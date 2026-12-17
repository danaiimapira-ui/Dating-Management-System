using DateConnect.DataStructures;
using DateConnect.Matching;

namespace DateConnect.Tests;

[TestClass]
public sealed class TextHelperTests
{
    [TestMethod]
    public void Stem_PluralWord_RemovesS()
    {
        string word = "books";

        string stem = TextHelper.Stem(word);

        Assert.AreEqual("book", stem);
    }

    [TestMethod]
    public void Stem_IngWithDoubleLetter_ReturnsBaseWord()
    {
        string word = "travelling";

        string stem = TextHelper.Stem(word);

        Assert.AreEqual("travel", stem);
    }

    [TestMethod]
    public void Stem_ThreeLetterWord_IsUnchanged()
    {
        string word = "gym";

        string stem = TextHelper.Stem(word);

        Assert.AreEqual("gym", stem);
    }

    [TestMethod]
    public void Stem_Null_ReturnsEmptyText()
    {
        string word = null!;

        string stem = TextHelper.Stem(word);

        Assert.AreEqual("", stem);
    }

    [TestMethod]
    public void Normalise_Synonym_ReturnsMainWordOfGroup()
    {
        string word = "gym";

        string normalised = TextHelper.Normalise(word);

        Assert.AreEqual("fitness", normalised);
    }

    [TestMethod]
    public void Normalise_PluralSynonym_ReturnsMainWordOfGroup()
    {
        string word = "photos";

        string normalised = TextHelper.Normalise(word);

        Assert.AreEqual("photography", normalised);
    }

    [TestMethod]
    public void Normalise_PluralWordNotInAnyGroup_ReturnsSingularStem()
    {
        string word = "volunteers";

        string normalised = TextHelper.Normalise(word);

        Assert.AreEqual("volunteer", normalised);
    }

    [TestMethod]
    public void CountWords_SentenceWithStopWordsAndRepeats_CountsOnlyKeywords()
    {
        string text = "I love the music and music festivals at the beach";

        StringHashTable words = TextHelper.CountWords(text);

        Assert.AreEqual(2, words.Count);
        Assert.AreEqual(3, words.GetOrDefault("music"));
        Assert.AreEqual(1, words.GetOrDefault("beach"));
        Assert.IsFalse(words.ContainsKey("love"));
        Assert.IsFalse(words.ContainsKey("at"));
    }

    [TestMethod]
    public void CountWords_EmptyText_ReturnsEmptyTable()
    {
        string text = "";

        StringHashTable words = TextHelper.CountWords(text);

        Assert.AreEqual(0, words.Count);
    }

    [TestMethod]
    public void ParseInterests_SameInterestThreeTimes_ReturnsOneKey()
    {
        string interests = "Music, music, MUSIC";

        StringHashTable set = TextHelper.ParseInterests(interests);

        Assert.AreEqual(1, set.Count);
        Assert.IsTrue(set.ContainsKey("music"));
    }

    [TestMethod]
    public void ParseInterests_PaintingAndArt_ReturnsOneKey()
    {
        string interests = "Painting, Art";

        StringHashTable set = TextHelper.ParseInterests(interests);

        Assert.AreEqual(1, set.Count);
        Assert.IsTrue(set.ContainsKey("art"));
    }

    [TestMethod]
    public void ParseInterests_SemicolonSeparator_SplitsInterests()
    {
        string interests = "Music; Cooking";

        StringHashTable set = TextHelper.ParseInterests(interests);

        Assert.AreEqual(2, set.Count);
    }

    [TestMethod]
    public void ParseInterests_EmptyText_ReturnsEmptySet()
    {
        string interests = "";

        StringHashTable set = TextHelper.ParseInterests(interests);

        Assert.AreEqual(0, set.Count);
    }
}
