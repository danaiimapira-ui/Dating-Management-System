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

        public const double AgeToleranceYears =
            WeightedMatchingStrategy.AgeToleranceYears;

        public const double MaxDistanceKm =
            WeightedMatchingStrategy.MaxDistanceKm;

        public const double MissingFactorValue =
            WeightedMatchingStrategy.MissingFactorValue;

        private static readonly IMatchingStrategy defaultStrategy =
            new WeightedMatchingStrategy();

        public static CompatibilityResult Calculate(
            MatchProfile firstProfile,
            MatchProfile secondProfile)
        {
            return defaultStrategy.Calculate(firstProfile, secondProfile);
        }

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
