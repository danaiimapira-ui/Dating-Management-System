using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using DateConnect;
using DateConnect.Data;
using DateConnect.Models;
using Message = DateConnect.Models.Message;

namespace DateConnect.Forms
{
    public partial class NotificationsForm : Form
    {
        private readonly int userID;
        private readonly System.Windows.Forms.Timer notificationTimer;
        private readonly Color burgundy = Color.FromArgb(128, 0, 32);
        private readonly Color burgundyDark = Color.FromArgb(96, 0, 24);
        private readonly Color paleRose = Color.FromArgb(250, 228, 234);
        private readonly Color unreadRowColour = Color.FromArgb(252, 238, 242);
        private readonly Color groupColour = Color.FromArgb(248, 226, 233);
        private readonly Color textColour = Color.FromArgb(40, 30, 35);
        private readonly Color mutedColour = Color.FromArgb(110, 100, 105);
        private List<NotificationItem> allItems = new List<NotificationItem>();
        private string currentTab = "All";
        private string lastLoadedSignature = "";

        private class NotificationItem
        {
            public bool IsMessage { get; set; }
            public int ItemID { get; set; }
            public string Title { get; set; } = "";
            public string Text { get; set; } = "";
            public string NotificationType { get; set; } = "";
            public int? RelatedUserID { get; set; }
            public int? RelatedPostID { get; set; }
            public int? RelatedGameID { get; set; }
            public string RelatedName { get; set; } = "";
            public bool IsRead { get; set; }
            public DateTime CreatedAt { get; set; }
        }

        // Constructor for the NotificationsForm, initializing the form and setting up event handlers and a timer for loading notifications
        public NotificationsForm(int userID)
        {
            InitializeComponent();
            this.userID = userID;

            panelHeader.Resize += (sender, e) => PlaceBell();
            PlaceBell();

            UpdateTabStyles();

            notificationTimer = new System.Windows.Forms.Timer();
            notificationTimer.Interval = 5000;
            notificationTimer.Tick += (sender, e) => LoadNotifications(false);
            notificationTimer.Start();

            FormClosed += (sender, e) =>
            {
                notificationTimer.Stop();
                notificationTimer.Dispose();
            };
        }

        // Scale a value based on the device's DPI, used for consistent sizing across different screen resolutions
        private int ScaleValue(int value)
        {
            return (int)Math.Round(value * DeviceDpi / 96f);
        }

        // Event handler for the form's Load event, triggering the initial loading of notifications
        private void NotificationsForm_Load(object? sender, EventArgs e)
        {
            LoadNotifications(true);
        }

        // Event handler for the "Go Back" button click event, closing the form when the button is clicked
        private void buttonGoBack_Click(object? sender, EventArgs e)
        {
            Close();
        }

        // Place the notification bell icon and title in the header panel, centering them horizontally and adjusting padding for proper alignment
        private void PlaceBell()
        {
            int gap = 4;
            int titleWidth = TextRenderer.MeasureText(labelHeaderTitle.Text, labelHeaderTitle.Font).Width;
            int groupWidth = labelBell.Width + gap + titleWidth;

            labelHeaderTitle.Padding = new Padding(labelBell.Width + gap, 0, 0, 0);
            labelBell.Location = new Point((panelHeader.Width - groupWidth) / 2,
                (panelHeader.Height - labelBell.Height) / 2);
        }

        // Event handler for tab button clicks, updating the current tab and refreshing the displayed notifications based on the selected tab
        private void buttonTab_Click(object? sender, EventArgs e)
        {
            if (sender is not RoundedButton tabButton)
            {
                return;
            }

            currentTab = tabButton.Text;
            UpdateTabStyles();
            ShowNotifications();
        }

