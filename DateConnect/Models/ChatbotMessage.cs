using System;

namespace DateConnect.Models
{
    public class ChatbotMessage
    {
        public int ChatbotMessageID { get; set; }
        public string MessageText { get; set; } = "";
        public string MessageType { get; set; } = "";
        public string AnswerSource { get; set; } = "";
        public int UserID { get; set; }
    }
}
