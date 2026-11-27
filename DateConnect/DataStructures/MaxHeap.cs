using System;

namespace DateConnect.DataStructures
{
    public class MaxHeap<ItemType>
    {
        
        private ItemType[] heapItems;
        private int count;
        private readonly Func<ItemType, ItemType, int> compare;
        public MaxHeap(Func<ItemType, ItemType, int> compare, int capacity = 16)
        {
            if (compare == null) throw new ArgumentNullException("compare");
            this.compare = compare;
            heapItems = new ItemType[capacity < 1 ? 1 : capacity];
        }

        //Gets the number of elements currently stored in the heap.   
        public int Count { get { return count; } }

        // Inserts a new element into the heap and maintains the max-heap property.
        public void Insert(ItemType item)
        {
            if (count == heapItems.Length) Grow();
            heapItems[count] = item;
            count++;
            SiftUp(count - 1);
        }

        //Returns the maximum element in the heap without removing it. Throws an exception if the heap is empty.  
        public ItemType Peek()
        {
            if (count == 0) throw new InvalidOperationException("Heap is empty.");
            return heapItems[0];
        }

        //Removes and returns the maximum element from the heap while maintaining the max-heap property. Throws an exception if the heap is empty.
        public ItemType ExtractMax()
        {
            if (count == 0) throw new InvalidOperationException("Heap is empty.");
            ItemType top = heapItems[0];
            count--;
            heapItems[0] = heapItems[count];
            heapItems[count] = default(ItemType);
            if (count > 0) SiftDown(0);
            return top;
        }

        //Bottom-up heap construction, O(n).
        public void BuildFrom(DynamicArray<ItemType> items)
        {
            heapItems = new ItemType[items.Count < 1 ? 1 : items.Count];
            for (int i = 0; i < items.Count; i++) heapItems[i] = items[i];
            count = items.Count;
            for (int i = count / 2 - 1; i >= 0; i--) SiftDown(i);
        }

        // Doubles the size of the underlying array when the heap is full.
        private void Grow()
        {
            ItemType[] bigger = new ItemType[heapItems.Length * 2];
            for (int i = 0; i < count; i++) bigger[i] = heapItems[i];
            heapItems = bigger;
        }


        // Moves the element at index i up the heap until the max-heap property is restored.
        private void SiftUp(int i)
        {
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (compare(heapItems[i], heapItems[parent]) > 0) { Swap(i, parent); i = parent; }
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
                if (left < count && compare(heapItems[left], heapItems[largest]) > 0) largest = left;
                if (right < count && compare(heapItems[right], heapItems[largest]) > 0) largest = right;
                if (largest == i) break;
                Swap(i, largest);
                i = largest;
            }
        }

        // Swaps the elements at indices a and b in the underlying array.
        private void Swap(int a, int b)
        {
            ItemType tmp = heapItems[a];
            heapItems[a] = heapItems[b];
            heapItems[b] = tmp;
        }
    }
}