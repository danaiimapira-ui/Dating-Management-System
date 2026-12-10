using System;

namespace DateConnect.Models
{
    public class GameSession
    {
        public int GameSessionID { get; set; }

        public string GameType { get; set; } = "";

        public int Player1UserID { get; set; }

        public int Player2UserID { get; set; }

        public string QuestionIDs { get; set; } = "";

        public string Player1Answers { get; set; } = "";

        public string? Player2Answers { get; set; }

        public string Status { get; set; } = "Waiting";

        public DateTime CreatedAt { get; set; }

        public DateTime? CompletedAt { get; set; }
    }
}
