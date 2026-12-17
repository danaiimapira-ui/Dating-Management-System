using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using DateConnect.Data;
using DateConnect.Models;

namespace DateConnect
{
    // Admin screen for viewing reports and banning or dismissing them
    public partial class ReportsForm : Form
    {
        private readonly Color burgundy = Color.FromArgb(139, 30, 63);
        private readonly Color burgundyHover = Color.FromArgb(112, 22, 50);
        private readonly Color paleRose = Color.FromArgb(250, 228, 234);
        private readonly Color cardBorder = Color.FromArgb(232, 205, 213);
        private readonly Color inputBorder = Color.FromArgb(223, 197, 204);
        private readonly Color darkText = Color.FromArgb(40, 30, 35);
        private readonly Color mutedText = Color.FromArgb(130, 100, 112);
        private readonly Color greyPill = Color.FromArgb(238, 234, 235);
        private readonly Color greyText = Color.FromArgb(110, 98, 102);
        private readonly Font nameFont = new Font("Segoe UI", 11.4F, FontStyle.Bold);
        private readonly Font usernameFont = new Font("Segoe UI", 10.2F);
        private readonly Font pillFont = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        private readonly Font metaFont = new Font("Segoe UI", 9.6F);
        private readonly Font detailsFont = new Font("Segoe UI", 10.2F);
        private readonly Font emptyDetailsFont = new Font("Segoe UI", 10.2F, FontStyle.Italic);
        private readonly Font buttonFont = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
        private readonly Font linkFont = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold);
        private readonly Font linkHoverFont = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold | FontStyle.Underline);
        private readonly Font initialsFont = new Font("Segoe UI", 12F, FontStyle.Bold);

        // Which tab is showing: PENDING, REVIEWED or ALL
        private string currentTab = "PENDING";

        // Raised after a ban or dismissal so other screens can update
        public event EventHandler? ReportsChanged;

        public ReportsForm()
        {
            InitializeComponent();
            LoadReports();
        }

        // Lets another form reload the list
        public void RefreshReports()
        {
            LoadReports();
        }

        // Tab buttons: set the filter, then reload
        private void ButtonPending_Click(object? sender, EventArgs e)
        {
            currentTab = "PENDING";
            LoadReports();
        }

        private void ButtonReviewed_Click(object? sender, EventArgs e)
        {
            currentTab = "REVIEWED";
            LoadReports();
        }

        private void ButtonAll_Click(object? sender, EventArgs e)
        {
            currentTab = "ALL";
            LoadReports();
        }

        // Styles the selected tab differently from the other two
        private void HighlightTab()
        {
            RoundedButton[] tabButtons = { buttonPending, buttonReviewed, buttonAll };

            foreach (RoundedButton tabButton in tabButtons)
            {
                tabButton.BackColor = Color.White;
                tabButton.ForeColor = burgundy;
                tabButton.BorderColor = inputBorder;
                tabButton.HoverBackColor = paleRose;
            }

            RoundedButton selectedButton = buttonPending;

            if (currentTab == "REVIEWED")
            {
                selectedButton = buttonReviewed;
            }
            else if (currentTab == "ALL")
            {
                selectedButton = buttonAll;
            }

            selectedButton.BackColor = burgundy;
            selectedButton.ForeColor = Color.White;
            selectedButton.BorderColor = burgundy;
            selectedButton.HoverBackColor = burgundyHover;
        }

        // Clears the list and rebuilds it from the database for the current tab
        private void LoadReports()
        {
            HighlightTab();

            flowLayoutPanelReports.SuspendLayout();

            foreach (Control oldControl in flowLayoutPanelReports.Controls.Cast<Control>().ToList())
            {
                oldControl.Dispose();
            }

            flowLayoutPanelReports.Controls.Clear();

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    IQueryable<Report> query = databaseContext.Reports;

                    if (currentTab == "PENDING")
                    {
                        query = query.Where(report => report.Status == "PENDING");
                    }
                    else if (currentTab == "REVIEWED")
                    {
                        query = query.Where(report => report.Status != "PENDING");
                    }

                    List<Report> reports = query
                        .OrderByDescending(report => report.CreatedAt)
                        .ToList();

                    List<int> userIDs = reports.Select(report => report.ReporterUserID)
                        .Concat(reports.Select(report => report.ReportedUserID))
                        .Distinct()
                        .ToList();

                    Dictionary<int, UserAccount> accounts = databaseContext.UserAccounts
                        .Where(account => userIDs.Contains(account.UserID))
                        .ToDictionary(account => account.UserID);

                    Dictionary<int, ReportProfileInfo> profiles = databaseContext.Profiles
                        .Where(profile => userIDs.Contains(profile.UserID))
                        .Select(profile => new ReportProfileInfo
                        {
                            UserID = profile.UserID,
                            ProfileID = profile.ProfileID,
                            Name = profile.Name
                        })
                        .ToDictionary(profile => profile.UserID);

                    Dictionary<int, int> pendingCounts = databaseContext.Reports
                        .Where(report => report.Status == "PENDING")
                        .GroupBy(report => report.ReportedUserID)
                        .Select(group => new { UserID = group.Key, Total = group.Count() })
                        .ToDictionary(item => item.UserID, item => item.Total);

                    int totalPending = pendingCounts.Values.Sum();
                    labelSummary.Text = totalPending == 1
                        ? "1 pending report"
                        : totalPending + " pending reports";

                    foreach (Report report in reports)
                    {
                        flowLayoutPanelReports.Controls.Add(CreateReportCard(report, accounts, profiles, pendingCounts));
                    }

                    if (reports.Count == 0)
                    {
                        flowLayoutPanelReports.Controls.Add(CreateEmptyLabel());
                    }
                }
            }
            catch (Exception ex)
            {
                labelSummary.Text = "";
                MessageBox.Show("Could not load reports: " + (ex.InnerException ?? ex).Message);
            }
            finally
            {
                flowLayoutPanelReports.ResumeLayout();
            }
        }

        // Message shown when the current tab has no reports
        private Label CreateEmptyLabel()
        {
            Label emptyLabel = new Label();
            emptyLabel.AutoSize = true;
            emptyLabel.Font = new Font("Segoe UI", 11F);
            emptyLabel.ForeColor = mutedText;
            emptyLabel.Margin = new Padding(4, 24, 4, 4);

            if (currentTab == "PENDING")
            {
                emptyLabel.Text = "No pending reports. Everything looks good.";
            }
            else if (currentTab == "REVIEWED")
            {
                emptyLabel.Text = "No reviewed reports yet.";
            }
            else
            {
                emptyLabel.Text = "No reports yet.";
            }

            return emptyLabel;
        }

        // Card width that leaves room for the scroll bar 
        private int CardWidth()
        {
            int width = flowLayoutPanelReports.ClientSize.Width - flowLayoutPanelReports.Padding.Horizontal
                - SystemInformation.VerticalScrollBarWidth;
            return Math.Max(600, width);
        }

        // Scales pixel values to the screen's DPI 
        private int ScaleForScreen(int value)
        {
            return (int)Math.Round(value * DeviceDpi / 96f);
        }

        // Builds one card showing a report and its actions
        private RoundedPanel CreateReportCard(Report report, Dictionary<int, UserAccount> accounts,
            Dictionary<int, ReportProfileInfo> profiles, Dictionary<int, int> pendingCounts)
        {
            UserAccount? reportedAccount = accounts.GetValueOrDefault(report.ReportedUserID);
            UserAccount? reporterAccount = accounts.GetValueOrDefault(report.ReporterUserID);
            ReportProfileInfo? reportedProfile = profiles.GetValueOrDefault(report.ReportedUserID);
            ReportProfileInfo? reporterProfile = profiles.GetValueOrDefault(report.ReporterUserID);

            string reportedUsername = reportedAccount?.Username ?? "deleted user";
            string reportedName = reportedProfile?.Name ?? reportedUsername;
            string reporterUsername = reporterAccount?.Username ?? "deleted user";
            string reporterName = reporterProfile?.Name ?? reporterUsername;

            RoundedPanel card = new RoundedPanel();
            card.BackColor = Color.White;
            card.BorderColor = cardBorder;
            card.CornerRadius = 12;
            card.Size = new Size(CardWidth(), ScaleForScreen(142));
            card.Margin = new Padding(0, 0, 0, ScaleForScreen(12));

            int left = ScaleForScreen(18);
            int textLeft = ScaleForScreen(82);
            int rightWidth = ScaleForScreen(150);
            int rightLeft = card.Width - ScaleForScreen(18) - rightWidth;

            Label initialsLabel = new Label();
            initialsLabel.AutoSize = false;
            initialsLabel.Size = new Size(ScaleForScreen(48), ScaleForScreen(48));
            initialsLabel.Location = new Point(left, ScaleForScreen(18));
            initialsLabel.BackColor = paleRose;
            initialsLabel.ForeColor = burgundy;
            initialsLabel.Font = initialsFont;
            initialsLabel.TextAlign = ContentAlignment.MiddleCenter;
            initialsLabel.Text = GetInitials(reportedName);

            using (GraphicsPath circlePath = new GraphicsPath())
            {
                circlePath.AddEllipse(0, 0, initialsLabel.Width, initialsLabel.Height);
                initialsLabel.Region = new Region(circlePath);
            }

            card.Controls.Add(initialsLabel);

            Label nameLabel = new Label();
            nameLabel.AutoSize = true;
            nameLabel.Font = nameFont;
            nameLabel.ForeColor = darkText;
            nameLabel.BackColor = Color.White;
            nameLabel.Text = reportedName;
            nameLabel.Location = new Point(textLeft, ScaleForScreen(14));
            card.Controls.Add(nameLabel);

            Label usernameLabel = new Label();
            usernameLabel.AutoSize = true;
            usernameLabel.Font = usernameFont;
            usernameLabel.ForeColor = mutedText;
            usernameLabel.BackColor = Color.White;
            usernameLabel.Text = "@" + reportedUsername;
            usernameLabel.Location = new Point(nameLabel.Left + nameLabel.PreferredWidth + ScaleForScreen(4),
                nameLabel.Top + (nameLabel.PreferredHeight - usernameLabel.PreferredHeight) / 2 + ScaleForScreen(1));
            card.Controls.Add(usernameLabel);

            Label reasonLabel = CreatePill(report.Reason, paleRose, burgundy);
            reasonLabel.Location = new Point(textLeft, ScaleForScreen(48));
            card.Controls.Add(reasonLabel);

            int pendingForUser = pendingCounts.GetValueOrDefault(report.ReportedUserID);

            if (report.Status == "PENDING" && pendingForUser > 1)
            {
                Label countLabel = new Label();
                countLabel.AutoSize = true;
                countLabel.Font = metaFont;
                countLabel.ForeColor = mutedText;
                countLabel.BackColor = Color.White;
                countLabel.Text = pendingForUser + " pending reports for this account";
                countLabel.Location = new Point(reasonLabel.Right + ScaleForScreen(10),
                    reasonLabel.Top + (reasonLabel.Height - countLabel.PreferredHeight) / 2);
                card.Controls.Add(countLabel);
            }

            Label metaLabel = new Label();
            metaLabel.AutoSize = true;
            metaLabel.Font = metaFont;
            metaLabel.ForeColor = mutedText;
            metaLabel.BackColor = Color.White;
            metaLabel.Text = "Reported by " + reporterName + " (@" + reporterUsername + ")  ·  "
                + report.CreatedAt.ToString("dd MMM yyyy, HH:mm");
            metaLabel.Location = new Point(textLeft, ScaleForScreen(82));
            card.Controls.Add(metaLabel);

            Label detailsLabel = new Label();
            detailsLabel.AutoSize = false;
            detailsLabel.AutoEllipsis = true;
            detailsLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            detailsLabel.BackColor = Color.White;
            detailsLabel.Location = new Point(textLeft, ScaleForScreen(106));
            detailsLabel.Size = new Size(Math.Max(ScaleForScreen(100), rightLeft - textLeft - ScaleForScreen(16)), ScaleForScreen(24));

            if (string.IsNullOrWhiteSpace(report.Details))
            {
                detailsLabel.Font = emptyDetailsFont;
                detailsLabel.ForeColor = mutedText;
                detailsLabel.Text = "No details given.";
            }
            else
            {
                detailsLabel.Font = detailsFont;
                detailsLabel.ForeColor = darkText;
                detailsLabel.Text = "“" + report.Details.Replace(Environment.NewLine, " ") + "”";
            }

            card.Controls.Add(detailsLabel);

            if (report.Status == "PENDING")
            {
                RoundedButton banButton = CreateButton("Ban account", burgundy, Color.White, burgundy, burgundyHover);
                banButton.Location = new Point(rightLeft, ScaleForScreen(16));
                banButton.Size = new Size(rightWidth, ScaleForScreen(40));
                banButton.Click += (sender, e) => BanAccount(report.ReportedUserID, reportedName);
                card.Controls.Add(banButton);

                RoundedButton dismissButton = CreateButton("Dismiss", Color.White, burgundy, inputBorder, paleRose);
                dismissButton.Location = new Point(rightLeft, ScaleForScreen(62));
                dismissButton.Size = new Size(rightWidth, ScaleForScreen(40));
                dismissButton.Click += (sender, e) => DismissReport(report.ReportID);
                card.Controls.Add(dismissButton);
            }
            else
            {
                bool wasBanned = report.Status == "BANNED";
                Label statusLabel = CreatePill(wasBanned ? "Banned" : "Dismissed",
                    wasBanned ? burgundy : greyPill,
                    wasBanned ? Color.White : greyText);
                statusLabel.Location = new Point(rightLeft + rightWidth - statusLabel.Width, ScaleForScreen(22));
                statusLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                card.Controls.Add(statusLabel);

                if (report.ReviewedAt.HasValue)
                {
                    Label reviewedLabel = new Label();
                    reviewedLabel.AutoSize = false;
                    reviewedLabel.Font = metaFont;
                    reviewedLabel.ForeColor = mutedText;
                    reviewedLabel.BackColor = Color.White;
                    reviewedLabel.TextAlign = ContentAlignment.MiddleRight;
                    reviewedLabel.Text = "Reviewed " + report.ReviewedAt.Value.ToString("dd MMM yyyy");
                    reviewedLabel.Location = new Point(rightLeft - ScaleForScreen(40), ScaleForScreen(58));
                    reviewedLabel.Size = new Size(rightWidth + ScaleForScreen(40), ScaleForScreen(24));
                    reviewedLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                    card.Controls.Add(reviewedLabel);
                }
            }

            if (reportedProfile != null)
            {
                int profileID = reportedProfile.ProfileID;

                Label viewProfileLabel = new Label();
                viewProfileLabel.AutoSize = false;
                viewProfileLabel.Cursor = Cursors.Hand;
                viewProfileLabel.Font = linkFont;
                viewProfileLabel.ForeColor = burgundy;
                viewProfileLabel.BackColor = Color.White;
                viewProfileLabel.TextAlign = ContentAlignment.MiddleCenter;
                viewProfileLabel.Text = "View profile";
                viewProfileLabel.Location = new Point(rightLeft, ScaleForScreen(108));
                viewProfileLabel.Size = new Size(rightWidth, ScaleForScreen(24));
                viewProfileLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                viewProfileLabel.MouseEnter += (sender, e) => viewProfileLabel.Font = linkHoverFont;
                viewProfileLabel.MouseLeave += (sender, e) => viewProfileLabel.Font = linkFont;
                viewProfileLabel.Click += (sender, e) => ShowUserDetails(profileID);
                card.Controls.Add(viewProfileLabel);

                initialsLabel.Cursor = Cursors.Hand;
                initialsLabel.Click += (sender, e) => ShowUserDetails(profileID);
                nameLabel.Cursor = Cursors.Hand;
                nameLabel.Click += (sender, e) => ShowUserDetails(profileID);
            }

            if (report.Status == "PENDING")
            {
                foreach (Control control in card.Controls)
                {
                    if (control is RoundedButton)
                    {
                        control.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                    }
                }
            }

            return card;
        }

        // Creates a small rounded tag sized to fit its text
        private Label CreatePill(string text, Color backColour, Color textColour)
        {
            Label pillLabel = new Label();
            pillLabel.AutoSize = false;
            pillLabel.Font = pillFont;
            pillLabel.BackColor = backColour;
            pillLabel.ForeColor = textColour;
            pillLabel.TextAlign = ContentAlignment.MiddleCenter;
            pillLabel.Text = text;

            Size textSize = TextRenderer.MeasureText(text, pillFont);
            pillLabel.Size = new Size(textSize.Width + ScaleForScreen(22), textSize.Height + ScaleForScreen(8));

            using (GraphicsPath pillPath = RoundedPanel.CreateRoundedPath(
                new Rectangle(0, 0, pillLabel.Width, pillLabel.Height), pillLabel.Height / 2))
            {
                pillLabel.Region = new Region(pillPath);
            }

            return pillLabel;
        }

        // Creates a button with the shared style
        private RoundedButton CreateButton(string text, Color backColour, Color textColour, Color borderColour, Color hoverColour)
        {
            RoundedButton button = new RoundedButton();
            button.Text = text;
            button.IconText = "";
            button.BackColor = backColour;
            button.ForeColor = textColour;
            button.BorderColor = borderColour;
            button.HoverBackColor = hoverColour;
            button.CornerRadius = 10;
            button.FlatStyle = FlatStyle.Flat;
            button.Font = buttonFont;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            return button;
        }

        // First letter of the first and last names, or "?" if the name is blank
        private string GetInitials(string name)
        {
            string[] parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
            {
                return "?";
            }

            if (parts.Length == 1)
            {
                return parts[0].Substring(0, 1).ToUpper();
            }

            return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpper();
        }

        // Asks for confirmation, then bans the account
        private void BanAccount(int userID, string name)
        {
            DialogResult answer = MessageBox.Show(
                "Ban " + name + "?\n\nThey won't be able to log in and their profile will be hidden from other users. " +
                "All pending reports for this account will be marked as reviewed.\n\n" +
                "You can unban them later from User management.",
                "Ban account",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                AccountBanManager.BanAccount(userID);
                LoadReports();
                ReportsChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not ban this account: " + (ex.InnerException ?? ex).Message);
            }
        }

        // Dismisses a single report without banning
        private void DismissReport(int reportID)
        {
            try
            {
                AccountBanManager.DismissReport(reportID);
                LoadReports();
                ReportsChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not dismiss this report: " + (ex.InnerException ?? ex).Message);
            }
        }

        // Opens the profile inside this form, hiding the report list
        private void ShowUserDetails(int profileID)
        {
            UserDetailsForm userDetailsForm = new UserDetailsForm(profileID);
            userDetailsForm.TopLevel = false;
            userDetailsForm.FormBorderStyle = FormBorderStyle.None;
            userDetailsForm.MinimumSize = new Size(0, 0);
            userDetailsForm.Dock = DockStyle.Fill;

            userDetailsForm.FormClosed += UserDetailsForm_FormClosed;

            ShowReportList(false);

            Controls.Add(userDetailsForm);
            userDetailsForm.Show();
            userDetailsForm.BringToFront();
        }

        // Brings the list back when the profile is closed
        private void UserDetailsForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            ShowReportList(true);
        }

        // Shows or hides the header, tabs and report list together
        private void ShowReportList(bool isVisible)
        {
            panelHeader.Visible = isVisible;
            panelTabs.Visible = isVisible;
            flowLayoutPanelReports.Visible = isVisible;
        }

        // Stretches the cards to match the new width
        private void FlowLayoutPanelReports_Resize(object? sender, EventArgs e)
        {
            int width = CardWidth();

            foreach (Control control in flowLayoutPanelReports.Controls)
            {
                if (control is RoundedPanel)
                {
                    control.Width = width;
                }
            }
        }

        // Holds only the profile fields this screen needs
        private class ReportProfileInfo
        {
            public int UserID { get; set; }

            public int ProfileID { get; set; }

            public string Name { get; set; } = "";
        }
    }
}
