using DateConnect.Forms;
using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;
using DateConnect.Models;
using System.Linq;
using System.Drawing;

namespace DateConnect
{
    public partial class MainForm : Form
    {
        private int userID;
        private LoginForm loginForm;
        public MainForm(int userID, LoginForm loginForm)
        {
            InitializeComponent();

            cmbGender.SelectedIndex = 0;

            btnApplyFilters.Click += btnApplyFilters_Click;
            btnClearFilters.Click += btnClearFilters_Click;

            pnlFilters.Visible = false;
            flpSearchResults.Visible = false;

            pnlSearchArea.BorderStyle = BorderStyle.None;
            pnlFilters.BorderStyle = BorderStyle.None;

            this.userID = userID;
            this.loginForm = loginForm;

            labelWelcome.Text = "Welcome!";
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
            int profileID = 0;

            string connectionString = @"Server=localhost;Database=DateConnectDB;Integrated Security=True;TrustServerCertificate=True;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT ProfileID FROM Profiles WHERE UserID = @UserID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);

                    object result = command.ExecuteScalar();

                    if (result != null)
                    {
                        profileID = Convert.ToInt32(result);
                    }
                }
            }
            return profileID;
        }

        private void buttonMessaging_Click(object sender, EventArgs e)
        {
            using (Messaging messagingForm = new Messaging(userID))
            {
                messagingForm.ShowDialog(this);
            }
        }

        private void buttonAskCupid_Click(object sender, EventArgs e)
        {
            ChatbotForm chatbotForm = new ChatbotForm(userID);
            chatbotForm.ShowDialog(this);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            SearchUsers();
        }


        private void SearchUsers()
        {
            flpSearchResults.Visible = true;
            flpSearchResults.Controls.Clear();

            // Get search criteria
            string searchText = txtSearch.Text.Trim();
            string ageText = txtAge.Text.Trim();
            string location = txtLocation.Text.Trim();
            string interest = txtInterest.Text.Trim();
            string gender = cmbGender.Text;

            // Validate age if entered
            int? age = null;

            if (!string.IsNullOrWhiteSpace(ageText))
            {
                if (!int.TryParse(ageText, out int enteredAge) || enteredAge <= 0)
                {
                    flpSearchResults.Controls.Add(new Label
                    {
                        Text = "Please enter a valid age.",
                        AutoSize = true,
                        Font = new Font("Segoe UI", 12),
                        Margin = new Padding(15)
                    });

                    return;
                }

                age = enteredAge;
            }

            // Save the search before checking for results
            DatabaseManager db = new DatabaseManager();

            db.SaveSearchHistory(
                userID,
                searchText,
                age,
                gender,
                location,
                interest
            );

            // Check whether any search criteria were entered
            bool hasSearchCriteria =
                !string.IsNullOrWhiteSpace(searchText) ||
                age.HasValue ||
                (gender != "Any" && !string.IsNullOrWhiteSpace(gender)) ||
                !string.IsNullOrWhiteSpace(location) ||
                !string.IsNullOrWhiteSpace(interest);

            if (!hasSearchCriteria)
            {
                flpSearchResults.Controls.Add(new Label
                {
                    Text = "Please enter what you want to search for.",
                    AutoSize = true,
                    Font = new Font("Segoe UI", 12),
                    Margin = new Padding(15)
                });

                return;
            }

            // Retrieve profiles from the database
            var profiles = db.GetAllProfiles();

            // Apply search filters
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
                 profile.Interests.ToLower().Contains(searchInterest))
            ).ToList();

            if (filteredProfiles.Count == 0)
            {
                flpSearchResults.Controls.Add(new Label
                {
                    Text = "No results match your search.",
                    AutoSize = true,
                    Font = new Font("Segoe UI", 12),
                    Margin = new Padding(15)
                });

                return;
            }

            // Display matching profiles
            foreach (var profile in filteredProfiles)
            {
                flpSearchResults.Controls.Add(CreateProfileCard(profile));
            }
        }


        private Panel CreateProfileCard(DatingProfile profile)
        {
            Panel card = new Panel
            {
                Width = 250,
                Height = 180,
                BackColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10)
            };

            Label name = new Label
            {
                Text = profile.Name,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(15, 15),
                AutoSize = true
            };

            Label age = new Label
            {
                Text = "Age: " + profile.Age,
                Location = new Point(15, 50),
                AutoSize = true
            };

            Label gender = new Label
            {
                Text = "Gender: " + profile.Gender,
                Location = new Point(15, 75),
                AutoSize = true
            };

            Label location = new Label
            {
                Text = "Location: " + profile.Location,
                Location = new Point(15, 100),
                AutoSize = true
            };

            Label interests = new Label
            {
                Text = "Interests: " + profile.Interests,
                Location = new Point(15, 125),
                AutoSize = true,
                MaximumSize = new Size(220, 0)
            };

            card.Controls.Add(name);
            card.Controls.Add(age);
            card.Controls.Add(gender);
            card.Controls.Add(location);
            card.Controls.Add(interests);

            return card;
        }

        private void btnFilters_Click(object sender, EventArgs e)
        {
            pnlFilters.Visible = !pnlFilters.Visible;
            pnlSearchArea.Height = pnlFilters.Visible ? 256 : 60;
            flpSearchResults.Top = pnlSearchArea.Bottom + 10;
        }

        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            txtAge.Clear();
            txtLocation.Clear();
            txtInterest.Clear();

            cmbGender.SelectedIndex = 0;
        }

        private void btnApplyFilters_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchUsers();
        }

        private void buttonSearchHistory_Click(object sender, EventArgs e)
        {
            using (SearchHistoryForm historyForm = new SearchHistoryForm(userID))
            {
                historyForm.ShowDialog(this);
            }
        }
    }
}
