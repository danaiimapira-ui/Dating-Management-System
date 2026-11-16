using System;
using DateConnect.DataStructures;

namespace DateConnect.Matching
{
    /// Compatibility result between two profiles, with scores for each factor and a base score.
    public class MatchProfile
    {
        /// The unique user ID of the profile.
        private string interests = "";

        // The free-text bio of the profile.
        private string bio = "";

        // Set of interest keys, used for comparing and learning.
        private StringHashTable interestSet;

        // The interest keys this user typed (for showing on screen).
        private DynamicArray<string> interestKeys;

        // The wording this user typed for an interest key (for showing on screen).
        private DynamicArray<string> interestLabels;

        // Set of words in the bio, used for comparing and learning.
        private StringHashTable bioWords;

        public int UserId { get; set; }
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public int MinAgePref { get; set; }
        public int MaxAgePref { get; set; }
        public DateTime LastActive { get; set; }
        public bool IsActive { get; set; } = true;
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string LocationName { get; set; } = "";

        ///Comma-separated list of interest keys and labels, e.g. "hiking:Hiking, music:Music".
        public string Interests
        {
            get { return interests; }
            set { interests = value ?? ""; interestSet = null; interestKeys = null; interestLabels = null; }
        }

        ///>Free text, e.g. "I love hiking and music".
        public string Bio
        {
            get { return bio; }
            set { bio = value ?? ""; bioWords = null; }
        }

        ///Set of interest keys, used for comparing and learning.
        public StringHashTable InterestSet
        {
            get { EnsureInterests(); return interestSet; }
        }

        ///The interest keys this user typed (for showing on screen).
        public DynamicArray<string> InterestKeys
        {
            get { EnsureInterests(); return interestKeys; }
        }

        ///The wording this user typed for an interest key (for showing on screen).
        public DynamicArray<string> InterestLabels
        {
            get { EnsureInterests(); return interestLabels; }
        }

        ///The wording this user typed for an interest key (for showing on screen).
        public string InterestLabel(string key)
        {
            EnsureInterests();
            for (int i = 0; i < interestKeys.Count; i++)
                if (interestKeys[i] == key) return interestLabels[i];
            return key;
        }

        //>Set of words in the bio, used for comparing and learning.
        public StringHashTable BioWords
        {
            get { if (bioWords == null) bioWords = TextHelper.CountWords(bio); return bioWords; }
        }

        ///Parses the Interests string into a set of keys and labels.
        private void EnsureInterests()
        {
            if (interestSet != null) return;
            interestLabels = new DynamicArray<string>();
            interestKeys = new DynamicArray<string>();
            interestSet = TextHelper.ParseInterests(interests, interestLabels, interestKeys);
        }
    }
}