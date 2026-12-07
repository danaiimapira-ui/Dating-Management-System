using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
        private bool showSearchBar = true;
        private const int CardsPerPage = 24;
        private List<DatingProfile> currentResults = new List<DatingProfile>();
        private int shownCount = 0;

        public event EventHandler? BackClicked;

        public SearchUsersControl(int userID)
        {
            InitializeComponent();
            ApplyTheme();
            this.userID = userID;

            // Clicking anywhere in the rounded search box puts the cursor in it
            roundedPanelSearchBox.Click += (sender, e) => txtSearch.Focus();
            labelSearchIcon.Click += (sender, e) => txtSearch.Focus();

            cmbGender.SelectedIndex = 0; // "Any"

            CreateFilterBoxes();
            flpSearchResults.Click += (sender, e) => CloseFilters();
            panelTop.Click += (sender, e) => CloseFilters();

            // Pressing Enter in any box runs the search
            foreach (TextBox box in new[] { txtSearch, txtAge, txtLocation, txtInterest })
            {
                box.KeyDown += SearchBox_KeyDown;
            }
        }

        // false when the main page's top-bar search box (NavSearchBar) is used
        // instead: the page's own name box is hidden, and Search and Filters
        // move left into its place. Search stays, to re-run after changing filters.
        // [DefaultValue(true)] tells the designer what "not changed" means.
        [Category("Behavior")]
        [Description("Show the page's own name search box.")]
        [DefaultValue(true)]
        public bool ShowSearchBar
        {
            get { return showSearchBar; }
            set
            {
                showSearchBar = value;
                roundedPanelSearchBox.Visible = value;

                buttonSearch.Left = value
                    ? roundedPanelSearchBox.Right + 12
                    : roundedPanelSearchBox.Left;
                buttonFilters.Left = buttonSearch.Right + 10;
            }
        }

        // All colours come from SearchTheme (the designer file has layout only)
        private void ApplyTheme()
        {
            BackColor = SearchTheme.PageBackground;
            panelTop.BackColor = SearchTheme.PageBackground;
            panelFilters.BackColor = SearchTheme.PageBackground;
            flpSearchResults.BackColor = SearchTheme.PageBackground;

            labelTitle.ForeColor = SearchTheme.Burgundy;
            labelResultsTitle.ForeColor = SearchTheme.Burgundy;
            labelResultCount.ForeColor = SearchTheme.MutedText;

            // Rounded search box, like User management
            roundedPanelSearchBox.BackColor = SearchTheme.CardBackground;
            roundedPanelSearchBox.BorderColor = SearchTheme.InputBorder;
            labelSearchIcon.BackColor = SearchTheme.CardBackground;
            labelSearchIcon.ForeColor = SearchTheme.MutedText;
            txtSearch.BackColor = SearchTheme.CardBackground;
            txtSearch.ForeColor = SearchTheme.Text;

            SearchTheme.StyleSecondaryButton(buttonBack);
            SearchTheme.StylePrimaryButton(buttonSearch);
            SearchTheme.StyleSecondaryButton(buttonFilters);

            foreach (Label label in new[] { labelAge, labelGender, labelLocation, labelInterest })
            {
                label.ForeColor = SearchTheme.Text;
            }

            StyleFilterPanel();
        }

        private void StyleFilterPanel()
        {
            panelFilters.BackColor = SearchTheme.CardBackground;
            panelFilters.BorderColor = SearchTheme.CardBorder;

            foreach (Label label in new[] { labelAge, labelGender, labelLocation, labelInterest })
            {
                label.ForeColor = SearchTheme.MutedText;
                label.BackColor = SearchTheme.CardBackground;
                label.Font = new Font("Segoe UI", 9F);
            }

            foreach (TextBox box in new[] { txtAge, txtLocation, txtInterest })
            {
                box.BackColor = SearchTheme.CardBackground;
                box.ForeColor = SearchTheme.Text;
                box.Font = new Font("Segoe UI", 10.2F);
            }

            cmbGender.BackColor = SearchTheme.CardBackground;
            cmbGender.ForeColor = SearchTheme.Text;
            cmbGender.Font = new Font("Segoe UI", 10.2F);

            txtLocation.PlaceholderText = "Port Louis";
            txtInterest.PlaceholderText = "Music";

            SearchTheme.StyleSecondaryButton(buttonClearFilters);
            SearchTheme.StylePrimaryButton(buttonApplyFilters);
            buttonClearFilters.CornerRadius = 8;
            buttonApplyFilters.CornerRadius = 8;

            buttonFilters.IconText = "\uE71C";
            UpdateFiltersButton();
        }

        private void CreateFilterBoxes()
        {
            foreach (TextBox box in new[] { txtAge, txtLocation, txtInterest })
            {
                RoundedPanel fieldBox = new RoundedPanel();
                fieldBox.CornerRadius = 8;
                fieldBox.BackColor = SearchTheme.CardBackground;
                fieldBox.BorderColor = SearchTheme.InputBorder;
                fieldBox.Bounds = new Rectangle(box.Left - 10, box.Top - 7, box.Width + 20, box.Height + 14);
                fieldBox.Cursor = Cursors.IBeam;
                fieldBox.Click += (sender, e) => box.Focus();
                panelFilters.Controls.Add(fieldBox);
                fieldBox.SendToBack();
            }
        }

        private void UpdateFiltersButton()
        {
            if (panelFilters.Visible)
            {
                buttonFilters.BackColor = SearchTheme.PaleHover;
                buttonFilters.ForeColor = SearchTheme.Burgundy;
                buttonFilters.BorderColor = SearchTheme.Burgundy;
                buttonFilters.HoverBackColor = SearchTheme.PaleHover;
            }
            else
            {
                SearchTheme.StyleSecondaryButton(buttonFilters);
            }
        }

        private void OpenFilters()
        {
            int left = Math.Max(12, buttonFilters.Right - panelFilters.Width);
            panelFilters.Location = new Point(left, panelTop.Top + buttonFilters.Bottom + 6);
            panelFilters.Visible = true;
            panelFilters.BringToFront();
            UpdateFiltersButton();
        }

        private void CloseFilters()
        {
            if (!panelFilters.Visible)
            {
                return;
            }

            panelFilters.Visible = false;
            UpdateFiltersButton();
        }

        private void buttonBack_Click(object? sender, EventArgs e)
        {
            BackClicked?.Invoke(this, EventArgs.Empty);
        }

        private void buttonClearFilters_Click(object? sender, EventArgs e)
        {
            txtAge.Text = "";
            txtLocation.Text = "";
            txtInterest.Text = "";
            cmbGender.SelectedItem = "Any";
        }

        private void buttonApplyFilters_Click(object? sender, EventArgs e)
        {
            SearchUsers();
        }

        // Temporary way to open the page until MainForm has a content area.
        // MainForm only needs one line: SearchUsersControl.ShowInWindow(this, userID);
        // savedSearch is optional ("= null"): MainForm's call without it still works.
        // Search History passes a saved search to re-run it with all its criteria.
        public static void ShowInWindow(IWin32Window owner, int userID,
                                        SearchHistory? savedSearch = null)
        {
            using (Form window = new Form())
            {
                SearchUsersControl page = new SearchUsersControl(userID) { Dock = DockStyle.Fill };

                window.Text = "Search Users";
                window.Size = new Size(950, 650);
                window.StartPosition = FormStartPosition.CenterParent;
                window.Controls.Add(page);
                page.BackClicked += (sender, e) => window.Close();

                if (savedSearch != null)
                {
                    // Run it once the window is on screen
                    window.Shown += (sender, e) => page.RunSearch(
                        savedSearch.SearchText, savedSearch.Age, savedSearch.Gender,
                        savedSearch.Location, savedSearch.Interests);
                }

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

        // Shows or hides the age / gender / location / interest boxes
        private void buttonFilters_Click(object? sender, EventArgs e)
        {
            if (panelFilters.Visible)
            {
                CloseFilters();
            }
            else
            {
                OpenFilters();
            }
        }

        // Runs whenever a filter box changes, so the button always shows
        // how many filters are set - even while the panel is hidden
        private void Filter_Changed(object? sender, EventArgs e)
        {
            int count = CountActiveFilters();
            buttonFilters.Text = count == 0 ? "Filters" : "Filters (" + count + ")";
        }

        private int CountActiveFilters()
        {
            int count = 0;

            if (!string.IsNullOrWhiteSpace(txtAge.Text)) count++;
            if (cmbGender.Text != "Any" && !string.IsNullOrWhiteSpace(cmbGender.Text)) count++;
            if (!string.IsNullOrWhiteSpace(txtLocation.Text)) count++;
            if (!string.IsNullOrWhiteSpace(txtInterest.Text)) count++;

            return count;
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

            CloseFilters();

            try
            {
                // Save search history (every search, even with zero results)
                SearchHistoryInfo historyInfo = new SearchHistoryInfo();
                historyInfo.SaveSearchHistory(userID, searchText, age, gender, location, interest);

                // Retrieve matching profiles (filtered in SQL)
                UserSearchInfo searchInfo = new UserSearchInfo();
                List<DatingProfile> profiles =
                    searchInfo.SearchProfiles(searchText, age, gender, location, interest);

                ShowResults(searchText, profiles);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed: " + ex.Message);
            }
        }

        private void ShowResults(string searchText, List<DatingProfile> profiles)
        {
            // Header: Results for "anna"  ·  7 profiles
            labelResultsTitle.Text = string.IsNullOrWhiteSpace(searchText)
                ? "Results for your filters"
                : "Results for \"" + searchText + "\"";

            labelResultCount.Text = profiles.Count == 1
                ? "1 profile"
                : profiles.Count + " profiles";

            // Place the count just after the title, whatever the title's width
            labelResultCount.Left = labelResultsTitle.Right + 8;

            // SuspendLayout stops the panel re-arranging after every card
            flpSearchResults.SuspendLayout();

            // Dispose old cards so their window handles and photos are freed
            while (flpSearchResults.Controls.Count > 0)
            {
                flpSearchResults.Controls[0].Dispose();
            }

            if (profiles.Count == 0)
            {
                flpSearchResults.Controls.Add(new Label
                {
                    Text = "No profiles match your search. Try fewer filters.",
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10.2F, FontStyle.Regular),
                    ForeColor = SearchTheme.MutedText,
                    Margin = new Padding(10)
                });
            }

            currentResults = profiles;
            shownCount = 0;
            AddNextCards();

            flpSearchResults.ResumeLayout();
        }

        private void AddNextCards()
        {
            int end = Math.Min(shownCount + CardsPerPage, currentResults.Count);

            for (int index = shownCount; index < end; index++)
            {
                // 1. create a card, 2. give it the profile, 3. listen to its buttons,
                // 4. add it - the FlowLayoutPanel positions it automatically
                ProfileCardControl card = new ProfileCardControl();
                card.SetProfile(currentResults[index]);

                card.ViewClicked += Card_ViewClicked;
                card.LikeClicked += Card_LikeClicked;
                card.MessageClicked += Card_MessageClicked;

                flpSearchResults.Controls.Add(card);
            }

            shownCount = end;

            if (shownCount < currentResults.Count)
            {
                RoundedButton showMoreButton = new RoundedButton();
                showMoreButton.Text = "Show more (" + (currentResults.Count - shownCount) + " left)";
                showMoreButton.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
                showMoreButton.Size = new Size(280, 42);
                showMoreButton.Margin = new Padding(8, 8, 8, 16);
                SearchTheme.StyleSecondaryButton(showMoreButton);
                showMoreButton.Click += ShowMoreButton_Click;
                flpSearchResults.Controls.Add(showMoreButton);
                flpSearchResults.SetFlowBreak(showMoreButton, true);
            }
        }

        private void ShowMoreButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Control showMoreButton)
            {
                return;
            }

            BeginInvoke(new Action(() =>
            {
                flpSearchResults.SuspendLayout();
                flpSearchResults.Controls.Remove(showMoreButton);
                showMoreButton.Dispose();
                AddNextCards();
                flpSearchResults.ResumeLayout();
            }));
        }

        // Placeholders: viewing, liking and messaging belong to teammates.
        // When their features are ready, only ViewProfile and the two Card_
        // methods below change.
        private void Card_ViewClicked(object? sender, DatingProfile profile)
        {
            ViewProfile(this, userID, profile);
        }

        // The ONE place a profile is "viewed", used by the result cards and by
        // Recently viewed on the history page. It saves the view (unless it's
        // the user's own profile or saving is off), then opens the profile.
        public static void ViewProfile(IWin32Window owner, int userID, DatingProfile profile)
        {
            try
            {
                new ProfileViewInfo().RecordView(userID, profile);
            }
            catch (Exception ex)
            {
                // Not being able to save the view shouldn't stop the user viewing
                MessageBox.Show(owner, "Could not save this view: " + ex.Message);
            }

            ViewProfileForm.ShowForUser(owner, userID, profile.ProfileID);
        }

        private void Card_LikeClicked(object? sender, DatingProfile profile)
        {
            MessageBox.Show("You liked " + profile.Name + " - coming soon.", "Like");
        }

        private void Card_MessageClicked(object? sender, DatingProfile profile)
        {
            MessageBox.Show("Message " + profile.Name + " - coming soon.", "Message");
        }
    }
}