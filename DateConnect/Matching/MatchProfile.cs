using System;
using DateConnect.DataStructures;

namespace DateConnect.Matching
{
    public class MatchProfile
    {
        private string interests = "";
        private string bio = "";
        private StringHashTable? interestSet;
        private DynamicArray<string>? interestKeys;
        private DynamicArray<string>? interestLabels;
        private StringHashTable? bioWords;
        public int UserId { get; set; }
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string Gender { get; set; } = "";
        public DynamicArray<string> PreferredGenders { get; set; }
            = new DynamicArray<string>();
        public int MinAgePref { get; set; }
        public int MaxAgePref { get; set; }
        public DateTime LastActive { get; set; }
        public bool IsActive { get; set; } = true;
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string LocationName { get; set; } = "";

        // Comma-separated list of interest keys and labels, e.g. "hiking:Hiking, music:Music".
        public string Interests
        {
            get { return interests; }
            set { interests = value ?? ""; interestSet = null; interestKeys = null; interestLabels = null; }
        }

        //Free text, e.g. "I love hiking and music".
        public string Bio
        {
            get { return bio; }
            set { bio = value ?? ""; bioWords = null; }
        }

        // Returns a hash table of interest keys and their labels.
        public StringHashTable InterestSet
        {
            get { EnsureInterests(); return interestSet!; }
        }

        //  Returns the interest keys in the same order as InterestLabels.
        public DynamicArray<string> InterestKeys
        {
            get { EnsureInterests(); return interestKeys!; }
        }

        // Returns the labels for the interest keys, in the same order as InterestKeys.
        public DynamicArray<string> InterestLabels
        {
            get { EnsureInterests(); return interestLabels!; }
        }

        // Returns the label for a given interest key, or the key itself if no label is found.
        public string InterestLabel(string key)
        {
            EnsureInterests();

            for (int keyIndex = 0; keyIndex < interestKeys!.Count; keyIndex++)
            {
                if (interestKeys[keyIndex] == key)
                    return interestLabels![keyIndex];
            }

            return key;
        }

        // Returns a hash table of words in the bio, with their counts.
        public StringHashTable BioWords
        {
            get { if (bioWords == null) bioWords = TextHelper.CountWords(bio); return bioWords; }
        }

        // Ensures that the interest set, keys, and labels are initialized by parsing the Interests string.
        private void EnsureInterests()
        {
            if (interestSet != null) return;
            interestLabels = new DynamicArray<string>();
            interestKeys = new DynamicArray<string>();
            interestSet = TextHelper.ParseInterests(interests, interestLabels, interestKeys);
        }
    }
}