using DateConnect.Data;
using DateConnect.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DateConnect
{
    public class SearchHistoryInfo
    {
        public const int AutoClearDays = 30;

        // Saves a user's search, unless the user turned saving off.
        // Returns true if it was saved.
        public bool SaveSearchHistory(
            int userID,
            string searchText,
            int? age,
            string gender,
            string location,
            string interests)
        {
            if (!GetSettings(userID).SaveHistory)
            {
                return false;
            }

            using (DateConnectDbContext context = new DateConnectDbContext())
            {
                SearchHistory history = new SearchHistory
                {
                    UserID = userID,

                    SearchText = string.IsNullOrWhiteSpace(searchText)
                        ? null : searchText,

                    Age = age,

                    Gender = string.IsNullOrWhiteSpace(gender) || gender == "Any"
                        ? null : gender,

                    Location = string.IsNullOrWhiteSpace(location)
                        ? null : location,

                    Interests = string.IsNullOrWhiteSpace(interests)
                        ? null : interests
                };

                context.SearchHistories.Add(history);
                context.SaveChanges();
            }

            ApplyAutoClear(userID);
            return true;
        }

        // Retrieves search history for a specific user
        public List<SearchHistory> GetSearchHistory(int userID)
        {
            using (DateConnectDbContext context = new DateConnectDbContext())
            {
                return context.SearchHistories
                    .Where(history => history.UserID == userID)
                    .OrderByDescending(history => history.SearchDate)
                    .ToList();
            }
        }

        // For the history page: like GetSearchHistory, but the same search made
        // several times appears once, at its latest time.
        public List<SearchHistory> GetDistinctSearches(int userID)
        {
            // DistinctBy keeps the first of each, which is the newest
            return GetSearchHistory(userID).DistinctBy(GetRepeatKey).ToList();
        }

        // Two searches with the same key are repeats: the same text and filters,
        // ignoring capitals (like SQL Server does)
        private static (string?, int?, string?, string?, string?) GetRepeatKey(SearchHistory history)
        {
            return (history.SearchText?.ToLower(), history.Age, history.Gender?.ToLower(),
                    history.Location?.ToLower(), history.Interests?.ToLower());
        }

        // Past searches whose text contains the given text, newest first, for the
        // top-bar dropdown. The same search re-run several times appears once.
        public List<SearchHistory> GetMatchingSearches(int userID, string text, int max)
        {
            using (DateConnectDbContext context = new DateConnectDbContext())
            {
                string part = text.Trim();

                // SQL part: the newest 30 matches are plenty to pick max from
                List<SearchHistory> matches = context.SearchHistories
                    .Where(history => history.UserID == userID &&
                                      history.SearchText != null &&
                                      history.SearchText.Contains(part))
                    .OrderByDescending(history => history.SearchDate)
                    .Take(30)
                    .ToList();

                // C# part: skip repeats (same text and filters). DistinctBy keeps
                // the first of each, which is the newest because of the order.
                return matches
                    .DistinctBy(GetRepeatKey)
                    .Take(max)
                    .ToList();
            }
        }

        // Deletes one saved search. Checking UserID too means a user can only
        // delete their own searches. Returns true if a row was deleted.
        public bool DeleteSearchHistory(int searchHistoryID, int userID)
        {
            using (DateConnectDbContext context = new DateConnectDbContext())
            {
                // ExecuteDelete sends one SQL "DELETE ... WHERE ..." straight to
                // the database, without loading the row into memory first
                int deleted = context.SearchHistories
                    .Where(history => history.SearchHistoryID == searchHistoryID &&
                                      history.UserID == userID)
                    .ExecuteDelete();

                return deleted > 0;
            }
        }

        // Deletes a search and its repeats. The history page shows repeats as one
        // row; deleting only the newest would make an older copy appear instead.
        public int DeleteSearchAndRepeats(SearchHistory search, int userID)
        {
            using (DateConnectDbContext context = new DateConnectDbContext())
            {
                // EF Core turns "== null" into SQL's IS NULL where needed
                return context.SearchHistories
                    .Where(history => history.UserID == userID &&
                                      history.SearchText == search.SearchText &&
                                      history.Age == search.Age &&
                                      history.Gender == search.Gender &&
                                      history.Location == search.Location &&
                                      history.Interests == search.Interests)
                    .ExecuteDelete();
            }
        }

        // Deletes all of a user's saved searches. Returns how many were deleted.
        public int ClearSearchHistory(int userID)
        {
            using (DateConnectDbContext context = new DateConnectDbContext())
            {
                return context.SearchHistories
                    .Where(history => history.UserID == userID)
                    .ExecuteDelete();
            }
        }

        // The user's settings. A user who never changed them has no row in
        // SearchHistorySettings: then the defaults are returned (nothing is saved).
        public SearchHistorySettings GetSettings(int userID)
        {
            using (DateConnectDbContext context = new DateConnectDbContext())
            {
                // Find looks a row up by its primary key (UserID); null if none
                SearchHistorySettings? settings = context.SearchHistorySettings.Find(userID);

                return settings ?? new SearchHistorySettings { UserID = userID };
            }
        }

        // Inserts the user's settings row the first time, updates it after that
        public void SaveSettings(int userID, bool saveHistory, bool autoClearAfter30Days)
        {
            using (DateConnectDbContext context = new DateConnectDbContext())
            {
                SearchHistorySettings? settings = context.SearchHistorySettings.Find(userID);

                if (settings == null)
                {
                    settings = new SearchHistorySettings { UserID = userID };
                    context.SearchHistorySettings.Add(settings);
                }

                // Always set both values ourselves. The DbContext deliberately has
                // no HasDefaultValue(true) for SaveHistory: with one, EF Core treats
                // false as "not set", leaves it out, and the database stores 1.
                settings.SaveHistory = saveHistory;
                settings.AutoClearAfter30Days = autoClearAfter30Days;
                settings.UpdatedAt = DateTime.Now;

                context.SaveChanges();
            }
        }

        // If the user ticked "delete after 30 days", deletes their searches and
        // viewed profiles older than that. Returns how many rows were deleted.
        public int ApplyAutoClear(int userID)
        {
            if (!GetSettings(userID).AutoClearAfter30Days)
            {
                return 0;
            }

            DateTime cutoff = DateTime.Now.AddDays(-AutoClearDays);

            using (DateConnectDbContext context = new DateConnectDbContext())
            {
                int deletedSearches = context.SearchHistories
                    .Where(history => history.UserID == userID && history.SearchDate < cutoff)
                    .ExecuteDelete();

                int deletedViews = context.ProfileViews
                    .Where(view => view.ViewerUserID == userID && view.ViewedAt < cutoff)
                    .ExecuteDelete();

                return deletedSearches + deletedViews;
            }
        }
    }
}
