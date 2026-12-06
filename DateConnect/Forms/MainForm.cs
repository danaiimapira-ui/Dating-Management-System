using DateConnect.Data;
using DateConnect.Forms;
using DateConnect.Matching;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DateConnect.Models;

namespace DateConnect
{
    public partial class MainForm : Form
    {
        private int userID;
        private LoginForm loginForm;
        private Button buttonNotification = null!;
        private Label labelNotificationCount = null!;
        private System.Windows.Forms.Timer notificationCountTimer = null!;
        public MainForm(int userID, LoginForm loginForm)
        {
            InitializeComponent();
            this.userID = userID;
            this.loginForm = loginForm;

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

            // Stop the timer when MainForm closes
            FormClosed += (s, e) =>
            {
                notificationCountTimer.Stop();
                notificationCountTimer.Dispose();
            };
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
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

        private void SearchUsers()
        {
            // Get search criteria
            string searchText = txtSearch.Text.Trim();
            string ageText = txtAge.Text.Trim();
            string location = txtLocation.Text.Trim();
            string interest = txtInterest.Text.Trim();
            string gender = cmbGender.Text;

            // Validate age
            int? age = null;

            if (!string.IsNullOrWhiteSpace(ageText))
            {
                if (!int.TryParse(ageText, out int enteredAge) || enteredAge <= 0)
                {
                    MessageBox.Show("Please enter a valid age.");
                    return;
                }

                age = enteredAge;
            }

            // Check whether any search criteria were entered
            bool hasSearchCriteria =
                !string.IsNullOrWhiteSpace(searchText) ||
                age.HasValue ||
                (gender != "Any" && !string.IsNullOrWhiteSpace(gender)) ||
                !string.IsNullOrWhiteSpace(location) ||
                !string.IsNullOrWhiteSpace(interest);

            if (!hasSearchCriteria)
            {
                MessageBox.Show("Please enter what you want to search for.");
                return;
            }

            // Save search history
            SearchHistoryInfo historyInfo = new SearchHistoryInfo();

            historyInfo.SaveSearchHistory(userID, searchText, age, gender, location, interest
            );

            // Retrieve profiles
            using (DateConnectDbContext context = new DateConnectDbContext())
            {
                var profiles = context.Profiles.ToList();

                string search = searchText.ToLower();
                string searchLocation = location.ToLower();
                string searchInterest = interest.ToLower();

                var filteredProfiles = profiles.Where(profile =>
                    (string.IsNullOrEmpty(search) ||
                     profile.Name.ToLower().Contains(search)) &&

                    (!age.HasValue || profile.Age == age.Value) &&

                    (gender == "Any" || profile.Gender == gender) &&

                    (string.IsNullOrEmpty(searchLocation) ||
                     profile.Location.ToLower().Contains(searchLocation)) &&

                    (string.IsNullOrEmpty(searchInterest) ||
                     (profile.Interests ?? "").ToLower().Contains(searchInterest))
                ).ToList();

                MessageBox.Show("Profiles found: " + filteredProfiles.Count);
            }
        }

        private void LoadUnreadNotificationCount()
        {
            try
            {
                using (DateConnectDbContext context =
                    new DateConnectDbContext())
                {
                    int unreadCount = context.Notifications.Count(
                        notification =>
                            notification.UserID == userID &&
                            !notification.IsRead);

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

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            SearchUsers();
        }
    }
}
