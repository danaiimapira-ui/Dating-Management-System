using System;
using System.Collections.Generic;
using System.Linq;
using DateConnect.Data;
using DateConnect.Models;

namespace DateConnect
{
    public static class AccountBanManager
    {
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

                List<Report> pendingReports = databaseContext.Reports
                    .Where(report => report.ReportedUserID == userID && report.Status == "PENDING")
                    .ToList();

                foreach (Report report in pendingReports)
                {
                    report.Status = "BANNED";
                    report.ReviewedAt = DateTime.Now;
                }

                ActivityLog logEntry = new ActivityLog();
                logEntry.Username = userAccount.Username;
                logEntry.Action = "Banned";
                databaseContext.ActivityLogs.Add(logEntry);

                databaseContext.SaveChanges();
            }
        }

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

        public static int CountPendingReports()
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                return databaseContext.Reports.Count(report => report.Status == "PENDING");
            }
        }
    }
}
