using System;

namespace DateConnect.DataStructures
{
    // A dynamic array that automatically resizes as elements are added.
    public class DynamicArray<ItemType>
    {
        private ItemType[] items;
        private int count;

        public DynamicArray(int capacity = 8)
        {
            if (capacity < 1) capacity = 1;
            items = new ItemType[capacity];
        }

        public int Count { get { return count; } }

        public ItemType this[int index]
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

        public void Add(ItemType item)
        {
            if (count == items.Length) Grow();
            items[count] = item;
            count++;
        }

        private void Grow()
        {
            ItemType[] bigger = new ItemType[items.Length * 2];
            for (int i = 0; i < count; i++) bigger[i] = items[i];
            items = bigger;
        }
    }
}