using DateConnect.Data;
using DateConnect.Forms;
using DateConnect.MachineLearning;
using DateConnect.Matching;
using DateConnect.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace DateConnect
{
    public partial class MainForm : Form
    {
        private int userID;
        private LoginForm loginForm;
        private Button buttonNotification = null!;
        private Label labelNotificationCount = null!;
        private System.Windows.Forms.Timer notificationCountTimer = null!;
        private readonly MatchRepository mlRepository = new MatchRepository();
        private readonly MatchPredictionModel mlModel = new MatchPredictionModel();
        private System.Windows.Forms.Timer mlRetrainingTimer = null!;
        private bool isMlRetrainingCheckRunning = false;
        public MainForm(int userID, LoginForm loginForm)
        {
            InitializeComponent();
            this.userID = userID;
            this.loginForm = loginForm;
            UpdateUnreadMessageCount();
            timerUnreadMessages.Start();

            labelWelcome.Text = "Welcome!";

            Button buttonStartMatching = new Button();
            buttonStartMatching.Text = "Start Matching";
            buttonStartMatching.Size = new Size(140, 35);
            buttonStartMatching.Location = new Point(20, 100);   // change if it overlaps another control
            buttonStartMatching.Click += buttonStartMatching_Click;
            Controls.Add(buttonStartMatching);
            buttonStartMatching.BringToFront();

            // Notifications button
            buttonNotification = new Button();
            buttonNotification.Text = "Notifications";
            buttonNotification.Size = new Size(140, 35);
            buttonNotification.Location = new Point(20, 140);
            buttonNotification.Click += buttonNotification_Click;
            Controls.Add(buttonNotification);

            // Unread notification badge
            labelNotificationCount = new Label();
            labelNotificationCount.Size = new Size(28, 28);
            labelNotificationCount.Location = new Point(145, 143);
            labelNotificationCount.BackColor = Color.Red;
            labelNotificationCount.ForeColor = Color.White;
            labelNotificationCount.Font = new Font(
                "Segoe UI", 9F, FontStyle.Bold);
            labelNotificationCount.TextAlign = ContentAlignment.MiddleCenter;
            labelNotificationCount.BorderStyle = BorderStyle.None;
            labelNotificationCount.Visible = false;

            Controls.Add(labelNotificationCount);
            labelNotificationCount.BringToFront();

            // Automatically refresh unread notification count
            notificationCountTimer = new System.Windows.Forms.Timer();
            notificationCountTimer.Interval = 5000;
            notificationCountTimer.Tick += (s, e) =>
                LoadUnreadNotificationCount();

            notificationCountTimer.Start();

            // Load the initial count
            LoadUnreadNotificationCount();

            // Stop timers when MainForm closes
            FormClosed += (s, e) =>
            {
                notificationCountTimer.Stop();
                notificationCountTimer.Dispose();

                mlRetrainingTimer.Stop();
                mlRetrainingTimer.Dispose();
            };

            // Automatic ML.NET retraining timer
            mlRetrainingTimer = new System.Windows.Forms.Timer();
            mlRetrainingTimer.Interval = 24 * 60 * 60 * 1000;

            mlRetrainingTimer.Tick += async (s, e) =>
                await CheckMlRetrainingAsync();

            mlRetrainingTimer.Start();

            // Check whether ML.NET retraining is due when MainForm opens
            Shown += async (s, e) =>
                await CheckMlRetrainingAsync();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            MakeUnreadBadgeRound();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            loginForm.Show();
            loginForm.ClearLoginFields();
            this.Close();
        }

        // Opens the matching test screen
        private void buttonStartMatching_Click(object? sender, EventArgs e)
        {
            try
            {
                using (MatchingSystemForm matchForm = new MatchingSystemForm(
            userID, new MatchRepository()))
                {
                    matchForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open matching: " + ex.Message);
            }
        }

        // Opens the notifications screen
        private void buttonNotification_Click(object? sender, EventArgs e)
        {
            try
            {
                using (NotificationsForm notificationsForm =
                    new NotificationsForm(userID))
                {
                    notificationsForm.ShowDialog(this);
                }

                // Refresh the badge after closing Notifications.
                LoadUnreadNotificationCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open notifications: " + ex.Message);
            }
        }

        // Open the profile of the logged-in user
        private void buttonMyProfile_Click(object sender, EventArgs e)
        {
            // Create the Profile form for the logged-in user
            using (ProfileForm profileForm = new ProfileForm(userID))
            {
                profileForm.ShowDialog(this);

                if (profileForm.AccountDeleted)
                {
                    loginForm.ClearLoginFields();
                    loginForm.Show();
                    this.Close();
                }
            }
        }

        private void buttonMutualMatches_Click(object sender, EventArgs e)
        {
            int profileID = GetProfileID();

            if (profileID == 0)
            {
                labelWelcome.Text = "Profile not found.";
                return;
            }

            using (MutualMatchesForm mutualMatchForm = new MutualMatchesForm(profileID))
            {
                mutualMatchForm.ShowDialog(this);
            }
        }

        private int GetProfileID()
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                DatingProfile? profile = databaseContext.Profiles
                    .FirstOrDefault(profile => profile.UserID == userID);

                if (profile != null)
                {
                    return profile.ProfileID;
                }
            }

            return 0;
        }

        private void buttonMessaging_Click(object sender, EventArgs e)
        {
            using (MessagingForm messagingForm = new MessagingForm(userID))
            {
                messagingForm.ShowDialog(this);
            }

            // Refresh the unread message count after closing MessagingForm
            UpdateUnreadMessageCount();
        }

        private void buttonAskCupid_Click(object sender, EventArgs e)
        {
            ChatbotForm chatbotForm = new ChatbotForm(userID);
            chatbotForm.ShowDialog(this);
        }


        private void buttonFeed_Click(object sender, EventArgs e)
        {
            using (FeedForm feedForm = new FeedForm(userID))
            {
                feedForm.ShowDialog(this);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            using (SearchHistoryForm historyForm =
                new SearchHistoryForm(userID))
            {
                historyForm.ShowDialog(this);
            }
        }

        // Makes the unread message badge circular
        private void MakeUnreadBadgeRound()
        {
            labelUnreadMessages.AutoSize = false;
            labelUnreadMessages.Size = new Size(38, 38);
            labelUnreadMessages.Padding = new Padding(0);
            labelUnreadMessages.Margin = new Padding(0);
            labelUnreadMessages.BackColor = Color.FromArgb(139, 30, 63);
            labelUnreadMessages.ForeColor = Color.White;
            labelUnreadMessages.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            labelUnreadMessages.TextAlign = ContentAlignment.MiddleCenter;
            labelUnreadMessages.UseCompatibleTextRendering = true;
            labelUnreadMessages.Paint -= LabelUnreadMessages_Paint;
            labelUnreadMessages.Paint += LabelUnreadMessages_Paint;
            labelUnreadMessages.BringToFront();
        }

        private void LabelUnreadMessages_Paint(object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.Clear(labelUnreadMessages.Parent?.BackColor ?? BackColor);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (SolidBrush circleBrush = new SolidBrush(labelUnreadMessages.BackColor))
            {
                graphics.FillEllipse(circleBrush, 0, 0, labelUnreadMessages.Width - 1, labelUnreadMessages.Height - 1);
            }

            TextRenderer.DrawText(graphics, labelUnreadMessages.Text, labelUnreadMessages.Font,
                labelUnreadMessages.ClientRectangle, labelUnreadMessages.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }

        // Retrieves the total number of unread messages
        private void UpdateUnreadMessageCount()
        {
            using DateConnectDbContext databaseContext = new DateConnectDbContext();

            int unreadCount = databaseContext.Messages
                .Count(message => message.ReceiverID == userID
                               && !message.IsRead);

            // Display the number of unread messages
            labelUnreadMessages.Text = unreadCount > 99
                ? "99+"
                : unreadCount.ToString();

            // Hide the badge when there are no unread messages
            labelUnreadMessages.Visible = unreadCount > 0;

            labelUnreadMessages.BringToFront();
        }

        // Refreshes the unread message count every five seconds
        private void timerUnreadMessages_Tick(object sender, EventArgs e)
        {
            UpdateUnreadMessageCount();
        }

        private void LoadUnreadNotificationCount()
        {
            try
            {
                using (DateConnectDbContext context =
                    new DateConnectDbContext())
                {
                    int unreadNotifications = context.Notifications.Count(
                        notification =>
                            notification.UserID == userID &&
                                !notification.IsRead);

                    int unreadMessageSenders = context.Messages
                        .Where(message => message.ReceiverID == userID && !message.IsRead)
                        .Select(message => message.SenderID)
                        .Distinct()
                        .Count();

                    int unreadCount = unreadNotifications + unreadMessageSenders;

                    if (unreadCount > 0)
                    {
                        labelNotificationCount.Text =
                            unreadCount > 99 ? "99+" : unreadCount.ToString();

                        labelNotificationCount.Visible = true;
                    }
                    else
                    {
                        labelNotificationCount.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                // Do not interrupt the main screen if counting fails.
                System.Diagnostics.Debug.WriteLine(
                    "Could not load notification count: " + ex.Message);
            }
        }

        // Search Users lives in Controls/SearchUsersControl
        private void buttonSearch_Click(object sender, EventArgs e)
        {
            DateConnect.Controls.SearchUsersControl.ShowInWindow(this, userID);
        }

        // Checks whether automatic ML.NET retraining is due.
        private async Task CheckMlRetrainingAsync()
        {
            if (isMlRetrainingCheckRunning)
                return;

            isMlRetrainingCheckRunning = true;

            try
            {
                // Load the currently saved model before checking for retraining.
                mlModel.LoadModel(out string loadMessage);

                System.Diagnostics.Debug.WriteLine(
                    "ML.NET model: " + loadMessage);

                // Check whether enough new decisions have been recorded.
                var result = await mlModel.TryRunScheduledRetrainingAsync(
                    mlRepository);

                System.Diagnostics.Debug.WriteLine(
                    "ML.NET scheduled check: " + result.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "ML.NET automatic retraining error: " + ex.Message);
            }
            finally
            {
                isMlRetrainingCheckRunning = false;
            }
        }
    }
}