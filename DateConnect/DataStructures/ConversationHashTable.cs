using DateConnect.Models;
using System;
using Message = DateConnect.Models.Message;

namespace DateConnect.DataStructures
{
    // Stores information about an individual conversation
    public class ConversationData
    {
        public int OtherUserID { get; set; }

        public DatingProfile? Contact { get; set; }

        public Message LatestMessage { get; set; }

        public int UnreadCount { get; set; }

        public ConversationData(int otherUserID, Message latestMessage)
        {
            OtherUserID = otherUserID;
            LatestMessage = latestMessage ??
                throw new ArgumentNullException(nameof(latestMessage));
            UnreadCount = 0;
        }
    }

    // Custom hash table for storing and retrieving conversations
    public class ConversationHashTable
    {
        private const int InitialCapacity = 101;

        private HashNode?[] buckets =
            new HashNode?[InitialCapacity];

        private int count = 0;

        public int Count => count;

        // Represents a node in the hash table
        private class HashNode
        {
            public int Key { get; set; }

            public ConversationData Value { get; set; }

            public HashNode? Next { get; set; }

            public HashNode(int key, ConversationData value)
            {
                Key = key;
                Value = value;
                Next = null;
            }
        }

        // Calculates the bucket index using the user ID
        private int GetBucketIndex(int userID)
        {
            return (int)((uint)userID % (uint)buckets.Length);
        }

        // Inserts a new conversation or updates an existing one
        public void Insert(int userID, ConversationData conversation)
        {
            ArgumentNullException.ThrowIfNull(conversation);

            int bucketIndex = GetBucketIndex(userID);

            HashNode? currentNode = buckets[bucketIndex];

            while (currentNode != null)
            {
                if (currentNode.Key == userID)
                {
                    currentNode.Value = conversation;
                    return;
                }

                currentNode = currentNode.Next;
            }

            // Handle collisions using separate chaining
            HashNode newNode = new HashNode(userID, conversation);

            newNode.Next = buckets[bucketIndex];
            buckets[bucketIndex] = newNode;

            count++;

            // Increase capacity when the load factor exceeds 0.75
            if ((double)count / buckets.Length > 0.75)
            {
                Resize();
            }
        }

        // Searches for a conversation using the user ID
        public ConversationData? Search(int userID)
        {
            int bucketIndex = GetBucketIndex(userID);

            HashNode? currentNode = buckets[bucketIndex];

            while (currentNode != null)
            {
                if (currentNode.Key == userID)
                {
                    return currentNode.Value;
                }

                currentNode = currentNode.Next;
            }

            return null;
        }

        // Removes a conversation from the hash table
        public bool Remove(int userID)
        {
            int bucketIndex = GetBucketIndex(userID);

            HashNode? currentNode = buckets[bucketIndex];
            HashNode? previousNode = null;

            while (currentNode != null)
            {
                if (currentNode.Key == userID)
                {
                    if (previousNode == null)
                    {
                        buckets[bucketIndex] = currentNode.Next;
                    }
                    else
                    {
                        previousNode.Next = currentNode.Next;
                    }

                    count--;
                    return true;
                }

                previousNode = currentNode;
                currentNode = currentNode.Next;
            }

            return false;
        }

        // Increases the capacity and redistributes existing nodes
        private void Resize()
        {
            HashNode?[] oldBuckets = buckets;

            buckets = new HashNode?[oldBuckets.Length * 2 + 1];

            foreach (HashNode? bucket in oldBuckets)
            {
                HashNode? currentNode = bucket;

                while (currentNode != null)
                {
                    HashNode? nextNode = currentNode.Next;

                    int bucketIndex =
                        GetBucketIndex(currentNode.Key);

                    currentNode.Next = buckets[bucketIndex];
                    buckets[bucketIndex] = currentNode;

                    currentNode = nextNode;
                }
            }
        }

        // Removes all conversations from the hash table
        public void Clear()
        {
            buckets = new HashNode?[InitialCapacity];
            count = 0;
        }
    }
}