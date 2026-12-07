using System;
using System.Drawing;

namespace DateConnect.Models
{
    public class DatingProfile
    {
        public int ProfileID { get; set; }
        public int UserID { get; set; }
        public Image? ProfilePicture { get; set; }
        public byte[]? ProfilePictureData { get; set; }
        public string Name { get; set; } = "";
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public int Age { get; set; }
        public string Gender { get; set; } = "";
        public string Location { get; set; } = "";
        public int LocationID { get; set; }
        public string? Interests { get; set; } = "";
        public string? Bio { get; set; } = "";
        public int MinPreferredAge { get; set; } = 18;
        public int MaxPreferredAge { get; set; } = 100;
        public DateTime RegisteredAt { get; set; }
        public DateTime? MatchedAt { get; set; }
        public string AccountStatus { get; set; } = "Active";
    }
}