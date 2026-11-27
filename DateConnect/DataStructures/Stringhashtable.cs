using System;

namespace DateConnect.DataStructures
{
    // A hash table that maps string keys to double values, using separate chaining for collision resolution.
    public class StringHashTable
    {
        private class Node
        {
            public string Key = "";
            public double Value;
            public Node Next;
        }

        private Node[] buckets;
        private int count;
        public StringHashTable(int capacity = 16)
        {
            if (capacity < 4) capacity = 4;
            buckets = new Node[capacity];
        }
        public int Count { get { return count; } }

        // Computes the hash code for a given string key and maps it to a bucket index.
        private static int Hash(string key, int bucketCount)
        {
            unchecked
            {
                uint hashValue = 2166136261;
                for (int characterIndex = 0; characterIndex < key.Length; characterIndex++) 
                {
                    hashValue ^= key[characterIndex];
                    hashValue *= 16777619;
                }
                return (int)(hashValue % (uint)bucketCount);
            }
        }

        // Associates the specified value with the specified key in the hash table. If the key already exists, its value is updated.
        public void Put(string key, double value)
        {
            if (key == null) throw new ArgumentNullException("key");
            int bucketIndex = Hash(key, buckets.Length); 
            for (Node currentNode = buckets[bucketIndex]; currentNode != null; currentNode = currentNode.Next)  
            {
                if (currentNode.Key == key) { currentNode.Value = value; return; }
            }
            Node newNode = new Node();  
            newNode.Key = key;
            newNode.Value = value;
            newNode.Next = buckets[bucketIndex];
            buckets[bucketIndex] = newNode;
            count++;
            if (count > buckets.Length * 3 / 4) Resize();
        }

        // Tries to get the value associated with the specified key. Returns true if found, false otherwise.
        public bool TryGet(string key, out double value)
        {
            value = 0;
            if (key == null) return false;
            int bucketIndex = Hash(key, buckets.Length); 
            for (Node currentNode = buckets[bucketIndex]; currentNode != null; currentNode = currentNode.Next)  
            {
                if (currentNode.Key == key) { value = currentNode.Value; return true; }
            }
            return false;
        }

        // Gets the value associated with the specified key, or returns the default value if the key is not found.
        public double GetOrDefault(string key, double defaultValue = 0)
        {
            double foundValue;  
            return TryGet(key, out foundValue) ? foundValue : defaultValue;
        }

        // Checks if the hash table contains the specified key.
        public bool ContainsKey(string key)
        {
            double foundValue; 
            return TryGet(key, out foundValue);
        }

        // Increments the value associated with the specified key by the given delta. If the key does not exist, it is added with the delta as its initial value.
        public void Add(string key, double delta)
        {
            Put(key, GetOrDefault(key) + delta);
        }

        // Returns a dynamic array containing all the keys in the hash table.
        public DynamicArray<string> Keys()
        {
            DynamicArray<string> keys = new DynamicArray<string>(count < 1 ? 1 : count);
            for (int bucketIndex = 0; bucketIndex < buckets.Length; bucketIndex++) 
                for (Node currentNode = buckets[bucketIndex]; currentNode != null; currentNode = currentNode.Next) 
                    keys.Add(currentNode.Key);
            return keys;
        }

        // Resizes the hash table by doubling the number of buckets and rehashing all existing entries.
        private void Resize()
        {
            Node[] largerBuckets = new Node[buckets.Length * 2];  
            for (int bucketIndex = 0; bucketIndex < buckets.Length; bucketIndex++)  
            {
                Node currentNode = buckets[bucketIndex];  
                while (currentNode != null)
                {
                    Node nextNode = currentNode.Next; 
                    int newBucketIndex = Hash(currentNode.Key, largerBuckets.Length);  
                    currentNode.Next = largerBuckets[newBucketIndex];
                    largerBuckets[newBucketIndex] = currentNode;
                    currentNode = nextNode;
                }
            }
            buckets = largerBuckets;
        }
    }
}