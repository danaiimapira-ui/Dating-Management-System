using System;
using DateConnect.DataStructures;
using DateConnect.MachineLearning;

namespace DateConnect.Matching
{
    // Represents a scored match between the viewer and a candidate profile.
    public class ScoredMatch
    {
        public required MatchProfile Profile;
        public required CompatibilityResult Compat;
        public double AffinityScore;   
        public double FinalScore;    
        public bool UsedLearning;
        public float? MlProbability;
        public string? MlPredictionMessage;
    }

    // The matching engine that scores and ranks candidate profiles for a viewer based on compatibility and affinity.
    public class MatchEngine
    {
        public const int ColdStartThreshold = 5;
        public const double BaseShare = 0.7;
        public const double AffinityShare = 0.3;
        private readonly MatchProfile viewer;
        private readonly DynamicArray<MatchProfile> candidates;
        private readonly IMatchingStrategy matchingStrategy;
        private readonly MatchPredictionModel? mlModel;
        private readonly StringHashTable acted = new StringHashTable();
        private readonly StringHashTable excludedUsers = new StringHashTable();
        private readonly AffinityProfile affinity = new AffinityProfile();
        private MaxHeap<ScoredMatch> heap;
        public AffinityProfile Affinity { get { return affinity; } }
        public int Remaining { get { return heap.Count; } }

        // Initializes a new instance of the MatchEngine class with the specified viewer and candidate profiles.
        public MatchEngine(MatchProfile viewer, DynamicArray<MatchProfile> candidates)
            : this(
                viewer,
                candidates,
                new WeightedMatchingStrategy(),
                null)
        {
        }

        // Allows a different matching strategy to be supplied.
        public MatchEngine(MatchProfile viewer, DynamicArray<MatchProfile> candidates, IMatchingStrategy matchingStrategy)
            : this(
                viewer,
                candidates,
                matchingStrategy,
                null)
        {
        }

        // Allows the matching engine to receive an optional ML.NET model.
        internal MatchEngine(MatchProfile viewer, DynamicArray<MatchProfile> candidates, IMatchingStrategy matchingStrategy, MatchPredictionModel? mlModel)
        {
            if (viewer == null)
                throw new ArgumentNullException("viewer");

            if (candidates == null)
                throw new ArgumentNullException("candidates");

            if (matchingStrategy == null)
                throw new ArgumentNullException("matchingStrategy");

            this.viewer = viewer;
            this.candidates = candidates;
            this.matchingStrategy = matchingStrategy;
            this.mlModel = mlModel;

            heap = BuildHeap();
        }

