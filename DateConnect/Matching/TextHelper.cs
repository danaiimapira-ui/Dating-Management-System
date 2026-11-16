using System;
using DateConnect.DataStructures;

namespace DateConnect.Matching
{
    /// <summary>
    /// Turns free text into comparable keywords, using only our own code (no libraries):
    ///   1. split into lowercase words,
    ///   2. drop stop words (the, and, love ...),
    ///   3. reduce each word to a stem so "travel", "travels" and "travelling" become the same keyword,
    ///   4. map related words to one concept so "hike", "trekking" and "mountains" count as "hiking".
    /// Cost: O(m) for a text of m characters (hash table look-ups are O(1) on average).
    /// </summary>
    public static class TextHelper
    {
        // The first word of each group is the keyword the whole group is reduced to.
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

        ///Set of common words that are ignored when comparing text.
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
            StringHashTable t = new StringHashTable(128);
            for (int i = 0; i < words.Length; i++) t.Put(words[i], 1);
            return t;
        }

        /// Synonym group index: keyword -> group number. Used to reduce related words to the same concept.
        private static StringHashTable BuildSynonymIndex()
        {
            StringHashTable index = new StringHashTable(512);
            for (int g = 0; g < SynonymGroups.Length; g++)
            {
                for (int i = 0; i < SynonymGroups[g].Length; i++)
                {
                    string w = SynonymGroups[g][i];
                    index.Put(w, g);          // the word itself
                    index.Put(Stem(w), g);    // and its stem, so other forms of it are found too
                }
            }
            return index;
        }

        
        /// Simple suffix stripping (plurals, -ing, -ed, trailing e/y) so related word forms look the same"(travelling", "travelled", "travels" -> "travel"; "hike", "hikes" -> "hik").
        public static string Stem(string word)
        {
            if (word == null) return "";
            if (word.Length <= 3) return word;
            string w = word;

            // plurals
            if (w.Length > 4 && w.EndsWith("ies", StringComparison.Ordinal))
                w = w.Substring(0, w.Length - 3) + "i";
            else if (w.Length > 4 && (w.EndsWith("ches", StringComparison.Ordinal) || w.EndsWith("shes", StringComparison.Ordinal)
                  || w.EndsWith("xes", StringComparison.Ordinal) || w.EndsWith("sses", StringComparison.Ordinal)
                  || w.EndsWith("zes", StringComparison.Ordinal)))
                w = w.Substring(0, w.Length - 2);
            else if (w.EndsWith("s", StringComparison.Ordinal) && !w.EndsWith("ss", StringComparison.Ordinal)
                  && !w.EndsWith("us", StringComparison.Ordinal) && !w.EndsWith("is", StringComparison.Ordinal))
                w = w.Substring(0, w.Length - 1);

            // verb endings
            if (w.Length > 5 && w.EndsWith("ing", StringComparison.Ordinal))
                w = RemoveDoubleEnd(w.Substring(0, w.Length - 3));
            else if (w.Length > 4 && w.EndsWith("ed", StringComparison.Ordinal))
                w = RemoveDoubleEnd(w.Substring(0, w.Length - 2));

            // trailing e / y so "hike" = "hiking", "hobby" = "hobbies"
            if (w.Length > 3 && w.EndsWith("e", StringComparison.Ordinal))
                w = w.Substring(0, w.Length - 1);
            else if (w.Length > 3 && w.EndsWith("y", StringComparison.Ordinal))
                w = w.Substring(0, w.Length - 1) + "i";

            return w;
        }

        /// Removes a double letter at the end of a word, except for vowels and s/z. So "hiking" -> "hik", but "hobby" -> "hobbi".
        private static string RemoveDoubleEnd(string w)
        {
            int n = w.Length;
            if (n >= 3 && w[n - 1] == w[n - 2])
            {
                char c = w[n - 1];
                if (c != 'a' && c != 'e' && c != 'i' && c != 'o' && c != 'u' && c != 's' && c != 'z')
                    return w.Substring(0, n - 1);
            }
            return w;
        }

        ///The keyword used for comparing: the concept of its synonym group, otherwise its stem.
        public static string Normalise(string word)
        {
            double group;
            if (SynonymIndex.TryGet(word, out group)) return SynonymGroups[(int)group][0];
            string stem = Stem(word);
            if (SynonymIndex.TryGet(stem, out group)) return SynonymGroups[(int)group][0];
            return stem;
        }

        /// Counts the words in a text, ignoring stop words and reducing to stems. Returns a table of keyword -> count.
        public static StringHashTable CountWords(string text)
        {
            StringHashTable words = new StringHashTable();
            if (string.IsNullOrWhiteSpace(text)) return words;
            int start = -1;
            for (int i = 0; i <= text.Length; i++)
            {
                bool isWord = i < text.Length && char.IsLetterOrDigit(text[i]);
                if (isWord)
                {
                    if (start < 0) start = i;
                }
                else if (start >= 0)
                {
                    string w = text.Substring(start, i - start).ToLowerInvariant();
                    start = -1;
                    if (w.Length >= 3 && !StopWords.ContainsKey(w)) words.Add(Normalise(w), 1);
                }
            }
            return words;
        }

        /// Parses a comma-separated list of interest labels into a set of interest keys, and optionally fills the labels and keys arrays for showing on screen.
        public static StringHashTable ParseInterests(string csv, DynamicArray<string> labels, DynamicArray<string> keys)
        {
            StringHashTable set = new StringHashTable();
            if (string.IsNullOrWhiteSpace(csv)) return set;
            string[] parts = csv.Split(new char[] { ',', ';' });
            for (int i = 0; i < parts.Length; i++)
            {
                string label = parts[i].Trim().ToLowerInvariant();
                if (label.Length == 0) continue;
                string key = InterestKey(label);
                if (key.Length == 0 || set.ContainsKey(key)) continue;
                set.Put(key, 1);
                if (labels != null) labels.Add(label);
                if (keys != null) keys.Add(key);
            }
            return set;
        }

        public static StringHashTable ParseInterests(string csv)
        {
            return ParseInterests(csv, null, null);
        }

        // "board games" -> "board game"; "hike" -> "hiking" (synonym group); words are joined back with a space.
        private static string InterestKey(string label)
        {
            string key = "";
            int start = -1;
            for (int i = 0; i <= label.Length; i++)
            {
                bool isWord = i < label.Length && char.IsLetterOrDigit(label[i]);
                if (isWord)
                {
                    if (start < 0) start = i;
                }
                else if (start >= 0)
                {
                    string w = label.Substring(start, i - start);
                    start = -1;
                    key += (key.Length > 0 ? " " : "") + Normalise(w);
                }
            }
            return key;
        }
    }
}