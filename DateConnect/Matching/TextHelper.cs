using System;
using DateConnect.DataStructures;

namespace DateConnect.Matching
{
    public static class TextHelper
    {
        // Groups of related words that are treated as synonyms. The first word in each group is the canonical form.
        private static readonly string[][] SynonymGroups = new string[][]
        {
            new string[] { "hiking", "hike", "hiker", "trek", "trekking", "trail", "trails", "mountain", "mountains" },
            new string[] { "travel", "traveler", "traveller", "traveling", "travelling", "trip", "trips", "journey",
                           "explore", "exploring", "explorer", "adventure", "adventures", "wanderlust", "backpacking",
                           "abroad", "vacation", "vacations", "holiday", "holidays" },
            new string[] { "photography", "photographer", "photo", "photos", "photograph", "photographs", "camera" },
            new string[] { "music", "song", "songs", "sing", "singing", "singer", "concert", "concerts", "festival",
                           "festivals", "band", "bands", "guitar", "piano", "musician" },
            new string[] { "cooking", "cook", "chef", "baking", "bake", "baker", "recipe", "recipes", "food", "foodie",
                           "kitchen", "cuisine" },
            new string[] { "fitness", "gym", "workout", "workouts", "exercise", "training", "weights", "lifting",
                           "run", "running", "runner", "jogging", "crossfit" },
            new string[] { "gaming", "gamer", "game", "games", "videogames", "esports", "console", "playstation", "xbox", "nintendo" },
            new string[] { "coding", "coder", "code", "programming", "programmer", "developer", "software", "tech", "computer", "computers" },
            new string[] { "movie", "movies", "film", "films", "cinema", "netflix", "series", "documentary", "documentaries" },
            new string[] { "reading", "reader", "book", "books", "novel", "novels", "literature", "library", "bookworm" },
            new string[] { "yoga", "meditation", "meditate", "mindfulness", "pilates", "wellness" },
            new string[] { "dancing", "dance", "dancer", "salsa", "ballet", "zumba" },
            new string[] { "beach", "beaches", "sea", "ocean", "surf", "surfing", "surfer", "swim", "swimming", "snorkeling", "diving" },
            new string[] { "fishing", "fish", "fisherman", "angling" },
            new string[] { "gardening", "garden", "gardens", "gardener", "plant", "plants", "flower", "flowers" },
            new string[] { "camping", "camp", "outdoor", "outdoors", "nature", "tent" },
            new string[] { "sport", "sports", "football", "soccer", "basketball", "tennis", "cricket", "rugby", "volleyball", "athlete" },
            new string[] { "art", "artist", "painting", "paint", "drawing", "draw", "sketch", "museum", "gallery", "creative", "design", "designer" },
            new string[] { "family", "kid", "kids", "child", "children" },
            new string[] { "pet", "pets", "dog", "dogs", "puppy", "cat", "cats", "kitten", "animals" },
            new string[] { "relationship", "partner", "soulmate", "commitment" }
        };

        private static readonly StringHashTable StopWords;
        private static readonly StringHashTable SynonymIndex;

        static TextHelper()
        {
            StopWords = BuildStopWords();
            SynonymIndex = BuildSynonymIndex();
        }

        // Set of common words that are ignored when comparing text.
        private static StringHashTable BuildStopWords()
        {
            string[] words =
            {
                "the","and","for","are","but","not","you","your","with","this","that","from","have","has",
                "was","were","will","can","all","any","too","very","just","also","its","our","out","about",
                "into","over","who","what","when","where","how","they","them","their","she","him","her",
                "his","been","being","than","then","there","here","some","more","most","other","always",
                "like","love","loves","loved","loving","enjoy","enjoys","enjoying","really","looking","someone","person",
                "together","would","could","want","wants","need","needs","good","great","nice","something","anything","everything"
            };
            StringHashTable stopWordTable = new StringHashTable(128); 
            for (int wordIndex = 0; wordIndex < words.Length; wordIndex++) stopWordTable.Put(words[wordIndex], 1);  
            return stopWordTable;
        }

        // Synonym group index: keyword -> group number. Used to reduce related words to the same concept.
        private static StringHashTable BuildSynonymIndex()
        {
            StringHashTable index = new StringHashTable(512);
            for (int groupIndex = 0; groupIndex < SynonymGroups.Length; groupIndex++) 
            {
                for (int wordIndex = 0; wordIndex < SynonymGroups[groupIndex].Length; wordIndex++)  
                {
                    string synonymWord = SynonymGroups[groupIndex][wordIndex];  
                    index.Put(synonymWord, groupIndex);         
                    index.Put(Stem(synonymWord), groupIndex);   
                }
            }
            return index;
        }