        // Checks whether a user has selected a particular gender.
        private static bool HasGenderPreference(
            MatchProfile profile,
            string gender)
        {
            for (int i = 0; i < profile.PreferredGenders.Count; i++)
            {
                if (string.Equals(
                    profile.PreferredGenders[i],
                    gender,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        // Determines whether two users are mutually compatible by gender.
        private bool HasMutualGenderPreference(MatchProfile candidate)
        {
            bool viewerAcceptsCandidate =
                HasGenderPreference(viewer, candidate.Gender);

            bool candidateAcceptsViewer =
                HasGenderPreference(candidate, viewer.Gender);

            return viewerAcceptsCandidate && candidateAcceptsViewer;
        }

        // Loads users who have a pending request, rejected request, or confirmed match with the viewer.
        public void LoadExcludedUsers(DynamicArray<int> userIDs)
        {
            if (userIDs == null)
            {
                return;
            }

            for (int i = 0; i < userIDs.Count; i++)
            {
                excludedUsers.Put(userIDs[i].ToString(), 1);
            }

            heap = BuildHeap();
        }

        // Determines whether a candidate is eligible for matching.
        public bool IsEligible(MatchProfile candidate)
        {
            return candidate != null
                && candidate.UserId != viewer.UserId
                && candidate.IsActive
                && !acted.ContainsKey(candidate.UserId.ToString())
                && !excludedUsers.ContainsKey(candidate.UserId.ToString())
                && HasMutualGenderPreference(candidate);
        }

        // Scores a candidate profile, returning a ScoredMatch that includes compatibility and affinity scores, as well as the final score based on the viewer's learning state.
        public ScoredMatch Score(MatchProfile candidate)
        {
            ScoredMatch scoredMatch = new ScoredMatch
            {
                Profile = candidate,
                Compat = matchingStrategy.Calculate(viewer, candidate)
            };

            scoredMatch.AffinityScore = affinity.Score(candidate);

            scoredMatch.UsedLearning = affinity.ActionCount >= ColdStartThreshold;

            scoredMatch.FinalScore = scoredMatch.UsedLearning
                ? BaseShare * scoredMatch.Compat.BaseScore
                    + AffinityShare * scoredMatch.AffinityScore
                : scoredMatch.Compat.BaseScore;


            // Make an ML.NET prediction only when a trained model is available.
            if (mlModel != null && mlModel.IsTrained)
            {
                MatchTrainingData input = new MatchTrainingData
                {
                    InterestScore = scoredMatch.Compat.InterestScore.HasValue
                        ? (float)scoredMatch.Compat.InterestScore.Value
                        : 0.2f,

                    AgeScore = scoredMatch.Compat.AgeScore.HasValue
                        ? (float)scoredMatch.Compat.AgeScore.Value
                        : 0.2f,

                    BioScore = scoredMatch.Compat.BioScore.HasValue
                        ? (float)scoredMatch.Compat.BioScore.Value
                        : 0.2f,

                    LocationScore = scoredMatch.Compat.LocationScore.HasValue
                        ? (float)scoredMatch.Compat.LocationScore.Value
                        : 0.2f,

                    Liked = false
                };

                if (mlModel.TryPredict(
                    input,
                    out MatchPrediction? prediction,
                    out string predictionMessage)
                    && prediction != null)
                {
                    scoredMatch.MlProbability = prediction.Probability;
                }
                else
                {
                    scoredMatch.MlPredictionMessage = predictionMessage;
                }
            }

            return scoredMatch;
        }

        // Compares two ScoredMatch instances for ordering in the MaxHeap, prioritizing final score, then last active time, and finally user ID.
        private static int Compare(ScoredMatch firstMatch, ScoredMatch secondMatch)  
        {
            int comparisonResult = Math.Round(firstMatch.FinalScore, 4).CompareTo(Math.Round(secondMatch.FinalScore, 4));  
            if (comparisonResult != 0) return comparisonResult;
            comparisonResult = firstMatch.Profile.LastActive.CompareTo(secondMatch.Profile.LastActive);
            if (comparisonResult != 0) return comparisonResult;
            return secondMatch.Profile.UserId.CompareTo(firstMatch.Profile.UserId);
        }

        // Builds a MaxHeap of ScoredMatch instances from the eligible candidate profiles, scoring each one and ordering them based on the comparison logic.
        private MaxHeap<ScoredMatch> BuildHeap()
        {
            DynamicArray<ScoredMatch> scoredMatches = new DynamicArray<ScoredMatch>();  
            for (int candidateIndex = 0; candidateIndex < candidates.Count; candidateIndex++)  
                if (IsEligible(candidates[candidateIndex])) scoredMatches.Add(Score(candidates[candidateIndex]));
            MaxHeap<ScoredMatch> newHeap = new MaxHeap<ScoredMatch>(Compare);  
            newHeap.BuildFrom(scoredMatches);
            return newHeap;
        }

        // Retrieves the next suggested match for the viewer, returning null if there are no more eligible candidates.
        public ScoredMatch? NextSuggestion()
        {
            if (heap.Count == 0)
            {
                return null;
            }
            else
            {
                return heap.ExtractMax();
            }
        }

        // Records that the viewer liked or disliked a particular match, updating the affinity profile and rebuilding the heap.
        public void Like(ScoredMatch match) { Record(match, true); }  
        public void Pass(ScoredMatch match) { Record(match, false); }

        // Records the viewer's action on a match, updating the acted table and learning from the match to update the affinity profile.
        private void Record(ScoredMatch match, bool liked)  
        {
            if (match == null) throw new ArgumentNullException("match");
            acted.Put(match.Profile.UserId.ToString(), 1);
            affinity.Learn(match.Profile, liked);
            heap = BuildHeap();   
        }

        // Loads the viewer's past actions on candidate profiles, updating the affinity profile and rebuilding the heap accordingly.
        public void LoadHistory(DynamicArray<MatchAction> history)
        {
            if (history == null) return;
            for (int historyIndex = 0; historyIndex < history.Count; historyIndex++)  
            {
                for (int candidateIndex = 0; candidateIndex < candidates.Count; candidateIndex++) 
                {
                    if (candidates[candidateIndex].UserId == history[historyIndex].TargetUserId)
                    {
                        acted.Put(candidates[candidateIndex].UserId.ToString(), 1);
                        affinity.Learn(candidates[candidateIndex], history[historyIndex].Liked);
                        break;
                    }
                }
            }
            heap = BuildHeap();
        }

        // Returns a preview ranking of the remaining eligible matches, ordered by their final scores.
        public DynamicArray<ScoredMatch> PreviewRanking()
        {
            MaxHeap<ScoredMatch> temporaryHeap = BuildHeap(); 
            DynamicArray<ScoredMatch> ranking = new DynamicArray<ScoredMatch>();  
            while (temporaryHeap.Count > 0) ranking.Add(temporaryHeap.ExtractMax());
            return ranking;
        }
    }
}