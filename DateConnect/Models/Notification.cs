using System;

namespace DateConnect.Models
{
    public class Notification
    {
        public int NotificationID { get; set; }

        public int UserID { get; set; }

        public string Title { get; set; } = "";

        public string Message { get; set; } = "";

        public string NotificationType { get; set; } = "";

        public int? RelatedUserID { get; set; }

        public int? RelatedPostID { get; set; }

        public int? RelatedGameID { get; set; }

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; }
    }
}