using DateConnect.Data;
using DateConnect.Models;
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
    }
}
