using System;   

namespace DateConnect.Models
{
    public class LikeDislikeDecision 
    {
        public int FromUserID { get; set; }
        public int TargetProfileID { get; set; }
        public string Choice { get; set; } = ""; // "like" or "dislike"
        public DateTime DecisionDate { get; set; } = DateTime.Now;
    }
}