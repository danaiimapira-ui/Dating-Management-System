using System;
using DateConnect.DataStructures;

namespace DateConnect.Matching
{
    /// <summary>
    /// What one user has "taught" the system through likes/passes.
    /// Interest and keyword weights are clamped to [-5, 5] so results cannot collapse onto one narrow type.
    /// </summary>
    public class AffinityProfile
    {
        /// Maximum absolute weight for interests and keywords. Weights are clamped to [-MaxWeight, MaxWeight].
        private const double MaxWeight = 5.0;

        /// Set of interest keys the user has liked or passed on, with weights.
        private readonly StringHashTable interests = new StringHashTable();

        // Index of the interest keys the user has liked or passed on, so they can be shown later.
        private readonly StringHashTable keywords = new StringHashTable();

        // Index of the labels the user typed for the interest keys, so they can be shown later.
        private readonly StringHashTable labelIndex = new StringHashTable();

        /// Labels the user typed for the interest keys, in the same order as labelIndex.
        private readonly DynamicArray<string> labels = new DynamicArray<string>();

        // Number of profiles the user has liked that have an age >= 18, and the sum of their ages.
        private double likedAgeSum;

        // Number of profiles the user has liked that have an age >= 18, and the sum of their ages.
        private int likedCount;

        /// Number of profiles the user has liked or passed on.
        public int ActionCount { get; private set; }

        /// Set of interest keys the user has liked or passed on, with weights.
        public StringHashTable Interests { get { return interests; } }

        // Set of interest keys the user has liked or passed on, with weights.
        public StringHashTable Keywords { get { return keywords; } }

        /// Learns from a profile that the user liked or passed on. Liked profiles are weighted more heavily.
        public void Learn(MatchProfile p, bool liked)
        {
            if (p == null) throw new ArgumentNullException("p");
            RememberLabels(p);
            Nudge(interests, p.InterestSet, liked ? 1.0 : -0.3);
            Nudge(keywords, p.BioWords, liked ? 0.5 : -0.2);
            if (liked && p.Age >= 18) { likedAgeSum += p.Age; likedCount++; }
            ActionCount++;
        }

        // Returns the label the user typed for an interest key, or the key itself if not found.
        public string LabelFor(string key)
        {
            double index;
            if (labelIndex.TryGet(key, out index)) return labels[(int)index];
            return key;
        }

        ///Score of how well the profile matches the affinity profile, 0..100.
        public double Score(MatchProfile p)
        {
            double iAff = Average(interests, p.InterestSet) / MaxWeight;   ///-1..1
            double kAff = Average(keywords, p.BioWords) / MaxWeight;       // -1..1
            double aAff = 0;
            if (likedCount > 0 && p.Age >= 18)
            {
                double avg = likedAgeSum / likedCount;
                double closeness = 1.0 - Math.Abs(p.Age - avg) / 10.0;
                if (closeness < 0) closeness = 0;
                aAff = closeness * 2 - 1;
            }
            double combined = 0.60 * iAff + 0.25 * kAff + 0.15 * aAff;
            return (combined + 1.0) / 2.0 * 100.0;
        }

        /// Remembers the labels for the interest keys in the profile, so they can be shown later.
        private void RememberLabels(MatchProfile p)
        {
            DynamicArray<string> keys = p.InterestSet.Keys();
            for (int i = 0; i < keys.Count; i++)
            {
                if (!labelIndex.ContainsKey(keys[i]))
                {
                    labelIndex.Put(keys[i], labels.Count);
                    labels.Add(p.InterestLabel(keys[i]));
                }
            }
        }

        /// Adds or subtracts a step to the weights of the terms in the table, clamped to [-MaxWeight, MaxWeight].
        private static void Nudge(StringHashTable table, StringHashTable terms, double step)
        {
            DynamicArray<string> keys = terms.Keys();
            for (int i = 0; i < keys.Count; i++)
            {
                double v = table.GetOrDefault(keys[i]) + step;
                if (v > MaxWeight) v = MaxWeight;
                if (v < -MaxWeight) v = -MaxWeight;
                table.Put(keys[i], v);
            }
        }

        ///Average weight of the terms in the table, or 0 if there are no terms.
        private static double Average(StringHashTable weights, StringHashTable terms)
        {
            if (terms.Count == 0) return 0;
            DynamicArray<string> keys = terms.Keys();
            double sum = 0;
            for (int i = 0; i < keys.Count; i++) sum += weights.GetOrDefault(keys[i]);
            return sum / keys.Count;
        }
    }
}