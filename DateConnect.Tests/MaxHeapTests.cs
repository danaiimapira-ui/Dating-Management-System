using DateConnect.DataStructures;

namespace DateConnect.Tests;

[TestClass]
public sealed class MaxHeapTests
{
    private static MaxHeap<int> CreateHeap(int capacity = 16)
    {
        return new MaxHeap<int>((first, second) => first.CompareTo(second), capacity);
    }

    private static List<int> ExtractAll(MaxHeap<int> heap)
    {
        List<int> numbers = new List<int>();
        while (heap.Count > 0)
        {
            numbers.Add(heap.ExtractMax());
        }
        return numbers;
    }

    [TestMethod]
    public void ExtractMax_SeveralNumbers_ReturnsLargestFirst()
    {
        MaxHeap<int> heap = CreateHeap();
        heap.Insert(40);
        heap.Insert(10);
        heap.Insert(70);
        heap.Insert(25);
        heap.Insert(55);

        List<int> extracted = ExtractAll(heap);

        CollectionAssert.AreEqual(new List<int> { 70, 55, 40, 25, 10 }, extracted);
    }

    [TestMethod]
    public void Peek_SeveralNumbers_ReturnsLargestAndKeepsCount()
    {
        MaxHeap<int> heap = CreateHeap();
        heap.Insert(40);
        heap.Insert(70);
        heap.Insert(10);

        int top = heap.Peek();

        Assert.AreEqual(70, top);
        Assert.AreEqual(3, heap.Count);
        Assert.AreEqual(70, heap.ExtractMax());
    }

    [TestMethod]
    public void BuildFrom_UnsortedArray_ExtractsInSortedOrder()
    {
        MaxHeap<int> heap = CreateHeap();
        DynamicArray<int> numbers = new DynamicArray<int>();
        numbers.Add(3);
        numbers.Add(9);
        numbers.Add(1);
        numbers.Add(7);
        numbers.Add(5);

        heap.BuildFrom(numbers);
        List<int> extracted = ExtractAll(heap);

        CollectionAssert.AreEqual(new List<int> { 9, 7, 5, 3, 1 }, extracted);
    }

    [TestMethod]
    public void BuildFrom_HeapWithItems_ReplacesOldItems()
    {
        MaxHeap<int> heap = CreateHeap();
        heap.Insert(100);
        DynamicArray<int> numbers = new DynamicArray<int>();
        numbers.Add(2);
        numbers.Add(8);

        heap.BuildFrom(numbers);

        Assert.AreEqual(2, heap.Count);
        Assert.AreEqual(8, heap.Peek());
    }

    [TestMethod]
    public void Constructor_NewHeap_CountIsZero()
    {
        MaxHeap<int> heap;

        heap = CreateHeap();

        Assert.AreEqual(0, heap.Count);
    }

    [TestMethod]
    public void ExtractMax_SingleItem_ReturnsItAndLeavesHeapEmpty()
    {
        MaxHeap<int> heap = CreateHeap();
        heap.Insert(42);

        int top = heap.ExtractMax();

        Assert.AreEqual(42, top);
        Assert.AreEqual(0, heap.Count);
    }

    [TestMethod]
    public void Insert_MoreThanStartingCapacity_KeepsEveryItemInOrder()
    {
        MaxHeap<int> heap = CreateHeap(16);

        for (int number = 1; number <= 20; number++)
        {
            heap.Insert(number);
        }

        Assert.AreEqual(20, heap.Count);
        List<int> expected = Enumerable.Range(1, 20).Reverse().ToList();
        CollectionAssert.AreEqual(expected, ExtractAll(heap));
    }

    [TestMethod]
    public void ExtractMax_DuplicateValues_ReturnsEveryCopy()
    {
        MaxHeap<int> heap = CreateHeap();
        heap.Insert(5);
        heap.Insert(8);
        heap.Insert(5);
        heap.Insert(8);
        heap.Insert(1);

        List<int> extracted = ExtractAll(heap);

        CollectionAssert.AreEqual(new List<int> { 8, 8, 5, 5, 1 }, extracted);
    }

    [TestMethod]
    public void Peek_EmptyHeap_ThrowsInvalidOperationException()
    {
        MaxHeap<int> heap = CreateHeap();

        Func<object?> peek = () => heap.Peek();

        Assert.ThrowsExactly<InvalidOperationException>(peek);
    }

    [TestMethod]
    public void ExtractMax_EmptyHeap_ThrowsInvalidOperationException()
    {
        MaxHeap<int> heap = CreateHeap();

        Func<object?> extract = () => heap.ExtractMax();

        Assert.ThrowsExactly<InvalidOperationException>(extract);
    }

    [TestMethod]
    public void ExtractMax_AfterHeapEmptied_ThrowsInvalidOperationException()
    {
        MaxHeap<int> heap = CreateHeap();
        heap.Insert(42);
        heap.ExtractMax();

        Func<object?> extract = () => heap.ExtractMax();

        Assert.ThrowsExactly<InvalidOperationException>(extract);
    }

    [TestMethod]
    public void Constructor_NullCompare_ThrowsArgumentNullException()
    {
        Func<int, int, int> compare = null!;

        Func<object?> create = () => new MaxHeap<int>(compare);

        Assert.ThrowsExactly<ArgumentNullException>(create);
    }
}
