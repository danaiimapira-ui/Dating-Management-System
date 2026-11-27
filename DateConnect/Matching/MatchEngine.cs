using System;
using DateConnect.DataStructures;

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
    }

    // The matching engine that scores and ranks candidate profiles for a viewer based on compatibility and affinity.
    public class MatchEngine
    {
        public const int ColdStartThreshold = 5;
        public const double BaseShare = 0.7;
        public const double AffinityShare = 0.3;
        private readonly MatchProfile viewer;
        private readonly DynamicArray<MatchProfile> candidates;
        private readonly StringHashTable acted = new StringHashTable();
        private readonly AffinityProfile affinity = new AffinityProfile();
        private MaxHeap<ScoredMatch> heap;
        public AffinityProfile Affinity { get { return affinity; } }
        public int Remaining { get { return heap.Count; } }

        // Initializes a new instance of the MatchEngine class with the specified viewer and candidate profiles.
        public MatchEngine(MatchProfile viewer, DynamicArray<MatchProfile> candidates)
        {
            if (viewer == null) throw new ArgumentNullException("viewer");
            if (candidates == null) throw new ArgumentNullException("candidates");
            this.viewer = viewer;
            this.candidates = candidates;
            heap = BuildHeap();
        }

        // Determines if a candidate profile is eligible for scoring and ranking, based on whether the viewer has already acted on it and if it is active.
        public bool IsEligible(MatchProfile candidate)  
        {
            return candidate != null && candidate.UserId != viewer.UserId && candidate.IsActive && !acted.ContainsKey(candidate.UserId.ToString());
        }

        // Scores a candidate profile, returning a ScoredMatch that includes compatibility and affinity scores, as well as the final score based on the viewer's learning state.
        public ScoredMatch Score(MatchProfile candidate)
        {
            ScoredMatch scoredMatch = new ScoredMatch
            {
                Profile = candidate,
                Compat = CompatibilityCalculator.Calculate(viewer, candidate)
            };
            scoredMatch.AffinityScore = affinity.Score(candidate);
            scoredMatch.UsedLearning = affinity.ActionCount >= ColdStartThreshold;
            scoredMatch.FinalScore = scoredMatch.UsedLearning
                ? BaseShare * scoredMatch.Compat.BaseScore + AffinityShare * scoredMatch.AffinityScore
                : scoredMatch.Compat.BaseScore;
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

        public void Like(ScoredMatch match) { Record(match, true); }  
        public void Pass(ScoredMatch match) { Record(match, false); }  

        private void Record(ScoredMatch match, bool liked)  
        {
            if (match == null) throw new ArgumentNullException("match");
            acted.Put(match.Profile.UserId.ToString(), 1);
            affinity.Learn(match.Profile, liked);
            heap = BuildHeap();   
        }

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
        
        public DynamicArray<ScoredMatch> PreviewRanking()
        {
            MaxHeap<ScoredMatch> temporaryHeap = BuildHeap(); 
            DynamicArray<ScoredMatch> ranking = new DynamicArray<ScoredMatch>();  
            while (temporaryHeap.Count > 0) ranking.Add(temporaryHeap.ExtractMax());
            return ranking;
        }
    }
}