
using System;
using DateConnect.DataStructures;

namespace DateConnect.Matching
{
    // Implements the existing weighted compatibility calculation.
    public class WeightedMatchingStrategy : IMatchingStrategy
    {
        // Weight of each factor in the base score (they add up to 1.0).
        public const double WInterests = 0.35;
        public const double WAge = 0.20;
        public const double WBio = 0.25;
        public const double WLocation = 0.20;
        public const double AgeToleranceYears = 10.0;
        public const double MaxDistanceKm = 50.0;
        public const double MissingFactorValue = 0.2;

        // Calculates every factor, combines them into a 0-100 base score and returns the breakdown.
        public CompatibilityResult Calculate(
            MatchProfile firstProfile,
            MatchProfile secondProfile)
        {
            if (firstProfile == null || secondProfile == null)
                throw new ArgumentNullException();

            CompatibilityResult result = new CompatibilityResult();

            result.InterestScore = Jaccard(firstProfile, secondProfile, result);
            result.AgeScore = AgeCompatibility(firstProfile, secondProfile);
            result.BioScore = Cosine(firstProfile.BioWords, secondProfile.BioWords);
            result.LocationScore = LocationCompatibility(firstProfile, secondProfile, result);

            // Add up only the factors that could be calculated.
            double weightedSum = 0;
            double availableWeight = 0;

            if (result.InterestScore.HasValue)
            {
                weightedSum += WInterests * result.InterestScore.Value;
                availableWeight += WInterests;
            }

            if (result.AgeScore.HasValue)
            {
                weightedSum += WAge * result.AgeScore.Value;
                availableWeight += WAge;
            }

            if (result.BioScore.HasValue)
            {
                weightedSum += WBio * result.BioScore.Value;
                availableWeight += WBio;
            }

            if (result.LocationScore.HasValue)
            {
                weightedSum += WLocation * result.LocationScore.Value;
                availableWeight += WLocation;
            }

            double totalWeight = WInterests + WAge + WBio + WLocation;

            // Missing factors count as MissingFactorValue; if every factor is missing the score is 0.
            result.BaseScore = availableWeight > 0
                ? (weightedSum + (totalWeight - availableWeight) * MissingFactorValue)
                    / totalWeight * 100.0
                : 0.0;

            return result;
        }

        // Missing factors count as MissingFactorValue; if every factor is missing the score is 0.
        private static double? Jaccard(
            MatchProfile firstProfile,
            MatchProfile secondProfile,
            CompatibilityResult result)
        {
            StringHashTable firstInterestSet = firstProfile.InterestSet;
            StringHashTable secondInterestSet = secondProfile.InterestSet;

            if (firstInterestSet.Count == 0 || secondInterestSet.Count == 0)
                return null;

            DynamicArray<string> firstInterestKeys = firstProfile.InterestKeys;
            DynamicArray<string> firstInterestLabels = firstProfile.InterestLabels;

            int sharedCount = 0;
            string sharedNames = "";

            for (int interestIndex = 0;
                 interestIndex < firstInterestKeys.Count;
                 interestIndex++)
            {
                if (secondInterestSet.ContainsKey(firstInterestKeys[interestIndex]))
                {
                    sharedCount++;

                    sharedNames += (sharedNames.Length > 0 ? ", " : "")
                        + firstInterestLabels[interestIndex];
                }
            }

            result.SharedInterestCount = sharedCount;
            result.SharedInterests = sharedNames;

            int unionCount = firstInterestSet.Count
                + secondInterestSet.Count - sharedCount;

            return (double)sharedCount / unionCount;
        }

        // How well one person's age fits another's preferred range
        private static double? AgeFit(int age, int minimumAge, int maximumAge)
        {
            if (age < 18)
                return null;

            if (minimumAge <= 0 || maximumAge < minimumAge)
                return null;

            if (age >= minimumAge && age <= maximumAge)
                return 1.0;

            int ageDistance = age < minimumAge
                ? minimumAge - age
                : age - maximumAge;

            double score = 1.0 - ageDistance / AgeToleranceYears;

            return score < 0 ? 0 : score;
        }

