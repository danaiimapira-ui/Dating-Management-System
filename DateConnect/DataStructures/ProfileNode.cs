using System;
using DateConnect.Models;

namespace DateConnect.DataStructures
{
    public class ProfileNode
    {
        // Stores the dating profile in this node
        public DatingProfile Profile { get; set; }

        // References to the left and right child nodes
        public ProfileNode? Left { get; set; }
        public ProfileNode? Right { get; set; }

        // Create a node containing a dating profile
        public ProfileNode(DatingProfile profile)
        {
            Profile = profile;
        }
    }
}