using DateConnect.DataStructures;

namespace DateConnect.Tests;

[TestClass]
public sealed class DynamicArrayTests
{
    [TestMethod]
    public void Add_ThreeItems_CountIsThree()
    {
        DynamicArray<string> array = new DynamicArray<string>();

        array.Add("Reading");
        array.Add("Music");
        array.Add("Travel");

        Assert.AreEqual(3, array.Count);
    }

    [TestMethod]
    public void Add_ThreeItems_EachIndexReturnsItemInOrder()
    {
        DynamicArray<string> array = new DynamicArray<string>();

        array.Add("Reading");
        array.Add("Music");
        array.Add("Travel");

        Assert.AreEqual("Reading", array[0]);
        Assert.AreEqual("Music", array[1]);
        Assert.AreEqual("Travel", array[2]);
    }

    [TestMethod]
    public void Indexer_SetExistingIndex_ReplacesItem()
    {
        DynamicArray<string> array = new DynamicArray<string>();
        array.Add("Reading");
        array.Add("Music");

        array[1] = "Cooking";

        Assert.AreEqual("Cooking", array[1]);
        Assert.AreEqual("Reading", array[0]);
        Assert.AreEqual(2, array.Count);
    }

    [TestMethod]
    public void Constructor_NewArray_CountIsZero()
    {
        DynamicArray<string> array;

        array = new DynamicArray<string>();

        Assert.AreEqual(0, array.Count);
    }

    [TestMethod]
    public void Add_NineItemsWithCapacityEight_KeepsAllItemsInOrder()
    {
        DynamicArray<int> array = new DynamicArray<int>(8);

        for (int number = 1; number <= 9; number++)
        {
            array.Add(number);
        }

        Assert.AreEqual(9, array.Count);
        for (int index = 0; index < 9; index++)
        {
            Assert.AreEqual(index + 1, array[index]);
        }
    }

    [TestMethod]
    public void Constructor_CapacityZero_StillAcceptsItems()
    {
        DynamicArray<string> array = new DynamicArray<string>(0);

        array.Add("Reading");
        array.Add("Music");

        Assert.AreEqual(2, array.Count);
        Assert.AreEqual("Reading", array[0]);
        Assert.AreEqual("Music", array[1]);
    }

    [TestMethod]
    public void Indexer_LastValidIndex_ReturnsLastItem()
    {
        DynamicArray<string> array = new DynamicArray<string>();
        array.Add("Reading");
        array.Add("Music");
        array.Add("Travel");

        string lastItem = array[array.Count - 1];

        Assert.AreEqual("Travel", lastItem);
    }

    [TestMethod]
    public void Indexer_GetMinusOne_ThrowsIndexOutOfRangeException()
    {
        DynamicArray<string> array = new DynamicArray<string>();
        array.Add("Reading");

        Func<object?> readMinusOne = () => array[-1];

        Assert.ThrowsExactly<IndexOutOfRangeException>(readMinusOne);
    }

    [TestMethod]
    public void Indexer_GetIndexEqualToCount_ThrowsIndexOutOfRangeException()
    {
        DynamicArray<string> array = new DynamicArray<string>();
        array.Add("Reading");
        array.Add("Music");

        Func<object?> readAtCount = () => array[array.Count];

        Assert.ThrowsExactly<IndexOutOfRangeException>(readAtCount);
    }
}
