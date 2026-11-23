using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using DateConnect.Database;

namespace DateConnect
{
    public partial class UserDetailsForm : Form
    {
        private int userID = 0;
        private int[] messageDayCounts = new int[7];

        public UserDetailsForm(int profileID)
        {
            InitializeComponent();
            LoadProfile(profileID);
            LoadPhotos();
            LoadMessagesPerDay();
        }

        private void LoadProfile(int profileID)
        {
            try
            {
                DatabaseManager db = new DatabaseManager();
                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT Profiles.UserID, Profiles.Name, Profiles.Age, Profiles.Gender,
                                            Profiles.Location, Profiles.Interests, Profiles.Bio,
                                            Profiles.MinPreferredAge, Profiles.MaxPreferredAge, Profiles.ProfilePicture,
                                            UserAccounts.Username, UserAccounts.Email, UserAccounts.RegisteredAt
                                     FROM Profiles
                                     JOIN UserAccounts ON Profiles.UserID = UserAccounts.UserID
                                     WHERE Profiles.ProfileID = @ProfileID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProfileID", profileID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("This user could not be found.");
                                return;
                            }

                            userID = (int)reader["UserID"];
                            string name = reader["Name"].ToString() ?? "";
                            string username = reader["Username"].ToString() ?? "";

                            labelUserTitle.Text = name + "'s profile";
                            labelNameAge.Text = name + ", " + reader["Age"];
                            labelUsernameID.Text = "@" + username + " · ID " + profileID;

                            DateTime registeredAt = (DateTime)reader["RegisteredAt"];

                            AddDetail("Email", reader["Email"].ToString() ?? "");
                            AddDetail("Gender", reader["Gender"].ToString() ?? "");
                            AddDetail("Location", reader["Location"].ToString() ?? "");
                            AddDetail("Joined", registeredAt.ToString("dd MMM yyyy"));
                            AddDetail("Looking for ages", reader["MinPreferredAge"] + " to " + reader["MaxPreferredAge"]);

                            string interests = reader["Interests"].ToString() ?? "";
                            if (interests == "")
                            {
                                interests = "No interests added yet.";
                            }
                            labelInterests.Text = interests;

                            string bio = reader["Bio"].ToString() ?? "";
                            if (bio == "")
                            {
                                bio = "No bio added yet.";
                            }
                            labelBio.Text = bio;

                            if (reader["ProfilePicture"] != DBNull.Value)
                            {
                                byte[] pictureBytes = (byte[])reader["ProfilePicture"];

                                using (MemoryStream stream = new MemoryStream(pictureBytes))
                                using (Image savedImage = Image.FromStream(stream))
                                {
                                    pictureBoxProfilePicture.Image = new Bitmap(savedImage);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load user details: " + ex.Message);
            }
        }

        private void AddDetail(string title, string value)
        {
            Label titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            titleLabel.AutoSize = true;
            titleLabel.Margin = new Padding(0, 20, 0, 0);

            Label valueLabel = new Label();
            valueLabel.Text = value;
            valueLabel.Font = new Font("Segoe UI Semibold", 10.2F);
            valueLabel.ForeColor = Color.FromArgb(80, 80, 80);
            valueLabel.AutoSize = true;
            valueLabel.Margin = new Padding(0, 5, 0, 0);

            flowLayoutPanelDetails.Controls.Add(titleLabel);
            flowLayoutPanelDetails.Controls.Add(valueLabel);
        }

        private void LoadPhotos()
        {
            flowLayoutPanelPhotos.Controls.Clear();
            int photoCount = 0;

            try
            {
                DatabaseManager db = new DatabaseManager();
                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT Photo FROM ProfilePhotos
                                     WHERE UserID = @UserID
                                     ORDER BY UploadedAt DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                byte[] photoBytes = (byte[])reader["Photo"];

                                PictureBox photoBox = new PictureBox();
                                photoBox.Size = new Size(90, 90);
                                photoBox.Margin = new Padding(4);
                                photoBox.SizeMode = PictureBoxSizeMode.Zoom;
                                photoBox.BackColor = Color.FromArgb(251, 234, 240);

                                using (MemoryStream stream = new MemoryStream(photoBytes))
                                using (Image savedImage = Image.FromStream(stream))
                                {
                                    photoBox.Image = new Bitmap(savedImage);
                                }

                                flowLayoutPanelPhotos.Controls.Add(photoBox);
                                photoCount++;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load photos: " + ex.Message);
            }

            if (photoCount == 0)
            {
                Label noPhotosLabel = new Label();
                noPhotosLabel.Text = "No photos yet.";
                noPhotosLabel.AutoSize = true;
                noPhotosLabel.ForeColor = Color.DimGray;
                flowLayoutPanelPhotos.Controls.Add(noPhotosLabel);
            }
        }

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
                                     WHERE SenderID = @UserID
                                       AND SentAt >= DATEADD(DAY, -6, CAST(GETDATE() AS DATE))
                                     GROUP BY CAST(SentAt AS DATE)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userID);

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
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load messages: " + ex.Message);
            }
        }

        private void panelActivityChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            int left = 20;
            int right = panelActivityChart.Width - 20;
            int top = 55;
            int bottom = panelActivityChart.Height - 30;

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

            using (Font numberFont = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (Font nameFont = new Font("Segoe UI", 9F))
            using (Pen axisPen = new Pen(Color.FromArgb(234, 219, 198), 2))
            using (Brush barBrush = new SolidBrush(Color.FromArgb(255, 133, 166)))
            using (Brush numberBrush = new SolidBrush(Color.FromArgb(196, 47, 102)))
            using (Brush nameBrush = new SolidBrush(Color.FromArgb(122, 106, 94)))
            {
                if (biggestCount == 0)
                {
                    graphics.DrawString("No messages sent in the last 7 days", nameFont, nameBrush, 10, 45);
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

                    graphics.FillRectangle(barBrush, barX, barY, barWidth, barHeight);

                    string countText = messageDayCounts[index].ToString();
                    SizeF countSize = graphics.MeasureString(countText, numberFont);
                    graphics.DrawString(countText, numberFont, numberBrush,
                        barX + (barWidth - countSize.Width) / 2, barY - countSize.Height);

                    string dayName = DateTime.Today.AddDays(index - 6).ToString("ddd");
                    SizeF dayNameSize = graphics.MeasureString(dayName, nameFont);
                    graphics.DrawString(dayName, nameFont, nameBrush,
                        barX + (barWidth - dayNameSize.Width) / 2, bottom + 6);
                }
            }
        }

        private void panelActivityChart_Resize(object sender, EventArgs e)
        {
            panelActivityChart.Invalidate();
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}