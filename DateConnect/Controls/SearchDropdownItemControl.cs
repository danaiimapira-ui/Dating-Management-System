using DateConnect.Models;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DateConnect.Controls
{
    // One row in the top-bar search dropdown: a person, a recent search,
    // or "See all results for ...". It only displays and raises events.
    public partial class SearchDropdownItemControl : UserControl
    {
        public const int TwoLineHeight = 52;
        public const int OneLineHeight = 44;

        // What the row stands for; the dropdown reads these when it is chosen
        public DatingProfile? Profile { get; private set; }
        public SearchHistory? Search { get; private set; }
        public bool IsSeeAll { get; private set; }

        public event EventHandler? ItemClicked;
        public event EventHandler? ItemHovered;

        private bool selected;

        // Parameterless constructor so the Visual Studio designer can open it
        public SearchDropdownItemControl()
        {
            InitializeComponent();

            // Not selectable: clicking a row must not take the keyboard focus
            // away from the search box (that would close the dropdown first)
            SetStyle(ControlStyles.Selectable, false);

            foreach (Control part in new Control[] { this, picAvatar, labelIcon, labelTitle, labelSubtitle })
            {
                part.Click += (sender, e) => ItemClicked?.Invoke(this, EventArgs.Empty);
                part.MouseEnter += (sender, e) => ItemHovered?.Invoke(this, EventArgs.Empty);
            }

            Disposed += (sender, e) => picAvatar.Image?.Dispose();
            ApplyTheme();
        }

        // Highlighted row (keyboard Up/Down or mouse hover).
        // Hidden from the designer: it changes while the app runs, so it
        // must not be saved into a Designer.cs file (the WFO1000 rule).
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Selected
        {
            get { return selected; }
            set { selected = value; ApplyTheme(); }
        }

        private void ApplyTheme()
        {
            Color back = selected ? SearchTheme.PaleHover : SearchTheme.CardBackground;

            BackColor = back;
            picAvatar.BackColor = back;
            labelIcon.BackColor = back;
            labelIcon.ForeColor = SearchTheme.MutedText;
            labelTitle.BackColor = back;
            labelTitle.ForeColor = IsSeeAll ? SearchTheme.Burgundy : SearchTheme.Text;
            labelSubtitle.BackColor = back;
            labelSubtitle.ForeColor = SearchTheme.MutedText;
        }

        // Person: avatar, "Name, 25", location
        public void SetProfile(DatingProfile profile)
        {
            Profile = profile;
            Height = TwoLineHeight;

            picAvatar.Visible = true;
            labelIcon.Visible = false;
            picAvatar.Image?.Dispose();
            picAvatar.Image = AvatarHelper.CreateAvatar(profile, picAvatar.Width);

            SetText(profile.Name + ", " + profile.Age,
                    string.IsNullOrWhiteSpace(profile.Location) ? "Location not set" : profile.Location);
        }

        // Recent search: history icon, search text, filter summary
        public void SetSearch(SearchHistory search)
        {
            Search = search;
            Height = TwoLineHeight;

            picAvatar.Visible = false;
            labelIcon.Visible = true;
            labelIcon.Text = "";   // Segoe MDL2 "History" (clock with arrow)

            SetText(search.SearchText ?? "Filters only",
                    SearchHistoryRowControl.DescribeFilters(search));
        }

        // Last row: search icon, See all results for "anna"
        public void SetSeeAll(string text)
        {
            IsSeeAll = true;
            Height = OneLineHeight;

            picAvatar.Visible = false;
            labelIcon.Visible = true;
            labelIcon.Text = "";   // Segoe MDL2 "Search" (magnifying glass)

            SetText("See all results for \"" + text + "\"", null);
            labelTitle.Font = new Font(labelTitle.Font, FontStyle.Bold);
            ApplyTheme();
        }

        // One line is centred vertically; two lines sit above each other
        private void SetText(string title, string? subtitle)
        {
            labelTitle.Text = title;
            labelSubtitle.Text = subtitle ?? "";
            labelSubtitle.Visible = subtitle != null;

            labelTitle.Top = subtitle == null ? (Height - labelTitle.Height) / 2 : 6;
            picAvatar.Top = (Height - picAvatar.Height) / 2;
            labelIcon.Top = (Height - labelIcon.Height) / 2;
        }
    }
}
