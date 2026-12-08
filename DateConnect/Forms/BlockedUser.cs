using System;

namespace DateConnect.Models
{
    public class BlockedUser
    {
        public int BlockID { get; set; }

        public int BlockerUserID { get; set; }

        public int BlockedUserID { get; set; }

        public DateTime BlockedAt { get; set; }
    }
}
