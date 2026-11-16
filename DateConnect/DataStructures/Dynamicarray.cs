using System;

namespace DateConnect.DataStructures
{
    /// <summary>Resizable array written from scratch. Add is amortised O(1), index access is O(1).</summary>
    public class DynamicArray<T>
    {
        private T[] items;
        private int count;

        public DynamicArray(int capacity = 8)
        {
            if (capacity < 1) capacity = 1;
            items = new T[capacity];
        }

        public int Count { get { return count; } }

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= count) throw new IndexOutOfRangeException();
                return items[index];
            }
            set
            {
                if (index < 0 || index >= count) throw new IndexOutOfRangeException();
                items[index] = value;
            }
        }

        public void Add(T item)
        {
            if (count == items.Length) Grow();
            items[count] = item;
            count++;
        }

        private void Grow()
        {
            T[] bigger = new T[items.Length * 2];
            for (int i = 0; i < count; i++) bigger[i] = items[i];
            items = bigger;
        }
    }
}