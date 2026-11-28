using System;
using System.Collections.Generic;

namespace DateConnect.Data
{
    public class MutualMatchHashTable
    {
        private class Node
        {
            public int Profile1ID;
            public int Profile2ID;
            public Node? Next;

            public Node(int profile1ID, int profile2ID)
            {
                Profile1ID = profile1ID;
                Profile2ID = profile2ID;
            }
        }
        private const int Capacity = 101;
        private readonly Node?[] buckets = new Node[Capacity];

        // Calculates the bucket index for a pair of profile IDs
        private int GetHash(int profile1ID, int profile2ID)
        {
            int hash = (profile1ID * 31 + profile2ID) % Capacity;
            return hash < 0 ? hash + Capacity : hash;
        }

        // Ensures that the same pair is stored in the same order
        private void SortProfileIDs(ref int profile1ID, ref int profile2ID)
        {
            if (profile1ID > profile2ID)
            {
                int temporaryProfileID = profile1ID;
                profile1ID = profile2ID;
                profile2ID = temporaryProfileID;
            }
        }

        // Adds a mutual match to the hash table
        public void Insert(int profile1ID, int profile2ID)
        {
            if (profile1ID == profile2ID)
            {
                return;
            }

            SortProfileIDs(ref profile1ID, ref profile2ID);

            int index = GetHash(profile1ID, profile2ID);
            Node? current = buckets[index];

            while (current != null)
            {
                if (current.Profile1ID == profile1ID &&
                    current.Profile2ID == profile2ID)
                {
                    return;
                }

                current = current.Next;
            }

            Node newNode = new Node(profile1ID, profile2ID);
            newNode.Next = buckets[index];
            buckets[index] = newNode;
        }

        // Checks whether two profiles are mutual matches
        public bool Contains(int profile1ID, int profile2ID)
        {
            if (profile1ID == profile2ID)
            {
                return false;
            }

            SortProfileIDs(ref profile1ID, ref profile2ID);

            int index = GetHash(profile1ID, profile2ID);
            Node? current = buckets[index];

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

        // Removes a mutual match from the hash table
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

        // Removes all mutual matches from the hash table
        public void Clear()
        {
            for (int index = 0; index < Capacity; index++)
            {
                buckets[index] = null;
            }
        }
    }
}
