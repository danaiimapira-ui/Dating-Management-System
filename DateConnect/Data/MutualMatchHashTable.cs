using System;
using System.Collections.Generic;

namespace DateConnect.Data
{
    // Stores mutual matches using a hash table with separate chaining.
    public class MutualMatchHashTable
    {
        // Stores two matched profile IDs and a reference to the next node.
        private class Node
        {
            public int Profile1ID;
            public int Profile2ID;
            public Node? Next;

            // Initialises a node with the matched profile IDs.
            public Node(int profile1ID, int profile2ID)
            {
                Profile1ID = profile1ID;
                Profile2ID = profile2ID;
            }
        }
        private const int Capacity = 101;
        private readonly Node?[] buckets = new Node[Capacity];

        // Calculates the bucket index for a pair of profile IDs.
        private int GetHash(int profile1ID, int profile2ID)
        {
            int hash = (profile1ID * 31 + profile2ID) % Capacity;
            return hash < 0 ? hash + Capacity : hash;
        }

        // Orders the profile IDs so the same pair always produces the same hash.
        private void SortProfileIDs(ref int profile1ID, ref int profile2ID)
        {
            if (profile1ID > profile2ID)
            {
                int temporaryProfileID = profile1ID;
                profile1ID = profile2ID;
                profile2ID = temporaryProfileID;
            }
        }

        // Adds a mutual match while preventing duplicate entries.
        public void Insert(int profile1ID, int profile2ID)
        {
            if (profile1ID == profile2ID)
            {
                return;
            }

            SortProfileIDs(ref profile1ID, ref profile2ID);

            int index = GetHash(profile1ID, profile2ID);
            Node? current = buckets[index];

            // Traverses the bucket to check whether the match already exists.
            while (current != null)
            {
                if (current.Profile1ID == profile1ID &&
                    current.Profile2ID == profile2ID)
                {
                    return;
                }

                current = current.Next;
            }

            // Inserts the new node at the beginning of the linked list.
            Node newNode = new Node(profile1ID, profile2ID);
            newNode.Next = buckets[index];
            buckets[index] = newNode;
        }

        // Checks whether a mutual match exists between two profiles.
        public bool Contains(int profile1ID, int profile2ID)
        {
            if (profile1ID == profile2ID)
            {
                return false;
            }

            SortProfileIDs(ref profile1ID, ref profile2ID);

            int index = GetHash(profile1ID, profile2ID);
            Node? current = buckets[index];

            // Searches the linked list for the matching pair of profile IDs.
            while (current != null)
            {
                if (current.Profile1ID == profile1ID &&
                    current.Profile2ID == profile2ID)
                {
                    return true;
                }

                current = current.Next;
            }

            return false;
        }

        // Removes a mutual match from the hash table if it exists.
        public bool Remove(int profile1ID, int profile2ID)
        {
            SortProfileIDs(ref profile1ID, ref profile2ID);

            int index = GetHash(profile1ID, profile2ID);
            Node? current = buckets[index];
            Node? previous = null;

            while (current != null)
            {
                if (current.Profile1ID == profile1ID &&
                    current.Profile2ID == profile2ID)
                {
                    if (previous == null)
                    {
                        buckets[index] = current.Next;
                    }
                    else
                    {
                        previous.Next = current.Next;
                    }

                    return true;
                }

                previous = current;
                current = current.Next;
            }

            return false;
        }

        // Removes all mutual matches by resetting every bucket.
        public void Clear()
        {
            for (int index = 0; index < Capacity; index++)
            {
                buckets[index] = null;
            }
        }
    }
}
