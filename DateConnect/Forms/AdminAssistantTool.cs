using DateConnect.Data;
using DateConnect.DataStructures;
using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace DateConnect
{
    public class AdminAssistantTools
    {
        public int[]? LastUserCounts { get; private set; }
        public int LastProfileCount { get; private set; }
        public double LastAverageAge { get; private set; }
        public int LastTotalMatches { get; private set; }
        public Dictionary<string, int>? LastGenderCounts { get; private set; }
        public List<KeyValuePair<string, int>>? LastTopLocations { get; private set; }
        public int[]? LastMessageDayCounts { get; private set; }
        public AssistantUserDetails? LastUserDetails { get; private set; }
        public int[]? LastTrendCounts { get; private set; }
        public string[]? LastTrendLabels { get; private set; }
        public string LastTrendPeriod { get; private set; } = "";

        public void ClearLastResults()
        {
            LastUserCounts = null;
            LastGenderCounts = null;
            LastTopLocations = null;
            LastMessageDayCounts = null;
            LastUserDetails = null;
            LastTrendCounts = null;
            LastTrendLabels = null;
        }

        public object[] GetToolDeclarations()
        {
            object[] functionDeclarations =
            {
                new
                {
                    name = "count_users",
                    description = "Counts user accounts (admins are not counted). Can count all users, or only Active or Deactivated ones.",
                    parameters = new
                    {
                        type = "object",
                        properties = new
                        {
                            status = new
                            {
                                type = "string",
                                description = "Which users to count",
                                @enum = new[] { "all", "Active", "Deactivated" }
                            }
                        },
                        required = new[] { "status" }
                    }
                },
                new
                {
                    name = "find_user",
                    description = "Finds users whose username or name contains the given text. Returns up to 5 users with their profile details.",
                    parameters = new
                    {
                        type = "object",
                        properties = new
                        {
                            search_text = new { type = "string", description = "Part of the username or name to look for" }
                        },
                        required = new[] { "search_text" }
                    }
                },
                new
                {
                    name = "get_profile_by_id",
                    description = "Gets one profile using its profile ID number.",
                    parameters = new
                    {
                        type = "object",
                        properties = new
                        {
                            profile_id = new { type = "integer", description = "The profile ID number" }
                        },
                        required = new[] { "profile_id" }
                    }
                },
                new
                {
                    name = "get_recent_activity",
                    description = "Gets activity log entries from the last number of days, for example registrations, deactivations, reactivations and deletions.",
                    parameters = new
                    {
                        type = "object",
                        properties = new
                        {
                            days = new { type = "integer", description = "How many days to look back, for example 7 for this week" },
                            action = new
                            {
                                type = "string",
                                description = "Which action to show",
                                @enum = new[] { "all", "Registered", "Deactivated", "Reactivated", "Deleted", "Deleted by admin" }
                            }
                        },
                        required = new[] { "days", "action" }
                    }
                },
                new
                {
                    name = "get_profile_statistics",
                    description = "Gets an overview of all profiles: number of profiles, average age, gender split, top locations and total matches. Use this only for general profile statistics."
                },
                new
                {
                    name = "get_gender_split",
                    description = "Gets how many profiles are Female, Male, Other or Prefer not to say. Use this when the admin asks only about gender."
                },
                new
                {
                    name = "get_top_locations",
                    description = "Gets the top 5 locations where users live and how many users are in each. Use this when the admin asks only about locations."
                },
                new
                {
                    name = "get_user_details",
                    description = "Gets all details about one user: account status, profile, interests, bio, matches, likes, messages, photos and recent activity. Use this when the admin asks for details or everything about a specific user.",
                    parameters = new
                    {
                        type = "object",
                        properties = new
                        {
                            username = new { type = "string", description = "The username of the user" }
                        },
                        required = new[] { "username" }
                    }
                },
                new
                {
                    name = "get_registration_trend",
                    description = "Gets how many users registered over time. week = each of the last 7 days, month = each of the last 4 weeks, year = each of the last 12 months.",
                    parameters = new
                    {
                        type = "object",
                        properties = new
                        {
                            period = new
                            {
                                type = "string",
                                description = "How far back to look",
                                @enum = new[] { "week", "month", "year" }
                            }
                        },
                        required = new[] { "period" }
                    }
                },
                new
                {
                    name = "get_message_activity",
                    description = "Gets how many messages were sent on each of the last 7 days. Use this when the admin asks about messages or messaging activity."
                }
            };

            return new object[] { new { function_declarations = functionDeclarations } };
        }

        public string RunTool(string toolName, JsonElement arguments)
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    if (toolName == "count_users")
                    {
                        return CountUsers(databaseContext, GetText(arguments, "status", "all"));
                    }

                    if (toolName == "find_user")
                    {
                        return FindUser(databaseContext, GetText(arguments, "search_text", ""));
                    }

                    if (toolName == "get_profile_by_id")
                    {
                        return GetProfileByID(databaseContext, GetNumber(arguments, "profile_id", 0));
                    }

                    if (toolName == "get_recent_activity")
                    {
                        return GetRecentActivity(databaseContext,
                            GetNumber(arguments, "days", 7),
                            GetText(arguments, "action", "all"));
                    }

                    if (toolName == "get_profile_statistics")
                    {
                        return GetProfileStatistics(databaseContext);
                    }

                    if (toolName == "get_gender_split")
                    {
                        return GetGenderSplit(databaseContext);
                    }

                    if (toolName == "get_top_locations")
                    {
                        return GetTopLocations(databaseContext);
                    }

                    if (toolName == "get_user_details")
                    {
                        return GetUserDetails(databaseContext, GetText(arguments, "username", ""));
                    }

                    if (toolName == "get_registration_trend")
                    {
                        return GetRegistrationTrend(databaseContext, GetText(arguments, "period", "month"));
                    }

                    if (toolName == "get_message_activity")
                    {
                        return GetMessageActivity(databaseContext);
                    }

                    return "Unknown tool: " + toolName;
                }
            }
            catch (Exception)
            {
                return "The database could not be read. Tell the admin to try again.";
            }
        }

        private string CountUsers(DateConnectDbContext databaseContext, string status)
        {
            IQueryable<UserAccount> users = databaseContext.UserAccounts
                .Where(account => account.Role == "User");

            if (status == "Active" || status == "Deactivated")
            {
                int count = users.Count(account => account.AccountStatus == status);
                return count + " " + status + " users.";
            }

            int total = users.Count();
            int active = users.Count(account => account.AccountStatus == "Active");
            int deactivated = users.Count(account => account.AccountStatus == "Deactivated");

            LastUserCounts = new int[] { total, active, deactivated };

            return "Total users: " + total + ". Active: " + active + ". Deactivated: " + deactivated + ".";
        }

        private string FindUser(DateConnectDbContext databaseContext, string searchText)
        {
            string search = searchText.Trim().ToLower();

            if (search == "")
            {
                return "No search text was given.";
            }

            ProfileTree profileTree = BuildProfileTree(databaseContext);
            Dictionary<int, string> accountStatuses = GetAccountStatuses(databaseContext);

            List<DatingProfile> foundProfiles = new List<DatingProfile>();

            foreach (DatingProfile profile in profileTree.GetAllProfiles())
            {
                if (profile.Username.ToLower().Contains(search) || profile.Name.ToLower().Contains(search))
                {
                    foundProfiles.Add(profile);

                    if (foundProfiles.Count == 5)
                    {
                        break;
                    }
                }
            }

            if (foundProfiles.Count == 0)
            {
                return "No users found matching '" + searchText + "'.";
            }

            StringBuilder result = new StringBuilder();
            result.AppendLine("Found " + foundProfiles.Count + " user(s):");

            foreach (DatingProfile profile in foundProfiles)
            {
                result.AppendLine(DescribeProfile(profile, accountStatuses));
            }

            return result.ToString();
        }

        private string GetProfileByID(DateConnectDbContext databaseContext, int profileID)
        {
            ProfileTree profileTree = BuildProfileTree(databaseContext);
            DatingProfile? profile = profileTree.Search(profileID);

            if (profile == null)
            {
                return "No profile has the ID " + profileID + ".";
            }

            return DescribeProfile(profile, GetAccountStatuses(databaseContext));
        }

        private string GetRecentActivity(DateConnectDbContext databaseContext, int days, string action)
        {
            if (days < 1)
            {
                days = 1;
            }

            if (days > 365)
            {
                days = 365;
            }

            DateTime fromDate = DateTime.Now.AddDays(-days);

            IQueryable<ActivityLog> logs = databaseContext.ActivityLogs
                .Where(log => log.ActionAt >= fromDate);

            if (action != "all")
            {
                logs = logs.Where(log => log.Action == action);
            }

            int count = logs.Count();

            if (count == 0)
            {
                return "No matching activity in the last " + days + " days.";
            }

            List<ActivityLog> latestLogs = logs
                .OrderByDescending(log => log.ActionAt)
                .Take(10)
                .ToList();

            StringBuilder result = new StringBuilder();
            result.AppendLine(count + " matching entries in the last " + days + " days. Latest:");

            foreach (ActivityLog log in latestLogs)
            {
                result.AppendLine(log.ActionAt.ToString("dd MMM yyyy HH:mm") + " - " + log.Username + " - " + log.Action);
            }

            return result.ToString();
        }

        private string GetProfileStatistics(DateConnectDbContext databaseContext)
        {
            List<DatingProfile> profiles = LoadProfiles(databaseContext);

            if (profiles.Count == 0)
            {
                return "There are no profiles yet.";
            }

            double averageAge = profiles.Average(profile => profile.Age);

            Dictionary<string, int> genderCounts = new Dictionary<string, int>();
            Dictionary<string, int> locationCounts = new Dictionary<string, int>();

            foreach (DatingProfile profile in profiles)
            {
                string gender = profile.Gender == "" ? "Not given" : profile.Gender;
                genderCounts[gender] = genderCounts.GetValueOrDefault(gender) + 1;

                if (profile.Location != "")
                {
                    string town = profile.Location.Split(',')[0].Trim();
                    locationCounts[town] = locationCounts.GetValueOrDefault(town) + 1;
                }
            }

            List<KeyValuePair<string, int>> topLocations = locationCounts
                .OrderByDescending(location => location.Value)
                .Take(3)
                .ToList();

            int totalMatches = databaseContext.Matches.Count();

            LastProfileCount = profiles.Count;
            LastAverageAge = Math.Round(averageAge, 1);
            LastTotalMatches = totalMatches;
            LastGenderCounts = genderCounts;
            LastTopLocations = topLocations;

            StringBuilder result = new StringBuilder();
            result.AppendLine("Profiles: " + profiles.Count);
            result.AppendLine("Average age: " + Math.Round(averageAge, 1));
            result.AppendLine("Genders: " + string.Join(", ", genderCounts.Select(gender => gender.Key + " " + gender.Value)));
            result.AppendLine("Top locations: " + string.Join(", ", topLocations.Select(location => location.Key + " " + location.Value)));
            result.AppendLine("Total matches: " + totalMatches);

            return result.ToString();
        }

        private string GetGenderSplit(DateConnectDbContext databaseContext)
        {
            List<string> genders = databaseContext.Profiles
                .Select(profile => profile.Gender)
                .ToList();

            if (genders.Count == 0)
            {
                return "There are no profiles yet.";
            }

            Dictionary<string, int> genderCounts = new Dictionary<string, int>();

            foreach (string gender in genders)
            {
                string genderName = gender == "" ? "Not given" : gender;
                genderCounts[genderName] = genderCounts.GetValueOrDefault(genderName) + 1;
            }

            LastGenderCounts = genderCounts;

            return "Gender split of " + genders.Count + " profiles: " +
                   string.Join(", ", genderCounts.Select(gender =>
                       gender.Key + " " + gender.Value + " (" + Math.Round(gender.Value * 100.0 / genders.Count) + "%)"));
        }

        private string GetTopLocations(DateConnectDbContext databaseContext)
        {
            List<string> locations = databaseContext.Profiles
                .Where(profile => profile.Location != null && profile.Location != "")
                .Select(profile => profile.Location)
                .ToList();

            if (locations.Count == 0)
            {
                return "No profiles have a location yet.";
            }

            Dictionary<string, int> locationCounts = new Dictionary<string, int>();

            foreach (string location in locations)
            {
                string town = location.Split(',')[0].Trim();
                locationCounts[town] = locationCounts.GetValueOrDefault(town) + 1;
            }

            List<KeyValuePair<string, int>> topLocations = locationCounts
                .OrderByDescending(location => location.Value)
                .Take(5)
                .ToList();

            LastTopLocations = topLocations;

            return "Top locations: " + string.Join(", ", topLocations.Select(location => location.Key + " " + location.Value));
        }

        private string GetUserDetails(DateConnectDbContext databaseContext, string username)
        {
            string search = username.Trim().TrimStart('@').ToLower();

            if (search == "")
            {
                return "No username was given.";
            }

            List<UserAccount> possibleAccounts = databaseContext.UserAccounts
                .Where(account => account.Role == "User" && account.Username.ToLower().Contains(search))
                .Take(6)
                .ToList();

            UserAccount? userAccount = possibleAccounts.FirstOrDefault(account => account.Username.ToLower() == search);

            if (userAccount == null)
            {
                if (possibleAccounts.Count == 0)
                {
                    return "No user found with the username '" + username + "'.";
                }

                if (possibleAccounts.Count > 1)
                {
                    return "Several users match '" + username + "': " +
                           string.Join(", ", possibleAccounts.Select(account => account.Username)) +
                           ". Ask the admin which one they mean.";
                }

                userAccount = possibleAccounts[0];
            }

            int userID = userAccount.UserID;

            AssistantUserDetails details = new AssistantUserDetails();
            details.Username = userAccount.Username;
            details.Email = userAccount.Email;
            details.Status = userAccount.AccountStatus;
            details.RegisteredAt = userAccount.RegisteredAt;

            DatingProfile? profile = databaseContext.Profiles
                .Where(datingProfile => datingProfile.UserID == userID)
                .Select(datingProfile => new DatingProfile
                {
                    ProfileID = datingProfile.ProfileID,
                    Name = datingProfile.Name,
                    Age = datingProfile.Age,
                    Gender = datingProfile.Gender,
                    Location = datingProfile.Location,
                    Interests = datingProfile.Interests,
                    Bio = datingProfile.Bio,
                    MinPreferredAge = datingProfile.MinPreferredAge,
                    MaxPreferredAge = datingProfile.MaxPreferredAge
                })
                .FirstOrDefault();

            if (profile != null)
            {
                int profileID = profile.ProfileID;

                details.HasProfile = true;
                details.Name = profile.Name;
                details.Age = profile.Age;
                details.Gender = profile.Gender;
                details.Location = profile.Location;
                details.Interests = profile.Interests ?? "";
                details.Bio = profile.Bio ?? "";
                details.MinPreferredAge = profile.MinPreferredAge;
                details.MaxPreferredAge = profile.MaxPreferredAge;
                details.Matches = databaseContext.Matches
                    .Count(match => match.Profile1ID == profileID || match.Profile2ID == profileID);
            }

            details.Photos = databaseContext.ProfilePhotos.Count(photo => photo.UserID == userID);
            details.LikesGiven = databaseContext.MatchActions.Count(action => action.UserID == userID && action.Action == "like");
            details.LikesReceived = databaseContext.MatchActions.Count(action => action.TargetUserID == userID && action.Action == "like");
            details.MessagesSent = databaseContext.Messages.Count(message => message.SenderID == userID);
            details.MessagesReceived = databaseContext.Messages.Count(message => message.ReceiverID == userID);

            string accountUsername = userAccount.Username;

            details.RecentActivity = databaseContext.ActivityLogs
                .Where(log => log.Username == accountUsername)
                .OrderByDescending(log => log.ActionAt)
                .Take(5)
                .ToList();

            LastUserDetails = details;

            StringBuilder result = new StringBuilder();
            result.AppendLine("Username: " + details.Username);
            result.AppendLine("Account status: " + details.Status);
            result.AppendLine("Joined: " + details.RegisteredAt.ToString("dd MMM yyyy"));

            if (details.HasProfile)
            {
                result.AppendLine("Name: " + details.Name);
                result.AppendLine("Age: " + details.Age);
                result.AppendLine("Gender: " + details.Gender);
                result.AppendLine("Location: " + details.Location);
                result.AppendLine("Interests: " + details.Interests);
                result.AppendLine("Bio: " + details.Bio);
                result.AppendLine("Looking for ages: " + details.MinPreferredAge + " to " + details.MaxPreferredAge);
                result.AppendLine("Matches: " + details.Matches);
            }
            else
            {
                result.AppendLine("This user has not created a profile yet.");
            }

            result.AppendLine("Photos: " + details.Photos);
            result.AppendLine("Likes given: " + details.LikesGiven + ", likes received: " + details.LikesReceived);
            result.AppendLine("Messages sent: " + details.MessagesSent + ", messages received: " + details.MessagesReceived);
            result.AppendLine("Recent activity: " + string.Join("; ",
                details.RecentActivity.Select(log => log.ActionAt.ToString("dd MMM yyyy") + " " + log.Action)));

            return result.ToString();
        }

        private string GetRegistrationTrend(DateConnectDbContext databaseContext, string period)
        {
            int[] counts;
            string[] labels;
            DateTime startDate;

            if (period == "week")
            {
                counts = new int[7];
                labels = new string[7];
                startDate = DateTime.Today.AddDays(-6);

                for (int index = 0; index < 7; index++)
                {
                    labels[index] = startDate.AddDays(index).ToString("ddd");
                }
            }
            else if (period == "year")
            {
                counts = new int[12];
                labels = new string[12];
                DateTime thisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                startDate = thisMonth.AddMonths(-11);

                for (int index = 0; index < 12; index++)
                {
                    labels[index] = startDate.AddMonths(index).ToString("MMM");
                }
            }
            else
            {
                period = "month";
                counts = new int[4];
                labels = new string[4];
                startDate = DateTime.Today.AddDays(-27);

                for (int index = 0; index < 4; index++)
                {
                    labels[index] = startDate.AddDays(index * 7).ToString("dd MMM");
                }
            }

            List<DateTime> registrationDates = databaseContext.UserAccounts
                .Where(account => account.Role == "User" && account.RegisteredAt >= startDate)
                .Select(account => account.RegisteredAt)
                .ToList();

            foreach (DateTime registrationDate in registrationDates)
            {
                int index;

                if (period == "week")
                {
                    index = (registrationDate.Date - startDate).Days;
                }
                else if (period == "year")
                {
                    index = (registrationDate.Year - startDate.Year) * 12 + registrationDate.Month - startDate.Month;
                }
                else
                {
                    index = (registrationDate.Date - startDate).Days / 7;
                }

                if (index >= 0 && index < counts.Length)
                {
                    counts[index]++;
                }
            }

            LastTrendCounts = counts;
            LastTrendLabels = labels;
            LastTrendPeriod = period;

            StringBuilder result = new StringBuilder();
            result.AppendLine(registrationDates.Count + " users registered in this period (" + period + ").");

            for (int index = 0; index < counts.Length; index++)
            {
                result.AppendLine(labels[index] + ": " + counts[index]);
            }

            result.AppendLine("Note: deleted accounts are not counted.");

            return result.ToString();
        }

        private string GetMessageActivity(DateConnectDbContext databaseContext)
        {
            DateTime startDate = DateTime.Today.AddDays(-6);
            DateTime endDate = DateTime.Today.AddDays(1);

            List<DateTime> messageDates = databaseContext.Messages
                .Where(message => message.SentAt >= startDate && message.SentAt < endDate)
                .Select(message => message.SentAt)
                .ToList();

            int[] dayCounts = new int[7];

            foreach (DateTime messageDate in messageDates)
            {
                int daysAgo = (DateTime.Today - messageDate.Date).Days;

                if (daysAgo >= 0 && daysAgo <= 6)
                {
                    dayCounts[6 - daysAgo]++;
                }
            }

            LastMessageDayCounts = dayCounts;

            StringBuilder result = new StringBuilder();
            result.AppendLine(messageDates.Count + " messages were sent in the last 7 days.");

            for (int index = 0; index < 7; index++)
            {
                result.AppendLine(DateTime.Today.AddDays(index - 6).ToString("dddd dd MMM") + ": " + dayCounts[index]);
            }

            return result.ToString();
        }

        private List<DatingProfile> LoadProfiles(DateConnectDbContext databaseContext)
        {
            return databaseContext.Profiles
                .OrderBy(profile => profile.ProfileID)
                .Select(profile => new DatingProfile
                {
                    ProfileID = profile.ProfileID,
                    UserID = profile.UserID,
                    Name = profile.Name,
                    Username = profile.Username,
                    Age = profile.Age,
                    Gender = profile.Gender,
                    Location = profile.Location,
                    RegisteredAt = profile.RegisteredAt
                })
                .ToList();
        }

        private ProfileTree BuildProfileTree(DateConnectDbContext databaseContext)
        {
            List<DatingProfile> profiles = LoadProfiles(databaseContext);
            ProfileTree profileTree = new ProfileTree();

            InsertBalanced(profileTree, profiles, 0, profiles.Count - 1);

            return profileTree;
        }

        private void InsertBalanced(ProfileTree profileTree, List<DatingProfile> sortedProfiles, int start, int end)
        {
            if (start > end)
            {
                return;
            }

            int middle = (start + end) / 2;
            profileTree.Insert(sortedProfiles[middle]);

            InsertBalanced(profileTree, sortedProfiles, start, middle - 1);
            InsertBalanced(profileTree, sortedProfiles, middle + 1, end);
        }

        private Dictionary<int, string> GetAccountStatuses(DateConnectDbContext databaseContext)
        {
            return databaseContext.UserAccounts
                .ToDictionary(account => account.UserID, account => account.AccountStatus);
        }

        private string DescribeProfile(DatingProfile profile, Dictionary<int, string> accountStatuses)
        {
            string status = accountStatuses.GetValueOrDefault(profile.UserID, "Unknown");

            return "Profile ID " + profile.ProfileID +
                   " | Username: " + profile.Username +
                   " | Name: " + profile.Name +
                   " | Age: " + profile.Age +
                   " | Gender: " + profile.Gender +
                   " | Location: " + profile.Location +
                   " | Status: " + status +
                   " | Joined: " + profile.RegisteredAt.ToString("dd MMM yyyy");
        }

        private string GetText(JsonElement arguments, string key, string defaultValue)
        {
            if (arguments.ValueKind == JsonValueKind.Object && arguments.TryGetProperty(key, out JsonElement value))
            {
                if (value.ValueKind == JsonValueKind.String)
                {
                    return value.GetString() ?? defaultValue;
                }

                return value.ToString();
            }

            return defaultValue;
        }

        private int GetNumber(JsonElement arguments, string key, int defaultValue)
        {
            if (double.TryParse(GetText(arguments, key, ""), NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
            {
                return (int)number;
            }

            return defaultValue;
        }
    }

    public class AssistantUserDetails
    {
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime RegisteredAt { get; set; }
        public bool HasProfile { get; set; }
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string Gender { get; set; } = "";
        public string Location { get; set; } = "";
        public string Interests { get; set; } = "";
        public string Bio { get; set; } = "";
        public int MinPreferredAge { get; set; }
        public int MaxPreferredAge { get; set; }
        public int Matches { get; set; }
        public int Photos { get; set; }
        public int LikesGiven { get; set; }
        public int LikesReceived { get; set; }
        public int MessagesSent { get; set; }
        public int MessagesReceived { get; set; }
        public List<ActivityLog> RecentActivity { get; set; } = new List<ActivityLog>();
    }
}