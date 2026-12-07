using DateConnect.Data;
using DateConnect.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DateConnect
{
    // Data access for "Recently viewed" (the ProfileViews table), EF Core only
    public class ProfileViewInfo
    {
        // Saves that userID clicked View on a profile. Returns false when
        // nothing was saved: it's the user's own profile, or saving is off.
        public bool RecordView(int userID, DatingProfile profile)
        {
            if (profile.UserID == userID)
            {
                return false;   // looking at yourself doesn't count
            }

            SearchHistoryInfo historyInfo = new SearchHistoryInfo();

            if (!historyInfo.GetSettings(userID).SaveHistory)
            {
                return false;
            }

            using (DateConnectDbContext context = new DateConnectDbContext())
            {
                // ViewedAt is left empty: the database fills it in (GETDATE())
                context.ProfileViews.Add(new ProfileView
                {
                    ViewerUserID = userID,
                    ViewedProfileID = profile.ProfileID
                });

                context.SaveChanges();
            }

            historyInfo.ApplyAutoClear(userID);
            return true;
        }

        // Each viewed profile once, with its latest view, newest first.
        // max = null returns all of them.
        public List<ViewedProfile> GetRecentlyViewed(int userID, int? max = null)
        {
            using (DateConnectDbContext context = new DateConnectDbContext())
            {
                // 1. GroupBy + Max runs in SQL: one row per viewed profile
                IQueryable<ProfileViewSummary> latestViews = context.ProfileViews
                    .Where(view => view.ViewerUserID == userID)
                    .GroupBy(view => view.ViewedProfileID)
                    .Select(group => new ProfileViewSummary
                    {
                        ProfileID = group.Key,
                        LastViewedAt = group.Max(view => view.ViewedAt)
                    })
                    .OrderByDescending(summary => summary.LastViewedAt);

                if (max.HasValue)
                {
                    latestViews = latestViews.Take(max.Value);
                }

                List<ProfileViewSummary> summaries = latestViews.ToList();

                // 2. Load only those profiles (SQL: WHERE ProfileID IN (...))
                List<int> profileIDs = summaries.Select(summary => summary.ProfileID).ToList();

                Dictionary<int, DatingProfile> profiles = context.Profiles
                    .Where(profile => profileIDs.Contains(profile.ProfileID))
                    .ToDictionary(profile => profile.ProfileID);

                // 3. Put them together, keeping the newest-first order
                List<ViewedProfile> result = new List<ViewedProfile>();

                foreach (ProfileViewSummary summary in summaries)
                {
                    if (profiles.TryGetValue(summary.ProfileID, out DatingProfile? profile))
                    {
                        result.Add(new ViewedProfile
                        {
                            Profile = profile,
                            LastViewedAt = summary.LastViewedAt
                        });
                    }
                }

                return result;
            }
        }

        // Removes one profile from the user's viewed list (all its view rows)
        public int DeleteViews(int userID, int profileID)
        {
            using (DateConnectDbContext context = new DateConnectDbContext())
            {
                return context.ProfileViews
                    .Where(view => view.ViewerUserID == userID &&
                                   view.ViewedProfileID == profileID)
                    .ExecuteDelete();
            }
        }

        // Removes the user's whole viewed list
        public int ClearViews(int userID)
        {
            using (DateConnectDbContext context = new DateConnectDbContext())
            {
                return context.ProfileViews
                    .Where(view => view.ViewerUserID == userID)
                    .ExecuteDelete();
            }
        }

        // Used only inside GetRecentlyViewed for the grouped SQL result
        private class ProfileViewSummary
        {
            public int ProfileID { get; set; }
            public DateTime LastViewedAt { get; set; }
        }
    }
}
