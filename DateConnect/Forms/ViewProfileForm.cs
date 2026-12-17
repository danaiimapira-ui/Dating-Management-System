using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DateConnect.Data;
using DateConnect.Models;

namespace DateConnect
{
    public partial class ViewProfileForm : Form
    {
        private readonly int currentProfileID;
        private readonly int viewedProfileID;
        private int currentUserID;
        private int viewedUserID;
        private int receivedRequestID;
        private string viewedName = "";
        private bool profileFound = false;
        private MatchState matchState = MatchState.None;
        private bool identityReady = false;
        private int personalOffset;
        private int aboutOffset;
        private int photosOffset;
        private ContextMenuStrip moreMenu = new ContextMenuStrip();
        private ToolStripMenuItem reportMenuItem = new ToolStripMenuItem();
        private ToolStripMenuItem blockMenuItem = new ToolStripMenuItem();
        private enum MatchState { None, RequestSent, RequestReceived, Matched, OwnProfile, Blocked }

        public bool MatchChanged { get; private set; } = false;

        // Sets up the form and loads the viewed profile.
        public ViewProfileForm(int currentProfileID, int viewedProfileID)
        {
            InitializeComponent();
            this.currentProfileID = currentProfileID;
            this.viewedProfileID = viewedProfileID;

            personalOffset = roundedPanelPersonal.Top - panelIdentity.Bottom;
            aboutOffset = roundedPanelAbout.Top - panelIdentity.Bottom;
            photosOffset = roundedPanelPhotos.Top - panelIdentity.Bottom;
            identityReady = true;

            Rectangle workArea = Screen.FromPoint(Cursor.Position).WorkingArea;
            int sideSpace = (int)Math.Round(40 * DeviceDpi / 96f);
            int windowWidth = Math.Min(workArea.Width, roundedPanelPhotos.Width + sideSpace * 2
                + SystemInformation.VerticalScrollBarWidth + (Width - ClientSize.Width));
            int windowHeight = workArea.Height * 85 / 100;
            MinimumSize = new Size(Math.Min(MinimumSize.Width, windowWidth), Math.Min(MinimumSize.Height, windowHeight));
            Size = new Size(windowWidth, windowHeight);
            Shown += ViewProfileForm_Shown;

            using (GraphicsPath circle = new GraphicsPath())
            {
                circle.AddEllipse(0, 0, pictureBoxProfile.Width, pictureBoxProfile.Height);
                pictureBoxProfile.Region = new Region(circle);
            }

            labelMatchBadge.Size = labelMatchBadge.PreferredSize;
            using (GraphicsPath badgePath = RoundedPanel.CreateRoundedPath(
                new Rectangle(0, 0, labelMatchBadge.Width, labelMatchBadge.Height), labelMatchBadge.Height / 2))
            {
                labelMatchBadge.Region = new Region(badgePath);
            }

            buttonMatch.MouseEnter += ButtonMatch_MouseEnter;
            buttonMatch.MouseLeave += ButtonMatch_MouseLeave;

            CreateMoreMenu();
            ShowLocationIcon();
            LoadProfile();
            LoadPhotos();
            UpdateMatchButtons();
        }

        // Loads the viewed user's details and match state.
        private void LoadProfile()
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    DatingProfile? currentProfile = databaseContext.Profiles
                        .FirstOrDefault(profile => profile.ProfileID == currentProfileID);

                    DatingProfile? viewedProfile = databaseContext.Profiles
                        .FirstOrDefault(profile => profile.ProfileID == viewedProfileID);

