using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DateConnect.Data;
using DateConnect.Models;

namespace DateConnect
{
    // Represents the form that displays the details of a user profile.
    public partial class UserDetailsForm : Form
    {
        private int userID = 0;
        private string userName = "";
        private readonly int[] messageDayCounts = new int[7];
        private readonly List<Image> allPhotos = new List<Image>();
        private const int PhotosToShow = 3;

        // Initializes a new instance of the UserDetailsForm class with the specified profile ID.
        public UserDetailsForm(int profileID)
        {
            InitializeComponent();
            LoadProfile(profileID);
            LoadMessagesPerDay();
            this.Load += UserDetailsForm_Load;
        }

        // Loads the photos of the user profile when the form is loaded.
        private async void UserDetailsForm_Load(object? sender, EventArgs e)
        {
            await LoadPhotos();
        }

        // Loads the details of the user profile with the specified profile ID from the database.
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
                    userName = savedProfile.Name;

                    int blockCount = databaseContext.BlockedUsers.Count(block =>
                        block.BlockerUserID == userID || block.BlockedUserID == userID);
                    buttonBlockedUsers.Text = "Blocked users (" + blockCount + ")";

                    labelUserTitle.Text = savedProfile.Name + "'s profile";
                    labelNameAge.Text = savedProfile.Name;
                    labelUsernameID.Text = "@" + savedUserAccount.Username + " · ID " + profileID;

                    AddDetail("\uE823", "Age", savedProfile.Age.ToString());
                    AddDetail("\uE715", "Email", savedUserAccount.Email);
                    AddDetail("\uE779", "Gender", savedProfile.Gender);
                    AddDetail("\uE707", "Location", savedProfile.Location);
                    AddDetail("\uE787", "Joined", savedUserAccount.RegisteredAt.ToString("dd MMM yyyy"));
                    AddDetail("\uE716", "Looking for ages",
                        savedProfile.MinPreferredAge + " to " + savedProfile.MaxPreferredAge);

