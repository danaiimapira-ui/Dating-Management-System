using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace DateConnect
{
    public partial class ActivityLogForm : Form
    {
        private class LogEntry
        {
            public DateTime ActionAt;
            public string Username = "";
            public string Action = "";
        }

        private List<LogEntry> allEntries = new List<LogEntry>();

        private string chosenFilter = "All";

        private Font pillFont = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);

        public ActivityLogForm()
        {
            InitializeComponent();
            SetUpColumns();
            RefreshLog();
        }

        private void SetUpColumns()
        {
            dataGridViewLog.Columns.Add("ActionAt", "Date & time");
            dataGridViewLog.Columns.Add("Username", "Username");
            dataGridViewLog.Columns.Add("Action", "Action");

            dataGridViewLog.Columns["ActionAt"]!.FillWeight = 35;
            dataGridViewLog.Columns["Username"]!.FillWeight = 35;
            dataGridViewLog.Columns["Action"]!.FillWeight = 30;

            foreach (DataGridViewColumn column in dataGridViewLog.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        public void RefreshLog()
        {
            allEntries.Clear();

            try
            {
                DatabaseManager db = new DatabaseManager();
                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT ActionAt, Username, Action
                                     FROM ActivityLog
                                     ORDER BY ActionAt DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            LogEntry entry = new LogEntry();
                            entry.ActionAt = (DateTime)reader["ActionAt"];
                            entry.Username = reader["Username"].ToString() ?? "";
                            entry.Action = reader["Action"].ToString() ?? "";
                            allEntries.Add(entry);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the activity log: " + ex.Message);
            }

            ShowLog();
        }

        private void ShowLog()
        {
            dataGridViewLog.Rows.Clear();

            string searchText = textBoxSearch.Text.Trim().ToLower();

            foreach (LogEntry entry in allEntries)
            {
                bool matchesSearch = searchText == "" || entry.Username.ToLower().Contains(searchText);

                bool matchesFilter = chosenFilter == "All" || entry.Action.StartsWith(chosenFilter);

                if (matchesSearch && matchesFilter)
                {
                    dataGridViewLog.Rows.Add(
                        entry.ActionAt.ToString("dd MMM yyyy, HH:mm"),
                        entry.Username,
                        entry.Action);
                }
            }
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            ShowLog();
        }

        private void filterButton_Click(object sender, EventArgs e)
        {
            RoundedButton? clickedButton = sender as RoundedButton;

            if (clickedButton == null)
            {
                return;
            }

            chosenFilter = clickedButton.Text;
            HighlightFilterButton(clickedButton);
            ShowLog();
        }

        private void HighlightFilterButton(RoundedButton selectedButton)
        {
            RoundedButton[] filterButtons =
            {
                buttonFilterAll, buttonFilterRegistered, buttonFilterDeactivated,
                buttonFilterReactivated, buttonFilterDeleted
            };

            foreach (RoundedButton button in filterButtons)
            {
                button.BackColor = Color.White;
                button.ForeColor = Color.FromArgb(139, 30, 63);
                button.BorderColor = Color.FromArgb(223, 197, 204);
                button.HoverBackColor = Color.FromArgb(250, 228, 234);
            }

            selectedButton.BackColor = Color.FromArgb(139, 30, 63);
            selectedButton.ForeColor = Color.White;
            selectedButton.BorderColor = Color.FromArgb(139, 30, 63);
            selectedButton.HoverBackColor = Color.FromArgb(112, 22, 50);
        }

        private void roundedPanelSearchBox_Click(object sender, EventArgs e)
        {
            textBoxSearch.Focus();
        }

        private void dataGridViewLog_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != dataGridViewLog.Columns["Action"]!.Index || e.Graphics == null)
            {
                return;
            }

            e.PaintBackground(e.CellBounds, true);

            string action = e.Value?.ToString() ?? "";

            Color pillColour = Color.FromArgb(250, 228, 234);
            Color textColour = Color.FromArgb(139, 30, 63);
            Color borderColour = Color.Empty;

            if (action == "Reactivated")
            {
                pillColour = Color.White;
                borderColour = Color.FromArgb(139, 30, 63);
            }
            else if (action == "Deactivated")
            {
                pillColour = Color.FromArgb(238, 234, 235);
                textColour = Color.FromArgb(110, 98, 102);
            }
            else if (action.StartsWith("Deleted"))
            {
                pillColour = Color.FromArgb(139, 30, 63);
                textColour = Color.White;
            }

            Size textSize = TextRenderer.MeasureText(action, pillFont);
            int pillHeight = 26;
            Rectangle pillArea = new Rectangle(
                e.CellBounds.X + 10,
                e.CellBounds.Y + (e.CellBounds.Height - pillHeight) / 2,
                textSize.Width + 20,
                pillHeight);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath pillPath = RoundedPanel.CreateRoundedPath(pillArea, pillHeight / 2))
            using (SolidBrush pillBrush = new SolidBrush(pillColour))
            {
                e.Graphics.FillPath(pillBrush, pillPath);

                if (borderColour != Color.Empty)
                {
                    using (Pen borderPen = new Pen(borderColour, 1.5F))
                    {
                        e.Graphics.DrawPath(borderPen, pillPath);
                    }
                }
            }

            TextRenderer.DrawText(e.Graphics, action, pillFont, pillArea, textColour,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            e.Handled = true;
        }
    }
}