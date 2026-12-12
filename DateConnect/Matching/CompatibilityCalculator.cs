namespace DateConnect.Matching
{
    // Stores the result of a compatibility calculation.
    public class CompatibilityResult
    {
        public double? InterestScore;
        public double? AgeScore;
        public double? BioScore;
        public double? LocationScore;
        public double? DistanceKm;
        public double BaseScore;
        public int SharedInterestCount;
        public string SharedInterests = "";
    }

    // Maintains compatibility with existing code that uses CompatibilityCalculator.
    public static class CompatibilityCalculator
    {
        public const double WInterests = WeightedMatchingStrategy.WInterests;
        public const double WAge = WeightedMatchingStrategy.WAge;
        public const double WBio = WeightedMatchingStrategy.WBio;
        public const double WLocation = WeightedMatchingStrategy.WLocation;

        // The maximum distance in kilometers for which a match is considered compatible.
        public const double AgeToleranceYears =
            WeightedMatchingStrategy.AgeToleranceYears;

        // The maximum distance in kilometers for which a match is considered compatible.
        public const double MaxDistanceKm =
            WeightedMatchingStrategy.MaxDistanceKm;

        // The value used to represent a missing factor in the compatibility calculation.
        public const double MissingFactorValue =
            WeightedMatchingStrategy.MissingFactorValue;

        // The default matching strategy used for compatibility calculations.
        private static readonly IMatchingStrategy defaultStrategy =
            new WeightedMatchingStrategy();

        // Calculates the compatibility between two profiles using the default matching strategy.
        public static CompatibilityResult Calculate(
            MatchProfile firstProfile,
            MatchProfile secondProfile)
        {
            return defaultStrategy.Calculate(firstProfile, secondProfile);
        }

        // Calculates the distance in kilometers between two geographic coordinates.
        public static double DistanceBetweenKm(
            double firstLatitude,
            double firstLongitude,
            double secondLatitude,
            double secondLongitude)
        {
            return WeightedMatchingStrategy.DistanceBetweenKm(
                firstLatitude,
                firstLongitude,
                secondLatitude,
                secondLongitude);
        }
    }
}
