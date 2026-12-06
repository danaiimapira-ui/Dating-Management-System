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

        public SearchHistoryForm(int userID)
        {
            this.userID = userID;

            Text = "Search History";
            Size = new Size(900, 650);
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

#if DEBUG
            // TEMPORARY test shortcut (Step 4): Ctrl+Shift+T opens my
            // SearchTestForm as the logged-in user. "#if DEBUG" means this code
            // only exists in Debug builds (F5), never in a Release build.
            // Remove once SearchNavigator is connected in MainForm.
            KeyPreview = true;   // the form sees key presses before its controls
            KeyDown += SearchHistoryForm_KeyDown;
#endif
        }

#if DEBUG
        private void SearchHistoryForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.Shift && e.KeyCode == Keys.T)
            {
                e.SuppressKeyPress = true;

                using (SearchTestForm testForm = new SearchTestForm(userID))
                {
                    testForm.ShowDialog(this);
                }
            }
        }
#endif

        // A saved search was clicked: re-run it with all its saved criteria,
        // then refresh the list (the re-run was saved to history again)
        private void HistoryControl_SearchSelected(object? sender, SearchHistory savedSearch)
        {
            SearchUsersControl.ShowInWindow(this, userID, savedSearch);

            if (sender is SearchHistoryControl historyControl)
            {
                historyControl.LoadHistory();
            }
        }

        // A recently viewed profile was clicked: view it again (this saves a
        // new view), then refresh the list so it moves to the top
        private void HistoryControl_ProfileSelected(object? sender, DatingProfile profile)
        {
            SearchUsersControl.ViewProfile(this, userID, profile);

            if (sender is SearchHistoryControl historyControl)
            {
                historyControl.LoadHistory();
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
