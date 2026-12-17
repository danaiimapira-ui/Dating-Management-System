using System;
using System.Collections.Generic;
using System.Linq;
using DateConnect.Data;
using DateConnect.Models;

namespace DateConnect
{
    // Manages account bans, account reactivation and user reports.
    public static class AccountBanManager
    {
        // Bans a user account and updates all pending reports against the user.
        public static void BanAccount(int userID)
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                UserAccount? userAccount = databaseContext.UserAccounts
                    .FirstOrDefault(account => account.UserID == userID);

                if (userAccount == null)
                {
                    return;
                }

                userAccount.AccountStatus = "Banned";

                // Retrieves all pending reports against the banned user.
                List<Report> pendingReports = databaseContext.Reports
                    .Where(report => report.ReportedUserID == userID && report.Status == "PENDING")
                    .ToList();

                // Updates the report status and records the review time.
                foreach (Report report in pendingReports)
                {
                    report.Status = "BANNED";
                    report.ReviewedAt = DateTime.Now;
                }

                // Records the account ban in the activity log.
                ActivityLog logEntry = new ActivityLog();
                logEntry.Username = userAccount.Username;
                logEntry.Action = "Banned";
                databaseContext.ActivityLogs.Add(logEntry);

                databaseContext.SaveChanges();
            }
        }

        // Reactivates a banned account and records the action in the activity log.
        public static void UnbanAccount(int userID)
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                UserAccount? userAccount = databaseContext.UserAccounts
                    .FirstOrDefault(account => account.UserID == userID);

                if (userAccount == null)
                {
                    return;
                }

                userAccount.AccountStatus = "Active";

                ActivityLog logEntry = new ActivityLog();
                logEntry.Username = userAccount.Username;
                logEntry.Action = "Unbanned";
                databaseContext.ActivityLogs.Add(logEntry);

                databaseContext.SaveChanges();
            }
        }

        // Dismisses a report and records the review time.
        public static void DismissReport(int reportID)
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                Report? report = databaseContext.Reports
                    .FirstOrDefault(savedReport => savedReport.ReportID == reportID);

                if (report == null)
                {
                    return;
                }

                report.Status = "DISMISSED";
                report.ReviewedAt = DateTime.Now;

                databaseContext.SaveChanges();
            }
        }

        // Returns the total number of reports awaiting review.
        public static int CountPendingReports()
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                return databaseContext.Reports.Count(report => report.Status == "PENDING");
            }
        }
    }
}
