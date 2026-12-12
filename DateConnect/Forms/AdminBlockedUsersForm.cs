using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DateConnect.Data;
using DateConnect.Models;

namespace DateConnect
{
    // Admin page that shows who a user has blocked and who has blocked them
    public partial class AdminBlockedUsersForm : Form
    {
        private readonly int userID;
        private readonly string userName;
        private readonly Font typeFont = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold);

        // Initialises the form, stores the user's details and loads their blocks
        public AdminBlockedUsersForm(int userID, string userName)
        {
            InitializeComponent();
            this.userID = userID;
            this.userName = userName;

            labelTitle.Text = userName + "'s blocked users";
            SetUpColumns();
            LoadBlocks();
        }

        // Adds the table columns and sets their widths
        private void SetUpColumns()
        {
            dataGridViewBlocked.Columns.Add("Type", "Type");
            dataGridViewBlocked.Columns.Add("Name", "Name");
            dataGridViewBlocked.Columns.Add("Username", "Username");
            dataGridViewBlocked.Columns.Add("Status", "Account status");
            dataGridViewBlocked.Columns.Add("BlockedAt", "Date blocked");

            dataGridViewBlocked.Columns["Type"]!.FillWeight = 150;
            dataGridViewBlocked.Columns["Name"]!.FillWeight = 130;
            dataGridViewBlocked.Columns["Username"]!.FillWeight = 120;
            dataGridViewBlocked.Columns["Status"]!.FillWeight = 90;
            dataGridViewBlocked.Columns["BlockedAt"]!.FillWeight = 110;

            foreach (DataGridViewColumn column in dataGridViewBlocked.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        // Retrieves and displays user's blocks from the database
        private void LoadBlocks()
        {
            dataGridViewBlocked.Rows.Clear();

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    List<BlockedUser> blocks = databaseContext.BlockedUsers
                        .Where(block => block.BlockerUserID == userID || block.BlockedUserID == userID)
                        .OrderByDescending(block => block.BlockedAt)
                        .ToList();

                    List<int> otherUserIDs = blocks
                        .Select(block => block.BlockerUserID == userID ? block.BlockedUserID : block.BlockerUserID)
                        .Distinct()
                        .ToList();

                    Dictionary<int, UserAccount> accounts = databaseContext.UserAccounts
                        .Where(account => otherUserIDs.Contains(account.UserID))
                        .ToDictionary(account => account.UserID);

                    Dictionary<int, string> names = databaseContext.Profiles
                        .Where(profile => otherUserIDs.Contains(profile.UserID))
                        .Select(profile => new { profile.UserID, profile.Name })
                        .ToDictionary(profile => profile.UserID, profile => profile.Name);

                    int blockedByUser = 0;
                    int blockedThisUser = 0;

                    foreach (BlockedUser block in blocks)
                    {
                        bool userIsBlocker = block.BlockerUserID == userID;
                        int otherUserID = userIsBlocker ? block.BlockedUserID : block.BlockerUserID;

                        UserAccount? otherAccount = accounts.GetValueOrDefault(otherUserID);
                        string username = otherAccount?.Username ?? "deleted user";
                        string name = names.GetValueOrDefault(otherUserID) ?? username;

                        if (userIsBlocker)
                        {
                            blockedByUser++;
                        }
                        else
                        {
                            blockedThisUser++;
                        }

                        dataGridViewBlocked.Rows.Add(
                            userIsBlocker ? userName + " blocked them" : "They blocked " + userName,
                            name,
                            "@" + username,
                            otherAccount?.AccountStatus ?? "",
                            block.BlockedAt.ToString("dd MMM yyyy, HH:mm"));
                    }

                    if (blocks.Count == 0)
                    {
                        labelSummary.Text = "No blocks for " + userName + ".";
                    }
                    else
                    {
                        labelSummary.Text = userName + " blocked " + blockedByUser + "  ·  Blocked by " + blockedThisUser;
                    }
                }
            }
            catch (Exception ex)
            {
                labelSummary.Text = "Could not load blocks.";
                MessageBox.Show("Could not load blocks: " + (ex.InnerException ?? ex).Message);
            }

            dataGridViewBlocked.ClearSelection();
        }

        // Formats the text colour and font based on the block type and account status
        private void DataGridViewBlocked_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.CellStyle == null)
            {
                return;
            }

            string columnName = dataGridViewBlocked.Columns[e.ColumnIndex].Name;

            if (columnName == "Type")
            {
                bool userIsBlocker = e.Value?.ToString()?.StartsWith(userName + " blocked") == true;
                e.CellStyle.ForeColor = userIsBlocker ? Color.FromArgb(139, 30, 63) : Color.FromArgb(110, 98, 102);
                e.CellStyle.Font = typeFont;
                e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            }
            else if (columnName == "Status")
            {
                string status = e.Value?.ToString() ?? "";
                e.CellStyle.ForeColor = status == "Banned" || status == "Deactivated"
                    ? Color.FromArgb(140, 130, 134)
                    : Color.FromArgb(139, 30, 63);
                e.CellStyle.Font = typeFont;
                e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            }
        }

        // Closes block users form and goes back
        private void ButtonBack_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
