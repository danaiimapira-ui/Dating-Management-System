using DateConnect.Matching;

namespace DateConnect.Tests;

[TestClass]
public sealed class MatchProfileTests
{
    [TestMethod]
    public void Interests_SetToNull_BecomesEmptyText()
    {
        MatchProfile profile = new MatchProfile();

        profile.Interests = null!;

        Assert.AreEqual("", profile.Interests);
        Assert.AreEqual(0, profile.InterestSet.Count);
    }

    [TestMethod]
    public void Bio_SetToNull_BecomesEmptyText()
    {
        MatchProfile profile = new MatchProfile();

        profile.Bio = null!;

        Assert.AreEqual("", profile.Bio);
        Assert.AreEqual(0, profile.BioWords.Count);
    }

    [TestMethod]
    public void InterestSet_TwoInterests_ContainsBothKeys()
    {
        MatchProfile profile = new MatchProfile();

        profile.Interests = "Music, Travel";

        Assert.AreEqual(2, profile.InterestSet.Count);
        Assert.IsTrue(profile.InterestSet.ContainsKey("music"));
        Assert.IsTrue(profile.InterestSet.ContainsKey("travel"));
    }

    [TestMethod]
    public void BioWords_RepeatedWord_CountsItTwice()
    {
        MatchProfile profile = new MatchProfile();

        profile.Bio = "Music and more music";

        Assert.AreEqual(1, profile.BioWords.Count);
        Assert.AreEqual(2, profile.BioWords.GetOrDefault("music"));
    }

    [TestMethod]
    public void Interests_ChangedAfterReading_InterestSetIsRefreshed()
    {
        MatchProfile profile = new MatchProfile();
        profile.Interests = "Music";
        int oldCount = profile.InterestSet.Count;

        profile.Interests = "Cooking, Reading";

        Assert.AreEqual(1, oldCount);
        Assert.AreEqual(2, profile.InterestSet.Count);
        Assert.IsFalse(profile.InterestSet.ContainsKey("music"));
        Assert.IsTrue(profile.InterestSet.ContainsKey("cooking"));
    }

    [TestMethod]
    public void Bio_ChangedAfterReading_BioWordsAreRefreshed()
    {
        MatchProfile profile = new MatchProfile();
        profile.Bio = "Music lover";
        bool hadMusic = profile.BioWords.ContainsKey("music");

        profile.Bio = "Beach walks";

        Assert.IsTrue(hadMusic);
        Assert.IsFalse(profile.BioWords.ContainsKey("music"));
        Assert.IsTrue(profile.BioWords.ContainsKey("beach"));
    }

    [TestMethod]
    public void InterestLabel_KnownKey_ReturnsDisplayText()
    {
        MatchProfile profile = new MatchProfile();
        profile.Interests = "Travelling, Music";

        string label = profile.InterestLabel("travel");

        Assert.AreEqual("travelling", label);
    }

    [TestMethod]
    public void InterestLabel_UnknownKey_ReturnsKeyItself()
    {
        MatchProfile profile = new MatchProfile();
        profile.Interests = "Music";

        string label = profile.InterestLabel("cooking");

        Assert.AreEqual("cooking", label);
    }
}
