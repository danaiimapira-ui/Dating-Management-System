using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DateConnect.DataStructures;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DateConnect.Data;
using DateConnect.Models;

namespace DateConnect
{
    // Admin dashboard that displays platform statistics, charts and a sidebar navigation to admin features
    public partial class AdminDashboardForm : Form
    {
        private readonly int[] ageGroupCounts = new int[5];
        private readonly string[] ageGroupNames = { "18-29", "30-39", "40-49", "50-59", "60+" };
        private int femaleCount = 0;
        private int maleCount = 0;
        private int otherCount = 0;
        private int preferNotToSayCount = 0;

        private readonly List<string> locationNames = new List<string>();
        private readonly List<int> locationCounts = new List<int>();

        private readonly LoginForm loginForm;
        private bool isLoggingOut = false;
        private readonly int adminUserID;
        private ManageUsersForm? manageUsersForm;
        private ActivityLogForm? activityLogForm;
        private AdminSettingsForm? adminSettingsForm;
        private AdminAssistantForm? adminAssistantForm;
        private AdminInsightsForm? adminInsightsForm;
        private ReportsForm? reportsForm;

        // Initialises the form and stores the admin's user ID and login form
        public AdminDashboardForm(int adminUserID, LoginForm loginForm)
        {
            InitializeComponent();
            this.adminUserID = adminUserID;
            this.loginForm = loginForm;
            this.Shown += AdminDashboardForm_Shown;
            this.FormClosed += AdminDashboardForm_FormClosed;
        }

        private void AdminDashboardForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (!isLoggingOut)
            {
                loginForm.Close();
            }
        }

        // Loads the statistic cards and loads the chart data at the same time
        private async void AdminDashboardForm_Shown(object? sender, EventArgs e)
        {
            buttonReports.MouseEnter += (hoverSender, hoverEvent) => labelReportsCount.Invalidate();
            buttonReports.MouseLeave += (hoverSender, hoverEvent) => labelReportsCount.Invalidate();

            LoadStatisticCards();

            await Task.WhenAll(
                Task.Run(() => LoadAgeGroups()),
                Task.Run(() => LoadGenderSplit()),
                Task.Run(() => LoadTopLocations()),
                Task.Run(() => LoadMessagesPerDay()));

            panelAgeChart.Invalidate();
            panelGenderChart.Invalidate();
            panelLocationChart.Invalidate();
            panelMessagesChart.Invalidate();
        }

        // Loads the total users, total matches, profile tree height and last search time
        private void LoadStatisticCards()
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    int totalUsers = databaseContext.UserAccounts
                        .Count(user => user.Role == "User");

                    labelTotalUsers.Text = totalUsers.ToString();

                    int totalMatches = databaseContext.Matches.Count();

                    labelTotalMatches.Text = totalMatches.ToString();

                    List<DatingProfile> userProfiles = (
                        from profile in databaseContext.Profiles
                        join userAccount in databaseContext.UserAccounts
                            on profile.UserID equals userAccount.UserID
                        where userAccount.Role == "User"
                        orderby profile.ProfileID
                        select new DatingProfile
                        {
                            ProfileID = profile.ProfileID,
                            UserID = profile.UserID,
                            Name = profile.Name
                        }
                    ).ToList();

                    ProfileTree profileTree = new ProfileTree();
                    InsertBalanced(profileTree, userProfiles, 0, userProfiles.Count - 1);

