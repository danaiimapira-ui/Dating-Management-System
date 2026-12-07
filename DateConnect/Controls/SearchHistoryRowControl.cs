using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DateConnect.Controls
{
    // One saved search in the history list. Like ProfileCardControl it only
    // displays data and raises events; SearchHistoryControl decides what happens.
    public partial class SearchHistoryRowControl : UserControl
    {
        public event EventHandler<SearchHistory>? RowClicked;
        public event EventHandler<SearchHistory>? DeleteClicked;

        public SearchHistory? Search { get; private set; }

        // Parameterless constructor so the Visual Studio designer can open it
        public SearchHistoryRowControl()
        {
            InitializeComponent();
            ApplyTheme();

            // High enough for both lines of text at any display scaling
            Height = Math.Max(labelSearchText.PreferredHeight + labelFilters.PreferredHeight, buttonDelete.Height)
                     + panelRow.Padding.Vertical + SearchTheme.Scale(6);

            // Clicking anywhere on the row (except the ×) re-runs the search
            panelRow.Click += Row_Click;
            tableRow.Click += Row_Click;
            labelSearchText.Click += Row_Click;
            labelFilters.Click += Row_Click;
            labelTime.Click += Row_Click;
        }

        private void ApplyTheme()
        {
            BackColor = SearchTheme.PageBackground;   // shows around the rounded corners

            panelRow.BackColor = SearchTheme.CardBackground;
            panelRow.BorderColor = SearchTheme.CardBorder;
            tableRow.BackColor = SearchTheme.CardBackground;

            labelSearchText.BackColor = SearchTheme.CardBackground;
            labelSearchText.ForeColor = SearchTheme.Text;
            labelFilters.BackColor = SearchTheme.CardBackground;
            labelFilters.ForeColor = SearchTheme.MutedText;
            labelTime.BackColor = SearchTheme.CardBackground;
            labelTime.ForeColor = SearchTheme.MutedText;

            SearchTheme.StyleSecondaryButton(buttonDelete);
        }

        // timeText is worked out by the list, because it depends on the date group
        public void SetSearch(SearchHistory search, string timeText)
        {
            Search = search;

            labelSearchText.Text = string.IsNullOrWhiteSpace(search.SearchText)
                ? "Filters only"
                : search.SearchText;

            labelFilters.Text = DescribeFilters(search);
            labelTime.Text = timeText;
        }

        // "Age 25 · Female · Port Louis · Interest: Art"
        // public static so the NavSearchBar dropdown can reuse it later
        public static string DescribeFilters(SearchHistory search)
        {
            List<string> parts = new List<string>();

            if (search.Age.HasValue) parts.Add("Age " + search.Age.Value);
            if (!string.IsNullOrWhiteSpace(search.Gender)) parts.Add(search.Gender);
            if (!string.IsNullOrWhiteSpace(search.Location)) parts.Add(search.Location);
            if (!string.IsNullOrWhiteSpace(search.Interests)) parts.Add("Interest: " + search.Interests);

            return parts.Count == 0 ? "No filters" : string.Join(" · ", parts);
        }

        private void Row_Click(object? sender, EventArgs e)
        {
            if (Search != null) RowClicked?.Invoke(this, Search);
        }

        private void buttonDelete_Click(object? sender, EventArgs e)
        {
            if (Search != null) DeleteClicked?.Invoke(this, Search);
        }
    }
}
