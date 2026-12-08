using DateConnect.Data;
using DateConnect.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DateConnect
{
    // What the user searched for. Kept together so "Show more" can ask for the
    // next results of the SAME search, even if the boxes have changed since.
    // "record" = a small class that just holds values.
    public record SearchCriteria(string? SearchText, int? Age, string? Gender,
                                 string? Location, string? Interests);

    // One batch of results, and how many profiles match altogether
    public record SearchResults(List<DatingProfile> Profiles, int TotalCount);

    // Searches profiles in the database. Kept separate from the UI so the
    // search page and Search History (re-running a past search) can share it.
    //
    // async/await: "await" hands control back to the window while SQL Server
    // works, so it can still move and repaint. The method carries on from the
    // same line when the answer arrives. Task<X> means "an X, later".
    public class UserSearchInfo
    {
        // Returns up to take matching profiles, after leaving out the first skip.
        public async Task<SearchResults> SearchProfilesAsync(SearchCriteria criteria, int skip, int take, int currentUserID = 0)
        {
            using (DateConnectDbContext context = new DateConnectDbContext())
            {
                IQueryable<DatingProfile> query = ApplyCriteria(context.Profiles, criteria);
                query = HideUnavailableProfiles(query, context, currentUserID);

                int totalCount = await query.CountAsync();

                // Skip/Take become SQL OFFSET/FETCH, so only this batch is loaded.
                // ThenBy keeps people with the same name in a fixed order, so no
                // one is repeated or missed between batches.
                // AsNoTracking: we only display them, so EF needn't watch for changes.
                List<DatingProfile> profiles = await query
                    .AsNoTracking()
                    .OrderBy(profile => profile.Name)
                    .ThenBy(profile => profile.ProfileID)
                    .Skip(skip)
                    .Take(take)
                    .ToListAsync();

                return new SearchResults(profiles, totalCount);
            }
        }

        // Adds a WHERE for every filter that was filled in.
        // Empty filters (and a gender of "Any") are ignored.
        // IQueryable = a query that has not run yet.
        private static IQueryable<DatingProfile> ApplyCriteria(
            IQueryable<DatingProfile> query, SearchCriteria criteria)
        {
            if (!string.IsNullOrWhiteSpace(criteria.SearchText))
            {
                string name = criteria.SearchText.Trim();
                query = query.Where(profile => profile.Name.Contains(name));
            }

            if (criteria.Age.HasValue)
            {
                int age = criteria.Age.Value;
                query = query.Where(profile => profile.Age == age);
            }

            // Blank-gender fix: null, "" or "Any" means "don't filter by gender"
            if (!string.IsNullOrWhiteSpace(criteria.Gender) && criteria.Gender != "Any")
            {
                string gender = criteria.Gender;
                query = query.Where(profile => profile.Gender == gender);
            }

            if (!string.IsNullOrWhiteSpace(criteria.Location))
            {
                string place = criteria.Location.Trim();
                query = query.Where(profile => profile.Location.Contains(place));
            }

            if (!string.IsNullOrWhiteSpace(criteria.Interests))
            {
                string interest = criteria.Interests.Trim();
                query = query.Where(profile =>
                    profile.Interests != null &&
                    profile.Interests.Contains(interest));
            }

            return query;
        }

        private static IQueryable<DatingProfile> HideUnavailableProfiles(
            IQueryable<DatingProfile> query, DateConnectDbContext context, int currentUserID)
        {
            query = query.Where(profile => !context.UserAccounts.Any(account =>
                account.UserID == profile.UserID &&
                account.AccountStatus == "Banned"));

            if (currentUserID > 0)
            {
                query = query.Where(profile => !context.BlockedUsers.Any(block =>
                    block.BlockerUserID == profile.UserID &&
                    block.BlockedUserID == currentUserID));
            }

            return query;
        }

        // Suggestions for the top-bar dropdown: up to max profiles whose name
        // contains the text, without the user's own profile.
        // Take(max) becomes SQL "TOP (max)", so only those rows are loaded.
        public async Task<List<DatingProfile>> SuggestProfilesAsync(string text, int max, int excludeUserID)
        {
            using (DateConnectDbContext context = new DateConnectDbContext())
            {
                string name = text.Trim();

                IQueryable<DatingProfile> query = HideUnavailableProfiles(context.Profiles, context, excludeUserID);

                return await query
                    .AsNoTracking()
                    .Where(profile => profile.UserID != excludeUserID &&
                                      profile.Name.Contains(name))
                    .OrderBy(profile => profile.Name)
                    .Take(max)
                    .ToListAsync();
            }
        }
    }
}