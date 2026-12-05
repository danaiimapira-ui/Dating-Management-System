using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace DateConnect.Controls
{
    // The Search History page: saved searches grouped by date, newest first.
    // Clicking a row raises SearchSelected; whoever hosts this control decides
    // how to re-run it (SearchHistoryForm now, SearchNavigator later).
    public partial class SearchHistoryControl : UserControl
    {
        public const string GroupToday = "Today";
        public const string GroupYesterday = "Yesterday";
        public const string GroupThisWeek = "Earlier this week";
        public const string GroupOlder = "Older";

        private readonly int userID;
        private readonly SearchHistoryInfo historyInfo = new SearchHistoryInfo();

        public event EventHandler<SearchHistory>? SearchSelected;

        public SearchHistoryControl(int userID)
        {
            InitializeComponent();
            ApplyTheme();
            this.userID = userID;

            LoadHistory();
        }

        private void ApplyTheme()
        {
            BackColor = SearchTheme.PageBackground;
            panelTop.BackColor = SearchTheme.PageBackground;
            flpHistory.BackColor = SearchTheme.PageBackground;

            labelTitle.ForeColor = SearchTheme.Burgundy;
            labelSubtitle.ForeColor = SearchTheme.MutedText;

            SearchTheme.StyleSecondaryButton(buttonClearAll);
        }

        // (Re)loads the list from the database. Public so the host can refresh
        // it, e.g. after a re-run search has been saved again.
        public void LoadHistory()
        {
            List<SearchHistory> searches;

            try
            {
                searches = historyInfo.GetSearchHistory(userID);   // newest first
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load search history: " + ex.Message);
                return;
            }

            flpHistory.SuspendLayout();

            // Dispose old rows and headings so their window handles are freed
            while (flpHistory.Controls.Count > 0)
            {
                flpHistory.Controls[0].Dispose();
            }

            // Hidden rather than disabled: RoundedButton looks the same when disabled
            buttonClearAll.Visible = searches.Count > 0;

            if (searches.Count == 0)
            {
                flpHistory.Controls.Add(new Label
                {
                    Text = "No searches yet. Your searches will appear here.",
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10.2F),
                    ForeColor = SearchTheme.MutedText,
                    Margin = new Padding(0, 12, 0, 0)
                });
            }

            DateTime now = DateTime.Now;
            string? currentGroup = null;

            foreach (SearchHistory search in searches)
            {
                // The list is already newest-first, so each group appears once,
                // in order. Add a heading whenever the group changes.
                string group = GetDateGroup(search.SearchDate, now);

                if (group != currentGroup)
                {
                    flpHistory.Controls.Add(CreateGroupHeading(group));
                    currentGroup = group;
                }

                SearchHistoryRowControl row = new SearchHistoryRowControl();
                row.SetSearch(search, FormatTime(search.SearchDate, group));
                row.RowClicked += Row_RowClicked;
                row.DeleteClicked += Row_DeleteClicked;

                flpHistory.Controls.Add(row);
            }

            FitRowsToWidth();
            flpHistory.ResumeLayout();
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

        private static Label CreateGroupHeading(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = false,
                Height = 34,
                TextAlign = ContentAlignment.BottomLeft,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = SearchTheme.Text,
                Margin = new Padding(0, 8, 0, 6)
            };
        }

        // A top-down FlowLayoutPanel doesn't stretch its children, so make
        // every row and heading as wide as the list whenever it resizes
        private void FitRowsToWidth()
        {
            // Always leave room for the vertical scrollbar: it appears only after
            // the rows are added, and would otherwise cover their right edge
            int width = flpHistory.ClientSize.Width - flpHistory.Padding.Horizontal
                        - SystemInformation.VerticalScrollBarWidth;

            foreach (Control child in flpHistory.Controls)
            {
                if (child is SearchHistoryRowControl || (child is Label && !child.AutoSize))
                {
                    child.Width = Math.Max(300, width);
                }
            }
        }

        private void flpHistory_Resize(object? sender, EventArgs e)
        {
            FitRowsToWidth();
        }

        // Both handlers below lead to LoadHistory(), which disposes the row that
        // was clicked. Disposing a control while its own Click is still running
        // can crash WinForms, so BeginInvoke queues the work to run just after
        // the click has completely finished.
        private void Row_RowClicked(object? sender, SearchHistory search)
        {
            BeginInvoke(new Action(() => SearchSelected?.Invoke(this, search)));
        }

        private void Row_DeleteClicked(object? sender, SearchHistory search)
        {
            BeginInvoke(new Action(() => DeleteSearch(search)));
        }

        private void DeleteSearch(SearchHistory search)
        {
            try
            {
                historyInfo.DeleteSearchHistory(search.SearchHistoryID, userID);
                LoadHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete this search: " + ex.Message);
            }
        }

        private void buttonClearAll_Click(object? sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                "Delete all your saved searches? This cannot be undone.",
                "Clear search history",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);   // "No" is the safe default

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                historyInfo.ClearSearchHistory(userID);
                LoadHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not clear search history: " + ex.Message);
            }
        }
    }
}
