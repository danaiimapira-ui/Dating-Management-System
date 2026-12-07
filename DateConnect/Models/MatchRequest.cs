
using System;

namespace DateConnect.Models
{
    public class MatchRequest
    {
        public int RequestID { get; set; }

        public int SenderUserID { get; set; }

        public int ReceiverUserID { get; set; }

        public string Status { get; set; } = "PENDING";

        public DateTime CreatedAt { get; set; }

        public DateTime? RespondedAt { get; set; }
    }
}