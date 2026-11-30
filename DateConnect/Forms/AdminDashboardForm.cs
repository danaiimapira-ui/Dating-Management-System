using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using DateConnect.DataStructures;
using System.Drawing.Drawing2D;

namespace DateConnect
{
    public partial class AdminDashboardForm : Form
    {
        private int[] ageGroupCounts = new int[5];
        private string[] ageGroupNames = { "18-29", "30-39", "40-49", "50-59", "60+" };
        private int femaleCount = 0;
        private int maleCount = 0;
        private int otherCount = 0;
        private int preferNotToSayCount = 0;

        private List<string> locationNames = new List<string>();
        private List<int> locationCounts = new List<int>();

        private LoginForm loginForm;
        private ManageUsersForm? manageUsersForm;
        private ActivityLogForm? activityLogForm;

        public AdminDashboardForm(LoginForm loginForm)
        {
            InitializeComponent();
            this.loginForm = loginForm;
            LoadAgeGroups();
            LoadGenderSplit();
            LoadTopLocations();
            LoadMessagesPerDay();
            LoadStatisticCards();
        }

        private void LoadStatisticCards()
        {
            try
            {
                DatabaseManager db = new DatabaseManager();
                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string usersQuery = "SELECT COUNT(*) FROM UserAccounts WHERE Role = 'User'";

                    using (SqlCommand command = new SqlCommand(usersQuery, connection))
                    {
                        int totalUsers = Convert.ToInt32(command.ExecuteScalar());
                        labelTotalUsers.Text = totalUsers.ToString();
                    }

                    string matchesQuery = @"IF OBJECT_ID('dbo.Matches', 'U') IS NOT NULL
                                                SELECT COUNT(*) FROM Matches
                                            ELSE
                                                SELECT 0";

                    using (SqlCommand command = new SqlCommand(matchesQuery, connection))
                    {
                        int totalMatches = Convert.ToInt32(command.ExecuteScalar());
                        labelTotalMatches.Text = totalMatches.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load statistics: " + ex.Message);
            }

            labelTreeHeight.Text = "–";
            labelLastSearch.Text = "–";
        }

        private int[] messageDayCounts = new int[7];

        private void LoadMessagesPerDay()
        {
            try
            {
                DatabaseManager db = new DatabaseManager();
                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT CAST(SentAt AS DATE), COUNT(*)
                                     FROM Messages
                                     WHERE SentAt >= DATEADD(DAY, -6, CAST(GETDATE() AS DATE))
                                     GROUP BY CAST(SentAt AS DATE)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime day = reader.GetDateTime(0);
                            int count = reader.GetInt32(1);

                            int daysAgo = (DateTime.Today - day.Date).Days;

                            if (daysAgo >= 0 && daysAgo <= 6)
                            {
                                messageDayCounts[6 - daysAgo] = count;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load messages per day: " + ex.Message);
            }
        }

        private void LoadTopLocations()
        {
            try
            {
                DatabaseManager db = new DatabaseManager();
                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT TOP 5 Location, COUNT(*) AS Total
                                     FROM Profiles
                                     WHERE Location IS NOT NULL AND Location <> ''
                                     GROUP BY Location
                                     ORDER BY Total DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            locationNames.Add(reader.GetString(0));
                            locationCounts.Add(reader.GetInt32(1));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load locations: " + ex.Message);
            }
        }
        private void LoadGenderSplit()
        {
            try
            {
                DatabaseManager db = new DatabaseManager();
                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT Gender, COUNT(*) FROM Profiles GROUP BY Gender";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string gender = reader.IsDBNull(0) ? "" : reader.GetString(0);
                            int count = reader.GetInt32(1);

                            if (gender == "Female")
                            {
                                femaleCount += count;
                            }
                            else if (gender == "Male")
                            {
                                maleCount += count;
                            }
                            else if (gender == "Other")
                            {
                                otherCount += count;
                            }
                            else
                            {
                                preferNotToSayCount += count;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load gender split: " + ex.Message);
            }
        }

        private void LoadAgeGroups()
        {
            try
            {
                DatabaseManager db = new DatabaseManager();
                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT Age FROM Profiles";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int age = reader.GetInt32(0);

                            if (age < 30)
                            {
                                ageGroupCounts[0]++;
                            }
                            else if (age < 40)
                            {
                                ageGroupCounts[1]++;
                            }
                            else if (age < 50)
                            {
                                ageGroupCounts[2]++;
                            }
                            else if (age < 60)
                            {
                                ageGroupCounts[3]++;
                            }
                            else
                            {
                                ageGroupCounts[4]++;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load age groups: " + ex.Message);
            }
        }

        private void panelAgeChart_Paint(object sender, PaintEventArgs e)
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
            int top = 60;
            int bottom = panelAgeChart.Height - 35;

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

        private void panelAgeChart_Resize(object sender, EventArgs e)
        {
            panelAgeChart.Invalidate();
        }

        private void panelGenderChart_Paint(object sender, PaintEventArgs e)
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
                    graphics.DrawString("No users yet", legendFont, greyBrush, 20, 60);
                    return;
                }

                int diameter = Math.Min(panelGenderChart.Width / 2, panelGenderChart.Height - 80);
                if (diameter <= 0)
                {
                    return;
                }

                int donutX = 30;
                int donutY = 60;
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

                int legendX = donutX + diameter + 30;
                int legendY = donutY + diameter / 2 - counts.Length * 14;

                for (int index = 0; index < counts.Length; index++)
                {
                    int percent = (int)Math.Round(counts[index] * 100.0 / total);
                    int rowY = legendY + index * 28;

                    using (Brush squareBrush = new SolidBrush(colours[index]))
                    {
                        graphics.FillRectangle(squareBrush, legendX, rowY + 4, 14, 14);
                    }

                    graphics.DrawString(names[index] + "  " + counts[index] + " (" + percent + "%)",
                        legendFont, textBrush, legendX + 22, rowY);
                }
            }
        }

        private void panelGenderChart_Resize(object sender, EventArgs e)
        {
            panelGenderChart.Invalidate();
        }

        private void panelLocationChart_Paint(object sender, PaintEventArgs e)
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
                    graphics.DrawString("No locations yet", nameFont, nameBrush, 20, 60);
                    return;
                }

