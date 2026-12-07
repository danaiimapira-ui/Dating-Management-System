using System;

namespace DateConnect.Models
{
    // One row in ProfileViews: "this user looked at this profile at this time".
    // Every click on View adds a row, so the table is a log; the history page
    // shows each profile once, with its latest view.
    public class ProfileView
    {
        public int ProfileViewID { get; set; }

        // UserAccounts.UserID of the person who clicked View
        public int ViewerUserID { get; set; }

        // Profiles.ProfileID of the profile that was viewed (NOT a UserID)
        public int ViewedProfileID { get; set; }

        public DateTime ViewedAt { get; set; }
    }
}
