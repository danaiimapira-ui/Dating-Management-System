using System;

namespace DateConnect.Models
{
    public class ActivityLog
    {
        public int LogID { get; set; }

        public string Username { get; set; } = "";

        public string Action { get; set; } = "";

        public DateTime ActionAt { get; set; } = DateTime.Now;
    }
}