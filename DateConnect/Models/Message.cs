using System;
using System.Collections.Generic;
using System.Text;

namespace DateConnect.Models
{
    public class Message
    {
        public int MessageID { get; set; }
        public string MessageText { get; set; } = "";
        public DateTime SentAt { get; set; }
        public bool IsRead { get; set; }
        public int SenderID { get; set; }
        public int ReceiverID { get; set; }

    }
}