        // Update the styles of the tab buttons based on the currently selected tab, changing background and text colors to indicate selection
        private void UpdateTabStyles()
        {
            foreach (RoundedButton tabButton in new[] { buttonTabAll, buttonTabUnread, buttonTabMatches, buttonTabMessages })
            {
                bool selected = tabButton.Text == currentTab;
                tabButton.BackColor = selected ? burgundy : Color.FromArgb(245, 237, 240);
                tabButton.HoverBackColor = selected ? burgundyDark : paleRose;
                tabButton.ForeColor = selected ? Color.White : textColour;
                tabButton.BorderColor = Color.Transparent;
            }
        }

        // Place the unread count label in the top-right corner of the card panel, adjusting its position based on the width of the panel and the size of the label
        private void PlaceUnreadCount()
        {
            labelUnreadCount.Left = roundedPanelCard.Width - labelUnreadCount.Width - ScaleValue(28);
            labelUnreadCount.Top = buttonTabAll.Top + (buttonTabAll.Height - labelUnreadCount.Height) / 2;
        }

        // Event handler for the card panel's Resize event, repositioning the unread count label when the panel is resized
        private void roundedPanelCard_Resize(object? sender, EventArgs e)
        {
            PlaceUnreadCount();
        }

        // Event handler for the notifications flow layout panel's Resize event, adjusting the width of notification rows to fit the new width of the panel
        private void flowLayoutPanelNotifications_Resize(object? sender, EventArgs e)
        {
            FitRowsToWidth();
        }

