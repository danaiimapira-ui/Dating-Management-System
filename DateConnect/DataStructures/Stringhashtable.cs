using System;

namespace DateConnect.DataStructures
{
    /// Hash table (separate chaining) mapping string -> double.
    /// Average O(1) Put/Get/ContainsKey, worst case O(n). Doubles in size when load factor > 0.75.
    /// Hash function: FNV-1a (deterministic, so results are repeatable).
    // Keys are case-sensitive. Null keys are not allowed.
    public class StringHashTable
    {
        // Node in the linked list for separate chaining.
        private class Node
        {
            public string Key;
            public double Value;
            public Node Next;
        }

        /// Array of buckets, each bucket is a linked list of nodes.
        private Node[] buckets;

        /// Number of key-value pairs stored in the table.
        private int count;

        /// Initializes a new instance of the StringHashTable class with the specified initial capacity.
        public StringHashTable(int capacity = 16)
        {
            if (capacity < 4) capacity = 4;
            buckets = new Node[capacity];
        }

        /// Gets the number of key-value pairs stored in the table.
        public int Count { get { return count; } }

        /// Hash function for strings, returns an index in the range [0, size).
        private static int Hash(string key, int size)
        {
            unchecked
            {
                uint h = 2166136261;
                for (int i = 0; i < key.Length; i++)
                {
                    h ^= key[i];
                    h *= 16777619;
                }
                return (int)(h % (uint)size);
            }
        }

        /// Adds a key-value pair to the table. If the key already exists, its value is updated.
        public void Put(string key, double value)
        {
            if (key == null) throw new ArgumentNullException("key");
            int index = Hash(key, buckets.Length);
            for (Node n = buckets[index]; n != null; n = n.Next)
            {
                if (n.Key == key) { n.Value = value; return; }
            }
            Node node = new Node();
            node.Key = key;
            node.Value = value;
            node.Next = buckets[index];
            buckets[index] = node;
            count++;
            if (count > buckets.Length * 3 / 4) Resize();
        }

        /// Tries to get the value associated with the specified key. Returns true if found, false otherwise.
        public bool TryGet(string key, out double value)
        {
            value = 0;
            if (key == null) return false;
            int index = Hash(key, buckets.Length);
            for (Node n = buckets[index]; n != null; n = n.Next)
            {
                if (n.Key == key) { value = n.Value; return true; }
            }
            return false;
        }

        /// Gets the value associated with the specified key, or returns the default value if the key is not found.
        public double GetOrDefault(string key, double defaultValue = 0)
        {
            double v;
            return TryGet(key, out v) ? v : defaultValue;
        }

        public bool ContainsKey(string key)
        {
            double v;
            return TryGet(key, out v);
        }

        ///Adds delta to the stored value (creates the key if missing).
        public void Add(string key, double delta)
        {
            Put(key, GetOrDefault(key) + delta);
        }

        /// <returns>DynamicArray of all keys in the table.</returns>
        public DynamicArray<string> Keys()
        {
            DynamicArray<string> keys = new DynamicArray<string>(count < 1 ? 1 : count);
            for (int i = 0; i < buckets.Length; i++)
                for (Node n = buckets[i]; n != null; n = n.Next)
                    keys.Add(n.Key);
            return keys;
        }

        /// Doubles the size of the underlying array and rehashes all entries.
        private void Resize()
        {
            Node[] bigger = new Node[buckets.Length * 2];
            for (int i = 0; i < buckets.Length; i++)
            {
                Node n = buckets[i];
                while (n != null)
                {
                    Node next = n.Next;
                    int index = Hash(n.Key, bigger.Length);
                    n.Next = bigger[index];
                    bigger[index] = n;
                    n = next;
                }
            }
            buckets = bigger;
        }
    }
}