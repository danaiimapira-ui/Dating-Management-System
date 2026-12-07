using DateConnect.Data;
using DateConnect.Forms;
using DateConnect.Matching;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DateConnect.Models;
using System.Drawing.Drawing2D;

namespace DateConnect
{
    public partial class MainForm : Form
    {
        private int userID;
        private LoginForm loginForm;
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
                using (MatchTestForm matchForm = new MatchTestForm(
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

            using GraphicsPath path = new GraphicsPath();

            path.AddEllipse(0, 0,
                labelUnreadMessages.Width,
                labelUnreadMessages.Height);

            labelUnreadMessages.Region = new Region(path);
            labelUnreadMessages.BringToFront();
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

        // Search Users lives in Controls/SearchUsersControl
        private void buttonSearch_Click(object sender, EventArgs e)
        {
            DateConnect.Controls.SearchUsersControl.ShowInWindow(this, userID);
        }
    }
}
