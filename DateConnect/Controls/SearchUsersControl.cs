using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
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

        public event EventHandler? BackClicked;

        // Results are shown in batches: fewer cards on screen = smooth scrolling
        private const int BatchSize = 20;

        private readonly UserSearchInfo searchInfo = new UserSearchInfo();
        private readonly RoundedButton buttonShowMore = new RoundedButton();

        // Every search gets the next number. After an await, a different number
        // means a newer search has started, so the old results are ignored.
        private int searchNumber;

        private SearchCriteria? shownCriteria;   // the search "Show more" continues
        private int shownCount;
        private bool loadingMore;

        public SearchUsersControl(int userID)
        {
            InitializeComponent();
            ApplyTheme();
            this.userID = userID;

            // Clicking anywhere in the rounded search box puts the cursor in it
            roundedPanelSearchBox.Click += (sender, e) => txtSearch.Focus();
            labelSearchIcon.Click += (sender, e) => txtSearch.Focus();

            cmbGender.SelectedIndex = 0; // "Any"

            buttonShowMore.Font = SearchTheme.ButtonFont;
            buttonShowMore.Size = new Size(SearchTheme.Scale(220), SearchTheme.Scale(42));
            buttonShowMore.Margin = new Padding(SearchTheme.Scale(8), SearchTheme.Scale(12), 0, SearchTheme.Scale(12));
            buttonShowMore.Click += buttonShowMore_Click;
            SearchTheme.StyleSecondaryButton(buttonShowMore);

            // It isn't always in the list, so it must be freed separately
            Disposed += (sender, e) => buttonShowMore.Dispose();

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

        private async void buttonApplyFilters_Click(object? sender, EventArgs e)
        {
            await SearchUsersAsync();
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
                window.Size = SearchTheme.ScaleWindow(950, 650);
                window.MinimumSize = SearchTheme.ScaleWindow(750, 450);   // can't be squeezed until text overlaps
                window.StartPosition = FormStartPosition.CenterParent;
                window.Controls.Add(page);
                page.BackClicked += (sender, e) => window.Close();

                if (savedSearch != null)
                {
                    // Run it once the window is on screen
                    window.Shown += async (sender, e) => await page.RunSearchAsync(
                        savedSearch.SearchText, savedSearch.Age, savedSearch.Gender,
                        savedSearch.Location, savedSearch.Interests);
                }

                window.ShowDialog(owner);
            }
        }

        // Re-runs a saved search (used by Search History).
        // Fills the boxes so the user can see the criteria, then searches as if
        // they clicked Search - so the re-run is saved to history again.
        public async Task RunSearchAsync(string? searchText, int? age, string? gender,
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

            await SearchUsersAsync();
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

        // "async void" is only for event handlers: nothing waits for them
        private async void buttonSearch_Click(object? sender, EventArgs e)
        {
            await SearchUsersAsync();
        }

        private async void SearchBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // stop the "ding" sound
                await SearchUsersAsync();
            }
        }

        // Moved here from MainForm.SearchUsers()
        private async Task SearchUsersAsync()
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

            SearchCriteria criteria = new SearchCriteria(searchText, age, gender, location, interest);
            int number = ++searchNumber;

            labelResultsTitle.Text = "Searching...";
            labelResultCount.Text = "";

            try
            {
                // Save search history (every search, even with zero results)
                SearchHistoryInfo historyInfo = new SearchHistoryInfo();
                await historyInfo.SaveSearchHistoryAsync(userID, searchText, age, gender, location, interest);

                // Retrieve the first matching profiles (filtered in SQL)
                SearchResults results = await searchInfo.SearchProfilesAsync(criteria, 0, BatchSize);

                // While we waited, a newer search may have started or the page closed
                if (IsOutdated(number))
                {
                    return;
                }

                ShowResults(criteria, results);
            }
            catch (Exception ex)
            {
                if (IsOutdated(number))
                {
                    return;
                }

                labelResultsTitle.Text = "";
                MessageBox.Show("Search failed: " + ex.Message);
            }
        }

        private bool IsOutdated(int number)
        {
            return number != searchNumber || IsDisposed;
        }

        private void ShowResults(SearchCriteria criteria, SearchResults results)
        {
            shownCriteria = criteria;
            shownCount = 0;

            // Header: Results for "anna"  ·  7 profiles
            labelResultsTitle.Text = string.IsNullOrWhiteSpace(criteria.SearchText)
                ? "Results for your filters"
                : "Results for \"" + criteria.SearchText + "\"";

            // SuspendLayout stops the panel re-arranging after every card
            flpSearchResults.SuspendLayout();

            // Keep the Show more button; dispose the old cards so their
            // window handles are freed
            flpSearchResults.Controls.Remove(buttonShowMore);

            while (flpSearchResults.Controls.Count > 0)
            {
                flpSearchResults.Controls[0].Dispose();
            }

            if (results.Profiles.Count == 0)
            {
                flpSearchResults.Controls.Add(new Label
                {
                    Text = "No profiles match your search. Try fewer filters.",
                    AutoSize = true,
                    Font = SearchTheme.BodyFont,
                    ForeColor = SearchTheme.MutedText,
                    Margin = new Padding(10)
                });
            }

            AddCards(results);
            flpSearchResults.ResumeLayout();
            UpdateScrollRange();

            flpSearchResults.AutoScrollPosition = Point.Empty;   // a new search starts at the top
        }

        // Adds one batch of cards, then "Show more" if there are any left
        private void AddCards(SearchResults results)
        {
            List<Control> cards = new List<Control>();

            foreach (DatingProfile profile in results.Profiles)
            {
                // 1. create a card, 2. give it the profile, 3. listen to its buttons
                ProfileCardControl card = new ProfileCardControl();
                card.SetProfile(profile);

                card.ViewClicked += Card_ViewClicked;
                card.LikeClicked += Card_LikeClicked;
                card.MessageClicked += Card_MessageClicked;

                cards.Add(card);
            }

            // Adding them together is faster than one by one
            flpSearchResults.Controls.AddRange(cards.ToArray());
            shownCount += cards.Count;

            int left = cards.Count == 0 ? 0 : results.TotalCount - shownCount;

            // A "flow break" makes the next control start on a new line. Only
            // the last card needs one, so Show more gets its own line.
            foreach (Control control in flpSearchResults.Controls)
            {
                flpSearchResults.SetFlowBreak(control, left > 0 && cards.Count > 0 && control == cards[^1]);
            }

            if (left > 0)
            {
                buttonShowMore.Text = "Show more (" + left + " left)";

                if (buttonShowMore.Parent != flpSearchResults)
                {
                    flpSearchResults.Controls.Add(buttonShowMore);
                }

                flpSearchResults.Controls.SetChildIndex(buttonShowMore, flpSearchResults.Controls.Count - 1);
            }
            else
            {
                flpSearchResults.Controls.Remove(buttonShowMore);
            }

            string total = results.TotalCount == 1 ? "1 profile" : results.TotalCount + " profiles";
            labelResultCount.Text = left > 0 ? "Showing " + shownCount + " of " + total : total;

            // Place the count just after the title, whatever the title's width
            labelResultCount.Left = labelResultsTitle.Right + 8;
        }

        // When the scrollbar appears it narrows the list, so fewer cards may fit
        // on a line and the list gets longer. Laying it out once more makes the
        // scrollbar reach the new bottom (and the Show more button).
        private void UpdateScrollRange()
        {
            flpSearchResults.PerformLayout();
        }

        private async void buttonShowMore_Click(object? sender, EventArgs e)
        {
            SearchCriteria? criteria = shownCriteria;

            // A double click must not load twice. (A flag, not Enabled = false:
            // disabling the clicked button moves the focus, and the list jumps.)
            if (criteria == null || loadingMore)
            {
                return;
            }

            loadingMore = true;

            try
            {
                SearchResults results =
                    await searchInfo.SearchProfilesAsync(criteria, shownCount, BatchSize);

                // Another search's results are showing now: don't mix them
                if (!ReferenceEquals(criteria, shownCriteria) || IsDisposed)
                {
                    return;
                }

                // Stay where the user was. (AutoScrollPosition is read as a
                // negative number but has to be set as a positive one.)
                Point scroll = flpSearchResults.AutoScrollPosition;

                flpSearchResults.SuspendLayout();
                AddCards(results);
                flpSearchResults.ResumeLayout();
                UpdateScrollRange();

                flpSearchResults.AutoScrollPosition = new Point(-scroll.X, -scroll.Y);
            }
            catch (Exception ex)
            {
                if (ReferenceEquals(criteria, shownCriteria) && !IsDisposed)
                {
                    MessageBox.Show("Could not load more profiles: " + ex.Message);
                }
            }
            finally
            {
                loadingMore = false;
            }
        }

        // Placeholders: viewing, liking and messaging belong to teammates.
        // When their features are ready, only ViewProfileAsync and the two Card_
        // methods below change.
        private async void Card_ViewClicked(object? sender, DatingProfile profile)
        {
            await ViewProfileAsync(this, userID, profile);
        }

        // The ONE place a profile is "viewed", used by the result cards and by
        // Recently viewed on the history page. It saves the view (unless it's
        // the user's own profile or saving is off), then opens the profile.
        public static async Task ViewProfileAsync(IWin32Window owner, int userID, DatingProfile profile)
        {
            try
            {
                await new ProfileViewInfo().RecordViewAsync(userID, profile);
            }
            catch (Exception ex)
            {
                // Not being able to save the view shouldn't stop the user viewing
                MessageBox.Show(owner, "Could not save this view: " + ex.Message);
            }

            // The page may have been closed while the view was being saved
            if (owner is Control control && control.IsDisposed)
            {
                return;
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