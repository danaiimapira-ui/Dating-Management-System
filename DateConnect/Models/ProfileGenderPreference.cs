using System;

namespace DateConnect.Models
{
    public class ProfileGenderPreference
    {
        public int PreferenceID { get; set; }

        public int ProfileID { get; set; }

        public string PreferredGender { get; set; } = string.Empty;
    }
}
