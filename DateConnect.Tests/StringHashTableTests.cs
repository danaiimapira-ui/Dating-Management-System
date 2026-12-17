using DateConnect.DataStructures;

namespace DateConnect.Tests;

[TestClass]
public sealed class StringHashTableTests
{
    [TestMethod]
    public void Put_NewKey_TryGetReturnsValue()
    {
        StringHashTable table = new StringHashTable();

        table.Put("music", 3);
        bool found = table.TryGet("music", out double value);

        Assert.IsTrue(found);
        Assert.AreEqual(3, value);
    }

    [TestMethod]
    public void Put_ExistingKey_OverwritesValueAndKeepsCount()
    {
        StringHashTable table = new StringHashTable();
        table.Put("music", 3);

        table.Put("music", 7);

        Assert.AreEqual(7, table.GetOrDefault("music"));
        Assert.AreEqual(1, table.Count);
    }

    [TestMethod]
    public void Add_ExistingKey_AddsToCurrentValue()
    {
        StringHashTable table = new StringHashTable();
        table.Put("travel", 2);

        table.Add("travel", 1);

        Assert.AreEqual(3, table.GetOrDefault("travel"));
    }

    [TestMethod]
    public void Add_NewKey_StartsFromZero()
    {
        StringHashTable table = new StringHashTable();

        table.Add("travel", 1);

        Assert.AreEqual(1, table.GetOrDefault("travel"));
        Assert.AreEqual(1, table.Count);
    }

    [TestMethod]
    public void ContainsKey_StoredKey_ReturnsTrue()
    {
        StringHashTable table = new StringHashTable();
        table.Put("reading", 1);

        bool contains = table.ContainsKey("reading");

        Assert.IsTrue(contains);
    }

    [TestMethod]
    public void Keys_ThreeKeys_ReturnsEveryKey()
    {
        StringHashTable table = new StringHashTable();
        table.Put("music", 1);
        table.Put("travel", 2);
        table.Put("reading", 3);

        DynamicArray<string> keys = table.Keys();
        List<string> keyList = new List<string>();
        for (int index = 0; index < keys.Count; index++)
        {
            keyList.Add(keys[index]);
        }

        CollectionAssert.AreEquivalent(new List<string> { "music", "travel", "reading" }, keyList);
    }

    [TestMethod]
    public void Constructor_NewTable_CountIsZero()
    {
        StringHashTable table;

        table = new StringHashTable();

        Assert.AreEqual(0, table.Count);
        Assert.AreEqual(0, table.Keys().Count);
    }

    [TestMethod]
    public void Put_MoreThanThreeQuartersFull_GrowsAndFindsEveryKey()
    {
        StringHashTable table = new StringHashTable(4);

        for (int number = 1; number <= 20; number++)
        {
            table.Put("key" + number, number);
        }

        Assert.AreEqual(20, table.Count);
        for (int number = 1; number <= 20; number++)
        {
            Assert.AreEqual(number, table.GetOrDefault("key" + number));
        }
    }

    [TestMethod]
    public void TryGet_MissingKey_ReturnsFalseAndZero()
    {
        StringHashTable table = new StringHashTable();
        table.Put("music", 3);

        bool found = table.TryGet("cooking", out double value);

        Assert.IsFalse(found);
        Assert.AreEqual(0, value);
    }

    [TestMethod]
    public void GetOrDefault_MissingKey_ReturnsGivenDefault()
    {
        StringHashTable table = new StringHashTable();

        double value = table.GetOrDefault("cooking", 0.2);

        Assert.AreEqual(0.2, value);
    }

    [TestMethod]
    public void ContainsKey_MissingKey_ReturnsFalse()
    {
        StringHashTable table = new StringHashTable();
        table.Put("music", 3);

        bool contains = table.ContainsKey("cooking");

        Assert.IsFalse(contains);
    }

    [TestMethod]
    public void Put_NullKey_ThrowsArgumentNullException()
    {
        StringHashTable table = new StringHashTable();

        Action putNullKey = () => table.Put(null!, 1);

        Assert.ThrowsExactly<ArgumentNullException>(putNullKey);
    }

    [TestMethod]
    public void TryGet_NullKey_ReturnsFalse()
    {
        StringHashTable table = new StringHashTable();
        table.Put("music", 3);

        bool found = table.TryGet(null!, out double value);

        Assert.IsFalse(found);
        Assert.AreEqual(0, value);
    }
}