        // Simple suffix stripping (plurals, -ing, -ed, trailing e/y) so related word forms look the same ("travelling", "travelled", "travels" -> "travel"; "hike", "hikes" -> "hik").
        public static string Stem(string word)
        {
            if (word == null) return "";
            if (word.Length <= 3) return word;
            string stemmedWord = word; 

            if (stemmedWord.Length > 4 && stemmedWord.EndsWith("ies", StringComparison.Ordinal))
                stemmedWord = stemmedWord.Substring(0, stemmedWord.Length - 3) + "i";
            else if (stemmedWord.Length > 4 && (stemmedWord.EndsWith("ches", StringComparison.Ordinal) || stemmedWord.EndsWith("shes", StringComparison.Ordinal)
                  || stemmedWord.EndsWith("xes", StringComparison.Ordinal) || stemmedWord.EndsWith("sses", StringComparison.Ordinal)
                  || stemmedWord.EndsWith("zes", StringComparison.Ordinal)))
                stemmedWord = stemmedWord.Substring(0, stemmedWord.Length - 2);
            else if (stemmedWord.EndsWith("s", StringComparison.Ordinal) && !stemmedWord.EndsWith("ss", StringComparison.Ordinal)
                  && !stemmedWord.EndsWith("us", StringComparison.Ordinal) && !stemmedWord.EndsWith("is", StringComparison.Ordinal))
                stemmedWord = stemmedWord.Substring(0, stemmedWord.Length - 1);

            if (stemmedWord.Length > 5 && stemmedWord.EndsWith("ing", StringComparison.Ordinal))
                stemmedWord = RemoveDoubleEnd(stemmedWord.Substring(0, stemmedWord.Length - 3));
            else if (stemmedWord.Length > 4 && stemmedWord.EndsWith("ed", StringComparison.Ordinal))
                stemmedWord = RemoveDoubleEnd(stemmedWord.Substring(0, stemmedWord.Length - 2));

            if (stemmedWord.Length > 3 && stemmedWord.EndsWith("e", StringComparison.Ordinal))
                stemmedWord = stemmedWord.Substring(0, stemmedWord.Length - 1);
            else if (stemmedWord.Length > 3 && stemmedWord.EndsWith("y", StringComparison.Ordinal))
                stemmedWord = stemmedWord.Substring(0, stemmedWord.Length - 1) + "i";

            return stemmedWord;
        }

        /// Removes a double letter at the end of a word, except for vowels and s/z. So "hiking" -> "hik", but "hobby" -> "hobbi".
        private static string RemoveDoubleEnd(string word)  
        {
            int wordLength = word.Length;  
            if (wordLength >= 3 && word[wordLength - 1] == word[wordLength - 2])
            {
                char lastCharacter = word[wordLength - 1];  
                if (lastCharacter != 'a' && lastCharacter != 'e' && lastCharacter != 'i' && lastCharacter != 'o'
                    && lastCharacter != 'u' && lastCharacter != 's' && lastCharacter != 'z')
                    return word.Substring(0, wordLength - 1);
            }
            return word;
        }

        ///The keyword used for comparing: the concept of its synonym group, otherwise its stem.
        public static string Normalise(string word)
        {
            double groupNumber;  
            if (SynonymIndex.TryGet(word, out groupNumber)) return SynonymGroups[(int)groupNumber][0];
            string stem = Stem(word);
            if (SynonymIndex.TryGet(stem, out groupNumber)) return SynonymGroups[(int)groupNumber][0];
            return stem;
        }

        /// Counts the words in a text, ignoring stop words and reducing to stems. Returns a table of keyword -> count.
        public static StringHashTable CountWords(string text)
        {
            StringHashTable words = new StringHashTable();
            if (string.IsNullOrWhiteSpace(text)) return words;
            int wordStart = -1;  
            for (int characterIndex = 0; characterIndex <= text.Length; characterIndex++) 
            {
                bool isWordCharacter = characterIndex < text.Length && char.IsLetterOrDigit(text[characterIndex]);  
                if (isWordCharacter)
                {
                    if (wordStart < 0) wordStart = characterIndex;
                }
                else if (wordStart >= 0)
                {
                    string currentWord = text.Substring(wordStart, characterIndex - wordStart).ToLowerInvariant();  
                    wordStart = -1;
                    if (currentWord.Length >= 3 && !StopWords.ContainsKey(currentWord)) words.Add(Normalise(currentWord), 1);
                }
            }
            return words;
        }

        /// Parses a comma-separated list of interest labels into a set of interest keys, and optionally fills the labels and keys arrays for showing on screen.
        public static StringHashTable ParseInterests(string commaSeparatedInterests, DynamicArray<string>? labels, DynamicArray<string>? keys)  
        {
            StringHashTable interestSet = new StringHashTable();  
            if (string.IsNullOrWhiteSpace(commaSeparatedInterests)) return interestSet;
            string[] parts = commaSeparatedInterests.Split(new char[] { ',', ';' });
            for (int partIndex = 0; partIndex < parts.Length; partIndex++)  
            {
                string label = parts[partIndex].Trim().ToLowerInvariant();
                if (label.Length == 0) continue;
                string key = InterestKey(label);
                if (key.Length == 0 || interestSet.ContainsKey(key)) continue;
                interestSet.Put(key, 1);
                if (labels != null) labels.Add(label);
                if (keys != null) keys.Add(key);
            }
            return interestSet;
        }

        public static StringHashTable ParseInterests(string commaSeparatedInterests)  
        {
            return ParseInterests(commaSeparatedInterests, null, null);
        }

        // "board games" -> "board game"; "hike" -> "hiking" (synonym group); words are joined back with a space.
        private static string InterestKey(string label)
        {
            string key = "";
            int wordStart = -1;  
            for (int characterIndex = 0; characterIndex <= label.Length; characterIndex++)  
            {
                bool isWordCharacter = characterIndex < label.Length && char.IsLetterOrDigit(label[characterIndex]);  
                if (isWordCharacter)
                {
                    if (wordStart < 0) wordStart = characterIndex;
                }
                else if (wordStart >= 0)
                {
                    string currentWord = label.Substring(wordStart, characterIndex - wordStart);  
                    wordStart = -1;
                    key += (key.Length > 0 ? " " : "") + Normalise(currentWord);
                }
            }
            return key;
        }
    }
}