                    if (currentProfile == null || viewedProfile == null)
                    {
                        MessageBox.Show("This profile could not be found.", "Profile Not Found",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    profileFound = true;
                    viewedName = viewedProfile.Name;
                    currentUserID = currentProfile.UserID;
                    viewedUserID = viewedProfile.UserID;

                    UserAccount? account = databaseContext.UserAccounts
                        .FirstOrDefault(existingAccount => existingAccount.UserID == viewedProfile.UserID);

                    string joinedText = account == null ? "" : "  ·  Joined " + account.RegisteredAt.ToString("MMM yyyy");
                    string locationText = string.IsNullOrWhiteSpace(viewedProfile.Location) ? "Location not set" : viewedProfile.Location;

                    labelDisplayName.Text = viewedProfile.Name + ", " + viewedProfile.Age;
                    labelDisplayLocation.Text = locationText + joinedText;
                    labelNameValue.Text = viewedProfile.Name;
                    labelAgeValue.Text = viewedProfile.Age.ToString();
                    labelGenderValue.Text = viewedProfile.Gender;
                    labelLocationValue.Text = locationText;
                    labelBiographyValue.Text = string.IsNullOrWhiteSpace(viewedProfile.Bio) ? "No biography added yet" : viewedProfile.Bio;
                    ShowInterestTags(viewedProfile.Interests ?? "");

                    if (viewedProfile.ProfilePictureData != null)
                    {
                        using (MemoryStream memoryStream = new MemoryStream(viewedProfile.ProfilePictureData))
                        using (Image savedImage = Image.FromStream(memoryStream))
                        {
                            pictureBoxProfile.Image = new Bitmap(savedImage);
                        }
                    }

                }

                LoadMatchState();
            }
            catch (Exception exception)
            {
                MessageBox.Show("Unable to load this profile: " + exception.Message, "Profile Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Works out how the two users are connected.
        private void LoadMatchState()
        {
            if (currentProfileID == viewedProfileID)
            {
                matchState = MatchState.OwnProfile;
                return;
            }

            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                bool blockedByMe = databaseContext.BlockedUsers.Any(block =>
                    block.BlockerUserID == currentUserID &&
                    block.BlockedUserID == viewedUserID);

                if (blockedByMe)
                {
                    matchState = MatchState.Blocked;
                    return;
                }

                int firstProfileID = Math.Min(currentProfileID, viewedProfileID);
                int secondProfileID = Math.Max(currentProfileID, viewedProfileID);

                bool isMatched = databaseContext.Matches.Any(match =>
                    match.Profile1ID == firstProfileID && match.Profile2ID == secondProfileID);

                if (isMatched)
                {
                    matchState = MatchState.Matched;
                    return;
                }

                bool requestSent = databaseContext.MatchRequests.Any(request =>
                    request.SenderUserID == currentUserID &&
                    request.ReceiverUserID == viewedUserID &&
                    request.Status == "PENDING");

                if (requestSent)
                {
                    matchState = MatchState.RequestSent;
                    return;
                }

                MatchRequest? receivedRequest = databaseContext.MatchRequests.FirstOrDefault(request =>
                    request.SenderUserID == viewedUserID &&
                    request.ReceiverUserID == currentUserID &&
                    request.Status == "PENDING");

                if (receivedRequest != null)
                {
                    receivedRequestID = receivedRequest.RequestID;
                    matchState = MatchState.RequestReceived;
                    return;
                }

                matchState = MatchState.None;
            }
        }

        // Gets the current profile ID and checks the profile can be viewed.
        public static bool TryGetProfileIds(IWin32Window owner, int currentUserID,
            int viewedProfileID, out int currentProfileID)
        {
            currentProfileID = 0;

            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                DatingProfile? currentProfile = databaseContext.Profiles
                    .FirstOrDefault(profile => profile.UserID == currentUserID);

                if (currentProfile == null)
                {
                    MessageBox.Show(owner, "Please create your profile first.", "View profile",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }

                currentProfileID = currentProfile.ProfileID;

                DatingProfile? viewedProfile = databaseContext.Profiles
                    .FirstOrDefault(profile => profile.ProfileID == viewedProfileID);

                if (viewedProfile != null && viewedProfile.UserID != currentUserID)
                {
                    bool isBanned = databaseContext.UserAccounts.Any(account =>
                        account.UserID == viewedProfile.UserID &&
                        account.AccountStatus == "Banned");

                    bool blockedMe = databaseContext.BlockedUsers.Any(block =>
                        block.BlockerUserID == viewedProfile.UserID &&
                        block.BlockedUserID == currentUserID);

                    if (isBanned || blockedMe)
                    {
                        MessageBox.Show(owner, "This profile is no longer available.", "View profile",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return false;
                    }
                }
            }

            return true;
        }

        public static void ShowForUser(IWin32Window owner, int currentUserID, int viewedProfileID,
                                       Action? afterClose = null)
        {
            int currentProfileID;

            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                DatingProfile? currentProfile = databaseContext.Profiles
                    .FirstOrDefault(profile => profile.UserID == currentUserID);

                if (currentProfile == null)
                {
                    MessageBox.Show(owner, "Please create your profile first.", "View profile",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                currentProfileID = currentProfile.ProfileID;

                DatingProfile? viewedProfile = databaseContext.Profiles
                    .FirstOrDefault(profile => profile.ProfileID == viewedProfileID);

                if (viewedProfile != null && viewedProfile.UserID != currentUserID)
                {
                    bool isBanned = databaseContext.UserAccounts.Any(account =>
                        account.UserID == viewedProfile.UserID &&
                        account.AccountStatus == "Banned");

                    bool blockedMe = databaseContext.BlockedUsers.Any(block =>
                        block.BlockerUserID == viewedProfile.UserID &&
                        block.BlockedUserID == currentUserID);

                    if (isBanned || blockedMe)
                    {
                        MessageBox.Show(owner, "This profile is no longer available.", "View profile",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
            }

            ViewProfileForm viewProfileForm = new ViewProfileForm(currentProfileID, viewedProfileID);

            Control? ownerControl = owner as Control;

            if (ownerControl != null && MainForm.TryShowPage(ownerControl, viewProfileForm, afterClose))
            {
                return;
            }

            using (viewProfileForm)
            {
                viewProfileForm.ShowDialog(owner);
            }

            if (afterClose != null)
            {
                afterClose();
            }
        }

        // Loads the viewed user's photos, favourites first.
        private void LoadPhotos()
        {
            flowLayoutPanelPhotos.SuspendLayout();

            try
            {
                flowLayoutPanelPhotos.Controls.Clear();

                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    DatingProfile? viewedProfile = databaseContext.Profiles
                        .FirstOrDefault(profile => profile.ProfileID == viewedProfileID);

                    if (viewedProfile == null)
                    {
                        return;
                    }

                    List<ProfilePhoto> savedPhotos = databaseContext.ProfilePhotos
                        .Where(photo => photo.UserID == viewedProfile.UserID)
                        .OrderByDescending(photo => photo.IsFavourite)
                        .ThenByDescending(photo => photo.UploadedAt)
                        .ToList();

                    int tileSize = (flowLayoutPanelPhotos.MaximumSize.Width - 64) / 4;

                    foreach (ProfilePhoto savedPhoto in savedPhotos)
                    {
                        PictureBox photoBox = new PictureBox();
                        photoBox.Size = new Size(tileSize, tileSize);
                        photoBox.Margin = new Padding(8);
                        photoBox.SizeMode = PictureBoxSizeMode.Zoom;
                        photoBox.BackColor = Color.FromArgb(240, 241, 243);

                        using (GraphicsPath tilePath = RoundedPanel.CreateRoundedPath(new Rectangle(0, 0, tileSize, tileSize), 12))
                        {
                            photoBox.Region = new Region(tilePath);
                        }

                        using (MemoryStream stream = new MemoryStream(savedPhoto.Photo))
                        using (Image savedImage = Image.FromStream(stream))
                        {
                            photoBox.Image = new Bitmap(savedImage);
                        }

                        flowLayoutPanelPhotos.Controls.Add(photoBox);
                    }

                    labelPhotosTitle.Text = "Photos (" + savedPhotos.Count + ")";

                    if (savedPhotos.Count == 0)
                    {
                        Label emptyLabel = new Label();
                        emptyLabel.AutoSize = true;
                        emptyLabel.Font = new Font("Segoe UI", 10.2F);
                        emptyLabel.ForeColor = Color.FromArgb(107, 107, 107);
                        emptyLabel.Margin = new Padding(8);
                        emptyLabel.Text = "No photos added yet";
                        flowLayoutPanelPhotos.Controls.Add(emptyLabel);
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Unable to load the photos: " + exception.Message, "Photos Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                flowLayoutPanelPhotos.ResumeLayout();
            }
        }

        // Shows interests as tags, or a placeholder if there are none.
        private void ShowInterestTags(string interests)
        {
            flowLayoutPanelInterests.SuspendLayout();
            flowLayoutPanelInterests.Controls.Clear();

            foreach (string interest in interests.Split(','))
            {
                string trimmedInterest = interest.Trim();

                if (trimmedInterest == "")
                {
                    continue;
                }

                Label tagLabel = new Label();
                tagLabel.AutoSize = true;
                tagLabel.Font = new Font("Segoe UI", 9.6F);
                tagLabel.ForeColor = Color.FromArgb(128, 0, 32);
                tagLabel.BackColor = flowLayoutPanelInterests.Controls.Count % 2 == 0
                    ? Color.FromArgb(248, 214, 224)
                    : Color.FromArgb(253, 240, 244);
                tagLabel.Padding = new Padding(10, 5, 10, 5);
                tagLabel.Margin = new Padding(0, 0, 8, 8);
                tagLabel.Text = trimmedInterest;
                tagLabel.Size = tagLabel.PreferredSize;

                using (GraphicsPath tagPath = RoundedPanel.CreateRoundedPath(new Rectangle(0, 0, tagLabel.Width, tagLabel.Height), tagLabel.Height / 2))
                {
                    tagLabel.Region = new Region(tagPath);
                }

                flowLayoutPanelInterests.Controls.Add(tagLabel);
            }

            if (flowLayoutPanelInterests.Controls.Count == 0)
            {
                Label emptyLabel = new Label();
                emptyLabel.AutoSize = true;
                emptyLabel.Font = new Font("Segoe UI", 10.2F);
                emptyLabel.ForeColor = Color.FromArgb(107, 107, 107);
                emptyLabel.Text = "No interests added yet";
                flowLayoutPanelInterests.Controls.Add(emptyLabel);
            }

            flowLayoutPanelInterests.ResumeLayout();
        }

        // Updates the buttons for the current match state.
        private void UpdateMatchButtons()
        {
            labelMatchBadge.Visible = matchState == MatchState.Matched;
            buttonUnmatch.Visible = matchState == MatchState.Matched;
            buttonSendMessage.Visible = matchState == MatchState.Matched;
            buttonDecline.Visible = matchState == MatchState.RequestReceived;
            buttonMatch.Visible = matchState == MatchState.None ||
                                  matchState == MatchState.RequestSent ||
                                  matchState == MatchState.RequestReceived ||
                                  matchState == MatchState.Blocked;
            buttonMore.Visible = profileFound && matchState != MatchState.OwnProfile;
            blockMenuItem.Text = matchState == MatchState.Blocked ? "Unblock user" : "Block user";

            if (matchState == MatchState.Blocked)
            {
                buttonMatch.Text = "Unblock";
                buttonMatch.IconText = "";
                buttonMatch.BackColor = Color.White;
                buttonMatch.ForeColor = Color.FromArgb(128, 0, 32);
                buttonMatch.HoverBackColor = Color.FromArgb(250, 228, 234);
            }
            else if (matchState == MatchState.RequestSent)
            {
                buttonMatch.Text = "Liked";
                buttonMatch.IconText = "\uE73E";
                buttonMatch.BackColor = Color.White;
                buttonMatch.ForeColor = Color.FromArgb(128, 0, 32);
                buttonMatch.HoverBackColor = Color.FromArgb(250, 228, 234);
            }
            else
            {
                buttonMatch.Text = matchState == MatchState.RequestReceived ? "Like back" : "Like";
                buttonMatch.IconText = "\uEB51";
                buttonMatch.BackColor = Color.FromArgb(128, 0, 32);
                buttonMatch.ForeColor = Color.White;
                buttonMatch.HoverBackColor = Color.FromArgb(96, 0, 24);
            }

            LayoutIdentity();
        }

        // Positions the identity section and the cards below it.
        private void LayoutIdentity()
        {
            if (!identityReady)
            {
                return;
            }

            int gap = (int)Math.Round(10 * DeviceDpi / 96f);
            int centre = panelIdentity.Width / 2;

            pictureBoxProfile.Location = new Point(panelIdentity.Left + centre - pictureBoxProfile.Width / 2,
                panelBanner.Bottom - pictureBoxProfile.Height / 2);

            int top = pictureBoxProfile.Height / 2 + gap;
            labelDisplayName.Location = new Point(centre - labelDisplayName.Width / 2, top);
            top = labelDisplayName.Bottom;

            int textHeight = TextRenderer.MeasureText("Ag", labelDisplayLocation.Font).Height;
            int locationWidth = labelDisplayLocationIcon.Width + 2 + labelDisplayLocation.Width;
            int locationLeft = centre - locationWidth / 2;
            labelDisplayLocationIcon.Location = new Point(locationLeft, top + (textHeight - labelDisplayLocationIcon.Height) / 2);
            labelDisplayLocation.Location = new Point(labelDisplayLocationIcon.Right + 2, top);
            top = labelDisplayLocation.Bottom + gap;

            if (matchState == MatchState.Matched)
            {
                labelMatchBadge.Location = new Point(centre - labelMatchBadge.Width / 2, top);
                top = labelMatchBadge.Bottom + gap;
                top = PlaceButtonRow(buttonUnmatch, buttonSendMessage, centre, top, gap);
            }
            else if (matchState == MatchState.RequestReceived)
            {
                top += gap;
                top = PlaceButtonRow(buttonDecline, buttonMatch, centre, top, gap);
            }
            else if (matchState != MatchState.OwnProfile)
            {
                top += gap;
                buttonMatch.Location = new Point(centre - buttonMatch.Width / 2, top);
                top = buttonMatch.Bottom;
            }

            panelIdentity.Height = top + gap * 2;

            int cardsLeft = Math.Max(gap, (panelIdentity.Width - roundedPanelPhotos.Width) / 2);
            int aboutLeft = cardsLeft + roundedPanelPhotos.Width - roundedPanelAbout.Width;

            roundedPanelPersonal.Location = new Point(cardsLeft, panelIdentity.Bottom + personalOffset);
            roundedPanelAbout.Location = new Point(aboutLeft, panelIdentity.Bottom + aboutOffset);
            roundedPanelPhotos.Location = new Point(cardsLeft, panelIdentity.Bottom + photosOffset);
        }

        // Centres two buttons in a row and returns the row's bottom.
        private int PlaceButtonRow(Control leftButton, Control rightButton, int centre, int top, int gap)
        {
            int rowWidth = leftButton.Width + gap + rightButton.Width;
            leftButton.Location = new Point(centre - rowWidth / 2, top);
            rightButton.Location = new Point(leftButton.Right + gap, top);
            return Math.Max(leftButton.Bottom, rightButton.Bottom);
        }

        // Shows "Remove like" on hover.
        private void ButtonMatch_MouseEnter(object? sender, EventArgs e)
        {
            if (matchState == MatchState.RequestSent)
            {
                buttonMatch.Text = "Remove like";
                buttonMatch.IconText = "\uE711";
            }
        }

        // Restores "Liked" after hover.
        private void ButtonMatch_MouseLeave(object? sender, EventArgs e)
        {
            if (matchState == MatchState.RequestSent)
            {
                buttonMatch.Text = "Liked";
                buttonMatch.IconText = "\uE73E";
            }
        }

        // Saves or updates a like or dislike.
        private void SaveAction(string actionName)
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                LikeDislikeDecision? existingAction = databaseContext.MatchActions
                    .FirstOrDefault(action =>
                        action.UserID == currentUserID &&
                        action.TargetUserID == viewedUserID);

                if (existingAction != null)
                {
                    existingAction.Action = actionName;
                    existingAction.ActionAt = DateTime.Now;
                }
                else
                {
                    databaseContext.MatchActions.Add(new LikeDislikeDecision
                    {
                        UserID = currentUserID,
                        TargetUserID = viewedUserID,
                        Action = actionName,
                        ActionAt = DateTime.Now
                    });
                }

                databaseContext.SaveChanges();
            }
        }

        // Withdraws a like after confirmation.   
        private void RemoveLike()
        {
            DialogResult answer = MessageBox.Show(
                "Remove your like for " + viewedName + "?",
                "Remove Like",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    List<MatchRequest> pendingRequests = databaseContext.MatchRequests
                        .Where(request =>
                            request.SenderUserID == currentUserID &&
                            request.ReceiverUserID == viewedUserID &&
                            request.Status == "PENDING")
                        .ToList();

                    List<Notification> likeNotifications = databaseContext.Notifications
                        .Where(notification =>
                            notification.UserID == viewedUserID &&
                            notification.RelatedUserID == currentUserID &&
                            notification.NotificationType == "LIKE")
                        .ToList();

                    List<LikeDislikeDecision> likeActions = databaseContext.MatchActions
                        .Where(action =>
                            action.UserID == currentUserID &&
                            action.TargetUserID == viewedUserID)
                        .ToList();

                    databaseContext.MatchRequests.RemoveRange(pendingRequests);
                    databaseContext.Notifications.RemoveRange(likeNotifications);
                    databaseContext.MatchActions.RemoveRange(likeActions);
                    databaseContext.SaveChanges();
                }

                MatchChanged = true;
                LoadMatchState();
                UpdateMatchButtons();
            }
            catch (Exception exception)
            {
                MessageBox.Show("Unable to remove your like: " + exception.Message, "Like Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Likes, likes back, removes a like or unblocks.
        private void buttonMatch_Click(object? sender, EventArgs e)
        {
            if (matchState == MatchState.Blocked)
            {
                UnblockUser();
                return;
            }

            if (matchState == MatchState.RequestSent)
            {
                RemoveLike();
                return;
            }

            try
            {
                MatchRequestManager requestManager = new MatchRequestManager();
                string message;
                bool success;

                if (matchState == MatchState.RequestReceived)
                {
                    success = requestManager.AcceptRequest(receivedRequestID, currentUserID, out message);
                }
                else
                {
                    success = requestManager.SendRequest(currentUserID, viewedUserID, out message);
                }

                if (success)
                {
                    SaveAction("LIKE");
                }

                MessageBox.Show(message, "Like", MessageBoxButtons.OK,
                    success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

                MatchChanged = true;
                LoadMatchState();
                UpdateMatchButtons();
            }
            catch (Exception exception)
            {
                MessageBox.Show("Unable to save your like: " + exception.Message, "Like Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Declines a match request after confirmation.
        private void buttonDecline_Click(object? sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                "Decline " + viewedName + "'s match request?",
                "Decline Request",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                MatchRequestManager requestManager = new MatchRequestManager();
                bool success = requestManager.RejectRequest(receivedRequestID, currentUserID, out string message);

                if (success)
                {
                    SaveAction("DISLIKE");
                }

                MatchChanged = true;
                LoadMatchState();
                UpdateMatchButtons();
            }
            catch (Exception exception)
            {
                MessageBox.Show("Unable to decline the request: " + exception.Message, "Match Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Unmatches after confirmation.                    
        private void buttonUnmatch_Click(object? sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                "Are you sure you want to unmatch with " + viewedName + "?",
                "Confirm Unmatch",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                MutualMatchManager mutualMatchManager = new MutualMatchManager();
                mutualMatchManager.Unmatch(currentProfileID, viewedProfileID);

                MatchChanged = true;
                LoadMatchState();
                UpdateMatchButtons();
            }
            catch (Exception exception)
            {
                MessageBox.Show("Unable to unmatch: " + exception.Message, "Unmatch Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Opens the chat with this user.
        private void buttonSendMessage_Click(object? sender, EventArgs e)
        {
            MessagingForm messagingForm = new MessagingForm(currentUserID, viewedUserID, viewedName);

            if (MainForm.TryShowPage(this, messagingForm))
            {
                return;
            }

            using (messagingForm)
            {
                messagingForm.ShowDialog(this);
            }
        }

        // Closes the profile.
        private void buttonGoBack_Click(object? sender, EventArgs e)
        {
            Close();
        }

        // Scales a pixel value for the screen's DPI.
        private int ScaleForScreen(int value)
        {
            return (int)Math.Round(value * DeviceDpi / 96f);
        }

        //  Builds the report and block menu.
        private void CreateMoreMenu()
        {
            moreMenu.ShowImageMargin = true;
            moreMenu.ImageScalingSize = new Size(24, 24);
            moreMenu.ShowCheckMargin = false;
            moreMenu.BackColor = Color.White;
            moreMenu.Padding = new Padding(8);
            moreMenu.DropShadowEnabled = false;
            moreMenu.Renderer = new MoreMenuRenderer();
            moreMenu.SizeChanged += MoreMenu_SizeChanged;
            moreMenu.Opened += MoreMenu_SizeChanged;
            moreMenu.Opened += (sender, e) => buttonMore.BackColor = Color.FromArgb(96, 0, 24);
            moreMenu.Closed += (sender, e) => buttonMore.BackColor = Color.FromArgb(128, 0, 32);

            SetUpMenuItem(reportMenuItem, "Report account", "Flag");
            reportMenuItem.Click += ReportMenuItem_Click;

            SetUpMenuItem(blockMenuItem, "Block user", "Block");
            blockMenuItem.Click += BlockMenuItem_Click;

            ToolStripSeparator menuLine = new ToolStripSeparator();
            menuLine.AutoSize = false;
            menuLine.Size = new Size(ScaleForScreen(40), ScaleForScreen(9));

            moreMenu.Items.Add(reportMenuItem);
            moreMenu.Items.Add(menuLine);
            moreMenu.Items.Add(blockMenuItem);
        }

        // Applies the shared menu item style.
        private void SetUpMenuItem(ToolStripMenuItem menuItem, string text, string iconName)
        {
            menuItem.Text = text;
            menuItem.Tag = iconName;
            menuItem.AutoSize = true;
            menuItem.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            menuItem.ForeColor = Color.FromArgb(139, 30, 63);
            menuItem.Padding = new Padding(ScaleForScreen(8), ScaleForScreen(10), ScaleForScreen(24), ScaleForScreen(10));
        }

        // Rounds the menu's corners.
        private void MoreMenu_SizeChanged(object? sender, EventArgs e)
        {
            using (GraphicsPath menuPath = RoundedPanel.CreateRoundedPath(
                new Rectangle(0, 0, moreMenu.Width, moreMenu.Height), 12))
            {
                moreMenu.Region = new Region(menuPath);
            }
        }

        // Shows the menu below the button.
        private void buttonMore_Click(object? sender, EventArgs e)
        {
            int gap = (int)Math.Round(6 * DeviceDpi / 96f);
            moreMenu.Show(buttonMore, new Point(buttonMore.Width, buttonMore.Height + gap), ToolStripDropDownDirection.BelowLeft);
        }

        // Opens the report form.
        private void ReportMenuItem_Click(object? sender, EventArgs e)
        {
            ReportAccountForm reportAccountForm = new ReportAccountForm(currentUserID, viewedUserID, viewedName);

            if (MainForm.TryShowPage(this, reportAccountForm))
            {
                return;
            }

            using (reportAccountForm)
            {
                reportAccountForm.ShowDialog(this);
            }
        }

        // Blocks or unblocks the user.
        private void BlockMenuItem_Click(object? sender, EventArgs e)
        {
            if (matchState == MatchState.Blocked)
            {
                UnblockUser();
            }
            else
            {
                BlockUser();
            }
        }

        // Blocks the user and removes likes, matches and notifications.
        private void BlockUser()
        {
            DialogResult answer = MessageBox.Show(
                "Block " + viewedName + "?\n\nThey won't be able to find you, see your profile or message you. " +
                "Any like or match between you will be removed.",
                "Block user",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    int firstProfileID = Math.Min(currentProfileID, viewedProfileID);
                    int secondProfileID = Math.Max(currentProfileID, viewedProfileID);

                    List<MatchRequest> requests = databaseContext.MatchRequests
                        .Where(request =>
                            (request.SenderUserID == currentUserID && request.ReceiverUserID == viewedUserID) ||
                            (request.SenderUserID == viewedUserID && request.ReceiverUserID == currentUserID))
                        .ToList();

                    List<Match> matches = databaseContext.Matches
                        .Where(match => match.Profile1ID == firstProfileID && match.Profile2ID == secondProfileID)
                        .ToList();

                    List<LikeDislikeDecision> actions = databaseContext.MatchActions
                        .Where(action =>
                            (action.UserID == currentUserID && action.TargetUserID == viewedUserID) ||
                            (action.UserID == viewedUserID && action.TargetUserID == currentUserID))
                        .ToList();

                    List<Notification> notifications = databaseContext.Notifications
                        .Where(notification =>
                            ((notification.UserID == currentUserID && notification.RelatedUserID == viewedUserID) ||
                             (notification.UserID == viewedUserID && notification.RelatedUserID == currentUserID)) &&
                            notification.NotificationType != "MESSAGE")
                        .ToList();

                    databaseContext.MatchRequests.RemoveRange(requests);
                    databaseContext.Matches.RemoveRange(matches);
                    databaseContext.MatchActions.RemoveRange(actions);
                    databaseContext.Notifications.RemoveRange(notifications);

                    databaseContext.BlockedUsers.Add(new BlockedUser
                    {
                        BlockerUserID = currentUserID,
                        BlockedUserID = viewedUserID,
                        BlockedAt = DateTime.Now
                    });

                    databaseContext.SaveChanges();
                }

                MatchChanged = true;
                LoadMatchState();
                UpdateMatchButtons();

                MessageBox.Show(viewedName + " has been blocked.", "Block user",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show("Unable to block this user: " + exception.Message, "Block Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Unblocks the user after confirmation.
        private void UnblockUser()
        {
            DialogResult answer = MessageBox.Show(
                "Unblock " + viewedName + "?\n\nThey will be able to find you and message you again.",
                "Unblock user",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    List<BlockedUser> blocks = databaseContext.BlockedUsers
                        .Where(block =>
                            block.BlockerUserID == currentUserID &&
                            block.BlockedUserID == viewedUserID)
                        .ToList();

                    databaseContext.BlockedUsers.RemoveRange(blocks);
                    databaseContext.SaveChanges();
                }

                MatchChanged = true;
                LoadMatchState();
                UpdateMatchButtons();
            }
            catch (Exception exception)
            {
                MessageBox.Show("Unable to unblock this user: " + exception.Message, "Unblock Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Styles the "More" menu.
        private class MoreMenuRenderer : ToolStripProfessionalRenderer
        {
            private readonly Color burgundy = Color.FromArgb(139, 30, 63);

            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                e.Graphics.Clear(Color.White);
            }

            // Draws a rounded menu border.
            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (GraphicsPath borderPath = RoundedPanel.CreateRoundedPath(
                    new Rectangle(1, 1, e.ToolStrip.Width - 3, e.ToolStrip.Height - 3), 11))
                using (Pen borderPen = new Pen(Color.FromArgb(232, 205, 213)))
                {
                    e.Graphics.DrawPath(borderPen, borderPath);
                }
            }

            // Highlights the selected item.
            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                if (!e.Item.Selected)
                {
                    return;
                }

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (GraphicsPath itemPath = RoundedPanel.CreateRoundedPath(
                    new Rectangle(0, 0, e.Item.Width - 1, e.Item.Height - 1), 8))
                using (SolidBrush itemBrush = new SolidBrush(Color.FromArgb(250, 228, 234)))
                {
                    e.Graphics.FillPath(itemBrush, itemPath);
                }
            }

            // Draws the divider line.
            protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
            {
                int lineY = e.Item.Height / 2;

                using (Pen linePen = new Pen(Color.FromArgb(240, 225, 230)))
                {
                    e.Graphics.DrawLine(linePen, 8, lineY, e.Item.Width - 8, lineY);
                }
            }

            // Left empty to hide the image margin.
            protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
            {
            }

            // Draws the item's icon and text.
            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                float scale = e.ToolStrip != null ? e.ToolStrip.DeviceDpi / 96f : 1f;
                float iconSize = (float)Math.Round(16 * scale);
                float iconLeft = (float)Math.Round(Math.Max(6 * scale, e.TextRectangle.Left - iconSize - 10 * scale));
                float iconTop = (float)Math.Round((e.Item.Height - iconSize) / 2f);
                float penWidth = (float)Math.Max(1.5, Math.Round(1.6 * scale));

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (Pen iconPen = new Pen(burgundy, penWidth))
                {
                    iconPen.LineJoin = LineJoin.Round;
                    iconPen.StartCap = LineCap.Round;
                    iconPen.EndCap = LineCap.Round;

                    if (e.Item.Tag as string == "Flag")
                    {
                        DrawFlag(e.Graphics, iconPen, iconLeft, iconTop, iconSize);
                    }
                    else
                    {
                        DrawBlock(e.Graphics, iconPen, iconLeft, iconTop, iconSize);
                    }
                }

                int textLeft = Math.Max(e.TextRectangle.Left,
                    (int)Math.Ceiling(iconLeft + iconSize + 10 * scale));
                Rectangle textArea = new Rectangle(textLeft, 0, e.Item.Width - textLeft, e.Item.Height);

                TextRenderer.DrawText(e.Graphics, e.Text, e.TextFont, textArea, burgundy,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            }

            // // Draws the flag icon.
            private static void DrawFlag(Graphics graphics, Pen iconPen, float left, float top, float size)
            {
                float poleX = left + size * 0.15f;
                graphics.DrawLine(iconPen, poleX, top, poleX, top + size);

                PointF[] flag =
                {
                    new PointF(poleX, top + size * 0.05f),
                    new PointF(left + size * 0.95f, top + size * 0.05f),
                    new PointF(left + size * 0.72f, top + size * 0.3f),
                    new PointF(left + size * 0.95f, top + size * 0.55f),
                    new PointF(poleX, top + size * 0.55f)
                };

                graphics.DrawPolygon(iconPen, flag);
            }

            // Draws a block icon on the specified graphics surface using the provided pen, position, and size. The block consists of a circular shape with a diagonal line across it, representing a "no entry" or "blocked" symbol. This method is used to render the "Block user" menu item icon in the "More" context menu.
            private static void DrawBlock(Graphics graphics, Pen iconPen, float left, float top, float size)
            {
                graphics.DrawEllipse(iconPen, left, top, size, size);

                float inset = size * 0.15f;
                graphics.DrawLine(iconPen, left + inset, top + inset, left + size - inset, top + size - inset);
            }
        }

        // Handles the Shown event of the ViewProfileForm, checking if the profile was found. If not, it closes the form; otherwise, it resets the AutoScrollPosition to ensure the form starts at the top-left corner. This ensures that users see the beginning of the profile content when the form is displayed.
        private void ViewProfileForm_Shown(object? sender, EventArgs e)
        {
            if (!profileFound)
            {
                Close();
                return;
            }

            AutoScrollPosition = new Point(0, 0);
        }

        // Handles the Resize event of the panelIdentity, calling the LayoutIdentity method to rearrange the layout of the identity panel based on its new size. This ensures that the UI elements within the panel are properly positioned and sized when the panel is resized.
        private void PanelIdentity_Resize(object? sender, EventArgs e)
        {
            LayoutIdentity();
        }

        // Handles the Resize event of the panelBanner, invalidating the panel to trigger a repaint. This ensures that the banner is redrawn correctly when its size changes, maintaining the visual appearance of the gradient background.
        private void PanelBanner_Resize(object? sender, EventArgs e)
        {
            panelBanner.Invalidate();
        }

        // Handles the Paint event of the panelBanner, drawing a horizontal linear gradient background using specified colors. The method checks if the panel's dimensions are valid before creating a LinearGradientBrush and filling the panel's rectangle with the gradient. This provides a visually appealing banner effect for the profile view.
        private void PanelBanner_Paint(object? sender, PaintEventArgs e)
        {
            if (panelBanner.Width <= 0 || panelBanner.Height <= 0)
            {
                return;
            }

            using (LinearGradientBrush bannerBrush = new LinearGradientBrush(panelBanner.ClientRectangle,
                Color.FromArgb(96, 0, 24), Color.FromArgb(128, 0, 32), LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(bannerBrush, panelBanner.ClientRectangle);
            }
        }

        // Handles the Paint event of the pictureBoxProfile, drawing a default profile icon if no image is set. The method creates a circular background and draws a stylized person icon in the center, providing a placeholder visual for users without a profile picture. Anti-aliasing is used to ensure smooth edges for the shapes.
        private void PictureBoxProfile_Paint(object? sender, PaintEventArgs e)
        {
            if (pictureBoxProfile.Image != null)
            {
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int size = pictureBoxProfile.Width;
            Rectangle circle = new Rectangle(0, 0, size, size);

            using (GraphicsPath circlePath = new GraphicsPath())
            using (SolidBrush backBrush = new SolidBrush(Color.FromArgb(229, 231, 235)))
            using (SolidBrush personBrush = new SolidBrush(Color.FromArgb(156, 163, 175)))
            {
                circlePath.AddEllipse(circle);
                e.Graphics.FillPath(backBrush, circlePath);
                e.Graphics.SetClip(circlePath);

                int headSize = size * 34 / 100;
                e.Graphics.FillEllipse(personBrush, (size - headSize) / 2, size * 20 / 100, headSize, headSize);

                int bodyWidth = size * 64 / 100;
                e.Graphics.FillEllipse(personBrush, (size - bodyWidth) / 2, size * 60 / 100, bodyWidth, size * 56 / 100);

                e.Graphics.ResetClip();
            }
        }

        // Displays the location icon next to the location label, scaling it based on the font size of the label. The method calculates the appropriate dimensions for the icon and sets its size and image accordingly, ensuring that it aligns visually with the text in the label.
        private void ShowLocationIcon()
        {
            int textHeight = TextRenderer.MeasureText("Ag", labelDisplayLocation.Font).Height;
            int iconHeight = textHeight + 2;
            int iconWidth = iconHeight * 78 / 96;

            labelDisplayLocationIcon.AutoSize = false;
            labelDisplayLocationIcon.Text = "";
            labelDisplayLocationIcon.Size = new Size(iconWidth, iconHeight);
            labelDisplayLocationIcon.Image = new Bitmap(Properties.Resources.location_pin, iconWidth, iconHeight);
        }

        // Handles the Paint event of the labelPhotosIcon, drawing a stylized photo icon with a rounded rectangle frame, a circular element representing a camera lens, and a mountain-like shape to indicate a photo. The method calculates the appropriate dimensions and positions for the elements based on the label's size and uses anti-aliasing for smooth rendering.
        private void LabelPhotosIcon_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int size = Math.Min(labelPhotosIcon.Width, labelPhotosIcon.Height);
            float unit = size / 36f;
            float left = (labelPhotosIcon.Width - size) / 2f + 9 * unit;
            float top = (labelPhotosIcon.Height - size) / 2f + 10 * unit;
            float width = 18 * unit;
            float height = 15 * unit;

            using (Pen iconPen = new Pen(Color.FromArgb(128, 0, 32), Math.Max(1.5f, 1.6f * unit)))
            using (SolidBrush iconBrush = new SolidBrush(Color.FromArgb(128, 0, 32)))
            {
                iconPen.LineJoin = LineJoin.Round;

                using (GraphicsPath framePath = RoundedPanel.CreateRoundedPath(
                    new Rectangle((int)left, (int)top, (int)width, (int)height), (int)Math.Max(2, 3 * unit)))
                {
                    e.Graphics.DrawPath(iconPen, framePath);
                }

                e.Graphics.FillEllipse(iconBrush, left + 11.5f * unit, top + 3 * unit, 3 * unit, 3 * unit);

                PointF[] mountain =
                {
                    new PointF(left + 2 * unit, top + height - 2.5f * unit),
                    new PointF(left + 7 * unit, top + 6.5f * unit),
                    new PointF(left + 11 * unit, top + 10.5f * unit),
                    new PointF(left + 13 * unit, top + 8.5f * unit),
                    new PointF(left + width - 2 * unit, top + height - 2.5f * unit)
                };

                e.Graphics.DrawLines(iconPen, mountain);
            }
        }
    }
}