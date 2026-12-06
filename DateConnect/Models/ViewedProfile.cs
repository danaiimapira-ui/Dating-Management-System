using System;

namespace DateConnect.Models
{
    // Not a table: what the history page shows for a viewed profile,
    // the profile itself plus when the user last viewed it.
    public class ViewedProfile
    {
        public DatingProfile Profile { get; set; } = null!;

        public DateTime LastViewedAt { get; set; }
    }
}
