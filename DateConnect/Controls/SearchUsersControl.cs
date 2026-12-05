using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace DateConnect.Controls
{
    // The Search Users page. A UserControl is a reusable block of controls
    // that can be placed inside any form (later: MainForm's content area).
    // The layout lives in SearchUsersControl.Designer.cs (partial class).
    public partial class SearchUsersControl : UserControl
    {
        private readonly int userID;

        public SearchUsersControl(int userID)
        {
            InitializeComponent();
            this.userID = userID;

            cmbGender.SelectedIndex = 0; // "Any"

            // Pressing Enter in any box runs the search
            foreach (TextBox box in new[] { txtSearch, txtAge, txtLocation, txtInterest })
            {
                box.KeyDown += SearchBox_KeyDown;
            }
        }

        // Temporary way to open the page until MainForm has a content area.
        // MainForm only needs one line: SearchUsersControl.ShowInWindow(this, userID);
        public static void ShowInWindow(IWin32Window owner, int userID)
        {
            using (Form window = new Form())
            {
                window.Text = "Search Users";
                window.Size = new Size(950, 650);
                window.StartPosition = FormStartPosition.CenterParent;
                window.Controls.Add(new SearchUsersControl(userID) { Dock = DockStyle.Fill });
                window.ShowDialog(owner);
            }
        }

        // Re-runs a saved search (used by Search History).
        // Fills the boxes so the user can see the criteria, then searches as if
        // they clicked Search - so the re-run is saved to history again.
        public void RunSearch(string? searchText, int? age, string? gender,
                              string? location, string? interests)
        {
            txtSearch.Text = searchText ?? "";
            txtAge.Text = age.HasValue ? age.Value.ToString() : "";
            txtLocation.Text = location ?? "";
            txtInterest.Text = interests ?? "";

            // History stores "no gender filter" as null
            string genderToSelect = string.IsNullOrWhiteSpace(gender) ? "Any" : gender;

            // A DropDownList can only show items in its list, so add an
            // unexpected saved value instead of silently dropping the filter
            if (!cmbGender.Items.Contains(genderToSelect))
            {
                cmbGender.Items.Add(genderToSelect);
            }

            cmbGender.SelectedItem = genderToSelect;

            SearchUsers();
        }

        private void buttonSearch_Click(object? sender, EventArgs e)
        {
            SearchUsers();
        }

        private void SearchBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // stop the "ding" sound
                SearchUsers();
            }
        }

        // Moved here from MainForm.SearchUsers()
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

            try
            {
                // Save search history (every search, even with zero results)
                SearchHistoryInfo historyInfo = new SearchHistoryInfo();
                historyInfo.SaveSearchHistory(userID, searchText, age, gender, location, interest);

                // Retrieve matching profiles (filtered in SQL)
                UserSearchInfo searchInfo = new UserSearchInfo();
                List<DatingProfile> profiles =
                    searchInfo.SearchProfiles(searchText, age, gender, location, interest);

                ShowResults(profiles);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed: " + ex.Message);
            }
        }

        private void ShowResults(List<DatingProfile> profiles)
        {
            // SuspendLayout stops the panel redrawing after every card
            flpSearchResults.SuspendLayout();

            // Dispose old cards so their window handles are freed
            while (flpSearchResults.Controls.Count > 0)
            {
                flpSearchResults.Controls[0].Dispose();
            }

            if (profiles.Count == 0)
            {
                labelResultCount.Text = "No profiles match your search.";
                flpSearchResults.Controls.Add(new Label
                {
                    Text = "No profiles match your search. Try fewer filters.",
                    AutoSize = true,
                    Font = new Font("Segoe UI", 11F, FontStyle.Italic),
                    ForeColor = Color.FromArgb(107, 13, 30),
                    Margin = new Padding(10)
                });
            }
            else
            {
                labelResultCount.Text = profiles.Count == 1
                    ? "1 profile found"
                    : profiles.Count + " profiles found";

                foreach (DatingProfile profile in profiles)
                {
                    flpSearchResults.Controls.Add(CreateProfileCard(profile));
                }
            }

            flpSearchResults.ResumeLayout();
        }

        // Simple card for now; View / Like / Message buttons come with the results-page design
        private Panel CreateProfileCard(DatingProfile profile)
        {
            Panel card = new Panel
            {
                Size = new Size(260, 130),
                Margin = new Padding(8),
                BackColor = Color.FromArgb(253, 244, 248),
                BorderStyle = BorderStyle.FixedSingle
            };

            card.Controls.Add(new Label
            {
                Text = profile.Name + ", " + profile.Age,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(107, 13, 30),
                Location = new Point(10, 8),
                Size = new Size(240, 25)
            });

            card.Controls.Add(new Label
            {
                Text = profile.Gender + " · " + profile.Location,
                Location = new Point(10, 36),
                Size = new Size(240, 22)
            });

            card.Controls.Add(new Label
            {
                Text = string.IsNullOrWhiteSpace(profile.Interests)
                    ? "No interests listed"
                    : "Interests: " + profile.Interests,
                ForeColor = Color.DimGray,
                Location = new Point(10, 62),
                Size = new Size(240, 58)
            });

            return card;
        }
    }
}
