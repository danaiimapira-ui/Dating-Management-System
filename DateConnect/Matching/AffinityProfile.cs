using System;
using DateConnect.DataStructures;

namespace DateConnect.Matching
{
    // A user's affinity profile, which is learned from their actions on other profiles.
    public class AffinityProfile
    {
        private const double MaxWeight = 5.0;
        private readonly StringHashTable interests = new StringHashTable();
        private readonly StringHashTable keywords = new StringHashTable();
        private readonly StringHashTable labelIndex = new StringHashTable();
        private readonly DynamicArray<string> labels = new DynamicArray<string>();
        private double likedAgeSum;
        private int likedCount;
        public int ActionCount { get; private set; }
        public StringHashTable Interests { get { return interests; } }
        public StringHashTable Keywords { get { return keywords; } }

        // Learns from the viewer's actions on a candidate profile, updating the affinity profile accordingly.
        public void Learn(MatchProfile profile, bool liked)  
        {
            if (profile == null) throw new ArgumentNullException("profile");
            RememberLabels(profile);
            Nudge(interests, profile.InterestSet, liked ? 1.0 : -0.3);
            Nudge(keywords, profile.BioWords, liked ? 0.5 : -0.2);
            if (liked && profile.Age >= 18) { likedAgeSum += profile.Age; likedCount++; }
            ActionCount++;
        }

        // Returns the label for a given interest key, or the key itself if no label is found.
        public string LabelFor(string key)
        {
            double labelPosition;
            if (labelIndex.TryGet(key, out labelPosition)) return labels[(int)labelPosition];
            return key;
        }

        // Computes the affinity score for a given candidate profile, based on the learned interests, keywords, and age preferences.
        public double Score(MatchProfile profile)  
        {
            double interestAffinity = Average(interests, profile.InterestSet) / MaxWeight;   
            double keywordAffinity = Average(keywords, profile.BioWords) / MaxWeight;        
            double ageAffinity = 0;
            if (likedCount > 0 && profile.Age >= 18)
            {
                double averageLikedAge = likedAgeSum / likedCount;  
                double closeness = 1.0 - Math.Abs(profile.Age - averageLikedAge) / 10.0;
                if (closeness < 0) closeness = 0;
                ageAffinity = closeness * 2 - 1;
            }
            double combinedAffinity = 0.60 * interestAffinity + 0.25 * keywordAffinity + 0.15 * ageAffinity; 
            return (combinedAffinity + 1.0) / 2.0 * 100.0;
        }

        // Remembers the labels for the interest keys in the given profile, so they can be used for display purposes.
        private void RememberLabels(MatchProfile profile) 
        {
            DynamicArray<string> interestKeys = profile.InterestSet.Keys(); 
            for (int keyIndex = 0; keyIndex < interestKeys.Count; keyIndex++)  
            {
                if (!labelIndex.ContainsKey(interestKeys[keyIndex]))
                {
                    labelIndex.Put(interestKeys[keyIndex], labels.Count);
                    labels.Add(profile.InterestLabel(interestKeys[keyIndex]));
                }
            }
        }

        // Nudges the weights in the given table based on the terms in the given profile, increasing or decreasing them by the specified step.
        private static void Nudge(StringHashTable table, StringHashTable terms, double step)
        {
            DynamicArray<string> termKeys = terms.Keys();  
            for (int keyIndex = 0; keyIndex < termKeys.Count; keyIndex++)  
            {
                double updatedWeight = table.GetOrDefault(termKeys[keyIndex]) + step; 
                if (updatedWeight > MaxWeight) updatedWeight = MaxWeight;
                if (updatedWeight < -MaxWeight) updatedWeight = -MaxWeight;
                table.Put(termKeys[keyIndex], updatedWeight);
            }
        }

        // Computes the average weight of the terms in the given profile, based on the weights in the given table.
        private static double Average(StringHashTable weights, StringHashTable terms)
        {
            if (terms.Count == 0) return 0;
            DynamicArray<string> termKeys = terms.Keys();  
            double weightSum = 0;  
            for (int keyIndex = 0; keyIndex < termKeys.Count; keyIndex++) weightSum += weights.GetOrDefault(termKeys[keyIndex]);  
            return weightSum / termKeys.Count;
        }
    }
}