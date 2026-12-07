using DateConnect.Data;
using DateConnect.Models;
using System.Collections.Generic;
using System.Linq;

namespace DateConnect
{
    // Searches profiles in the database. Kept separate from the UI so the
    // search page and Search History (re-running a past search) can share it.
    public class UserSearchInfo
    {
        // Returns the profiles that match every filter that was filled in.
        // Empty filters (and a gender of "Any") are ignored.
        public List<DatingProfile> SearchProfiles(
            string? searchText,
            int? age,
            string? gender,
            string? location,
            string? interests)
        {
            using (DateConnectDbContext context = new DateConnectDbContext())
            {
                // IQueryable = a query that has not run yet.
                // Each Where() below is added to the SQL WHERE clause.
                IQueryable<DatingProfile> query = context.Profiles;

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    string name = searchText.Trim();
                    query = query.Where(profile => profile.Name.Contains(name));
                }

                if (age.HasValue)
                {
                    query = query.Where(profile => profile.Age == age.Value);
                }

                // Blank-gender fix: null, "" or "Any" means "don't filter by gender"
                if (!string.IsNullOrWhiteSpace(gender) && gender != "Any")
                {
                    query = query.Where(profile => profile.Gender == gender);
                }

                if (!string.IsNullOrWhiteSpace(location))
                {
                    string place = location.Trim();
                    query = query.Where(profile => profile.Location.Contains(place));
                }

                if (!string.IsNullOrWhiteSpace(interests))
                {
                    string interest = interests.Trim();
                    query = query.Where(profile =>
                        profile.Interests != null &&
                        profile.Interests.Contains(interest));
                }

                // The SQL query runs here, once, and only matching rows come back
                return query
                    .OrderBy(profile => profile.Name)
                    .ToList();
            }
        }

        // Suggestions for the top-bar dropdown: up to max profiles whose name
        // contains the text, without the user's own profile.
        // Take(max) becomes SQL "TOP (max)", so only those rows are loaded.
        public List<DatingProfile> SuggestProfiles(string text, int max, int excludeUserID)
        {
            using (DateConnectDbContext context = new DateConnectDbContext())
            {
                string name = text.Trim();

                return context.Profiles
                    .Where(profile => profile.UserID != excludeUserID &&
                                      profile.Name.Contains(name))
                    .OrderBy(profile => profile.Name)
                    .Take(max)
                    .ToList();
            }
        }
    }
}
