using System;

namespace DateConnect.Models
{
    public class PostComment
    {
        public int CommentID { get; set; }

        public int PostID { get; set; }

        public int UserID { get; set; }

        public int? ParentCommentID { get; set; }

        public string CommentText { get; set; } = "";

        public DateTime CreatedAt { get; set; }
    }
}
