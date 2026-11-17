using System;
using System.Collections.Generic;
using DateConnect.Models;

namespace DateConnect.DataStructures
{
    public class ProfileTree
    {
        private ProfileNode? root;

        // Insert a new dating profile into the tree
        public void Insert(DatingProfile profile)
        {
            if (profile == null)
                throw new ArgumentNullException(nameof(profile));

            root = InsertNode(root, profile);
        }

        // Find the correct position for the new profile
        private ProfileNode InsertNode(ProfileNode? node, DatingProfile profile)
        {
            if (node == null)
                return new ProfileNode(profile);

            // Compare Profile IDs to decide which side to insert
            if (profile.ProfileID < node.Profile.ProfileID)
                node.Left = InsertNode(node.Left, profile);

            else if (profile.ProfileID > node.Profile.ProfileID)
                node.Right = InsertNode(node.Right, profile);

            else
                throw new InvalidOperationException("Profile ID already exists.");

            return node;
        }

        // Search for a profile using its Profile ID
        public DatingProfile? Search(int profileID)
        {
            ProfileNode? current = root;

            while (current != null)
            {
                if (profileID == current.Profile.ProfileID)
                    return current.Profile;

                // Move left or right depending on the Profile ID
                if (profileID < current.Profile.ProfileID)
                    current = current.Left;
                else
                    current = current.Right;
            }
            return null;
        }

        // Delete a profile from the tree
        public bool Delete(int profileID)
        {
            if (Search(profileID) == null)
                return false;

            root = DeleteNode(root, profileID);
            return true;
        }

        // Handle the different cases when deleting a node
        private ProfileNode? DeleteNode(ProfileNode? node, int profileID)
        {
            if (node == null)
                return null;

            if (profileID < node.Profile.ProfileID)
                node.Left = DeleteNode(node.Left, profileID);

            else if (profileID > node.Profile.ProfileID)
                node.Right = DeleteNode(node.Right, profileID);

            else
            {
                // Replace the node if it has no left child
                if (node.Left == null)
                    return node.Right;

                // Replace the node if it has no right child
                if (node.Right == null)
                    return node.Left;

                // Find the smallest node in the right subtree
                ProfileNode successor = FindMinimum(node.Right);

                // Replace the deleted profile with its successor
                node.Profile = successor.Profile;

                node.Right = DeleteNode(
                    node.Right, successor.Profile.ProfileID);
            }
            return node;
        }

        private ProfileNode FindMinimum(ProfileNode node)
        {
            while (node.Left != null)
                node = node.Left;

            return node;
        }

        public int Height()
        {
            return GetHeight(root);
        }

        private int GetHeight(ProfileNode? node)
        {
            if (node == null)
                return 0;

            int leftHeight = GetHeight(node.Left);
            int rightHeight = GetHeight(node.Right);

            return Math.Max(leftHeight, rightHeight) + 1;
        }

        // Retrieve all profiles stored in the tree
        public List<DatingProfile> GetAllProfiles()
        {
            List<DatingProfile> profiles =
                new List<DatingProfile>();

            InOrderTraversal(root, profiles);

            return profiles;
        }

        // Visit nodes in ascending order of Profile ID
        private void InOrderTraversal(ProfileNode? node, List<DatingProfile> profiles)
        {
            if (node == null)
                return;

            InOrderTraversal(node.Left, profiles);

            profiles.Add(node.Profile);

            InOrderTraversal(node.Right, profiles);
        }
    }
}

