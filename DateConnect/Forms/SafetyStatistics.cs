using DateConnect.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DateConnect
{
    public class SafetyStatistics
    {
        public const int WeekCount = 4;

        public static readonly string[] ReasonNames =
        {
            "Fake profile",
            "Inappropriate photos",
            "Harassment or abusive messages",
            "Spam or scam",
            "Under 18",
            "Other"
        };

        public string Message { get; private set; } = "";

        public int PendingReports { get; private set; }
        public int ReportsLastMonth { get; private set; }
        public int BannedAccounts { get; private set; }
        public int BlocksLastMonth { get; private set; }

        public int BannedReports { get; private set; }
        public int DismissedReports { get; private set; }
        public int TotalReports { get; private set; }

        public List<string> WeekNames { get; } = new List<string>();
        public List<int> ReportsPerWeek { get; } = new List<int>();
        public List<int> BlocksPerWeek { get; } = new List<int>();

        public List<KeyValuePair<string, int>> ReasonCounts { get; private set; } = new List<KeyValuePair<string, int>>();

        // Loads the safety statistics from the database.
        public bool Load()
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    var reports = databaseContext.Reports
                        .Select(report => new { report.Reason, report.Status, report.CreatedAt })
                        .ToList();

                    // Get the dates of blocked users
                    List<DateTime> blockDates = databaseContext.BlockedUsers
                        .Select(block => block.BlockedAt)
                        .ToList();

                    BannedAccounts = databaseContext.UserAccounts
                        .Count(account => account.Role == "User" && account.AccountStatus == "Banned");

                    DateTime today = DateTime.Today;
                    DateTime monthStart = today.AddDays(-29);

                    TotalReports = reports.Count;
                    PendingReports = reports.Count(report => report.Status == "PENDING");
                    BannedReports = reports.Count(report => report.Status == "BANNED");
                    DismissedReports = reports.Count(report => report.Status == "DISMISSED");
                    ReportsLastMonth = reports.Count(report => report.CreatedAt >= monthStart);
                    BlocksLastMonth = blockDates.Count(date => date >= monthStart);

                    WeekNames.Clear();
                    ReportsPerWeek.Clear();
                    BlocksPerWeek.Clear();

                    // Calculate weekly statistics for the last 4 weeks
                    for (int week = 0; week < WeekCount; week++)
                    {
                        DateTime weekStart = today.AddDays(-7 * (WeekCount - week) + 1);
                        DateTime weekEnd = weekStart.AddDays(7);

                        WeekNames.Add(weekStart.ToString("dd MMM") + " - " + weekEnd.AddDays(-1).ToString("dd MMM"));
                        ReportsPerWeek.Add(reports.Count(report => report.CreatedAt >= weekStart && report.CreatedAt < weekEnd));
                        BlocksPerWeek.Add(blockDates.Count(date => date >= weekStart && date < weekEnd));
                    }

                    // Calculate the counts of reports for each reason
                    List<KeyValuePair<string, int>> reasonCounts = new List<KeyValuePair<string, int>>();

                    foreach (string reasonName in ReasonNames)
                    {
                        reasonCounts.Add(new KeyValuePair<string, int>(reasonName,
                            reports.Count(report => report.Reason == reasonName)));
                    }

                    ReasonCounts = reasonCounts
                        .OrderByDescending(reason => reason.Value)
                        .ToList();
                }

                return true;
            }
            catch (Exception)
            {
                Message = "Could not load safety data. Make sure the Reports and BlockedUsers tables exist.";
                return false;
            }
        }
    }
}
