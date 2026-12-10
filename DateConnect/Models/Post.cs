using System;

namespace DateConnect.Models
{
    public class Post
    {
        public int PostID { get; set; }

        public int UserID { get; set; }

        public string? PostText { get; set; }

        public byte[]? Photo { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
