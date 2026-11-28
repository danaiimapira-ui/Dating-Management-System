using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DateConnect.DataStructures;
using System.Drawing.Drawing2D;
using System.Linq;
using DateConnect.Data;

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

        public AdminDashboardForm(LoginForm loginForm)
        {
            InitializeComponent();
            this.loginForm = loginForm;
            // this.Size = new Size(1135, 758); //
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
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    int totalUsers = databaseContext.UserAccounts
                        .Count(user => user.Role == "User");

                    labelTotalUsers.Text = totalUsers.ToString();

                    int totalMatches = databaseContext.Matches.Count();

                    labelTotalMatches.Text = totalMatches.ToString();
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
                        locationNames.Add(location.Location);
                        locationCounts.Add(location.Total);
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

                    foreach (int age in profileAges)
                    {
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
                Color.FromArgb(60, 208, 170),
                Color.FromArgb(255, 133, 166),
                Color.FromArgb(255, 190, 152)
            };

            Color[] numberColours =
            {
                Color.FromArgb(31, 138, 112),
                Color.FromArgb(196, 47, 102),
                Color.FromArgb(200, 100, 46)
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
            using (Pen axisPen = new Pen(Color.FromArgb(234, 219, 198), 2))
            using (Brush nameBrush = new SolidBrush(Color.FromArgb(122, 106, 94)))
            {
                graphics.DrawLine(axisPen, left, bottom, right, bottom);

                for (int index = 0; index < ageGroupCounts.Length; index++)
                {
                    int barHeight = ageGroupCounts[index] * chartHeight / biggestCount;
                    int barX = left + index * slotWidth + (slotWidth - barWidth) / 2;
                    int barY = bottom - barHeight;

                    using (Brush barBrush = new SolidBrush(barColours[index % 3]))
                    {
                        graphics.FillRectangle(barBrush, barX, barY, barWidth, barHeight);
                    }

                    string countText = ageGroupCounts[index].ToString();
                    SizeF countSize = graphics.MeasureString(countText, numberFont);

                    using (Brush numberBrush = new SolidBrush(numberColours[index % 3]))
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
                Color.FromArgb(224, 64, 122),
                Color.FromArgb(60, 208, 170),
                Color.FromArgb(255, 190, 152),
                Color.FromArgb(240, 214, 140)
            };

            int total = femaleCount + maleCount + otherCount + preferNotToSayCount;

            using (Font legendFont = new Font("Segoe UI", 10F))
            using (Font totalFont = new Font("Segoe UI", 16F, FontStyle.Bold))
            using (Font smallFont = new Font("Segoe UI", 9F))
            using (Brush textBrush = new SolidBrush(Color.FromArgb(47, 42, 40)))
            using (Brush greyBrush = new SolidBrush(Color.FromArgb(122, 106, 94)))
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

        // Draw the top 5 locations as horizontal bars
        private void panelLocationChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            // Bar colours repeat mint, pink, peach
            Color[] barColours =
            {
                Color.FromArgb(60, 208, 170),
                Color.FromArgb(255, 133, 166),
                Color.FromArgb(255, 190, 152)
            };

            // Darker shade of each colour for the number
            Color[] numberColours =
            {
                Color.FromArgb(31, 138, 112),
                Color.FromArgb(196, 47, 102),
                Color.FromArgb(200, 100, 46)
            };

            using (Font nameFont = new Font("Segoe UI", 9.5F))
            using (Font numberFont = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (Brush nameBrush = new SolidBrush(Color.FromArgb(122, 106, 94)))
            {
                // Nothing to draw yet
                if (locationNames.Count == 0)
                {
                    graphics.DrawString("No locations yet", nameFont, nameBrush, 20, 60);
                    return;
                }

                // Area for the bars: names on the left, numbers on the right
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

                    // The bar
                    using (Brush barBrush = new SolidBrush(barColours[index % 3]))
                    {
                        graphics.FillRectangle(barBrush, left, barY, barWidth, barHeight);
                    }

                    string countText = locationCounts[index].ToString();
                    SizeF countSize = graphics.MeasureString(countText, numberFont);

                    using (Brush numberBrush = new SolidBrush(numberColours[index % 3]))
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
                Color.FromArgb(60, 208, 170),
                Color.FromArgb(255, 133, 166),
                Color.FromArgb(255, 190, 152)
            };

            Color[] numberColours =
            {
                Color.FromArgb(31, 138, 112),
                Color.FromArgb(196, 47, 102),
                Color.FromArgb(200, 100, 46)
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
            using (Pen axisPen = new Pen(Color.FromArgb(234, 219, 198), 2))
            using (Brush nameBrush = new SolidBrush(Color.FromArgb(122, 106, 94)))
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

                    using (Brush barBrush = new SolidBrush(barColours[index % 3]))
                    {
                        graphics.FillRectangle(barBrush, barX, barY, barWidth, barHeight);
                    }

                    string countText = messageDayCounts[index].ToString();
                    SizeF countSize = graphics.MeasureString(countText, numberFont);

                    using (Brush numberBrush = new SolidBrush(numberColours[index % 3]))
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

        private void buttonLogout_Click(object sender, EventArgs e)
        {
            loginForm.ClearLoginFields();
            loginForm.Show();
            this.Close();
        }

        private void AdminDashboardForm_Resize(object sender, EventArgs e)
        {
            int usedHeight = panelAdminDashboardWaves.Height
                           + tableLayoutPanelStatistics.Height
                           + panelBottomWaves.Height;

            int spaceLeft = this.ClientSize.Height - usedHeight;

            tableLayoutPanelCharts.Height = Math.Max(620, spaceLeft);
        }

        private void buttonManageUsers_Click(object sender, EventArgs e)
        {
            ManageUsersForm manageUsersForm = new ManageUsersForm();
            manageUsersForm.ShowDialog(this);

            LoadStatisticCards();

            labelTreeHeight.Text = manageUsersForm.TreeHeight.ToString();

            if (manageUsersForm.LastSearchTime != "–")
            {
                labelLastSearch.Text = manageUsersForm.LastSearchTime;
            }
        }
    }
}
