using System;

namespace DateConnect.Models
{
    public class Report
    {
        public int ReportID { get; set; }

        public int ReporterUserID { get; set; }

        public int ReportedUserID { get; set; }

        public string Reason { get; set; } = string.Empty;

        public string? Details { get; set; }

        public string Status { get; set; } = "PENDING";

        public DateTime CreatedAt { get; set; }

        public DateTime? ReviewedAt { get; set; }
    }
}
