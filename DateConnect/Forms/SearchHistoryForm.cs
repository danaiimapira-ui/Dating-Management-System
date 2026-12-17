using DateConnect.Controls;
using DateConnect.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DateConnect.Forms
{
    public partial class SearchHistoryForm : Form
    {
        private int userID;
        private DataGridView dgvSearchHistory = null!;
        private readonly TopBarSearch? topBarSearch;

        public SearchHistoryForm(int userID, TopBarSearch? topBarSearch = null)
        {
            this.userID = userID;
            this.topBarSearch = topBarSearch;

            Text = "Search History";
            Size = SearchTheme.ScaleWindow(900, 650);
            MinimumSize = SearchTheme.ScaleWindow(640, 450);   // can't be squeezed until text overlaps
            StartPosition = FormStartPosition.CenterScreen;

            // New grouped history list (Step 3) instead of the DataGridView
            SearchHistoryControl historyControl = new SearchHistoryControl(userID)
            {
                Dock = DockStyle.Fill
            };
            historyControl.SearchSelected += HistoryControl_SearchSelected;
            historyControl.ProfileSelected += HistoryControl_ProfileSelected;

            // Back closes this window, which returns to the main page.
            // (Later SearchNavigator will show the previous page instead.)
            historyControl.BackClicked += (sender, e) => Close();

            Controls.Add(historyControl);
        }

        // A saved search was clicked: re-run it with all its saved criteria,
        // then refresh the list (the re-run was saved to history again)
        private async void HistoryControl_SearchSelected(object? sender, SearchHistory savedSearch)
        {
            if (topBarSearch != null && !topBarSearch.IsDisposed)
            {
                topBarSearch.BeginInvoke(async () => await topBarSearch.RunSavedSearchAsync(savedSearch));
                return;
            }

            SearchUsersControl.ShowInWindow(this, userID, savedSearch);

            if (sender is SearchHistoryControl historyControl)
            {
                await historyControl.LoadHistoryAsync();
            }
        }

        // A recently viewed profile was clicked: view it again (this saves a
        // new view), then refresh the list so it moves to the top
        private async void HistoryControl_ProfileSelected(object? sender, DatingProfile profile)
        {
            await SearchUsersControl.ViewProfileAsync(this, userID, profile);

            if (sender is SearchHistoryControl historyControl)
            {
                await historyControl.LoadHistoryAsync();
            }
        }

        // OLD DataGridView version: no longer called. Kept until the new
        // SearchHistoryControl is confirmed to work, then it will be removed.
        private void CreateHistoryTable()
        {
            dgvSearchHistory = new DataGridView
            {
                Name = "dgvSearchHistory",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                AutoGenerateColumns = true
            };

            Controls.Add(dgvSearchHistory);
        }

        private void LoadSearchHistory()
        {
            SearchHistoryInfo historyInfo = new SearchHistoryInfo();

            dgvSearchHistory.DataSource =
                historyInfo.GetSearchHistory(userID);
        }
    }
}
