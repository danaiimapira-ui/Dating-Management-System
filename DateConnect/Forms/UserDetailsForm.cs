using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace DateConnect
{
    public partial class UserDetailsForm : Form
    {
        private int userID = 0;
        private int[] messageDayCounts = new int[7];
        private List<Image> allPhotos = new List<Image>();
        private const int PhotosToShow = 3;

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
                            labelNameAge.Text = name;
                            labelUsernameID.Text = "@" + username + " · ID " + profileID;

                            DateTime registeredAt = (DateTime)reader["RegisteredAt"];

                            AddDetail("\uE823", "Age", reader["Age"].ToString() ?? "");
                            AddDetail("\uE715", "Email", reader["Email"].ToString() ?? "");
                            AddDetail("\uE779", "Gender", reader["Gender"].ToString() ?? "");
                            AddDetail("\uE707", "Location", reader["Location"].ToString() ?? "");
                            AddDetail("\uE787", "Joined", registeredAt.ToString("dd MMM yyyy"));
                            AddDetail("\uE716", "Looking for ages", reader["MinPreferredAge"] + " to " + reader["MaxPreferredAge"]);

                            string interests = reader["Interests"].ToString() ?? "";
                            ShowInterests(interests);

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
                                    roundedPanelProfilePicture.BackgroundImage = new Bitmap(savedImage);
                                    labelDefaultPicture.Visible = false;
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

        private void AddDetail(string icon, string title, string value)
        {
            Panel rowPanel = new Panel();
            rowPanel.Size = new Size(flowLayoutPanelDetails.ClientSize.Width, 42);
            rowPanel.Margin = new Padding(0);
            rowPanel.BackColor = Color.White;

            Label iconLabel = new Label();
            iconLabel.Text = icon;
            iconLabel.Font = new Font("Segoe MDL2 Assets", 12F);
            iconLabel.ForeColor = Color.FromArgb(139, 30, 63);
            iconLabel.Location = new Point(2, 10);
            iconLabel.Size = new Size(26, 22);

            Label titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.Font = new Font("Segoe UI", 9.6F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(40, 30, 35);
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(34, 11);

            Label valueLabel = new Label();
            valueLabel.Text = value;
            valueLabel.Font = new Font("Segoe UI", 9.6F);
            valueLabel.ForeColor = Color.FromArgb(70, 55, 62);
            valueLabel.AutoEllipsis = true;
            valueLabel.Location = new Point(176, 11);
            valueLabel.Size = new Size(Math.Max(40, rowPanel.Width - 176), 22);
            valueLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            Panel linePanel = new Panel();
            linePanel.Height = 1;
            linePanel.Dock = DockStyle.Bottom;
            linePanel.BackColor = Color.FromArgb(240, 225, 230);

            rowPanel.Controls.Add(iconLabel);
            rowPanel.Controls.Add(titleLabel);
            rowPanel.Controls.Add(valueLabel);
            rowPanel.Controls.Add(linePanel);

            flowLayoutPanelDetails.Controls.Add(rowPanel);
        }

        private void flowLayoutPanelDetails_Resize(object? sender, EventArgs e)
        {
            foreach (Control rowPanel in flowLayoutPanelDetails.Controls)
            {
                rowPanel.Width = flowLayoutPanelDetails.ClientSize.Width;
            }
        }

        private void ShowInterests(string interests)
        {
            flowLayoutPanelInterests.Controls.Clear();

            foreach (string interest in interests.Split(','))
            {
                string trimmed = interest.Trim();

                if (trimmed != "")
                {
                    RoundedLabel chip = new RoundedLabel();
                    chip.Text = trimmed;
                    chip.AutoSize = true;
                    chip.CornerRadius = 14;
                    chip.Padding = new Padding(14, 6, 14, 6);
                    chip.Margin = new Padding(0, 0, 8, 8);
                    chip.Font = new Font("Segoe UI", 9.6F);
                    chip.BackColor = Color.FromArgb(250, 228, 234);
                    chip.ForeColor = Color.FromArgb(139, 30, 63);
                    flowLayoutPanelInterests.Controls.Add(chip);
                }
            }

            if (flowLayoutPanelInterests.Controls.Count == 0)
            {
                Label noInterestsLabel = new Label();
                noInterestsLabel.Text = "No interests added yet.";
                noInterestsLabel.AutoSize = true;
                noInterestsLabel.Font = new Font("Segoe UI", 9.6F);
                noInterestsLabel.ForeColor = Color.FromArgb(130, 100, 112);
                flowLayoutPanelInterests.Controls.Add(noInterestsLabel);
            }
        }

        private void LoadPhotos()
        {
            flowLayoutPanelPhotos.Controls.Clear();
            allPhotos.Clear();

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

                                using (MemoryStream stream = new MemoryStream(photoBytes))
                                using (Image savedImage = Image.FromStream(stream))
                                {
                                    allPhotos.Add(new Bitmap(savedImage));
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load photos: " + ex.Message);
            }

            if (allPhotos.Count == 0)
            {
                Label noPhotosLabel = new Label();
                noPhotosLabel.Text = "No photos yet.";
                noPhotosLabel.AutoSize = true;
                noPhotosLabel.Font = new Font("Segoe UI", 9.6F);
                noPhotosLabel.ForeColor = Color.FromArgb(130, 100, 112);
                flowLayoutPanelPhotos.Controls.Add(noPhotosLabel);
                return;
            }

            for (int index = 0; index < allPhotos.Count && index < PhotosToShow; index++)
            {
                RoundedPanel photoPanel = new RoundedPanel();
                photoPanel.Size = new Size(124, 96);
                photoPanel.CornerRadius = 10;
                photoPanel.BackColor = Color.FromArgb(250, 228, 234);
                photoPanel.BackgroundImage = allPhotos[index];
                photoPanel.Margin = new Padding(0, 0, 12, 0);
                photoPanel.Cursor = Cursors.Hand;
                photoPanel.Click += photo_Click;
                flowLayoutPanelPhotos.Controls.Add(photoPanel);
            }

            int hiddenCount = allPhotos.Count - PhotosToShow;

            if (hiddenCount > 0)
            {
                RoundedPanel moreTile = new RoundedPanel();
                moreTile.Size = new Size(124, 96);
                moreTile.CornerRadius = 10;
                moreTile.BackColor = Color.FromArgb(250, 228, 234);
                moreTile.Margin = new Padding(0);
                moreTile.Cursor = Cursors.Hand;
                moreTile.Click += morePhotos_Click;

                Label moreLabel = new Label();
                moreLabel.Text = "+" + hiddenCount + "\nmore";
                moreLabel.Location = new Point(10, 10);
                moreLabel.Size = new Size(104, 76);
                moreLabel.BackColor = Color.FromArgb(250, 228, 234);
                moreLabel.TextAlign = ContentAlignment.MiddleCenter;
                moreLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                moreLabel.ForeColor = Color.FromArgb(139, 30, 63);
                moreLabel.Cursor = Cursors.Hand;
                moreLabel.Click += morePhotos_Click;

                moreTile.Controls.Add(moreLabel);
                flowLayoutPanelPhotos.Controls.Add(moreTile);
            }
        }

        private void photo_Click(object? sender, EventArgs e)
        {
            RoundedPanel clickedPhoto = (RoundedPanel)sender!;

            using (PhotoViewerForm photoViewerForm = new PhotoViewerForm(clickedPhoto.BackgroundImage!))
            {
                photoViewerForm.ShowDialog(TopLevelControl);
            }
        }

        private void morePhotos_Click(object? sender, EventArgs e)
        {
            using (AllPhotosForm allPhotosForm = new AllPhotosForm(allPhotos))
            {
                allPhotosForm.ShowDialog(TopLevelControl);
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
            using (Pen axisPen = new Pen(Color.FromArgb(236, 220, 226), 2))
            using (Brush barBrush = new SolidBrush(Color.FromArgb(139, 30, 63)))
            using (Brush numberBrush = new SolidBrush(Color.FromArgb(90, 60, 72)))
            using (Brush nameBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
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