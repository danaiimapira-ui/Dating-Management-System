using System;

namespace DateConnect.DataStructures
{
    /// <summary>
    /// Binary max-heap priority queue.
    /// compare(a, b) must return a positive number when a should come out BEFORE b.
    /// BuildFrom O(n), Insert O(log n), ExtractMax O(log n), Peek O(1).
    /// </summary>
    public class MaxHeap<T>
    {
        // Stores the heap elements in an array.
        private T[] data;
        // Tracks the number of elements currently stored in the heap.
        private int count;
        // A comparison function used to determine the priority of two elements in the heap.
        private readonly Func<T, T, int> compare;
        // Initializes a new instance of the MaxHeap class with a specified comparison function and an optional initial capacity.  
        public MaxHeap(Func<T, T, int> compare, int capacity = 16)
        {
            //check if the comparison function is null and throw an exception if it is.
            if (compare == null) throw new ArgumentNullException("compare");
            this.compare = compare;
            data = new T[capacity < 1 ? 1 : capacity];
        }

        //Gets the number of elements currently stored in the heap.   
        public int Count { get { return count; } }

        // Inserts a new element into the heap and maintains the max-heap property.
        public void Insert(T item)
        {
            if (count == data.Length) Grow();
            data[count] = item;
            count++;
            SiftUp(count - 1);
        }

        //Returns the maximum element in the heap without removing it. Throws an exception if the heap is empty.  
        public T Peek()
        {
            if (count == 0) throw new InvalidOperationException("Heap is empty.");
            return data[0];
        }

        //Removes and returns the maximum element from the heap while maintaining the max-heap property. Throws an exception if the heap is empty.
        public T ExtractMax()
        {
            if (count == 0) throw new InvalidOperationException("Heap is empty.");
            T top = data[0];
            count--;
            data[0] = data[count];
            data[count] = default(T);
            if (count > 0) SiftDown(0);
            return top;
        }

        //Bottom-up heap construction, O(n).
        public void BuildFrom(DynamicArray<T> items)
        {
            data = new T[items.Count < 1 ? 1 : items.Count];
            for (int i = 0; i < items.Count; i++) data[i] = items[i];
            count = items.Count;
            for (int i = count / 2 - 1; i >= 0; i--) SiftDown(i);
        }

        // Doubles the size of the underlying array when the heap is full.
        private void Grow()
        {
            T[] bigger = new T[data.Length * 2];
            for (int i = 0; i < count; i++) bigger[i] = data[i];
            data = bigger;
        }


        // Moves the element at index i up the heap until the max-heap property is restored.
        private void SiftUp(int i)
        {
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (compare(data[i], data[parent]) > 0) { Swap(i, parent); i = parent; }
                else break;
            }
        }

        // Moves the element at index i down the heap until the max-heap property is restored.
        private void SiftDown(int i)
        {
            while (true)
            {
                int left = 2 * i + 1;
                int right = left + 1;
                int largest = i;
                if (left < count && compare(data[left], data[largest]) > 0) largest = left;
                if (right < count && compare(data[right], data[largest]) > 0) largest = right;
                if (largest == i) break;
                Swap(i, largest);
                i = largest;
            }
        }

        // Swaps the elements at indices a and b in the underlying array.
        private void Swap(int a, int b)
        {
            T tmp = data[a];
            data[a] = data[b];
            data[b] = tmp;
        }
    }
}