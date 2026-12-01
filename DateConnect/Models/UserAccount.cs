using System;

namespace DateConnect.Models
{
    public class UserAccount
    {
        public int UserID { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "User";
        public DateTime RegisteredAt { get; set; }
        public string AccountStatus { get; set; } = "Active";
    }
}