        // Two-way age score: averages how well each person fits the other's preferences.
        private static double? AgeCompatibility(
            MatchProfile firstProfile,
            MatchProfile secondProfile)
        {
            double? secondFitsFirst = AgeFit(
                secondProfile.Age,
                firstProfile.MinAgePref,
                firstProfile.MaxAgePref);

            double? firstFitsSecond = AgeFit(
                firstProfile.Age,
                secondProfile.MinAgePref,
                secondProfile.MaxAgePref);

            if (!secondFitsFirst.HasValue && !firstFitsSecond.HasValue)
                return null;

            if (!secondFitsFirst.HasValue)
                return firstFitsSecond;

            if (!firstFitsSecond.HasValue)
                return secondFitsFirst;

            return (secondFitsFirst.Value + firstFitsSecond.Value) / 2.0;
        }

        // Bio similarity using cosine similarity of the word-weight tables:
        // dot product divided by the product of the vector lengths.
        // Returns null if either bio has no usable words.
        private static double? Cosine(
            StringHashTable firstTable,
            StringHashTable secondTable)
        {
            if (firstTable.Count == 0 || secondTable.Count == 0)
                return null;

            double dotProduct = 0;
            double firstSquaredLength = 0;
            double secondSquaredLength = 0;

            DynamicArray<string> firstKeys = firstTable.Keys();

            for (int keyIndex = 0; keyIndex < firstKeys.Count; keyIndex++)
            {
                double firstValue = firstTable.GetOrDefault(firstKeys[keyIndex]);

                firstSquaredLength += firstValue * firstValue;

                double secondValue;

                if (secondTable.TryGet(firstKeys[keyIndex], out secondValue))
                    dotProduct += firstValue * secondValue;
            }

            DynamicArray<string> secondKeys = secondTable.Keys();

            for (int keyIndex = 0; keyIndex < secondKeys.Count; keyIndex++)
            {
                double secondValue = secondTable.GetOrDefault(secondKeys[keyIndex]);

                secondSquaredLength += secondValue * secondValue;
            }

            return dotProduct /
                (Math.Sqrt(firstSquaredLength) * Math.Sqrt(secondSquaredLength));
        }

        // Great-circle distance in kilometres between two coordinates (haversine formula).
        public static double DistanceBetweenKm(
            double firstLatitude,
            double firstLongitude,
            double secondLatitude,
            double secondLongitude)
        {
            const double EarthRadiusKm = 6371.0;

            double latitudeDifference = ToRadians(secondLatitude - firstLatitude);
            double longitudeDifference = ToRadians(secondLongitude - firstLongitude);

            double haversineValue =
                Math.Sin(latitudeDifference / 2) * Math.Sin(latitudeDifference / 2)
                + Math.Cos(ToRadians(firstLatitude))
                * Math.Cos(ToRadians(secondLatitude))
                * Math.Sin(longitudeDifference / 2)
                * Math.Sin(longitudeDifference / 2);

            // Rounding can push the value slightly above 1, which would break Math.Sqrt/Asin.
            if (haversineValue > 1)
                haversineValue = 1;

            return 2 * EarthRadiusKm * Math.Asin(Math.Sqrt(haversineValue));
        }

        private static double ToRadians(double degrees)
        {
            return degrees * Math.PI / 180.0;
        }

        // Location score: 1.0 at the same place, dropping linearly to 0 at MaxDistanceKm.
        // Also records the distance. Returns null if either profile has no coordinates.
        private static double? LocationCompatibility(
            MatchProfile firstProfile,
            MatchProfile secondProfile,
            CompatibilityResult result)
        {
            if (!firstProfile.Latitude.HasValue
                || !firstProfile.Longitude.HasValue
                || !secondProfile.Latitude.HasValue
                || !secondProfile.Longitude.HasValue)
            {
                return null;
            }

            double distanceKm = DistanceBetweenKm(
                firstProfile.Latitude.Value,
                firstProfile.Longitude.Value,
                secondProfile.Latitude.Value,
                secondProfile.Longitude.Value);

            result.DistanceKm = distanceKm;

            double score = 1.0 - distanceKm / MaxDistanceKm;

            return score < 0 ? 0 : score;
        }
    }
}
