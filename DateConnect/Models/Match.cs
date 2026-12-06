using System;
using System.Collections.Generic;
using System.Text;

namespace DateConnect.Models
{
    public class Match
    {
        public int MatchID { get; set; }
        public int Profile1ID { get; set; }
        public int Profile2ID { get; set; }
        public DateTime? MatchedAt { get; set; }
    }
}
