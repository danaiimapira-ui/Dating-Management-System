using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DateConnect.Controls
{
    // The Search History page with three tabs:
    //   All             - "Recently viewed" (last 5 profiles), then searches by date
    //   Searches        - saved searches grouped by date, newest first
    //   Viewed profiles - every viewed profile grouped by date, newest first
    // It raises events (SearchSelected, ProfileSelected, BackClicked); whoever
    // hosts this control decides what they do (SearchHistoryForm now,
    // SearchNavigator later).
    public partial class SearchHistoryControl : UserControl
    {
        public const string GroupToday = "Today";
        public const string GroupYesterday = "Yesterday";
        public const string GroupThisWeek = "Earlier this week";
        public const string GroupOlder = "Older";

        private const int RecentlyViewedOnAllTab = 5;

        // An enum is a fixed list of named choices: the tab can only be one of these
        private enum HistoryTab { All, Searches, Viewed }

        private readonly int userID;
        private readonly SearchHistoryInfo historyInfo = new SearchHistoryInfo();
        private readonly ProfileViewInfo viewInfo = new ProfileViewInfo();

        private HistoryTab currentTab = HistoryTab.All;

        // Goes up with every load; see LoadHistoryAsync
        private int loadNumber;

        // True while the checkboxes are filled from the database, so their
        // CheckedChanged events don't save the values straight back
        private bool loadingSettings;

        public event EventHandler<SearchHistory>? SearchSelected;
        public event EventHandler<DatingProfile>? ProfileSelected;
        public event EventHandler? BackClicked;

        public SearchHistoryControl(int userID)
        {
            InitializeComponent();
            this.userID = userID;
            ApplyTheme();

            LoadPage();
        }

        // A constructor can't use await, so the first load is done here: the
        // page appears straight away and fills in when the database answers
        private async void LoadPage()
        {
            await LoadSettingsAsync();

            try
            {
                // "Delete history older than 30 days" is applied when the page opens
                await historyInfo.ApplyAutoClearAsync(userID);
            }
            catch (Exception ex)
            {
                if (!IsDisposed) MessageBox.Show("Could not remove old history: " + ex.Message);
            }

            await LoadHistoryAsync();
        }

        private void ApplyTheme()
        {
            BackColor = SearchTheme.PageBackground;
            panelTop.BackColor = SearchTheme.PageBackground;
            panelSettings.BackColor = SearchTheme.PageBackground;
            flpHistory.BackColor = SearchTheme.PageBackground;

            labelTitle.ForeColor = SearchTheme.Burgundy;
            labelSubtitle.ForeColor = SearchTheme.MutedText;

            checkSaveHistory.ForeColor = SearchTheme.Text;
            checkAutoClear.ForeColor = SearchTheme.Text;

            SearchTheme.StyleSecondaryButton(buttonBack);
            SearchTheme.StyleSecondaryButton(buttonSettings);
            SearchTheme.StyleSecondaryButton(buttonClearAll);

            UpdateTabStyles();
        }

        // The selected tab is filled burgundy, the others are white
        private void UpdateTabStyles()
        {
            StyleTab(buttonTabAll, currentTab == HistoryTab.All);
            StyleTab(buttonTabSearches, currentTab == HistoryTab.Searches);
            StyleTab(buttonTabViewed, currentTab == HistoryTab.Viewed);
        }

        private static void StyleTab(RoundedButton tab, bool selected)
        {
            if (selected)
            {
                SearchTheme.StylePrimaryButton(tab);
            }
            else
            {
                SearchTheme.StyleSecondaryButton(tab);
            }

            tab.CornerRadius = SearchTheme.Scale(SearchTheme.PillCornerRadius);
        }

        private async void buttonTabAll_Click(object? sender, EventArgs e) => await SelectTabAsync(HistoryTab.All);
        private async void buttonTabSearches_Click(object? sender, EventArgs e) => await SelectTabAsync(HistoryTab.Searches);
        private async void buttonTabViewed_Click(object? sender, EventArgs e) => await SelectTabAsync(HistoryTab.Viewed);

        private async Task SelectTabAsync(HistoryTab tab)
        {
            currentTab = tab;
            UpdateTabStyles();
            await LoadHistoryAsync();
        }

        private void buttonBack_Click(object? sender, EventArgs e)
        {
            BackClicked?.Invoke(this, EventArgs.Empty);
        }

        // (Re)loads the current tab from the database. Public so the host can
        // refresh it, e.g. after a re-run search or a view has been saved.
        // The old rows stay until the new ones are ready.
        public async Task LoadHistoryAsync()
        {
            if (IsDisposed)
            {
                return;
            }

            int number = ++loadNumber;

            HistoryTab tab = currentTab;   // the user may switch tab while we wait
            List<SearchHistory> searches = new List<SearchHistory>();
            List<ViewedProfile> viewed = new List<ViewedProfile>();

            try
            {
                if (tab != HistoryTab.Viewed)
                {
                    searches = await historyInfo.GetDistinctSearchesAsync(userID);   // newest first
                }

                if (tab != HistoryTab.Searches)
                {
                    int? max = tab == HistoryTab.All ? RecentlyViewedOnAllTab : null;
                    viewed = await viewInfo.GetRecentlyViewedAsync(userID, max);  // newest first
                }
            }
            catch (Exception ex)
            {
                if (number == loadNumber && !IsDisposed)
                {
                    MessageBox.Show("Could not load search history: " + ex.Message);
                }

                return;
            }

            // A newer load has started (e.g. another tab), or the page closed
            if (number != loadNumber || IsDisposed)
            {
                return;
            }

            flpHistory.SuspendLayout();

            // Dispose old rows and headings so their window handles are freed
            while (flpHistory.Controls.Count > 0)
            {
                flpHistory.Controls[0].Dispose();
            }

            bool hasHistory = searches.Count > 0 || viewed.Count > 0;

            // Hidden rather than disabled: RoundedButton looks the same when disabled
            buttonClearAll.Visible = hasHistory;
            UpdateSubtitle();

            if (!hasHistory)
            {
                flpHistory.Controls.Add(new Label
                {
                    Text = GetEmptyMessage(),
                    AutoSize = true,
                    Font = SearchTheme.BodyFont,
                    ForeColor = SearchTheme.MutedText,
                    Margin = new Padding(0, 12, 0, 0)
                });
            }

            DateTime now = DateTime.Now;

            if (currentTab == HistoryTab.All)
            {
                // No date headings here, so the time text says the day itself
                if (viewed.Count > 0)
                {
                    flpHistory.Controls.Add(CreateSectionHeading("Recently viewed"));

                    foreach (ViewedProfile profile in viewed)
                    {
                        flpHistory.Controls.Add(
                            CreateViewedRow(profile, FormatTimeWithDay(profile.LastViewedAt, now)));
                    }
                }

                if (searches.Count > 0)
                {
                    flpHistory.Controls.Add(CreateSectionHeading("Searches"));
                    AddWithDateHeadings(searches, search => search.SearchDate, CreateSearchRow, now);
                }
            }
            else if (currentTab == HistoryTab.Searches)
            {
                AddWithDateHeadings(searches, search => search.SearchDate, CreateSearchRow, now);
            }
            else
            {
                AddWithDateHeadings(viewed, profile => profile.LastViewedAt, CreateViewedRow, now);
            }

            FitRowsToWidth();
            flpHistory.ResumeLayout();
        }

        // Adds rows under Today / Yesterday / ... headings. The items are already
        // newest first, so each heading appears once, in order: add one whenever
        // the group changes.
        // <T> makes this "generic": the same method works for searches and for
        // viewed profiles. Func<T, DateTime> is a small method passed in as a
        // value ("how to get the date of one item").
        private void AddWithDateHeadings<T>(List<T> items, Func<T, DateTime> getDate,
                                            Func<T, string, Control> createRow, DateTime now)
        {
            string? currentGroup = null;

            foreach (T item in items)
            {
                DateTime date = getDate(item);
                string group = GetDateGroup(date, now);

                if (group != currentGroup)
                {
                    flpHistory.Controls.Add(CreateGroupHeading(group));
                    currentGroup = group;
                }

                flpHistory.Controls.Add(createRow(item, FormatTime(date, group)));
            }
        }

        private Control CreateSearchRow(SearchHistory search, string timeText)
        {
            SearchHistoryRowControl row = new SearchHistoryRowControl();
            row.SetSearch(search, timeText);
            row.RowClicked += SearchRow_RowClicked;
            row.DeleteClicked += SearchRow_DeleteClicked;
            return row;
        }

        private Control CreateViewedRow(ViewedProfile viewed, string timeText)
        {
            ViewedProfileRowControl row = new ViewedProfileRowControl();
            row.SetViewedProfile(viewed, timeText);
            row.RowClicked += ViewedRow_RowClicked;
            row.DeleteClicked += ViewedRow_DeleteClicked;
            return row;
        }

        private void UpdateSubtitle()
        {
            if (!checkSaveHistory.Checked)
            {
                labelSubtitle.Text = "History saving is off: new searches and views are not saved.";
            }
            else if (currentTab == HistoryTab.Searches)
            {
                labelSubtitle.Text = "Click a search to run it again.";
            }
            else if (currentTab == HistoryTab.Viewed)
            {
                labelSubtitle.Text = "Click a profile to view it again.";
            }
            else
            {
                labelSubtitle.Text = "Click a search to run it again, or a profile to view it.";
            }
        }

        private string GetEmptyMessage()
        {
            if (currentTab == HistoryTab.Searches)
                return "No searches yet. Your searches will appear here.";

            if (currentTab == HistoryTab.Viewed)
                return "No viewed profiles yet. Profiles you open with View will appear here.";

            return "No history yet. Your searches and viewed profiles will appear here.";
        }

        // Today / Yesterday / Earlier this week (since Monday) / Older
        public static string GetDateGroup(DateTime searchDate, DateTime now)
        {
            DateTime today = now.Date;
            DateTime yesterday = today.AddDays(-1);

            // DayOfWeek: Sunday = 0, Monday = 1 ... so this counts days since Monday
            int daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;
            DateTime monday = today.AddDays(-daysSinceMonday);

            if (searchDate >= today) return GroupToday;
            if (searchDate >= yesterday) return GroupYesterday;
            if (searchDate >= monday) return GroupThisWeek;
            return GroupOlder;
        }

        // 14:32 for Today/Yesterday, "Wed 14:32" this week, "3 Dec 2026" older
        public static string FormatTime(DateTime searchDate, string group)
        {
            if (group == GroupThisWeek) return searchDate.ToString("ddd HH:mm");
            if (group == GroupOlder) return searchDate.ToString("d MMM yyyy");
            return searchDate.ToString("HH:mm");
        }

        // Like FormatTime, for rows without a date heading above them:
        // "today 14:32", "yesterday 14:32", "Wed 14:32", "3 Dec 2026"
        public static string FormatTimeWithDay(DateTime date, DateTime now)
        {
            string group = GetDateGroup(date, now);

            if (group == GroupToday) return "today " + date.ToString("HH:mm");
            if (group == GroupYesterday) return "yesterday " + date.ToString("HH:mm");
            return FormatTime(date, group);
        }

        // "Recently viewed" / "Searches" on the All tab
        private static Label CreateSectionHeading(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,   // always as big as its text
                Font = SearchTheme.SectionFont,
                ForeColor = SearchTheme.Burgundy,
                Margin = new Padding(0, SearchTheme.Scale(16), 0, SearchTheme.Scale(6))
            };
        }

        // Today / Yesterday / ...
        private static Label CreateGroupHeading(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = SearchTheme.GroupFont,
                ForeColor = SearchTheme.Text,
                Margin = new Padding(0, SearchTheme.Scale(12), 0, SearchTheme.Scale(6))
            };
        }

        // A top-down FlowLayoutPanel doesn't stretch its children, so make
        // every row as wide as the list whenever it resizes
        private void FitRowsToWidth()
        {
            // Always leave room for the vertical scrollbar. Width (not ClientSize)
            // includes the scrollbar, so rows are the same width whether or not
            // it is showing at the moment
            int width = flpHistory.Width - flpHistory.Padding.Horizontal
                        - SystemInformation.VerticalScrollBarWidth;

            foreach (Control child in flpHistory.Controls)
            {
                if (child is UserControl)
                {
                    child.Width = Math.Max(SearchTheme.Scale(300), width);
                }
            }
        }

        private void flpHistory_Resize(object? sender, EventArgs e)
        {
            FitRowsToWidth();
        }

        // All row handlers below lead to LoadHistoryAsync(), which disposes the row
        // that was clicked. Disposing a control while its own Click is still
        // running can crash WinForms, so BeginInvoke queues the work to run
        // just after the click has completely finished.
        private void SearchRow_RowClicked(object? sender, SearchHistory search)
        {
            BeginInvoke(new Action(() => SearchSelected?.Invoke(this, search)));
        }

        private void SearchRow_DeleteClicked(object? sender, SearchHistory search)
        {
            BeginInvoke(new Action(async () => await RunAndReloadAsync(
                () => historyInfo.DeleteSearchAndRepeatsAsync(search, userID),
                "Could not delete this search: ")));
        }

        private void ViewedRow_RowClicked(object? sender, ViewedProfile viewed)
        {
            BeginInvoke(new Action(() => ProfileSelected?.Invoke(this, viewed.Profile)));
        }

        private void ViewedRow_DeleteClicked(object? sender, ViewedProfile viewed)
        {
            BeginInvoke(new Action(async () => await RunAndReloadAsync(
                () => viewInfo.DeleteViewsAsync(userID, viewed.Profile.ProfileID),
                "Could not remove this profile: ")));
        }

        // Runs a database change, then reloads the list; shows errorText if it fails
        // (Func<Task> = a method that can be awaited, passed in as a value)
        private async Task RunAndReloadAsync(Func<Task> databaseChange, string errorText)
        {
            try
            {
                await databaseChange();
                await LoadHistoryAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed) MessageBox.Show(errorText + ex.Message);
            }
        }

        // Clear all only clears what the current tab shows
        private async void buttonClearAll_Click(object? sender, EventArgs e)
        {
            string question = currentTab == HistoryTab.Searches
                ? "Delete all your saved searches?"
                : currentTab == HistoryTab.Viewed
                    ? "Remove all your viewed profiles?"
                    : "Delete all your saved searches and viewed profiles?";

            DialogResult answer = MessageBox.Show(
                question + " This cannot be undone.",
                "Clear history",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);   // "No" is the safe default

            if (answer != DialogResult.Yes)
            {
                return;
            }

            HistoryTab tab = currentTab;

            await RunAndReloadAsync(async () =>
            {
                if (tab != HistoryTab.Viewed) await historyInfo.ClearSearchHistoryAsync(userID);
                if (tab != HistoryTab.Searches) await viewInfo.ClearViewsAsync(userID);
            }, "Could not clear history: ");
        }

        // Shows or hides the two settings checkboxes
        private void buttonSettings_Click(object? sender, EventArgs e)
        {
            panelSettings.Visible = !panelSettings.Visible;
        }

        private async Task LoadSettingsAsync()
        {
            loadingSettings = true;
            panelSettings.Enabled = false;   // no changes until they are loaded

            try
            {
                // No row in the table = the defaults (save on, auto-delete off)
                SearchHistorySettings settings = await historyInfo.GetSettingsAsync(userID);
                checkSaveHistory.Checked = settings.SaveHistory;
                checkAutoClear.Checked = settings.AutoClearAfter30Days;
            }
            catch (Exception ex)
            {
                if (!IsDisposed) MessageBox.Show("Could not load history settings: " + ex.Message);
            }
            finally
            {
                // finally runs whether or not there was an error
                loadingSettings = false;
                panelSettings.Enabled = true;
            }
        }

        // A checkbox was ticked or unticked: save straight away
        private async void Setting_CheckedChanged(object? sender, EventArgs e)
        {
            if (loadingSettings)
            {
                return;
            }

            bool saveHistory = checkSaveHistory.Checked;
            bool autoClear = checkAutoClear.Checked;

            // One save at a time, so two quick clicks can't overlap
            panelSettings.Enabled = false;

            await RunAndReloadAsync(async () =>
            {
                await historyInfo.SaveSettingsAsync(userID, saveHistory, autoClear);

                // Just ticked "delete after 30 days": delete the old history now
                if (sender == checkAutoClear && autoClear)
                {
                    await historyInfo.ApplyAutoClearAsync(userID);
                }
            }, "Could not save history settings: ");

            panelSettings.Enabled = true;
        }
    }
}
