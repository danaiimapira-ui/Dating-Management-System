using System;   

namespace DateConnect.Models
{
    public class LikeDislikeDecision 
    {
        public int ActionID { get; set; }
        public int UserID { get; set; }
        public int TargetUserID { get; set; }
        public string Action { get; set; } = ""; // "like" or "dislike"
        public DateTime ActionAt { get; set; }
    }
}