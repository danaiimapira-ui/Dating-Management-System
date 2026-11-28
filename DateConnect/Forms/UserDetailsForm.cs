using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Linq;
using DateConnect.Data;
using DateConnect.Models;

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
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    var profileDetails = (
                        from profile in databaseContext.Profiles
                        join userAccount in databaseContext.UserAccounts
                            on profile.UserID equals userAccount.UserID
                        where profile.ProfileID == profileID
                        select new
                        {
                            Profile = profile,
                            UserAccount = userAccount
                        }
                    ).FirstOrDefault();

                    if (profileDetails == null)
                    {
                        MessageBox.Show("This user could not be found.");
                        return;
                    }

                    DatingProfile savedProfile = profileDetails.Profile;
                    UserAccount savedUserAccount = profileDetails.UserAccount;

                    userID = savedProfile.UserID;

                    labelUserTitle.Text = savedProfile.Name + "'s profile";
                    labelNameAge.Text = savedProfile.Name + ", " + savedProfile.Age;
                    labelUsernameID.Text = "@" + savedUserAccount.Username + " · ID " + profileID;

                    AddDetail("Email", savedUserAccount.Email);
                    AddDetail("Gender", savedProfile.Gender);
                    AddDetail("Location", savedProfile.Location);
                    AddDetail("Joined", savedUserAccount.RegisteredAt.ToString("dd MMM yyyy"));
                    AddDetail("Looking for ages",
                        savedProfile.MinPreferredAge + " to " + savedProfile.MaxPreferredAge);

                    string interests = savedProfile.Interests ?? "";
                    if (interests == "")
                    {
                        interests = "No interests added yet.";
                    }
                    labelInterests.Text = interests;

                    string bio = savedProfile.Bio ?? "";
                    if (bio == "")
                    {
                        bio = "No bio added yet.";
                    }
                    labelBio.Text = bio;

                    if (savedProfile.ProfilePictureData != null)
                    {
                        using (MemoryStream stream = new MemoryStream(savedProfile.ProfilePictureData))
                        using (Image savedImage = Image.FromStream(stream))
                        {
                            pictureBoxProfilePicture.Image = new Bitmap(savedImage);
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
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    List<byte[]> savedPhotos = databaseContext.ProfilePhotos
                        .Where(photo => photo.UserID == userID)
                        .OrderByDescending(photo => photo.UploadedAt)
                        .Select(photo => photo.Photo)
                        .ToList();

                    foreach (byte[] photoBytes in savedPhotos)
                    {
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
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    DateTime startDate = DateTime.Today.AddDays(-6);

                    var dailyMessages = databaseContext.Messages
                        .Where(message =>
                            message.SenderID == userID &&
                            message.SentAt >= startDate)
                        .GroupBy(message => message.SentAt.Date)
                        .Select(messageGroup => new
                        {
                            Day = messageGroup.Key,
                            Count = messageGroup.Count()
                        })
                        .ToList();

                    foreach (var dailyMessage in dailyMessages)
                    {
                        int daysAgo = (DateTime.Today - dailyMessage.Day.Date).Days;

                        if (daysAgo >= 0 && daysAgo <= 6)
                        {
                            messageDayCounts[6 - daysAgo] = dailyMessage.Count;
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