                    labelTreeHeight.Text = profileTree.Height().ToString();
                }
            }
            catch (Exception ex)
            {
                labelTreeHeight.Text = "–";
                MessageBox.Show("Could not load statistics: " + ex.Message);
            }

            ShowLastSearch(manageUsersForm != null && !manageUsersForm.IsDisposed
                ? manageUsersForm.LastSearchTime
                : "–");

            UpdateReportsCount();
        }

        // Updates the number of pending reports shown on the reports button
        private void UpdateReportsCount()
        {
            try
            {
                int pendingReports = AccountBanManager.CountPendingReports();
                labelReportsCount.Text = pendingReports > 99 ? "99+" : pendingReports.ToString();
                labelReportsCount.Visible = pendingReports > 0;
            }
            catch
            {
                labelReportsCount.Visible = false;
            }
        }

        // Draws the pending reports count inside a white circle
        private void LabelReportsCount_Paint(object? sender, PaintEventArgs e)
        {
            Point cursorPoint = panelSidebar.PointToClient(Cursor.Position);
            bool isHovering = buttonReports.Bounds.Contains(cursorPoint) &&
                              !labelReportsCount.Bounds.Contains(cursorPoint);

            e.Graphics.Clear(isHovering ? buttonReports.HoverBackColor : buttonReports.BackColor);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (SolidBrush circleBrush = new SolidBrush(Color.White))
            {
                e.Graphics.FillEllipse(circleBrush, 0, 0, labelReportsCount.Width - 1, labelReportsCount.Height - 1);
            }

            TextRenderer.DrawText(e.Graphics, labelReportsCount.Text, labelReportsCount.Font,
                labelReportsCount.ClientRectangle, Color.FromArgb(139, 30, 63),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        // Recursively inserts profiles into the tree to keep it balanced
        private void InsertBalanced(ProfileTree profileTree, List<DatingProfile> profiles, int start, int end)
        {
            if (start > end)
            {
                return;
            }

            int middle = (start + end) / 2;
            profileTree.Insert(profiles[middle]);

            InsertBalanced(profileTree, profiles, start, middle - 1);
            InsertBalanced(profileTree, profiles, middle + 1, end);
        }

        private Font? lastSearchNumberFont;
        private int lastSearchNumberTop;
        private int lastSearchNumberHeight;

        // Displays the last search time or a message if no searches have been performed
        private void ShowLastSearch(string searchTime)
        {
            if (lastSearchNumberFont == null)
            {
                lastSearchNumberFont = labelLastSearch.Font;
                lastSearchNumberTop = labelLastSearch.Top;
                lastSearchNumberHeight = labelLastSearch.Height;
            }

            if (searchTime == "–")
            {
                labelLastSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular);
                labelLastSearch.ForeColor = Color.FromArgb(130, 100, 112);
                labelLastSearch.Text = "No searches yet";
            }
            else
            {
                labelLastSearch.Font = lastSearchNumberFont;
                labelLastSearch.ForeColor = Color.FromArgb(139, 30, 63);
                labelLastSearch.Text = searchTime;
            }

            labelLastSearch.Top = lastSearchNumberTop + (lastSearchNumberHeight - labelLastSearch.PreferredHeight) / 2;
        }

        private readonly int[] messageDayCounts = new int[7];

        // Counts the messages sent each day over the last 7 days
        private void LoadMessagesPerDay()
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    DateTime startDate = DateTime.Today.AddDays(-6);
                    DateTime endDate = DateTime.Today.AddDays(1);

                    List<DateTime> messageDates = databaseContext.Messages
                        .Where(message =>
                            message.SentAt >= startDate &&
                            message.SentAt < endDate)
                        .Select(message => message.SentAt)
                        .ToList();

                    Array.Clear(messageDayCounts, 0, messageDayCounts.Length);

                    foreach (DateTime messageDate in messageDates)
                    {
                        int daysAgo = (DateTime.Today - messageDate.Date).Days;

                        if (daysAgo >= 0 && daysAgo <= 6)
                        {
                            messageDayCounts[6 - daysAgo]++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load messages per day: " + ex.Message);
            }
        }

        // Gets the 5 locations with the highest number of profiles
        private void LoadTopLocations()
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    List<string> profileLocations = databaseContext.Profiles
                        .Where(profile =>
                            profile.Location != null &&
                            profile.Location != "")
                        .Select(profile => profile.Location)
                        .ToList();

                    var topLocations = profileLocations
                        .GroupBy(location => location)
                        .Select(group => new
                        {
                            Location = group.Key,
                            Total = group.Count()
                        })
                        .OrderByDescending(location => location.Total)
                        .Take(5)
                        .ToList();

                    locationNames.Clear();
                    locationCounts.Clear();

                    foreach (var location in topLocations)
                    {
                        locationNames.Add(location.Location.Split(',')[0].Trim());
                        locationCounts.Add(location.Total);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load locations: " + ex.Message);
            }
        }

        // Counts the number of profiles in each gender category
        private void LoadGenderSplit()
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    List<string> profileGenders = databaseContext.Profiles
                        .Select(profile => profile.Gender)
                        .ToList();

                    femaleCount = 0;
                    maleCount = 0;
                    otherCount = 0;
                    preferNotToSayCount = 0;

                    foreach (string gender in profileGenders)
                    {
                        if (gender == "Female")
                        {
                            femaleCount++;
                        }
                        else if (gender == "Male")
                        {
                            maleCount++;
                        }
                        else if (gender == "Other")
                        {
                            otherCount++;
                        }
                        else
                        {
                            preferNotToSayCount++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load gender split: " + ex.Message);
            }
        }

        // Counts the profiles in each age group using a parallel loop
        private void LoadAgeGroups()
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    List<int> profileAges = databaseContext.Profiles
                        .Select(profile => profile.Age)
                        .ToList();

                    Array.Clear(ageGroupCounts, 0, ageGroupCounts.Length);

                    Parallel.ForEach(profileAges, age =>
                    {
                        int groupIndex;

                        if (age < 30)
                        {
                            groupIndex = 0;
                        }
                        else if (age < 40)
                        {
                            groupIndex = 1;
                        }
                        else if (age < 50)
                        {
                            groupIndex = 2;
                        }
                        else if (age < 60)
                        {
                            groupIndex = 3;
                        }
                        else
                        {
                            groupIndex = 4;
                        }
                        // Safely increases the count without blocking other threads
                        Interlocked.Increment(ref ageGroupCounts[groupIndex]);
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load age groups: " + ex.Message);
            }
        }

        // Draws a vertical bar chart showing the number of profiles in each age group
        private void PanelAgeChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            Color[] barColours =
            {
                Color.FromArgb(139, 30, 63),
                Color.FromArgb(168, 72, 102),
                Color.FromArgb(190, 112, 137),
                Color.FromArgb(210, 152, 171),
                Color.FromArgb(226, 190, 202)
            };

            Color[] numberColours =
            {
                Color.FromArgb(90, 60, 72)
            };

            int left = 30;
            int right = panelAgeChart.Width - 30;
            int top = labelAgeChartTitle.Bottom + GetTextHeight(graphics, 10F, FontStyle.Bold) + 12;
            int bottom = panelAgeChart.Height - GetTextHeight(graphics, 9F, FontStyle.Regular) - 14;

            int chartWidth = right - left;
            int chartHeight = bottom - top;

            if (chartWidth <= 0 || chartHeight <= 0)
            {
                return;
            }

            int biggestCount = 0;
            foreach (int count in ageGroupCounts)
            {
                if (count > biggestCount)
                {
                    biggestCount = count;
                }
            }

            if (biggestCount == 0)
            {
                biggestCount = 1;
            }

            int slotWidth = chartWidth / ageGroupCounts.Length;
            int barWidth = slotWidth * 2 / 3;

            using (Font numberFont = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (Font nameFont = new Font("Segoe UI", 9F))
            using (Pen axisPen = new Pen(Color.FromArgb(236, 220, 226), 2))
            using (Brush nameBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            {
                graphics.DrawLine(axisPen, left, bottom, right, bottom);

                for (int index = 0; index < ageGroupCounts.Length; index++)
                {
                    int barHeight = ageGroupCounts[index] * chartHeight / biggestCount;
                    int barX = left + index * slotWidth + (slotWidth - barWidth) / 2;
                    int barY = bottom - barHeight;

                    using (Brush barBrush = new SolidBrush(barColours[index % barColours.Length]))
                    {
                        graphics.FillRectangle(barBrush, barX, barY, barWidth, barHeight);
                    }

                    string countText = ageGroupCounts[index].ToString();
                    SizeF countSize = graphics.MeasureString(countText, numberFont);

                    using (Brush numberBrush = new SolidBrush(numberColours[index % numberColours.Length]))
                    {
                        graphics.DrawString(countText, numberFont, numberBrush,
                            barX + (barWidth - countSize.Width) / 2, barY - countSize.Height);
                    }

                    SizeF nameSize = graphics.MeasureString(ageGroupNames[index], nameFont);
                    graphics.DrawString(ageGroupNames[index], nameFont, nameBrush,
                        barX + (barWidth - nameSize.Width) / 2, bottom + 6);
                }
            }
        }

        // Calculates the text height based on the font size and style
        private static int GetTextHeight(Graphics graphics, float size, FontStyle style)
        {
            using (Font font = new Font("Segoe UI", size, style))
            {
                return (int)Math.Ceiling(graphics.MeasureString("Ag", font).Height);
            }
        }

        // Redraws the age chart when the panel is resized
        private void PanelAgeChart_Resize(object sender, EventArgs e)
        {
            panelAgeChart.Invalidate();
        }

        // Draws a donut chart showing the gender distribution with counts and percentages
        private void PanelGenderChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int[] counts = { femaleCount, maleCount, otherCount, preferNotToSayCount };
            string[] names = { "Female", "Male", "Other", "Prefer not to say" };

            Color[] colours =
            {
                Color.FromArgb(139, 30, 63),
                Color.FromArgb(196, 130, 153),
                Color.FromArgb(232, 200, 210),
                Color.FromArgb(196, 160, 120)
            };

            int total = femaleCount + maleCount + otherCount + preferNotToSayCount;

            using (Font legendFont = new Font("Segoe UI", 10F))
            using (Font totalFont = new Font("Segoe UI", 16F, FontStyle.Bold))
            using (Font smallFont = new Font("Segoe UI", 9F))
            using (Brush textBrush = new SolidBrush(Color.FromArgb(40, 30, 35)))
            using (Brush greyBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            {
                if (total == 0)
                {
                    graphics.DrawString("No users yet", legendFont, greyBrush, 20, labelGenderChartTitle.Bottom + 31);
                    return;
                }

                int donutY = labelGenderChartTitle.Bottom + 31;
                int diameter = Math.Min(panelGenderChart.Width / 2, panelGenderChart.Height - donutY - 20);
                if (diameter <= 0)
                {
                    return;
                }

                int donutX = 30;
                float startAngle = -90;

                for (int index = 0; index < counts.Length; index++)
                {
                    float sweepAngle = counts[index] * 360f / total;

                    using (Brush sliceBrush = new SolidBrush(colours[index]))
                    {
                        graphics.FillPie(sliceBrush, donutX, donutY, diameter, diameter, startAngle, sweepAngle);
                    }

                    startAngle += sweepAngle;
                }

                int holeSize = diameter * 55 / 100;
                int holeX = donutX + (diameter - holeSize) / 2;
                int holeY = donutY + (diameter - holeSize) / 2;
                graphics.FillEllipse(Brushes.White, holeX, holeY, holeSize, holeSize);
                string totalText = total.ToString();
                SizeF totalSize = graphics.MeasureString(totalText, totalFont);
                SizeF usersSize = graphics.MeasureString("users", smallFont);
                float centreX = donutX + diameter / 2f;
                float centreY = donutY + diameter / 2f;
                graphics.DrawString(totalText, totalFont, textBrush,
                    centreX - totalSize.Width / 2, centreY - totalSize.Height + 4);
                graphics.DrawString("users", smallFont, greyBrush,
                    centreX - usersSize.Width / 2, centreY + 2);

                int legendRowHeight = Math.Max(28, (int)graphics.MeasureString("Ag", legendFont).Height + 8);
                int legendX = donutX + diameter + 30;
                int legendY = donutY + diameter / 2 - counts.Length * legendRowHeight / 2;

                for (int index = 0; index < counts.Length; index++)
                {
                    int percent = (int)Math.Round(counts[index] * 100.0 / total);
                    int rowY = legendY + index * legendRowHeight;

                    using (Brush squareBrush = new SolidBrush(colours[index]))
                    {
                        graphics.FillRectangle(squareBrush, legendX, rowY + 4, 14, 14);
                    }

                    graphics.DrawString(names[index] + "  " + counts[index] + " (" + percent + "%)",
                        legendFont, textBrush, legendX + 22, rowY);
                }
            }
        }

        // Redraws the gender chart when the panel is resized
        private void PanelGenderChart_Resize(object sender, EventArgs e)
        {
            panelGenderChart.Invalidate();
        }

        // Draws a horizontal bar chart showing the top 5 locations
        private void PanelLocationChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            Color[] barColours =
            {
                Color.FromArgb(139, 30, 63),
                Color.FromArgb(168, 72, 102),
                Color.FromArgb(190, 112, 137),
                Color.FromArgb(210, 152, 171),
                Color.FromArgb(226, 190, 202)
            };

            Color[] numberColours =
            {
                Color.FromArgb(90, 60, 72)
            };

            using (Font nameFont = new Font("Segoe UI", 9.5F))
            using (Font numberFont = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (Brush nameBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            {
                if (locationNames.Count == 0)
                {
                    graphics.DrawString("No locations yet", nameFont, nameBrush, 20, labelLocationChartTitle.Bottom + 31);
                    return;
                }

                int left = 0;
                foreach (string locationName in locationNames)
                {
                    int nameWidth = (int)graphics.MeasureString(locationName, nameFont).Width;

                    if (nameWidth > left)
                    {
                        left = nameWidth;
                    }
                }
                left += 20;

                int right = panelLocationChart.Width - 50;
                int top = labelLocationChartTitle.Bottom + 31;
                int bottom = panelLocationChart.Height - 20;

                if (right <= left || bottom <= top)
                {
                    return;
                }

                int biggestCount = locationCounts[0];

                int rowHeight = (bottom - top) / locationNames.Count;
                int barHeight = rowHeight * 55 / 100;

                for (int index = 0; index < locationNames.Count; index++)
                {
                    int barY = top + index * rowHeight + (rowHeight - barHeight) / 2;
                    int barWidth = locationCounts[index] * (right - left) / biggestCount;

                    SizeF nameSize = graphics.MeasureString(locationNames[index], nameFont);
                    graphics.DrawString(locationNames[index], nameFont, nameBrush,
                        left - 10 - nameSize.Width, barY + (barHeight - nameSize.Height) / 2);

                    using (Brush barBrush = new SolidBrush(barColours[index % barColours.Length]))
                    {
                        graphics.FillRectangle(barBrush, left, barY, barWidth, barHeight);
                    }

                    string countText = locationCounts[index].ToString();
                    SizeF countSize = graphics.MeasureString(countText, numberFont);

                    using (Brush numberBrush = new SolidBrush(numberColours[index % numberColours.Length]))
                    {
                        graphics.DrawString(countText, numberFont, numberBrush,
                            left + barWidth + 6, barY + (barHeight - countSize.Height) / 2);
                    }
                }
            }
        }

        // Redraws the location chart when the panel is resized
        private void PanelLocationChart_Resize(object sender, EventArgs e)
        {
            panelLocationChart.Invalidate();
        }

        // Draws a vertical bar chart showing messaging activity over the last 7 days
        private void PanelMessagesChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            Color[] barColours =
            {
                Color.FromArgb(139, 30, 63)
            };

            Color[] numberColours =
            {
                Color.FromArgb(90, 60, 72)
            };

            int left = 30;
            int right = panelMessagesChart.Width - 30;
            int top = labelMessagesChartSubtitle.Bottom + GetTextHeight(graphics, 10F, FontStyle.Bold) + 4;
            int bottom = panelMessagesChart.Height - GetTextHeight(graphics, 9F, FontStyle.Regular) - 14;

            int chartWidth = right - left;
            int chartHeight = bottom - top;

            if (chartWidth <= 0 || chartHeight <= 0)
            {
                return;
            }

            int biggestCount = 0;
            foreach (int count in messageDayCounts)
            {
                if (count > biggestCount)
                {
                    biggestCount = count;
                }
            }

            using (Font numberFont = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (Font nameFont = new Font("Segoe UI", 9F))
            using (Pen axisPen = new Pen(Color.FromArgb(236, 220, 226), 2))
            using (Brush nameBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            {
                if (biggestCount == 0)
                {
                    graphics.DrawString("No messages in the last 7 days", nameFont, nameBrush, 20, labelMessagesChartSubtitle.Bottom + 12);
                    return;
                }

                graphics.DrawLine(axisPen, left, bottom, right, bottom);

                int slotWidth = chartWidth / messageDayCounts.Length;
                int barWidth = slotWidth * 2 / 3;

                for (int index = 0; index < messageDayCounts.Length; index++)
                {
                    int barHeight = messageDayCounts[index] * chartHeight / biggestCount;
                    int barX = left + index * slotWidth + (slotWidth - barWidth) / 2;
                    int barY = bottom - barHeight;

                    using (Brush barBrush = new SolidBrush(barColours[index % barColours.Length]))
                    {
                        graphics.FillRectangle(barBrush, barX, barY, barWidth, barHeight);
                    }

                    string countText = messageDayCounts[index].ToString();
                    SizeF countSize = graphics.MeasureString(countText, numberFont);

                    using (Brush numberBrush = new SolidBrush(numberColours[index % numberColours.Length]))
                    {
                        graphics.DrawString(countText, numberFont, numberBrush,
                            barX + (barWidth - countSize.Width) / 2, barY - countSize.Height);
                    }

                    string dayName = DateTime.Today.AddDays(index - 6).ToString("ddd");
                    SizeF dayNameSize = graphics.MeasureString(dayName, nameFont);
                    graphics.DrawString(dayName, nameFont, nameBrush,
                        barX + (barWidth - dayNameSize.Width) / 2, bottom + 6);
                }
            }
        }

        // Redraws the messages chart when the panel is resized
        private void PanelMessagesChart_Resize(object sender, EventArgs e)
        {
            panelMessagesChart.Invalidate();
        }

        // Draws the admin avatar letter centred in its circle
        private void LabelAvatarLetter_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath letterPath = new GraphicsPath())
            {
                float letterSize = e.Graphics.DpiY * labelAvatarLetter.Font.SizeInPoints / 72;
                letterPath.AddString("A", labelAvatarLetter.Font.FontFamily, (int)FontStyle.Bold,
                                     letterSize, new Point(0, 0), StringFormat.GenericDefault);

                RectangleF letterBounds = letterPath.GetBounds();
                float moveX = (labelAvatarLetter.Width - letterBounds.Width) / 2 - letterBounds.X;
                float moveY = (labelAvatarLetter.Height - letterBounds.Height) / 2 - letterBounds.Y;

                using (Matrix moveMatrix = new Matrix())
                {
                    moveMatrix.Translate(moveX, moveY);
                    letterPath.Transform(moveMatrix);
                }

                using (SolidBrush letterBrush = new SolidBrush(labelAvatarLetter.ForeColor))
                {
                    e.Graphics.FillPath(letterBrush, letterPath);
                }
            }
        }

        // Logs out the admin and goes back to the login form
        private void ButtonLogout_Click(object sender, EventArgs e)
        {
            isLoggingOut = true;
            loginForm.ClearLoginFields();
            loginForm.Show();
            this.Close();
        }

        // Adjusts the height of the charts based on the available space on the form
        private void AdminDashboardForm_Resize(object sender, EventArgs e)
        {
            int usedHeight = panelPageHeader.Height
                           + tableLayoutPanelStatistics.Height
                           + labelAnalytics.Height
                           + panelMain.Padding.Vertical;

            int spaceLeft = panelMain.ClientSize.Height - usedHeight;

            int minimumChartsHeight = (int)Math.Round(520 * DeviceDpi / 96f);
            tableLayoutPanelCharts.Height = Math.Max(minimumChartsHeight, spaceLeft);
        }

        // Opens the user management form and hides the other forms
        private void ButtonManageUsers_Click(object sender, EventArgs e)
        {
            if (manageUsersForm == null || manageUsersForm.IsDisposed)
            {
                manageUsersForm = new ManageUsersForm();
                manageUsersForm.TopLevel = false;
                manageUsersForm.FormBorderStyle = FormBorderStyle.None;
                manageUsersForm.Dock = DockStyle.Fill;
                manageUsersForm.UsersChanged += (changedSender, changedEvent) => UpdateReportsCount();
                Controls.Add(manageUsersForm);
            }
            else
            {
                manageUsersForm.RefreshUsers();
            }

            HideActivityLog();
            HideReports();
            HideSettings();
            HideAssistant();
            HideInsights();
            panelMain.Visible = false;
            manageUsersForm.Show();
            manageUsersForm.BringToFront();

            HighlightSidebarButton(buttonUserManagement);
        }

        // Opens the activity log form and hides the other forms
        private void ButtonActivityLog_Click(object sender, EventArgs e)
        {
            if (activityLogForm == null || activityLogForm.IsDisposed)
            {
                activityLogForm = new ActivityLogForm();
                activityLogForm.TopLevel = false;
                activityLogForm.FormBorderStyle = FormBorderStyle.None;
                activityLogForm.Dock = DockStyle.Fill;
                Controls.Add(activityLogForm);
            }
            else
            {
                activityLogForm.RefreshLog();
            }

            if (manageUsersForm != null && !manageUsersForm.IsDisposed)
            {
                manageUsersForm.Hide();
            }

            HideSettings();
            HideReports();
            HideAssistant();
            HideInsights();
            panelMain.Visible = false;
            activityLogForm.Show();
            activityLogForm.BringToFront();

            HighlightSidebarButton(buttonActivityLog);
        }

        // Hides the activity log form if it is open
        private void HideActivityLog()
        {
            if (activityLogForm != null && !activityLogForm.IsDisposed)
            {
                activityLogForm.Hide();
            }
        }

        // Refreshes the statistics and returns to the dashboard
        private void ButtonDashboard_Click(object sender, EventArgs e)
        {
            LoadStatisticCards();

            if (manageUsersForm != null && !manageUsersForm.IsDisposed)
            {
                labelTreeHeight.Text = manageUsersForm.TreeHeight.ToString();
                manageUsersForm.Hide();
            }

            HideActivityLog();
            HideReports();
            HideSettings();
            HideAssistant();
            HideInsights();
            panelMain.Visible = true;
            HighlightSidebarButton(buttonDashboard);
        }

        // Opens the reports form and hides the other forms
        private void ButtonReports_Click(object? sender, EventArgs e)
        {
            if (reportsForm == null || reportsForm.IsDisposed)
            {
                reportsForm = new ReportsForm();
                reportsForm.TopLevel = false;
                reportsForm.FormBorderStyle = FormBorderStyle.None;
                reportsForm.Dock = DockStyle.Fill;
                reportsForm.ReportsChanged += (changedSender, changedEvent) => UpdateReportsCount();
                Controls.Add(reportsForm);
            }
            else
            {
                reportsForm.RefreshReports();
            }

            if (manageUsersForm != null && !manageUsersForm.IsDisposed)
            {
                manageUsersForm.Hide();
            }

            HideActivityLog();
            HideSettings();
            HideAssistant();
            HideInsights();
            panelMain.Visible = false;
            reportsForm.Show();
            reportsForm.BringToFront();

            HighlightSidebarButton(buttonReports);
        }

        // Hides the reports form if it is open
        private void HideReports()
        {
            if (reportsForm != null && !reportsForm.IsDisposed)
            {
                reportsForm.Hide();
            }
        }

        // Opens the admin settings form and hides the other forms
        private void ButtonSettings_Click(object sender, EventArgs e)
        {
            if (adminSettingsForm == null || adminSettingsForm.IsDisposed)
            {
                adminSettingsForm = new AdminSettingsForm(adminUserID);
                adminSettingsForm.TopLevel = false;
                adminSettingsForm.FormBorderStyle = FormBorderStyle.None;
                adminSettingsForm.Dock = DockStyle.Fill;
                Controls.Add(adminSettingsForm);
            }

            if (manageUsersForm != null && !manageUsersForm.IsDisposed)
            {
                manageUsersForm.Hide();
            }

            HideActivityLog();
            HideReports();
            HideAssistant();
            HideInsights();
            panelMain.Visible = false;
            adminSettingsForm.Show();
            adminSettingsForm.BringToFront();

            HighlightSidebarButton(buttonSettings);
        }

        // Hides the admin settings form if it is open
        private void HideSettings()
        {
            if (adminSettingsForm != null && !adminSettingsForm.IsDisposed)
            {
                adminSettingsForm.Hide();
            }
        }

        // Opens the admin assistant form and hides the other forms
        private void ButtonAssistant_Click(object sender, EventArgs e)
        {
            if (adminAssistantForm == null || adminAssistantForm.IsDisposed)
            {
                adminAssistantForm = new AdminAssistantForm(adminUserID);
                adminAssistantForm.TopLevel = false;
                adminAssistantForm.FormBorderStyle = FormBorderStyle.None;
                adminAssistantForm.Dock = DockStyle.Fill;
                Controls.Add(adminAssistantForm);
            }

            if (manageUsersForm != null && !manageUsersForm.IsDisposed)
            {
                manageUsersForm.Hide();
            }

            HideActivityLog();
            HideReports();
            HideSettings();
            HideInsights();
            panelMain.Visible = false;
            adminAssistantForm.Show();
            adminAssistantForm.BringToFront();

            HighlightSidebarButton(buttonAssistant);
        }

        // Hides the admin assistant form if it is open
        private void HideAssistant()
        {
            if (adminAssistantForm != null && !adminAssistantForm.IsDisposed)
            {
                adminAssistantForm.Hide();
            }
        }

        // Opens the admin insights form and hides the other forms
        private void ButtonInsights_Click(object sender, EventArgs e)
        {
            if (adminInsightsForm == null || adminInsightsForm.IsDisposed)
            {
                adminInsightsForm = new AdminInsightsForm();
                adminInsightsForm.TopLevel = false;
                adminInsightsForm.FormBorderStyle = FormBorderStyle.None;
                adminInsightsForm.Dock = DockStyle.Fill;
                Controls.Add(adminInsightsForm);
            }

            if (manageUsersForm != null && !manageUsersForm.IsDisposed)
            {
                manageUsersForm.Hide();
            }

            HideActivityLog();
            HideReports();
            HideSettings();
            HideAssistant();
            panelMain.Visible = false;
            adminInsightsForm.Show();
            adminInsightsForm.BringToFront();

            HighlightSidebarButton(buttonInsights);
        }

        // Hides the admin insights form if it is open
        private void HideInsights()
        {
            if (adminInsightsForm != null && !adminInsightsForm.IsDisposed)
            {
                adminInsightsForm.Hide();
            }
        }

        // Highlights the selected sidebar button and restores the colour of the other buttons
        private void HighlightSidebarButton(RoundedButton selectedButton)
        {
            Color normalColour = Color.FromArgb(139, 30, 63);
            Color selectedColour = Color.FromArgb(163, 66, 96);

            buttonDashboard.BackColor = normalColour;
            buttonUserManagement.BackColor = normalColour;
            buttonActivityLog.BackColor = normalColour;
            buttonReports.BackColor = normalColour;
            buttonInsights.BackColor = normalColour;
            buttonAssistant.BackColor = normalColour;
            buttonSettings.BackColor = normalColour;

            selectedButton.BackColor = selectedColour;
            UpdateReportsCount();
        }
    }
}