using DateConnect.DataStructures;
using DateConnect.Matching;

namespace DateConnect.Tests;

[TestClass]
public sealed class MatchEngineTests
{
    private static MatchProfile CreateProfile(int userId, string gender, params string[] preferredGenders)
    {
        MatchProfile profile = new MatchProfile
        {
            UserId = userId,
            Gender = gender,
            Age = 25,
            MinAgePref = 20,
            MaxAgePref = 30,
            Interests = "Music, Travel",
            Bio = "Music and beach walks",
            Latitude = -20.1609,
            Longitude = 57.5012
        };
        foreach (string preferredGender in preferredGenders)
        {
            profile.PreferredGenders.Add(preferredGender);
        }
        return profile;
    }

    private static MatchEngine CreateEngine(MatchProfile viewer, params MatchProfile[] candidates)
    {
        DynamicArray<MatchProfile> candidateArray = new DynamicArray<MatchProfile>();
        foreach (MatchProfile candidate in candidates)
        {
            candidateArray.Add(candidate);
        }
        return new MatchEngine(viewer, candidateArray);
    }

    [TestMethod]
    public void IsEligible_GendersMatchBothWays_ReturnsTrue()
    {
        MatchProfile viewer = CreateProfile(1, "Female", "Male");
        MatchProfile candidate = CreateProfile(2, "Male", "Female");
        MatchEngine engine = CreateEngine(viewer, candidate);

        bool eligible = engine.IsEligible(candidate);

        Assert.IsTrue(eligible);
    }

    [TestMethod]
    public void IsEligible_Yourself_ReturnsFalse()
    {
        MatchProfile viewer = CreateProfile(1, "Female", "Female");
        MatchEngine engine = CreateEngine(viewer);

        bool eligible = engine.IsEligible(viewer);

        Assert.IsFalse(eligible);
    }

    [TestMethod]
    public void IsEligible_CandidateDoesNotWantViewersGender_ReturnsFalse()
    {
        MatchProfile viewer = CreateProfile(1, "Female", "Male");
        MatchProfile candidate = CreateProfile(2, "Male", "Male");
        MatchEngine engine = CreateEngine(viewer, candidate);

        bool eligible = engine.IsEligible(candidate);

        Assert.IsFalse(eligible);
    }

    [TestMethod]
    public void IsEligible_ViewerDoesNotWantCandidatesGender_ReturnsFalse()
    {
        MatchProfile viewer = CreateProfile(1, "Female", "Male");
        MatchProfile candidate = CreateProfile(2, "Female", "Female");
        MatchEngine engine = CreateEngine(viewer, candidate);

        bool eligible = engine.IsEligible(candidate);

        Assert.IsFalse(eligible);
    }

    [TestMethod]
    public void IsEligible_ViewerHasNoPreferences_ReturnsFalse()
    {
        MatchProfile viewer = CreateProfile(1, "Female");
        MatchProfile candidate = CreateProfile(2, "Male", "Female");
        MatchEngine engine = CreateEngine(viewer, candidate);

        bool eligible = engine.IsEligible(candidate);

        Assert.IsFalse(eligible);
    }

    [TestMethod]
    public void IsEligible_InactiveCandidate_ReturnsFalse()
    {
        MatchProfile viewer = CreateProfile(1, "Female", "Male");
        MatchProfile candidate = CreateProfile(2, "Male", "Female");
        candidate.IsActive = false;
        MatchEngine engine = CreateEngine(viewer, candidate);

        bool eligible = engine.IsEligible(candidate);

        Assert.IsFalse(eligible);
    }

    [TestMethod]
    public void NextSuggestion_TwoCandidates_ReturnsHighestScoreFirst()
    {
        MatchProfile viewer = CreateProfile(1, "Female", "Male");
        MatchProfile weak = CreateProfile(2, "Male", "Female");
        weak.Age = 45;
        weak.Interests = "Gaming, Cricket";
        weak.Bio = "Quiet evenings indoors";
        weak.Longitude = 63.4167;
        MatchProfile strong = CreateProfile(3, "Male", "Female");
        MatchEngine engine = CreateEngine(viewer, weak, strong);

        ScoredMatch? first = engine.NextSuggestion();
        ScoredMatch? second = engine.NextSuggestion();

        Assert.AreEqual(3, first!.Profile.UserId);
        Assert.AreEqual(2, second!.Profile.UserId);
        Assert.IsGreaterThan(second.FinalScore, first.FinalScore);
    }

    [TestMethod]
    public void NextSuggestion_NoCandidatesLeft_ReturnsNull()
    {
        MatchProfile viewer = CreateProfile(1, "Female", "Male");
        MatchProfile candidate = CreateProfile(2, "Male", "Female");
        MatchEngine engine = CreateEngine(viewer, candidate);
        engine.NextSuggestion();

        ScoredMatch? next = engine.NextSuggestion();

        Assert.IsNull(next);
    }

    [TestMethod]
    public void NextSuggestion_OnlyIneligibleCandidates_ReturnsNull()
    {
        MatchProfile viewer = CreateProfile(1, "Female", "Male");
        MatchProfile candidate = CreateProfile(2, "Female", "Female");
        MatchEngine engine = CreateEngine(viewer, viewer, candidate);

        ScoredMatch? next = engine.NextSuggestion();

        Assert.IsNull(next);
        Assert.AreEqual(0, engine.Remaining);
    }

    [TestMethod]
    public void Remaining_SuggestionsTaken_GoesDownByOneEachTime()
    {
        MatchProfile viewer = CreateProfile(1, "Female", "Male");
        MatchEngine engine = CreateEngine(viewer,
            CreateProfile(2, "Male", "Female"),
            CreateProfile(3, "Male", "Female"),
            CreateProfile(4, "Male", "Female"));
        int before = engine.Remaining;

        engine.NextSuggestion();
        int afterOne = engine.Remaining;
        engine.NextSuggestion();
        int afterTwo = engine.Remaining;

        Assert.AreEqual(3, before);
        Assert.AreEqual(2, afterOne);
        Assert.AreEqual(1, afterTwo);
    }

    [TestMethod]
    public void Constructor_NullViewer_ThrowsArgumentNullException()
    {
        DynamicArray<MatchProfile> candidates = new DynamicArray<MatchProfile>();

        Func<object?> create = () => new MatchEngine(null!, candidates);

        Assert.ThrowsExactly<ArgumentNullException>(create);
    }
}