        // Load notifications from the database, including both standard notifications and messages, and update the displayed list of notifications based on the current tab selection
        private void LoadNotifications(bool forceRefresh)
        {
            try
            {
                List<NotificationItem> items = new List<NotificationItem>();

                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    List<Notification> notifications = databaseContext.Notifications
                        .Where(notification => notification.UserID == userID)
                        .OrderByDescending(notification => notification.CreatedAt)
                        .Take(100)
                        .ToList();

                    List<Message> receivedMessages = databaseContext.Messages
                        .Where(message => message.ReceiverID == userID)
                        .OrderByDescending(message => message.SentAt)
                        .Take(300)
                        .ToList();

                    List<Message> latestMessages = receivedMessages
                        .GroupBy(message => message.SenderID)
                        .Select(group => group.First())
                        .ToList();

                    List<int> relatedUserIDs = notifications
                        .Where(notification => notification.RelatedUserID.HasValue)
                        .Select(notification => notification.RelatedUserID!.Value)
                        .Concat(latestMessages.Select(message => message.SenderID))
                        .Distinct()
                        .ToList();

                    Dictionary<int, string> names = databaseContext.Profiles
                        .Where(profile => relatedUserIDs.Contains(profile.UserID))
                        .ToDictionary(profile => profile.UserID, profile => profile.Name);

                    foreach (Notification notification in notifications)
                    {
                        string relatedName = "";

                        if (notification.RelatedUserID.HasValue)
                        {
                            names.TryGetValue(notification.RelatedUserID.Value, out string? foundName);
                            relatedName = foundName ?? "";
                        }

                        items.Add(new NotificationItem
                        {
                            IsMessage = false,
                            ItemID = notification.NotificationID,
                            Title = notification.Title,
                            Text = notification.Message,
                            NotificationType = notification.NotificationType,
                            RelatedUserID = notification.RelatedUserID,
                            RelatedPostID = notification.RelatedPostID,
                            RelatedGameID = notification.RelatedGameID,
                            RelatedName = relatedName,
                            IsRead = notification.IsRead,
                            CreatedAt = notification.CreatedAt
                        });
                    }

                    foreach (Message message in latestMessages)
                    {
                        names.TryGetValue(message.SenderID, out string? senderName);
                        string firstName = (senderName ?? "someone").Split(' ')[0];

                        items.Add(new NotificationItem
                        {
                            IsMessage = true,
                            ItemID = message.MessageID,
                            Title = "New message from " + firstName,
                            Text = message.MessageText,
                            NotificationType = "MESSAGE",
                            RelatedUserID = message.SenderID,
                            RelatedName = senderName ?? "",
                            IsRead = receivedMessages.All(received => received.SenderID != message.SenderID || received.IsRead),
                            CreatedAt = message.SentAt
                        });
                    }
                }

                items = items.OrderByDescending(item => item.CreatedAt).ToList();

                string signature = string.Join("|", items.Select(item =>
                    item.NotificationType + item.ItemID + item.IsRead));

                if (!forceRefresh && signature == lastLoadedSignature)
                {
                    return;
                }

                lastLoadedSignature = signature;
                allItems = items;
                ShowNotifications();
            }
            catch (Exception exception)
            {
                notificationTimer.Stop();
                MessageBox.Show(
                    "Could not load notifications: " + exception.Message,
                    "Notification Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Display the notifications in the flow layout panel, filtering them based on the current tab selection and grouping them by date
        private void ShowNotifications()
        {
            int unreadCount = allItems.Count(item => !item.IsRead);
            labelUnreadCount.Text = unreadCount == 0 ? "All caught up" : unreadCount + " unread";
            PlaceUnreadCount();

            List<NotificationItem> shownItems = allItems;

            if (currentTab == "Unread")
            {
                shownItems = allItems.Where(item => !item.IsRead).ToList();
            }
            else if (currentTab == "Matches")
            {
                shownItems = allItems.Where(item =>
                    item.NotificationType == "LIKE" ||
                    item.NotificationType == "MATCH" ||
                    item.NotificationType == "MATCH_FAILED" ||
                    item.NotificationType == "GAME_INVITE" ||
                    item.NotificationType == "GAME_RESULT").ToList();
            }
            else if (currentTab == "Messages")
            {
                shownItems = allItems.Where(item => item.IsMessage).ToList();
            }

            int scrollPosition = -flowLayoutPanelNotifications.AutoScrollPosition.Y;

            flowLayoutPanelNotifications.SuspendLayout();

            while (flowLayoutPanelNotifications.Controls.Count > 0)
            {
                flowLayoutPanelNotifications.Controls[0].Dispose();
            }

            if (shownItems.Count == 0)
            {
                Label emptyLabel = new Label();
                emptyLabel.AutoSize = true;
                emptyLabel.Font = new Font("Segoe UI", 10.8F);
                emptyLabel.ForeColor = mutedColour;
                emptyLabel.Margin = new Padding(ScaleValue(16), ScaleValue(20), 0, 0);
                emptyLabel.Text = currentTab == "Unread"
                    ? "You're all caught up."
                    : "No notifications here yet.";
                flowLayoutPanelNotifications.Controls.Add(emptyLabel);
            }

            DateTime today = DateTime.Now.Date;
            string currentGroup = "";

            foreach (NotificationItem item in shownItems)
            {
                string group = item.CreatedAt >= today ? "Today" : "Earlier";

                if (group != currentGroup)
                {
                    flowLayoutPanelNotifications.Controls.Add(CreateGroupHeading(group));
                    currentGroup = group;
                }

                flowLayoutPanelNotifications.Controls.Add(CreateNotificationRow(item));
            }

            FitRowsToWidth();
            flowLayoutPanelNotifications.ResumeLayout();
            flowLayoutPanelNotifications.AutoScrollPosition = new Point(0, scrollPosition);
        }

        // Create a group heading label for the notifications list, with specified text and styling
        private Control CreateGroupHeading(string text)
        {
            Label groupLabel = new Label();
            groupLabel.AutoSize = false;
            groupLabel.Height = ScaleValue(38);
            groupLabel.Margin = new Padding(0, ScaleValue(8), 0, ScaleValue(4));
            groupLabel.Padding = new Padding(ScaleValue(16), 0, 0, 0);
            groupLabel.TextAlign = ContentAlignment.MiddleLeft;
            groupLabel.Font = new Font("Segoe UI Semibold", 11.4F, FontStyle.Bold);
            groupLabel.ForeColor = burgundy;
            groupLabel.BackColor = groupColour;
            groupLabel.Text = text;
            groupLabel.Resize += (sender, e) => RoundControl(groupLabel, 8);
            return groupLabel;
        }

        // Create a notification row panel for a given notification item, including icon, title, text, time, and interaction handling
        private Control CreateNotificationRow(NotificationItem item)
        {
            Color rowColour = item.IsRead ? Color.White : unreadRowColour;

            Panel row = new Panel();
            row.Height = ScaleValue(88);
            row.Margin = new Padding(0, 0, 0, ScaleValue(4));
            row.BackColor = rowColour;
            row.Cursor = Cursors.Hand;

            Label iconLabel = new Label();
            iconLabel.AutoSize = false;
            iconLabel.Size = new Size(ScaleValue(64), ScaleValue(64));
            iconLabel.Location = new Point(ScaleValue(20), ScaleValue(12));
            iconLabel.Font = new Font("Segoe MDL2 Assets", 16.2F);
            iconLabel.TextAlign = ContentAlignment.MiddleCenter;
            iconLabel.BackColor = item.IsRead ? Color.FromArgb(236, 236, 238) : Color.FromArgb(248, 214, 224);
            iconLabel.ForeColor = item.IsRead ? Color.FromArgb(90, 90, 95) : burgundy;
            iconLabel.Text = GetIcon(item);
            RoundControl(iconLabel, iconLabel.Width / 2);

            Label titleLabel = new Label();
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI Semibold", 11.4F, FontStyle.Bold);
            titleLabel.ForeColor = textColour;
            titleLabel.BackColor = rowColour;
            titleLabel.Location = new Point(ScaleValue(100), ScaleValue(10));
            titleLabel.Text = item.Title;

            Label textLabel = new Label();
            textLabel.AutoSize = false;
            textLabel.AutoEllipsis = true;
            textLabel.Font = new Font("Segoe UI", 10.2F);
            textLabel.ForeColor = Color.FromArgb(70, 60, 65);
            textLabel.BackColor = rowColour;
            textLabel.Location = new Point(ScaleValue(100), ScaleValue(36));
            textLabel.Height = ScaleValue(24);
            textLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textLabel.Text = GetDisplayText(item);

            Label timeLabel = new Label();
            timeLabel.AutoSize = true;
            timeLabel.Font = new Font("Segoe UI", 9.6F);
            timeLabel.ForeColor = mutedColour;
            timeLabel.BackColor = rowColour;
            timeLabel.Location = new Point(ScaleValue(100), ScaleValue(60));
            timeLabel.Text = FormatTime(item.CreatedAt);

            Label chevronLabel = new Label();
            chevronLabel.AutoSize = false;
            chevronLabel.Size = new Size(ScaleValue(30), ScaleValue(30));
            chevronLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chevronLabel.Font = new Font("Segoe MDL2 Assets", 11.4F);
            chevronLabel.ForeColor = Color.FromArgb(90, 90, 95);
            chevronLabel.BackColor = rowColour;
            chevronLabel.TextAlign = ContentAlignment.MiddleCenter;
            chevronLabel.Text = "";

            Panel unreadDot = new Panel();
            unreadDot.Size = new Size(ScaleValue(14), ScaleValue(14));
            unreadDot.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            unreadDot.BackColor = burgundy;
            unreadDot.Visible = !item.IsRead;
            RoundControl(unreadDot, unreadDot.Width / 2);

            Panel bottomLine = new Panel();
            bottomLine.Height = 1;
            bottomLine.Dock = DockStyle.Bottom;
            bottomLine.BackColor = Color.FromArgb(238, 232, 234);
            bottomLine.Visible = item.IsRead;

            row.Controls.Add(iconLabel);
            row.Controls.Add(titleLabel);
            row.Controls.Add(textLabel);
            row.Controls.Add(timeLabel);
            row.Controls.Add(chevronLabel);
            row.Controls.Add(unreadDot);
            row.Controls.Add(bottomLine);

            row.Resize += (sender, e) =>
            {
                chevronLabel.Location = new Point(row.Width - chevronLabel.Width - ScaleValue(20), (row.Height - chevronLabel.Height) / 2);
                unreadDot.Location = new Point(chevronLabel.Left - unreadDot.Width - ScaleValue(28), (row.Height - unreadDot.Height) / 2);
                textLabel.Width = Math.Max(ScaleValue(100), unreadDot.Left - textLabel.Left - ScaleValue(16));

                if (!item.IsRead)
                {
                    RoundControl(row, 10);
                }
            };

            foreach (Control part in new Control[] { row, iconLabel, titleLabel, textLabel, timeLabel, chevronLabel, unreadDot })
            {
                part.Cursor = Cursors.Hand;
                part.Click += (sender, e) => BeginInvoke(new Action(() => OpenNotification(item)));
                part.MouseEnter += (sender, e) => SetRowColour(row, item.IsRead ? Color.FromArgb(250, 246, 247) : Color.FromArgb(249, 226, 233));
                part.MouseLeave += (sender, e) => SetRowColour(row, rowColour);
            }

            return row;
        }

        // Set the background color of a notification row and its child labels, used for hover effects and read/unread status
        private void SetRowColour(Panel row, Color colour)
        {
            row.BackColor = colour;

            foreach (Control child in row.Controls)
            {
                if (child is Label && child.Region == null)
                {
                    child.BackColor = colour;
                }
            }
        }

        // Get the appropriate icon character for a notification item based on its type and content, returning a string representation of the icon
        private string GetIcon(NotificationItem item)
        {
            if (item.IsMessage) return "";
            if (item.NotificationType == "MATCH") return "";
            if (item.NotificationType == "LIKE") return "";
            if (item.NotificationType == "MATCH_FAILED") return "";
            if (item.NotificationType == "GAME_INVITE") return "\uE7FC";
            if (item.NotificationType == "GAME_RESULT") return "\uE734";
            if (item.NotificationType == "COMMENT") return "";
            if (item.NotificationType == "REPLY") return "";
            if (item.Title.Contains("Password")) return "";
            if (item.Title.Contains("Profile")) return "";
            return "";
        }

        // Get the display text for a notification item, customizing the message for match notifications to include the related user's name if available
        private string GetDisplayText(NotificationItem item)
        {
            if (item.NotificationType == "MATCH" && item.RelatedName != "")
            {
                return "You and " + item.RelatedName + " liked each other.";
            }

            return item.Text;
        }

        // Format the time of a notification item into a human-readable string, indicating how long ago the notification was created (e.g., "Just now", "5m ago", "Yesterday", etc.)
        private string FormatTime(DateTime createdAt)
        {
            TimeSpan age = DateTime.Now - createdAt;

            if (age.TotalMinutes < 1)
                return "Just now";

            if (age.TotalMinutes < 60)
                return (int)age.TotalMinutes + "m ago";

            if (age.TotalHours < 24)
                return (int)age.TotalHours + "h ago";

            if (createdAt.Date == DateTime.Today.AddDays(-1))
                return "Yesterday";

            if (age.TotalDays < 7)
                return (int)age.TotalDays + "d ago";

            return createdAt.ToString("dd MMM yyyy");
        }

        // Round the corners of a control by creating a rounded region based on the specified radius, used for styling notification rows and other UI elements
        private void RoundControl(Control control, int radius)
        {
            if (control.Width <= 0 || control.Height <= 0)
            {
                return;
            }

            using (GraphicsPath path = RoundedPanel.CreateRoundedPath(new Rectangle(0, 0, control.Width, control.Height), radius))
            {
                control.Region = new Region(path);
            }
        }

        // Adjust the width of notification rows to fit the width of the flow layout panel, ensuring that they are properly sized and aligned within the panel
        private void FitRowsToWidth()
        {
            int width = flowLayoutPanelNotifications.ClientSize.Width - SystemInformation.VerticalScrollBarWidth;

            foreach (Control child in flowLayoutPanelNotifications.Controls)
            {
                if (!child.AutoSize)
                {
                    child.Width = Math.Max(ScaleValue(300), width);
                }
            }
        }

        private void RefreshAfterPageCloses()
        {
            if (!IsDisposed)
            {
                LoadNotifications(true);
            }
        }

        // Open a notification item, handling different types of notifications such as messages, account updates, game invites/results, comments/replies, and profile interactions, and performing the appropriate action based on the notification type
        private void OpenNotification(NotificationItem item)
        {
            try
            {
                if (item.IsMessage)
                {
                    if (item.RelatedUserID.HasValue)
                    {
                        MessagingForm messagingForm = new MessagingForm(userID, item.RelatedUserID.Value, item.RelatedName);
                        MainForm.ShowPageOrDialog(this, messagingForm, RefreshAfterPageCloses);
                        return;
                    }

                    LoadNotifications(true);
                    return;
                }

                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    Notification? notification = databaseContext.Notifications.FirstOrDefault(existing =>
                        existing.NotificationID == item.ItemID &&
                        existing.UserID == userID);

                    if (notification != null && !notification.IsRead)
                    {
                        notification.IsRead = true;
                        databaseContext.SaveChanges();
                    }
                }

                if (item.NotificationType == "ACCOUNT" &&
                    item.Title == "Profile updated")
                {
                    MainForm.ShowPageOrDialog(this, new ProfileForm(userID), RefreshAfterPageCloses);
                    LoadNotifications(true);
                    return;
                }

                if (item.NotificationType == "GAME_INVITE" || item.NotificationType == "GAME_RESULT")
                {
                    if (item.RelatedGameID.HasValue)
                    {
                        GamesForm.OpenGame(this, userID, item.RelatedGameID.Value);
                    }
                    else
                    {
                        MessageBox.Show("This game is no longer available.", "Notifications",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    LoadNotifications(true);
                    return;
                }

                bool isCommentNotification = item.NotificationType == "COMMENT" ||
                                             item.NotificationType == "REPLY";

                if (isCommentNotification && item.RelatedPostID.HasValue)
                {
                    MainForm.ShowPageOrDialog(this, new FeedForm(userID, item.RelatedPostID.Value), RefreshAfterPageCloses);
                    LoadNotifications(true);
                    return;
                }

                bool opensProfile = item.NotificationType == "LIKE" ||
                                    item.NotificationType == "MATCH" ||
                                    item.NotificationType == "MATCH_FAILED" ||
                                    item.NotificationType == "COMMENT" ||
                                    item.NotificationType == "REPLY";

                if (opensProfile && item.RelatedUserID.HasValue)
                {
                    int? viewedProfileID;

                    using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                    {
                        viewedProfileID = databaseContext.Profiles
                            .Where(profile => profile.UserID == item.RelatedUserID.Value)
                            .Select(profile => (int?)profile.ProfileID)
                            .FirstOrDefault();
                    }

                    if (viewedProfileID.HasValue)
                    {
                        ViewProfileForm.ShowForUser(this, userID, viewedProfileID.Value);
                    }
                    else
                    {
                        MessageBox.Show("This profile is no longer available.", "Notifications",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                LoadNotifications(true);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Could not open the notification: " + exception.Message,
                    "Notification Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Event handler for the "Mark All Read" button click event, marking all unread notifications and messages as read in the database and refreshing the displayed list of notifications
        private void buttonMarkAllRead_Click(object? sender, EventArgs e)
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    List<Notification> unreadNotifications = databaseContext.Notifications
                        .Where(notification => notification.UserID == userID && !notification.IsRead)
                        .ToList();

                    List<Message> unreadMessages = databaseContext.Messages
                        .Where(message => message.ReceiverID == userID && !message.IsRead)
                        .ToList();

                    foreach (Notification notification in unreadNotifications)
                    {
                        notification.IsRead = true;
                    }

                    foreach (Message message in unreadMessages)
                    {
                        message.IsRead = true;
                    }

                    databaseContext.SaveChanges();
                }

                LoadNotifications(true);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Could not mark notifications as read: " + exception.Message,
                    "Notification Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Event handler for the notification bell icon click event, currently empty and can be implemented to handle bell icon interactions if needed
        private void labelBell_Click(object sender, EventArgs e)
        {

        }
    }
}