using DateConnect.Data;

namespace DateConnect.Tests;

[TestClass]
public sealed class MutualMatchHashTableTests
{
    [TestMethod]
    public void Insert_NewPair_ContainsReturnsTrue()
    {
        MutualMatchHashTable table = new MutualMatchHashTable();

        table.Insert(4, 9);

        Assert.IsTrue(table.Contains(4, 9));
    }

    [TestMethod]
    public void Contains_IDsInOtherOrder_ReturnsTrue()
    {
        MutualMatchHashTable table = new MutualMatchHashTable();
        table.Insert(4, 9);

        bool contains = table.Contains(9, 4);

        Assert.IsTrue(contains);
    }

    [TestMethod]
    public void Insert_SamePairTwice_StoresItOnce()
    {
        MutualMatchHashTable table = new MutualMatchHashTable();
        table.Insert(4, 9);
        table.Insert(9, 4);

        bool firstRemove = table.Remove(4, 9);
        bool secondRemove = table.Remove(4, 9);

        Assert.IsTrue(firstRemove);
        Assert.IsFalse(secondRemove);
    }

    [TestMethod]
    public void Remove_StoredPair_ReturnsTrueAndOtherPairsStay()
    {
        MutualMatchHashTable table = new MutualMatchHashTable();
        table.Insert(4, 9);
        table.Insert(4, 15);

        bool removed = table.Remove(9, 4);

        Assert.IsTrue(removed);
        Assert.IsFalse(table.Contains(4, 9));
        Assert.IsTrue(table.Contains(4, 15));
    }

    [TestMethod]
    public void Contains_NewTable_ReturnsFalse()
    {
        MutualMatchHashTable table;

        table = new MutualMatchHashTable();

        Assert.IsFalse(table.Contains(4, 9));
    }

    [TestMethod]
    public void Insert_MorePairsThanBuckets_FindsEveryPair()
    {
        MutualMatchHashTable table = new MutualMatchHashTable();

        for (int profileID = 1; profileID <= 300; profileID++)
        {
            table.Insert(profileID, profileID + 1000);
        }

        for (int profileID = 1; profileID <= 300; profileID++)
        {
            Assert.IsTrue(table.Contains(profileID, profileID + 1000));
        }
    }

    [TestMethod]
    public void Remove_OnlyPair_TableNoLongerContainsIt()
    {
        MutualMatchHashTable table = new MutualMatchHashTable();
        table.Insert(4, 9);

        table.Remove(4, 9);

        Assert.IsFalse(table.Contains(4, 9));
    }

    [TestMethod]
    public void Clear_TableWithPairs_EmptiesTable()
    {
        MutualMatchHashTable table = new MutualMatchHashTable();
        table.Insert(4, 9);
        table.Insert(7, 12);

        table.Clear();

        Assert.IsFalse(table.Contains(4, 9));
        Assert.IsFalse(table.Contains(7, 12));
    }

    [TestMethod]
    public void Contains_PairNeverInserted_ReturnsFalse()
    {
        MutualMatchHashTable table = new MutualMatchHashTable();
        table.Insert(4, 9);

        bool contains = table.Contains(4, 10);

        Assert.IsFalse(contains);
    }

    [TestMethod]
    public void Remove_PairNotInTable_ReturnsFalse()
    {
        MutualMatchHashTable table = new MutualMatchHashTable();
        table.Insert(4, 9);

        bool removed = table.Remove(5, 9);

        Assert.IsFalse(removed);
        Assert.IsTrue(table.Contains(4, 9));
    }

    [TestMethod]
    public void Insert_SameIDTwice_IsNotStored()
    {
        MutualMatchHashTable table = new MutualMatchHashTable();

        table.Insert(5, 5);

        Assert.IsFalse(table.Remove(5, 5));
    }
}
