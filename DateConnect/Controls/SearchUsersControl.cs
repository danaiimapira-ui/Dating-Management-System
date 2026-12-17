using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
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
        private readonly MatchStateInfo matchInfo = new MatchStateInfo();
        private readonly RoundedButton buttonShowMore = new RoundedButton();

        // Every search gets the next number. After an await, a different number
        // means a newer search has started, so the old results are ignored.
        private int searchNumber;

        private SearchCriteria? shownCriteria;   // the search "Show more" continues
        private int shownCount;
        private bool loadingMore;
        private bool openingMessages;

        private const string AnyGender = "Any";
        private string selectedGender = AnyGender;
        private ClickOutsideFilter? clickFilter;   // while the filter card is open
        private RoundedButton filtersButton;

        public SearchUsersControl(int userID)
        {
            InitializeComponent();
            filtersButton = buttonFilters;
            ApplyTheme();
            this.userID = userID;

            // Clicking anywhere in the rounded search box puts the cursor in it
            roundedPanelSearchBox.Click += (sender, e) => txtSearch.Focus();
            labelSearchIcon.Click += (sender, e) => txtSearch.Focus();

            foreach (string gender in new[] { AnyGender, "Male", "Female", "Other", "Prefer not to say" })
            {
                AddGenderChip(gender);
            }

            SelectGender(AnyGender);

            // Clicking anywhere in a rounded filter box puts the cursor in it
            boxAge.Click += (sender, e) => txtAge.Focus();
            boxLocation.Click += (sender, e) => txtLocation.Focus();
            boxInterest.Click += (sender, e) => txtInterest.Focus();

            buttonShowMore.Font = SearchTheme.ButtonFont;
            buttonShowMore.Size = new Size(SearchTheme.Scale(220), SearchTheme.Scale(42));
            buttonShowMore.Margin = new Padding(SearchTheme.Scale(8), SearchTheme.Scale(12), 0, SearchTheme.Scale(12));
            buttonShowMore.Click += buttonShowMore_Click;
            SearchTheme.StyleSecondaryButton(buttonShowMore);

            // It isn't always in the list, so it must be freed separately
            Disposed += (sender, e) => buttonShowMore.Dispose();
            Disposed += (sender, e) => RemoveClickFilter();

            // Pressing Enter in any box runs the search
            foreach (TextBox box in new[] { txtSearch, txtAge, txtLocation, txtInterest })
            {
                box.KeyDown += SearchBox_KeyDown;
            }
        }

        // false when the main page's top-bar search box (NavSearchBar) is used
        // instead: the page's own name box and Search button are hidden (Apply
        // in the filter card searches), and Filters moves left into their place.
        // [DefaultValue(true)] tells the designer what "not changed" means.
        [Category("Behavior")]
        [Description("Show the page's own name search box.")]
        [DefaultValue(true)]
        public bool ShowSearchBar
        {
            get { return showSearchBar; }
            set
            {
                if (value == showSearchBar)
                {
                    return;
                }

                showSearchBar = value;
                roundedPanelSearchBox.Visible = value;
                buttonSearch.Visible = value;
                buttonFilters.Visible = value;

                int rowHeight = roundedPanelSearchBox.Bottom - buttonBack.Bottom;
                int move = value ? rowHeight : -rowHeight;

                labelResultsTitle.Top += move;
                labelResultCount.Top += move;
                panelTop.Height += move;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SearchText
        {
            get { return txtSearch.Text; }
            set { txtSearch.Text = value; }
        }

        [Browsable(false)]
        public int ActiveFilterCount => CountActiveFilters();

        public void UseFiltersButton(RoundedButton button)
        {
            filtersButton = button;
            button.IconText = "";
            button.DrawSlidersIcon = true;
            UpdateFiltersButton();
            Filter_Changed(this, EventArgs.Empty);
        }

        public void ToggleFilters()
        {
            buttonFilters_Click(this, EventArgs.Empty);
        }

        public async Task SearchForAsync(string searchText)
        {
            txtSearch.Text = searchText;
            await SearchUsersAsync();
        }

        // All colours come from SearchTheme (the designer file has layout only)
        private void ApplyTheme()
        {
            BackColor = SearchTheme.PageBackground;
            panelTop.BackColor = SearchTheme.PageBackground;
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

            StyleFilterPanel();
        }

        private void StyleFilterPanel()
        {
            panelFilters.BackColor = SearchTheme.CardBackground;
            panelFilters.BorderColor = SearchTheme.CardBorder;

            // RoundedButtons paint their corners in their parent's colour, so
            // the panels inside the card need the card's colour too
            foreach (Panel panel in new Panel[] { tableFilters, flpGender, flpFilterButtons })
            {
                panel.BackColor = SearchTheme.CardBackground;
            }

            foreach (Label label in new[] { labelAge, labelGender, labelLocation, labelInterest })
            {
                label.ForeColor = SearchTheme.MutedText;
                label.BackColor = SearchTheme.CardBackground;
                label.Font = SearchTheme.CardTextFont;
            }

            foreach (RoundedPanel box in new[] { boxAge, boxLocation, boxInterest })
            {
                box.BackColor = SearchTheme.CardBackground;
                box.BorderColor = SearchTheme.InputBorder;
            }

            foreach (TextBox box in new[] { txtAge, txtLocation, txtInterest })
            {
                box.BackColor = SearchTheme.CardBackground;
                box.ForeColor = SearchTheme.Text;
            }

            buttonClearFilters.Font = SearchTheme.CardButtonFont;
            buttonApplyFilters.Font = SearchTheme.CardButtonFont;
            SearchTheme.StyleSecondaryButton(buttonClearFilters);
            SearchTheme.StylePrimaryButton(buttonApplyFilters);

            buttonFilters.IconText = "";
            buttonFilters.DrawSlidersIcon = true;
            UpdateFiltersButton();
        }

        // ---- Gender chips: like radio buttons, exactly one is selected ----

        private void AddGenderChip(string gender)
        {
            RoundedButton chip = new RoundedButton
            {
                Text = gender,
                Font = SearchTheme.CardButtonFont,
                Margin = new Padding(0, 0, SearchTheme.Scale(6), SearchTheme.Scale(6))
            };

            // As wide as its text, with round ends
            chip.Size = new Size(
                TextRenderer.MeasureText(gender, chip.Font).Width + SearchTheme.Scale(20),
                SearchTheme.Scale(34));

            chip.Click += (sender, e) => SelectGender(gender);
            flpGender.Controls.Add(chip);
        }

        private void SelectGender(string gender)
        {
            selectedGender = gender;

            foreach (RoundedButton chip in flpGender.Controls.OfType<RoundedButton>())
            {
                if (chip.Text == gender)
                {
                    SearchTheme.StylePrimaryButton(chip);
                }
                else
                {
                    SearchTheme.StyleSecondaryButton(chip);
                    chip.ForeColor = SearchTheme.Burgundy;
                }

                chip.CornerRadius = SearchTheme.Scale(SearchTheme.PillCornerRadius);
            }

            Filter_Changed(this, EventArgs.Empty);
        }

        private void UpdateFiltersButton()
        {
            if (panelFilters.Visible)
            {
                filtersButton.BackColor = SearchTheme.PaleHover;
                filtersButton.ForeColor = SearchTheme.Burgundy;
                filtersButton.BorderColor = SearchTheme.Burgundy;
                filtersButton.HoverBackColor = SearchTheme.PaleHover;
            }
            else
            {
                SearchTheme.StyleSecondaryButton(filtersButton);
                filtersButton.ForeColor = SearchTheme.Burgundy;
            }
        }

        private void OpenFilters()
        {
            // As high as its contents (the chips may need two lines)
            panelFilters.Height = tableFilters.PreferredSize.Height + panelFilters.Padding.Vertical;

            // Its right edge lines up with the button's, but it stays on the page
            Rectangle button = RectangleToClient(filtersButton.RectangleToScreen(filtersButton.ClientRectangle));
            int gap = SearchTheme.Scale(6);

            int left = button.Right - panelFilters.Width;
            left = Math.Min(left, ClientSize.Width - panelFilters.Width - gap);
            left = Math.Max(left, roundedPanelSearchBox.Left);

            int top = Math.Max(button.Bottom + gap, gap);

            panelFilters.Location = new Point(left, top);
            panelFilters.Visible = true;
            panelFilters.BringToFront();
            UpdateFiltersButton();
            txtAge.Focus();

            if (clickFilter == null)
            {
                // A click on the Filters button itself isn't "outside": its own
                // Click handler closes the card
                clickFilter = new ClickOutsideFilter(CloseFilters,
                    () => new Control?[] { panelFilters, filtersButton });
                Application.AddMessageFilter(clickFilter);
            }
        }

        private void CloseFilters()
        {
            RemoveClickFilter();

            if (!panelFilters.Visible)
            {
                return;
            }

            panelFilters.Visible = false;
            UpdateFiltersButton();
        }

        private void RemoveClickFilter()
        {
            if (clickFilter != null)
            {
                Application.RemoveMessageFilter(clickFilter);
                clickFilter = null;
            }
        }

        // Called for every key pressed on this page, whichever control has the
        // focus. Returning true means "handled".
        protected override bool ProcessCmdKey(ref System.Windows.Forms.Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape && panelFilters.Visible)
            {
                CloseFilters();
                filtersButton.Focus();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void buttonBack_Click(object? sender, EventArgs e)
        {
            BackClicked?.Invoke(this, EventArgs.Empty);
        }

        // With a name: search again without filters. Without one there is nothing
        // left to search for, so the results are emptied too.
        private async void buttonClearFilters_Click(object? sender, EventArgs e)
        {
            txtAge.Text = "";
            txtLocation.Text = "";
            txtInterest.Text = "";
            SelectGender(AnyGender);

            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                await SearchUsersAsync();
                return;
            }

            searchNumber++;   // ignore a search that is still loading
            shownCriteria = null;
            labelResultsTitle.Text = "";
            labelResultCount.Text = "";

            flpSearchResults.SuspendLayout();
            RemoveCards();
            flpSearchResults.ResumeLayout();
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
            string genderToSelect = string.IsNullOrWhiteSpace(gender) ? AnyGender : gender;

            // Add a chip for an unexpected saved value, instead of silently
            // dropping the filter
            if (!flpGender.Controls.OfType<RoundedButton>().Any(chip => chip.Text == genderToSelect))
            {
                AddGenderChip(genderToSelect);
            }

            SelectGender(genderToSelect);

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
            filtersButton.Text = count == 0 ? "Filters" : "Filters (" + count + ")";
        }

        private int CountActiveFilters()
        {
            int count = 0;

            if (!string.IsNullOrWhiteSpace(txtAge.Text)) count++;
            if (selectedGender != AnyGender) count++;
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
            string gender = selectedGender;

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
                gender != AnyGender ||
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
                SearchResults results = await searchInfo.SearchProfilesAsync(criteria, 0, BatchSize, userID);
                MatchStates states = await matchInfo.GetStatesAsync(userID);

                // While we waited, a newer search may have started or the page closed
                if (IsOutdated(number))
                {
                    return;
                }

                ShowResults(criteria, results, states);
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

        private void ShowResults(SearchCriteria criteria, SearchResults results, MatchStates states)
        {
            shownCriteria = criteria;
            shownCount = 0;

            // Header: Results for "anna"  ·  7 profiles
            labelResultsTitle.Text = string.IsNullOrWhiteSpace(criteria.SearchText)
                ? "Results for your filters"
                : "Results for \"" + criteria.SearchText + "\"";

            // SuspendLayout stops the panel re-arranging after every card
            flpSearchResults.SuspendLayout();

            RemoveCards();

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

            AddCards(results, states);
            flpSearchResults.ResumeLayout();
            UpdateScrollRange();

            flpSearchResults.AutoScrollPosition = Point.Empty;   // a new search starts at the top
        }

        // Keeps the Show more button for later; disposes the cards so their
        // window handles are freed
        private void RemoveCards()
        {
            flpSearchResults.Controls.Remove(buttonShowMore);

            while (flpSearchResults.Controls.Count > 0)
            {
                flpSearchResults.Controls[0].Dispose();
            }
        }

        // Adds one batch of cards, then "Show more" if there are any left
        private void AddCards(SearchResults results, MatchStates states)
        {
            List<Control> cards = new List<Control>();

            foreach (DatingProfile profile in results.Profiles)
            {
                // 1. create a card, 2. give it the profile, 3. listen to its buttons
                ProfileCardControl card = new ProfileCardControl();
                card.SetProfile(profile);
                card.SetMatchState(states.GetState(profile));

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
                    await searchInfo.SearchProfilesAsync(criteria, shownCount, BatchSize, userID);
                MatchStates states = await matchInfo.GetStatesAsync(userID);

                // Another search's results are showing now: don't mix them
                if (!ReferenceEquals(criteria, shownCriteria) || IsDisposed)
                {
                    return;
                }

                // Stay where the user was. (AutoScrollPosition is read as a
                // negative number but has to be set as a positive one.)
                Point scroll = flpSearchResults.AutoScrollPosition;

                flpSearchResults.SuspendLayout();
                AddCards(results, states);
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

        // ---- View, Like and Message: these use my teammates' features ----

        private async void Card_ViewClicked(object? sender, DatingProfile profile)
        {
            await ViewProfileAsync(this, userID, profile);
            await RefreshMatchStatesAsync();   // the profile page can like or unmatch too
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

        // People whose like is being saved now, so a double click can't like twice
        private readonly HashSet<int> likesInProgress = new HashSet<int>();

        private async void Card_LikeClicked(object? sender, DatingProfile profile)
        {
            // Add returns false if it was already in the set
            if (!likesInProgress.Add(profile.UserID))
            {
                return;
            }

            try
            {
                (bool sent, string message) = await matchInfo.LikeAsync(userID, profile.UserID);

                MatchStates states = await matchInfo.GetStatesAsync(userID);

                if (IsDisposed)
                {
                    return;
                }

                ShowMatchStates(states);

                // A normal like needs no message: the button now says "Liked"
                if (!sent || states.GetState(profile) == CardMatchState.Matched)
                {
                    MessageBox.Show(this, message, "Like", MessageBoxButtons.OK,
                        sent ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    MessageBox.Show(this, "Could not save your like: " + ex.Message);

                    // The like itself may have been saved before the error
                    await RefreshMatchStatesAsync();
                }
            }
            finally
            {
                likesInProgress.Remove(profile.UserID);
            }
        }

        // Only matches can message. MessagingForm doesn't check this itself, so
        // it's checked here, with fresh data: they may have unmatched meanwhile.
        private async void Card_MessageClicked(object? sender, DatingProfile profile)
        {
            if (openingMessages)
            {
                return;   // a double click must not open two windows
            }

            openingMessages = true;

            try
            {
                MatchStates states = await matchInfo.GetStatesAsync(userID);

                if (IsDisposed)
                {
                    return;
                }

                ShowMatchStates(states);

                switch (states.GetState(profile))
                {
                    case CardMatchState.Matched:
                        using (MessagingForm messagingForm = new MessagingForm(userID, profile.UserID, profile.Name))
                        {
                            messagingForm.ShowDialog(this);
                        }

                        await RefreshMatchStatesAsync();   // they can be unmatched from there
                        break;

                    case CardMatchState.Liked:
                        ShowMatchFirst("You can message " + profile.Name + " once they like you back.");
                        break;

                    case CardMatchState.LikedYou:
                        ShowMatchFirst(profile.Name + " likes you! Like them back to start messaging.");
                        break;

                    default:
                        ShowMatchFirst("Like " + profile.Name + ", and you can message once they like you back.");
                        break;
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    MessageBox.Show(this, "Could not open the conversation: " + ex.Message);
                }
            }
            finally
            {
                openingMessages = false;
            }
        }

        private void ShowMatchFirst(string explanation)
        {
            MessageBox.Show(this, explanation, "Match first to message",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Updates the buttons of every card on the page
        private void ShowMatchStates(MatchStates states)
        {
            foreach (ProfileCardControl card in flpSearchResults.Controls.OfType<ProfileCardControl>())
            {
                if (card.Profile != null)
                {
                    card.SetMatchState(states.GetState(card.Profile));
                }
            }
        }

        private async Task RefreshMatchStatesAsync()
        {
            if (IsDisposed)
            {
                return;
            }

            try
            {
                MatchStates states = await matchInfo.GetStatesAsync(userID);

                if (!IsDisposed)
                {
                    ShowMatchStates(states);
                }
            }
            catch (Exception)
            {
                // The buttons just stay as they were. Like and Message check
                // the database again anyway.
            }
        }
    }
}