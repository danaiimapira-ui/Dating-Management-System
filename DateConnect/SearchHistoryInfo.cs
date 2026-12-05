using DateConnect.Data;
using DateConnect.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DateConnect
{
    public class SearchHistoryInfo
    {
        // Saves a user's search
        public void SaveSearchHistory(
            int userID,
            string searchText,
            int? age,
            string gender,
            string location,
            string interests)
        {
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
    }
}
