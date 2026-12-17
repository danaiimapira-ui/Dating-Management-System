using DateConnect.Matching;

namespace DateConnect.Tests;

[TestClass]
public sealed class AffinityProfileTests
{
    private static MatchProfile CreateProfile(int age, string interests, string bio)
    {
        return new MatchProfile { Age = age, Interests = interests, Bio = bio };
    }

    [TestMethod]
    public void Score_BeforeAnyLearning_ReturnsFifty()
    {
        AffinityProfile affinity = new AffinityProfile();
        MatchProfile candidate = CreateProfile(25, "Music, Travel", "Beach walks");

        double score = affinity.Score(candidate);

        Assert.AreEqual(50, score, 0.000001);
        Assert.AreEqual(0, affinity.ActionCount);
    }

    [TestMethod]
    public void Learn_LikedProfile_RaisesScoreOfSimilarProfile()
    {
        AffinityProfile affinity = new AffinityProfile();
        MatchProfile liked = CreateProfile(25, "Music, Travel", "Music and beach walks");
        MatchProfile similar = CreateProfile(26, "Music, Cooking", "Beach music");
        double before = affinity.Score(similar);

        affinity.Learn(liked, true);
        double after = affinity.Score(similar);

        Assert.IsGreaterThan(before, after);
        Assert.AreEqual(1, affinity.ActionCount);
    }

    [TestMethod]
    public void Learn_PassedProfile_LowersScoreOfSimilarProfile()
    {
        AffinityProfile affinity = new AffinityProfile();
        MatchProfile passed = CreateProfile(25, "Gaming", "Gaming every night");
        MatchProfile similar = CreateProfile(25, "Gaming", "Gaming");

        affinity.Learn(passed, false);
        double after = affinity.Score(similar);

        Assert.IsLessThan(50, after);
    }

    [TestMethod]
    public void Learn_TenLikes_InterestWeightStopsAtFive()
    {
        AffinityProfile affinity = new AffinityProfile();
        MatchProfile liked = CreateProfile(25, "Music", "Music");

        for (int like = 0; like < 10; like++)
        {
            affinity.Learn(liked, true);
        }

        Assert.AreEqual(5, affinity.Interests.GetOrDefault("music"), 0.000001);
    }

    [TestMethod]
    public void Learn_TwentyPasses_InterestWeightStopsAtMinusFive()
    {
        AffinityProfile affinity = new AffinityProfile();
        MatchProfile passed = CreateProfile(25, "Gaming", "Gaming");

        for (int pass = 0; pass < 20; pass++)
        {
            affinity.Learn(passed, false);
        }

        Assert.AreEqual(-5, affinity.Interests.GetOrDefault("gaming"), 0.000001);
    }

    [TestMethod]
    public void Score_AfterManyLikes_StaysBetweenZeroAndHundred()
    {
        AffinityProfile affinity = new AffinityProfile();
        MatchProfile liked = CreateProfile(25, "Music, Travel", "Music travel beach");
        for (int like = 0; like < 50; like++)
        {
            affinity.Learn(liked, true);
        }

        double score = affinity.Score(liked);

        Assert.IsGreaterThanOrEqualTo(0, score);
        Assert.IsLessThanOrEqualTo(100, score);
    }

    [TestMethod]
    public void Learn_NullProfile_ThrowsArgumentNullException()
    {
        AffinityProfile affinity = new AffinityProfile();

        Action learnNull = () => affinity.Learn(null!, true);

        Assert.ThrowsExactly<ArgumentNullException>(learnNull);
    }
}
