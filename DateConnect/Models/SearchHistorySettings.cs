using System;

namespace DateConnect.Models
{
    // One row per user in SearchHistorySettings. A user who never changed a
    // setting has no row: the defaults below (same as the table's) are used.
    public class SearchHistorySettings
    {
        public int UserID { get; set; }

        // Save searches and viewed profiles
        public bool SaveHistory { get; set; } = true;

        // Delete searches and viewed profiles older than 30 days
        public bool AutoClearAfter30Days { get; set; } = false;

        public DateTime UpdatedAt { get; set; }
    }
}
