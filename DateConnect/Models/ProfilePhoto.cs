using System;

namespace DateConnect.Models
{
    public class ProfilePhoto
    {
        public int PhotoID { get; set; }
        public byte[] Photo { get; set; } = Array.Empty<byte>();
        public DateTime UploadedAt { get; set; }
        public int UserID { get; set; }
        public bool IsFavourite { get; set; }
    }
}