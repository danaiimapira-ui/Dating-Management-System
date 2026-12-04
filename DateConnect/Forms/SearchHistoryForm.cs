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
            Size = new Size(900, 550);
            StartPosition = FormStartPosition.CenterScreen;

            CreateHistoryTable();
            LoadSearchHistory();
        }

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
