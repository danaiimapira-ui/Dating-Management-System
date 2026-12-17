using DateConnect.Matching;

namespace DateConnect.Tests;

[TestClass]
public sealed class WeightedMatchingStrategyTests
{
    private static MatchProfile CreateProfile(int age, int minAge, int maxAge, string interests, string bio, double? latitude, double? longitude)
    {
        return new MatchProfile
        {
            Age = age,
            MinAgePref = minAge,
            MaxAgePref = maxAge,
            Interests = interests,
            Bio = bio,
            Latitude = latitude,
            Longitude = longitude
        };
    }

    [TestMethod]
    public void Calculate_OneSharedInterestOutOfFive_InterestScoreIsPointTwo()
    {
        MatchProfile first = CreateProfile(23, 22, 30, "Reading, Photography, Travelling", "", null, null);
        MatchProfile second = CreateProfile(34, 29, 42, "History, Travel, Architecture", "", null, null);
        WeightedMatchingStrategy strategy = new WeightedMatchingStrategy();

        CompatibilityResult result = strategy.Calculate(first, second);

        Assert.AreEqual(0.2, result.InterestScore!.Value, 0.000001);
        Assert.AreEqual(1, result.SharedInterestCount);
    }

    [TestMethod]
    public void Calculate_BothAgesOutsideRange_AgeScoreIsAverageOfBothFits()
    {
        MatchProfile first = CreateProfile(23, 22, 30, "Music", "", null, null);
        MatchProfile second = CreateProfile(34, 29, 42, "Music", "", null, null);
        WeightedMatchingStrategy strategy = new WeightedMatchingStrategy();

        CompatibilityResult result = strategy.Calculate(first, second);

        Assert.AreEqual(0.5, result.AgeScore!.Value, 0.000001);
    }

    [TestMethod]
    public void Calculate_SameCoordinates_LocationScoreIsOne()
    {
        MatchProfile first = CreateProfile(25, 20, 30, "Music", "", -20.1609, 57.5012);
        MatchProfile second = CreateProfile(25, 20, 30, "Music", "", -20.1609, 57.5012);
        WeightedMatchingStrategy strategy = new WeightedMatchingStrategy();

        CompatibilityResult result = strategy.Calculate(first, second);

        Assert.AreEqual(1, result.LocationScore!.Value, 0.000001);
    }

    [TestMethod]
    public void Calculate_MoreThanFiftyKmApart_LocationScoreIsZero()
    {
        MatchProfile first = CreateProfile(25, 20, 30, "Music", "", 0, 0);
        MatchProfile second = CreateProfile(25, 20, 30, "Music", "", 0, 1);
        WeightedMatchingStrategy strategy = new WeightedMatchingStrategy();

        CompatibilityResult result = strategy.Calculate(first, second);

        Assert.AreEqual(0, result.LocationScore!.Value);
    }

    [TestMethod]
    public void Calculate_OneProfileHasNoInterests_InterestScoreIsNull()
    {
        MatchProfile first = CreateProfile(25, 20, 30, "", "", null, null);
        MatchProfile second = CreateProfile(25, 20, 30, "Music, Travel", "", null, null);
        WeightedMatchingStrategy strategy = new WeightedMatchingStrategy();

        CompatibilityResult result = strategy.Calculate(first, second);

        Assert.IsNull(result.InterestScore);
    }

    [TestMethod]
    public void Calculate_OneBioIsEmpty_BioScoreIsNull()
    {
        MatchProfile first = CreateProfile(25, 20, 30, "Music", "", null, null);
        MatchProfile second = CreateProfile(25, 20, 30, "Music", "Beach walks and music", null, null);
        WeightedMatchingStrategy strategy = new WeightedMatchingStrategy();

        CompatibilityResult result = strategy.Calculate(first, second);

        Assert.IsNull(result.BioScore);
    }

    [TestMethod]
    public void Calculate_AllFourScoresMissing_BaseScoreIsZero()
    {
        MatchProfile first = CreateProfile(0, 0, 0, "", "", null, null);
        MatchProfile second = CreateProfile(0, 0, 0, "", "", null, null);
        WeightedMatchingStrategy strategy = new WeightedMatchingStrategy();

        CompatibilityResult result = strategy.Calculate(first, second);

        Assert.IsNull(result.InterestScore);
        Assert.IsNull(result.AgeScore);
        Assert.IsNull(result.BioScore);
        Assert.IsNull(result.LocationScore);
        Assert.AreEqual(0, result.BaseScore);
    }

    [TestMethod]
    public void Calculate_ProfilesSwapped_GivesSameScores()
    {
        MatchProfile first = CreateProfile(23, 22, 30, "Reading, Photography, Travelling", "Usually reading a book or planning my next trip.", -20.2761, 57.3636);
        MatchProfile second = CreateProfile(34, 29, 42, "History, Travel, Architecture", "Exploring historic places whenever I get the chance.", -20.2386, 57.7869);
        WeightedMatchingStrategy strategy = new WeightedMatchingStrategy();

        CompatibilityResult forward = strategy.Calculate(first, second);
        CompatibilityResult backward = strategy.Calculate(second, first);

        Assert.AreEqual(forward.InterestScore!.Value, backward.InterestScore!.Value, 0.000000001);
        Assert.AreEqual(forward.AgeScore!.Value, backward.AgeScore!.Value, 0.000000001);
        Assert.AreEqual(forward.BioScore!.Value, backward.BioScore!.Value, 0.000000001);
        Assert.AreEqual(forward.LocationScore!.Value, backward.LocationScore!.Value, 0.000000001);
        Assert.AreEqual(forward.BaseScore, backward.BaseScore, 0.000000001);
    }

    [TestMethod]
    public void Calculate_NullProfile_ThrowsArgumentNullException()
    {
        MatchProfile first = CreateProfile(25, 20, 30, "Music", "", null, null);
        WeightedMatchingStrategy strategy = new WeightedMatchingStrategy();

        Func<object?> calculate = () => strategy.Calculate(first, null!);

        Assert.ThrowsExactly<ArgumentNullException>(calculate);
    }

    [TestMethod]
    public void DistanceBetweenKm_SamePoint_ReturnsZero()
    {
        double latitude = -20.1609;
        double longitude = 57.5012;

        double distance = WeightedMatchingStrategy.DistanceBetweenKm(latitude, longitude, latitude, longitude);

        Assert.AreEqual(0, distance, 0.000001);
    }

    [TestMethod]
    public void DistanceBetweenKm_OneDegreeAlongEquator_ReturnsAbout111Km()
    {
        double expected = 2 * Math.PI * 6371.0 / 360;

        double distance = WeightedMatchingStrategy.DistanceBetweenKm(0, 0, 0, 1);

        Assert.AreEqual(111.19, expected, 0.01);
        Assert.AreEqual(expected, distance, 0.5);
    }
}