                    ShowInterests(savedProfile.Interests ?? "");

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
                            roundedPanelProfilePicture.BackgroundImage = new Bitmap(savedImage);
                            roundedPanelProfilePicture.BackgroundImageLayout = ImageLayout.Zoom;
                            labelDefaultPicture.Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load user details: " + ex.Message);
            }
        }

        // Adds a detail row to the details panel with the specified icon, title, and value.
        private void AddDetail(string icon, string title, string value)
        {
            Font iconFont = new Font("Segoe MDL2 Assets", 12F);
            Font titleFont = new Font("Segoe UI", 9.6F, FontStyle.Bold);
            Font valueFont = new Font("Segoe UI", 9.6F);

            Size iconSize = TextRenderer.MeasureText(icon, iconFont);
            int textHeight = TextRenderer.MeasureText("Ag", valueFont).Height;
            int titleColumnWidth = TextRenderer.MeasureText("Looking for ages", titleFont).Width;
            int rowHeight = Math.Max(textHeight, iconSize.Height) + 20;
            int textTop = (rowHeight - textHeight) / 2;
            int titleLeft = iconSize.Width + 8;
            int valueLeft = titleLeft + titleColumnWidth + 16;

            Panel rowPanel = new Panel();
            rowPanel.Size = new Size(flowLayoutPanelDetails.ClientSize.Width, rowHeight);
            rowPanel.Margin = new Padding(0);
            rowPanel.BackColor = Color.White;

            Label iconLabel = new Label();
            iconLabel.Text = icon;
            iconLabel.Font = iconFont;
            iconLabel.ForeColor = Color.FromArgb(139, 30, 63);
            iconLabel.AutoSize = true;
            iconLabel.Location = new Point(2, (rowHeight - iconSize.Height) / 2);

            Label titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.Font = titleFont;
            titleLabel.ForeColor = Color.FromArgb(40, 30, 35);
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(titleLeft, textTop);

            Label valueLabel = new Label();
            valueLabel.Text = value;
            valueLabel.Font = valueFont;
            valueLabel.ForeColor = Color.FromArgb(70, 55, 62);
            valueLabel.AutoEllipsis = true;
            valueLabel.Location = new Point(valueLeft, textTop);
            valueLabel.Size = new Size(Math.Max(40, rowPanel.Width - valueLeft), textHeight + 4);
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

        // Handles the Resize event of the flowLayoutPanelDetails control to adjust the width of each detail row.
        private void flowLayoutPanelDetails_Resize(object? sender, EventArgs e)
        {
            foreach (Control rowPanel in flowLayoutPanelDetails.Controls)
            {
                rowPanel.Width = flowLayoutPanelDetails.ClientSize.Width;
            }
        }

        // Displays the interests of the user profile as chips in the flowLayoutPanelInterests control.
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

        // Loads the profile photos of the user from the database and displays them in the flowLayoutPanelPhotos control.
        private async Task LoadPhotos()
        {
            flowLayoutPanelPhotos.Controls.Clear();
            allPhotos.Clear();

            try
            {
                List<byte[]> savedPhotos;

                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    savedPhotos = await databaseContext.ProfilePhotos
                        .Where(photo => photo.UserID == userID)
                        .OrderByDescending(photo => photo.UploadedAt)
                        .Select(photo => photo.Photo)
                        .ToListAsync();
                }

                Image[] decodedPhotos = new Image[savedPhotos.Count];

                await Task.Run(() =>
                {
                    Parallel.For(0, savedPhotos.Count, index =>
                    {
                        using (MemoryStream stream = new MemoryStream(savedPhotos[index]))
                        using (Image savedImage = Image.FromStream(stream))
                        {
                            decodedPhotos[index] = new Bitmap(savedImage);
                        }
                    });
                });

                allPhotos.AddRange(decodedPhotos);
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

        // Handles the Click event of a photo panel to open the photo in a PhotoViewerForm.
        private void photo_Click(object? sender, EventArgs e)
        {
            RoundedPanel clickedPhoto = (RoundedPanel)sender!;

            using (PhotoViewerForm photoViewerForm = new PhotoViewerForm(clickedPhoto.BackgroundImage!))
            {
                photoViewerForm.ShowDialog(TopLevelControl);
            }
        }

        // Handles the Click event of the "more photos" tile to open the AllPhotosForm with all photos of the user.
        private void morePhotos_Click(object? sender, EventArgs e)
        {
            using (AllPhotosForm allPhotosForm = new AllPhotosForm(allPhotos))
            {
                allPhotosForm.ShowDialog(TopLevelControl);
            }
        }

        // Loads the number of messages sent by the user in the last 7 days and stores them in the messageDayCounts array.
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

        // Handles the Paint event of the panelActivityChart control to draw the activity chart showing messages sent in the last 7 days.
        private void panelActivityChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            int left = 20;
            int right = panelActivityChart.Width - 20;
            int numberHeight;
            int nameHeight;

            using (Font measureNumberFont = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (Font measureNameFont = new Font("Segoe UI", 9F))
            {
                numberHeight = TextRenderer.MeasureText("0", measureNumberFont).Height;
                nameHeight = TextRenderer.MeasureText("Mon", measureNameFont).Height;
            }

            int top = labelActivityTitle.Bottom + numberHeight + 10;
            int bottom = panelActivityChart.Height - nameHeight - 12;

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
                    graphics.DrawString("No messages sent in the last 7 days", nameFont, nameBrush, 10, labelActivityTitle.Bottom + 8);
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

        // Handles the Resize event of the panelActivityChart control to invalidate the panel and trigger a repaint.
        private void panelActivityChart_Resize(object sender, EventArgs e)
        {
            panelActivityChart.Invalidate();
        }

        // Handles the Click event of the buttonClose control to close the UserDetailsForm.
        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Handles the Click event of the buttonBlockedUsers control to open the AdminBlockedUsersForm for the user.
        private void buttonBlockedUsers_Click(object? sender, EventArgs e)
        {
            if (userID == 0)
            {
                return;
            }

            AdminBlockedUsersForm adminBlockedUsersForm = new AdminBlockedUsersForm(userID, userName);
            adminBlockedUsersForm.TopLevel = false;
            adminBlockedUsersForm.FormBorderStyle = FormBorderStyle.None;
            adminBlockedUsersForm.MinimumSize = new Size(0, 0);
            adminBlockedUsersForm.Dock = DockStyle.Fill;
            adminBlockedUsersForm.FormClosed += AdminBlockedUsersForm_FormClosed;

            panelHeader.Visible = false;
            tableLayoutPanelDetails.Visible = false;

            Controls.Add(adminBlockedUsersForm);
            adminBlockedUsersForm.Show();
            adminBlockedUsersForm.BringToFront();
        }

        // Handles the FormClosed event of the AdminBlockedUsersForm to restore the visibility of the header panel and details table layout panel.
        private void AdminBlockedUsersForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            panelHeader.Visible = true;
            tableLayoutPanelDetails.Visible = true;
        }
    }
}