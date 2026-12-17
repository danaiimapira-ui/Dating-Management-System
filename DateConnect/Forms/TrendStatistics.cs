using DateConnect.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DateConnect
{
    public class TrendStatistics
    {
        public const int DayCount = 7;
        public const int TimeSlotCount = 6;
        public const int MatchMonthCount = 6;
        public const int SwipeMonthCount = 4;
        public const int InterestCount = 12;
        public string Message { get; private set; } = "";
        public int ActiveCount { get; private set; }
        public int ReactivatedCount { get; private set; }
        public int DeactivatedCount { get; private set; }
        public int DeletedCount { get; private set; }
        public int BannedCount { get; private set; }
        public int ProfileCount { get; private set; }
        public int[,] MessageCounts { get; } = new int[TimeSlotCount, DayCount];
        public int[,] LikeCounts { get; } = new int[TimeSlotCount, DayCount];
        public int[,] DislikeCounts { get; } = new int[TimeSlotCount, DayCount];
        public List<string> MatchMonthNames { get; } = new List<string>();
        public List<int> MatchMonthCounts { get; } = new List<int>();
        public List<string> SwipeMonthNames { get; } = new List<string>();
        public List<int> LikeMonthCounts { get; } = new List<int>();
        public List<int> DislikeMonthCounts { get; } = new List<int>();
        public List<KeyValuePair<string, int>> TopInterests { get; private set; } = new List<KeyValuePair<string, int>>();
        private readonly List<DateTime> registrationDates = new List<DateTime>();

        // Loads the trend statistics from the database.
        public bool Load()
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    var accounts = databaseContext.UserAccounts
                        .Where(account => account.Role == "User")
                        .Select(account => new { account.Username, account.AccountStatus, account.RegisteredAt })
                        .ToList();

                    var logs = databaseContext.ActivityLogs
                        .Select(log => new { log.Username, log.Action })
                        .ToList();

                    var profiles = databaseContext.Profiles
                        .Select(profile => new { profile.ProfileID, profile.UserID, profile.Interests })
                        .ToList();

                    var swipes = databaseContext.MatchActions
                        .Select(action => new { action.UserID, action.TargetUserID, action.Action, action.ActionAt })
                        .ToList();

                    var matches = databaseContext.Matches
                        .Select(match => new { match.Profile1ID, match.Profile2ID })
                        .ToList();

                    // Get the dates of messages sent
                    List<DateTime> messageTimes = databaseContext.Messages
                        .Select(message => message.SentAt)
                        .ToList();

                    registrationDates.Clear();
                    registrationDates.AddRange(accounts.Select(account => account.RegisteredAt));

                    HashSet<string> reactivatedNames = new HashSet<string>(logs
                        .Where(log => log.Action == "Reactivated")
                        .Select(log => log.Username));

                    HashSet<string> currentNames = new HashSet<string>(accounts.Select(account => account.Username));

                    int activeTotal = accounts.Count(account => account.AccountStatus == "Active");
                    ReactivatedCount = accounts.Count(account => account.AccountStatus == "Active" && reactivatedNames.Contains(account.Username));
                    ActiveCount = activeTotal - ReactivatedCount;
                    BannedCount = accounts.Count(account => account.AccountStatus == "Banned");
                    DeactivatedCount = accounts.Count - activeTotal - BannedCount;
                    DeletedCount = logs
                        .Where(log => log.Action.StartsWith("Deleted") && !currentNames.Contains(log.Username))
                        .Select(log => log.Username)
                        .Distinct()
                        .Count();

                    // Clear previous counts
                    foreach (DateTime messageTime in messageTimes)
                    {
                        MessageCounts[GetTimeSlot(messageTime), GetDayIndex(messageTime)]++;
                    }

                    Dictionary<string, DateTime> likeTimes = new Dictionary<string, DateTime>();

                    // Clear previous counts
                    foreach (var swipe in swipes)
                    {
                        string action = swipe.Action.ToLower();

                        if (action == "like")
                        {
                            LikeCounts[GetTimeSlot(swipe.ActionAt), GetDayIndex(swipe.ActionAt)]++;
                            likeTimes[swipe.UserID + "-" + swipe.TargetUserID] = swipe.ActionAt;
                        }
                        else if (action == "dislike")
                        {
                            DislikeCounts[GetTimeSlot(swipe.ActionAt), GetDayIndex(swipe.ActionAt)]++;
                        }
                    }

                    // Load the counts of matches for each of the last 6 months.
                    DateTime thisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

                    LoadMatchMonths(matches.Select(match => new KeyValuePair<int, int>(match.Profile1ID, match.Profile2ID)).ToList(),
                        profiles.ToDictionary(profile => profile.ProfileID, profile => profile.UserID),
                        likeTimes, thisMonth);

                    SwipeMonthNames.Clear();
                    LikeMonthCounts.Clear();
                    DislikeMonthCounts.Clear();

                    for (int index = SwipeMonthCount - 1; index >= 0; index--)
                    {
                        DateTime monthStart = thisMonth.AddMonths(-index);
                        DateTime monthEnd = monthStart.AddMonths(1);

                        SwipeMonthNames.Add(monthStart.ToString("MMM"));
                        LikeMonthCounts.Add(swipes.Count(swipe => swipe.Action.ToLower() == "like" &&
                                                                  swipe.ActionAt >= monthStart && swipe.ActionAt < monthEnd));
                        DislikeMonthCounts.Add(swipes.Count(swipe => swipe.Action.ToLower() == "dislike" &&
                                                                     swipe.ActionAt >= monthStart && swipe.ActionAt < monthEnd));
                    }

                    ProfileCount = profiles.Count;
                    LoadTopInterests(profiles.Select(profile => profile.Interests ?? "").ToList());
                }
            }
            catch (Exception)
            {
                Message = "Could not load trends from the database.";
                return false;
            }

            Message = "";
            return true;
        }

        // Loads the counts of matches for each of the last 6 months.
        private void LoadMatchMonths(List<KeyValuePair<int, int>> matches, Dictionary<int, int> userIDs,
                                     Dictionary<string, DateTime> likeTimes, DateTime thisMonth)
        {
            MatchMonthNames.Clear();
            MatchMonthCounts.Clear();

            DateTime firstMonth = thisMonth.AddMonths(-(MatchMonthCount - 1));
            int[] counts = new int[MatchMonthCount];

            foreach (KeyValuePair<int, int> match in matches)
            {
                if (!userIDs.ContainsKey(match.Key) || !userIDs.ContainsKey(match.Value))
                {
                    continue;
                }

                int firstUserID = userIDs[match.Key];
                int secondUserID = userIDs[match.Value];
                string firstKey = firstUserID + "-" + secondUserID;
                string secondKey = secondUserID + "-" + firstUserID;

                if (!likeTimes.ContainsKey(firstKey) || !likeTimes.ContainsKey(secondKey))
                {
                    continue;
                }

                DateTime matchedAt = likeTimes[firstKey] > likeTimes[secondKey] ? likeTimes[firstKey] : likeTimes[secondKey];
                int monthIndex = (matchedAt.Year - firstMonth.Year) * 12 + matchedAt.Month - firstMonth.Month;

                if (monthIndex >= 0 && monthIndex < MatchMonthCount)
                {
                    counts[monthIndex]++;
                }
            }

            for (int index = 0; index < MatchMonthCount; index++)
            {
                MatchMonthNames.Add(firstMonth.AddMonths(index).ToString("MMM"));
                MatchMonthCounts.Add(counts[index]);
            }
        }

        // Loads the top interests from the given list of interest texts.
        private void LoadTopInterests(List<string> interestTexts)
        {
            Dictionary<string, int> interestCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (string interestText in interestTexts)
            {
                HashSet<string> profileInterests = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (string interest in interestText.Split(','))
                {
                    string trimmed = interest.Trim();

                    if (trimmed != "" && profileInterests.Add(trimmed))
                    {
                        interestCounts[trimmed] = interestCounts.GetValueOrDefault(trimmed) + 1;
                    }
                }
            }

            TopInterests = interestCounts
                .OrderByDescending(interest => interest.Value)
                .ThenBy(interest => interest.Key)
                .Take(InterestCount)
                .ToList();
        }

        // Gets the index of the day of the week, with Monday as 0 and Sunday as 6.
        public void GetRegistrations(string range, List<string> labels, List<int> counts)
        {
            labels.Clear();
            counts.Clear();

            DateTime today = DateTime.Today;

            // Handle the "7 days" and "30 days" ranges.
            if (range == "7 days" || range == "30 days")
            {
                int dayCount = range == "7 days" ? 7 : 30;

                for (int index = dayCount - 1; index >= 0; index--)
                {
                    DateTime day = today.AddDays(-index);
                    labels.Add(dayCount == 7 ? day.ToString("ddd") : day.ToString("d MMM"));
                    counts.Add(registrationDates.Count(date => date.Date == day));
                }

                return;
            }

            // Handle the "3 months" range.
            if (range == "3 months")
            {
                DateTime thisWeek = today.AddDays(-GetDayIndex(today));

                for (int index = 12; index >= 0; index--)
                {
                    DateTime weekStart = thisWeek.AddDays(-7 * index);
                    DateTime weekEnd = weekStart.AddDays(7);
                    labels.Add(weekStart.ToString("d MMM"));
                    counts.Add(registrationDates.Count(date => date >= weekStart && date < weekEnd));
                }

                return;
            }

            DateTime thisMonth = new DateTime(today.Year, today.Month, 1);
            DateTime firstMonth = thisMonth.AddMonths(-5);

            // Handle the "6 months" range. 
            if (registrationDates.Count > 0)
            {
                DateTime firstDate = registrationDates.Min();
                DateTime firstRegistrationMonth = new DateTime(firstDate.Year, firstDate.Month, 1);

                if (firstRegistrationMonth < firstMonth)
                {
                    firstMonth = firstRegistrationMonth;
                }
            }

            bool sameYear = firstMonth.Year == thisMonth.Year;

            // Loop through each month from the first month to this month and count registrations.
            for (DateTime monthStart = firstMonth; monthStart <= thisMonth; monthStart = monthStart.AddMonths(1))
            {
                DateTime monthEnd = monthStart.AddMonths(1);
                labels.Add(sameYear ? monthStart.ToString("MMM") : monthStart.ToString("MMM yy"));
                counts.Add(registrationDates.Count(date => date >= monthStart && date < monthEnd));
            }
        }

        // Gets the index of the day of the week, with Monday as 0 and Sunday as 6.
        public static int GetDayIndex(DateTime date)
        {
            return ((int)date.DayOfWeek + 6) % 7;
        }

        // Gets the index of the time slot.
        private static int GetTimeSlot(DateTime date)
        {
            return date.Hour / 4;
        }
    }
}