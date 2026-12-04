using System;
using System.Collections.Generic;
using System.Text;

namespace DateConnect.Models
{
    public class SearchHistory
    {
        public int SearchHistoryID { get; set; }

        public int UserID { get; set; }

        public string? SearchText { get; set; }

        public int? Age { get; set; }

        public string? Gender { get; set; }

        public string? Location { get; set; }

        public string? Interests { get; set; }

        public DateTime SearchDate { get; set; }
    }
}
