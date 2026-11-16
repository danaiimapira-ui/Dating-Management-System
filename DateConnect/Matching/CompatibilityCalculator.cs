using System;
using DateConnect.DataStructures;

namespace DateConnect.Matching
{
    ///Compatibility result between two profiles, with scores for each factor and a base score.
    public class CompatibilityResult
    {
        public double? InterestScore;      // 0..1, null when it cannot be computed
        public double? AgeScore;           // 0..1
        public double? BioScore;           // 0..1
        public double? LocationScore;      // 0..1, null when either user has no location
        public double? DistanceKm;         // straight-line distance, null when no location
        public double BaseScore;           // 0..100
        public int SharedInterestCount;
        public string SharedInterests = "";
    }

    ///Computes a compatibility score between two profiles, based on interests, age, bio, and location.
    public static class CompatibilityCalculator
    {
        // Keep the weights in one place so they can be tuned and shown in the report. They add up to 1.
        public const double WInterests = 0.35;

        // Weight for age compatibility. If either user has no valid age, this factor is treated as missing.
        public const double WAge = 0.20;

        // Weight for bio compatibility. If either user has no bio, this factor is treated as missing.
        public const double WBio = 0.25;

        // Weight for location compatibility. If either user has no location, this factor is treated as missing.
        public const double WLocation = 0.20;

        // Maximum age difference in years for compatibility. Beyond this, the score is 0.
        public const double AgeToleranceYears = 10.0;

        // Maximum distance in kilometers for location compatibility. Beyond this, the score is 0.
        public const double MaxDistanceKm = 50.0;

        // When a factor is missing (e.g. no interests, no location), treat it as this value in the weighted average.
        public const double MissingFactorValue = 0.2;

        /// Returns a compatibility result for two profiles, with scores for each factor and a base score.
        public static CompatibilityResult Calculate(MatchProfile a, MatchProfile b)
        {
            if (a == null || b == null) throw new ArgumentNullException();
            CompatibilityResult r = new CompatibilityResult();
            r.InterestScore = Jaccard(a, b, r);
            r.AgeScore = AgeCompatibility(a, b);
            r.BioScore = Cosine(a.BioWords, b.BioWords);
            r.LocationScore = LocationCompatibility(a, b, r);

            // Compute the weighted average of the scores, treating missing factors as MissingFactorValue.
            double sum = 0, weight = 0;
            if (r.InterestScore.HasValue) { sum += WInterests * r.InterestScore.Value; weight += WInterests; }
            if (r.AgeScore.HasValue) { sum += WAge * r.AgeScore.Value; weight += WAge; }
            if (r.BioScore.HasValue) { sum += WBio * r.BioScore.Value; weight += WBio; }
            if (r.LocationScore.HasValue) { sum += WLocation * r.LocationScore.Value; weight += WLocation; }

            // Compute the base score as a percentage, treating missing factors as MissingFactorValue.
            double totalWeight = WInterests + WAge + WBio + WLocation;
            r.BaseScore = weight > 0
                ? (sum + (totalWeight - weight) * MissingFactorValue) / totalWeight * 100.0
                : 0.0;
            return r;
        }

        // Returns the Jaccard similarity of the interest sets of two profiles, or null if either set is empty.
        private static double? Jaccard(MatchProfile a, MatchProfile b, CompatibilityResult r)
        {
            StringHashTable setA = a.InterestSet;
            StringHashTable setB = b.InterestSet;
            if (setA.Count == 0 || setB.Count == 0) return null;
            DynamicArray<string> keysA = a.InterestKeys;
            DynamicArray<string> labelsA = a.InterestLabels;
            int shared = 0;
            string names = "";
            for (int i = 0; i < keysA.Count; i++)
            {
                if (setB.ContainsKey(keysA[i]))
                {
                    shared++;
                    names += (names.Length > 0 ? ", " : "") + labelsA[i];
                }
            }
            r.SharedInterestCount = shared;
            r.SharedInterests = names;
            int union = setA.Count + setB.Count - shared;
            return (double)shared / union;
        }

        // Returns a score from 0 to 1 based on how well the age of one profile fits within the age range of the other profile, or null if neither profile has a valid age.
        private static double? AgeFit(int age, int min, int max)
        {
            if (age < 18) return null;
            if (min <= 0 || max < min) return null;
            if (age >= min && age <= max) return 1.0;
            int distance = age < min ? min - age : age - max;
            double v = 1.0 - distance / AgeToleranceYears;
            return v < 0 ? 0 : v;
        }

        /// Returns the compatibility score based on the age ranges of two profiles, or null if neither profile has a valid age.
        private static double? AgeCompatibility(MatchProfile a, MatchProfile b)
        {
            double? f1 = AgeFit(b.Age, a.MinAgePref, a.MaxAgePref);  // is B inside A's range?
            double? f2 = AgeFit(a.Age, b.MinAgePref, b.MaxAgePref);  // is A inside B's range?
            if (!f1.HasValue && !f2.HasValue) return null;
            if (!f1.HasValue) return f2;
            if (!f2.HasValue) return f1;
            return (f1.Value + f2.Value) / 2.0;
        }

        /// Returns the cosine similarity of two term-weight tables, or null if either table is empty.
        private static double? Cosine(StringHashTable a, StringHashTable b)
        {
            if (a.Count == 0 || b.Count == 0) return null;
            double dot = 0, na = 0, nb = 0;
            DynamicArray<string> ka = a.Keys();
            for (int i = 0; i < ka.Count; i++)
            {
                double va = a.GetOrDefault(ka[i]);
                na += va * va;
                double vb;
                if (b.TryGet(ka[i], out vb)) dot += va * vb;
            }
            DynamicArray<string> kb = b.Keys();
            for (int i = 0; i < kb.Count; i++)
            {
                double vb = b.GetOrDefault(kb[i]);
                nb += vb * vb;
            }
            return dot / (Math.Sqrt(na) * Math.Sqrt(nb));
        }

        /// Returns the straight-line distance in kilometers between two points on the Earth specified by latitude and longitude.
        public static double DistanceBetweenKm(double lat1, double lon1, double lat2, double lon2)
        {
            const double EarthRadiusKm = 6371.0;
            double dLat = ToRadians(lat2 - lat1);
            double dLon = ToRadians(lon2 - lon1);
            double h = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                     + Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2))
                     * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            if (h > 1) h = 1;
            return 2 * EarthRadiusKm * Math.Asin(Math.Sqrt(h));
        }

        /// Converts degrees to radians. O(1).
        private static double ToRadians(double degrees)
        {
            return degrees * Math.PI / 180.0;
        }

        /// Returns a score based on the distance between two profiles' locations, or null if either profile has no location.
        private static double? LocationCompatibility(MatchProfile a, MatchProfile b, CompatibilityResult r)
        {
            if (!a.Latitude.HasValue || !a.Longitude.HasValue || !b.Latitude.HasValue || !b.Longitude.HasValue)
                return null;
            double km = DistanceBetweenKm(a.Latitude.Value, a.Longitude.Value, b.Latitude.Value, b.Longitude.Value);
            r.DistanceKm = km;
            double score = 1.0 - km / MaxDistanceKm;
            return score < 0 ? 0 : score;
        }
    }
}