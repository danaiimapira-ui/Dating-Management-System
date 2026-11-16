using System;
using DateConnect.DataStructures;

namespace DateConnect.Matching
{
    public class ScoredMatch
    {
        public MatchProfile Profile;
        public CompatibilityResult Compat;
        public double AffinityScore;   // 0..100
        public double FinalScore;      // 0..100
        public bool UsedLearning;
    }

    /// The match engine scores candidates for a viewer, using compatibility and affinity, and suggests the best ones.
    public class MatchEngine
    {
        // The number of actions (likes/passes) needed before the affinity profile is used in scoring.
        public const int ColdStartThreshold = 5;

        // The weight of the compatibility score in the final score, when the user has enough actions to use it.
        public const double BaseShare = 0.7;

        // The weight of the affinity score in the final score, when the user has enough actions to use it.
        public const double AffinityShare = 0.3;

        // The profile of the user who is viewing candidates and making like/pass decisions.
        private readonly MatchProfile viewer;

        // List of candidates to be scored and suggested, in the order they were passed in.
        private readonly DynamicArray<MatchProfile> candidates;

        // Tracks which candidates the viewer has already liked or passed on, so they are not suggested again.
        private readonly StringHashTable acted = new StringHashTable();

        // The viewer's affinity profile, which is updated as they like/pass candidates.
        private readonly AffinityProfile affinity = new AffinityProfile();

        // Max-heap of scored matches, highest score first. Ties -> most recently active, then lowest user id.
        private MaxHeap<ScoredMatch> heap;

        /// The viewer's affinity profile, which is updated as they like/pass candidates.
        public AffinityProfile Affinity { get { return affinity; } }

        /// Number of remaining suggestions in the heap.
        public int Remaining { get { return heap.Count; } }

        /// Initializes the match engine with a viewer and a list of candidates. The candidates are scored and stored in a max-heap.
        public MatchEngine(MatchProfile viewer, DynamicArray<MatchProfile> candidates)
        {
            if (viewer == null) throw new ArgumentNullException("viewer");
            if (candidates == null) throw new ArgumentNullException("candidates");
            this.viewer = viewer;
            this.candidates = candidates;
            heap = BuildHeap();
        }

        /// Excludes self, deleted profiles and anything already liked/passed.
        public bool IsEligible(MatchProfile c)
        {
            return c != null && c.UserId != viewer.UserId && c.IsActive && !acted.ContainsKey(c.UserId.ToString());
        }

        /// Returns a scored match for a candidate, with compatibility and affinity scores and a final score.
        public ScoredMatch Score(MatchProfile c)
        {
            ScoredMatch m = new ScoredMatch();
            m.Profile = c;
            m.Compat = CompatibilityCalculator.Calculate(viewer, c);
            m.AffinityScore = affinity.Score(c);
            m.UsedLearning = affinity.ActionCount >= ColdStartThreshold;
            m.FinalScore = m.UsedLearning
                ? BaseShare * m.Compat.BaseScore + AffinityShare * m.AffinityScore
                : m.Compat.BaseScore;
            return m;
        }

        /// Highest score first; ties -> most recently active, then lowest user id.
        private static int Compare(ScoredMatch a, ScoredMatch b)
        {
            int c = Math.Round(a.FinalScore, 4).CompareTo(Math.Round(b.FinalScore, 4));
            if (c != 0) return c;
            c = a.Profile.LastActive.CompareTo(b.Profile.LastActive);
            if (c != 0) return c;
            return b.Profile.UserId.CompareTo(a.Profile.UserId);
        }

        /// Builds a max-heap of all eligible candidates, scored with the current affinity profile.
        private MaxHeap<ScoredMatch> BuildHeap()
        {
            DynamicArray<ScoredMatch> scored = new DynamicArray<ScoredMatch>();
            for (int i = 0; i < candidates.Count; i++)
                if (IsEligible(candidates[i])) scored.Add(Score(candidates[i]));
            MaxHeap<ScoredMatch> h = new MaxHeap<ScoredMatch>(Compare);
            h.BuildFrom(scored);
            return h;
        }

        /// Removes and returns the best remaining suggestion, or null when none are left.
        public ScoredMatch NextSuggestion()
        {
            return heap.Count == 0 ? null : heap.ExtractMax();
        }

        public void Like(ScoredMatch m) { Record(m, true); }
        public void Pass(ScoredMatch m) { Record(m, false); }

        private void Record(ScoredMatch m, bool liked)
        {
            if (m == null) throw new ArgumentNullException("m");
            acted.Put(m.Profile.UserId.ToString(), 1);
            affinity.Learn(m.Profile, liked);
            heap = BuildHeap();   // re-score everything with the updated affinity
        }

        /// Replays saved likes/passes (oldest first) so the learning is restored when the user comes back.
        public void LoadHistory(DynamicArray<MatchAction> history)
        {
            if (history == null) return;
            for (int h = 0; h < history.Count; h++)
            {
                for (int i = 0; i < candidates.Count; i++)
                {
                    if (candidates[i].UserId == history[h].TargetUserId)
                    {
                        acted.Put(candidates[i].UserId.ToString(), 1);
                        affinity.Learn(candidates[i], history[h].Liked);
                        break;
                    }
                }
            }
            heap = BuildHeap();
        }

        /// Returns a sorted list of all remaining suggestions, without changing the heap.
        public DynamicArray<ScoredMatch> PreviewRanking()
        {
            MaxHeap<ScoredMatch> temp = BuildHeap();
            DynamicArray<ScoredMatch> result = new DynamicArray<ScoredMatch>();
            while (temp.Count > 0) result.Add(temp.ExtractMax());
            return result;
        }
    }
}