                int left = 130;
                int right = panelLocationChart.Width - 50;
                int top = 60;
                int bottom = panelLocationChart.Height - 25;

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

        private void panelLocationChart_Resize(object sender, EventArgs e)
        {
            panelLocationChart.Invalidate();
        }

        private void panelMessagesChart_Paint(object sender, PaintEventArgs e)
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
            int top = 60;
            int bottom = panelMessagesChart.Height - 35;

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
                    graphics.DrawString("No messages in the last 7 days", nameFont, nameBrush, 20, 60);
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

        private void panelMessagesChart_Resize(object sender, EventArgs e)
        {
            panelMessagesChart.Invalidate();
        }

        private void labelAvatarLetter_Paint(object? sender, PaintEventArgs e)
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
        private void buttonLogout_Click(object sender, EventArgs e)
        {
            loginForm.ClearLoginFields();
            loginForm.Show();
            this.Close();
        }

        private void AdminDashboardForm_Resize(object sender, EventArgs e)
        {
            int usedHeight = panelPageHeader.Height
                           + tableLayoutPanelStatistics.Height
                           + labelAnalytics.Height
                           + panelMain.Padding.Vertical;

            int spaceLeft = panelMain.ClientSize.Height - usedHeight;

            tableLayoutPanelCharts.Height = Math.Max(520, spaceLeft);
        }

        private void buttonManageUsers_Click(object sender, EventArgs e)
        {
            if (manageUsersForm == null || manageUsersForm.IsDisposed)
            {
                manageUsersForm = new ManageUsersForm();
                manageUsersForm.TopLevel = false;
                manageUsersForm.FormBorderStyle = FormBorderStyle.None;
                manageUsersForm.Dock = DockStyle.Fill;
                Controls.Add(manageUsersForm);
            }

            HideActivityLog();
            panelMain.Visible = false;
            manageUsersForm.Show();
            manageUsersForm.BringToFront();

            HighlightSidebarButton(buttonUserManagement);
        }

        private void buttonActivityLog_Click(object sender, EventArgs e)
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

            panelMain.Visible = false;
            activityLogForm.Show();
            activityLogForm.BringToFront();

            HighlightSidebarButton(buttonActivityLog);
        }

        private void HideActivityLog()
        {
            if (activityLogForm != null && !activityLogForm.IsDisposed)
            {
                activityLogForm.Hide();
            }
        }

        private void buttonDashboard_Click(object sender, EventArgs e)
        {
            LoadStatisticCards();

            if (manageUsersForm != null && !manageUsersForm.IsDisposed)
            {
                labelTreeHeight.Text = manageUsersForm.TreeHeight.ToString();

                if (manageUsersForm.LastSearchTime != "–")
                {
                    labelLastSearch.Text = manageUsersForm.LastSearchTime;
                }

                manageUsersForm.Hide();
            }

            HideActivityLog();
            panelMain.Visible = true;
            HighlightSidebarButton(buttonDashboard);
        }

        private void HighlightSidebarButton(RoundedButton selectedButton)
        {
            Color normalColour = Color.FromArgb(139, 30, 63);
            Color selectedColour = Color.FromArgb(163, 66, 96);

            buttonDashboard.BackColor = normalColour;
            buttonUserManagement.BackColor = normalColour;
            buttonActivityLog.BackColor = normalColour;

            selectedButton.BackColor = selectedColour;
        }
    }
}