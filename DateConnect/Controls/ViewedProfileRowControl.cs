using DateConnect.Models;
using System;
using System.Windows.Forms;

namespace DateConnect.Controls
{
    // One viewed profile in the history list. Same look as a search row,
    // with the profile's avatar. It only displays data and raises events;
    // SearchHistoryControl decides what happens.
    public partial class ViewedProfileRowControl : UserControl
    {
        public event EventHandler<ViewedProfile>? RowClicked;
        public event EventHandler<ViewedProfile>? DeleteClicked;

        public ViewedProfile? Viewed { get; private set; }

        // Parameterless constructor so the Visual Studio designer can open it
        public ViewedProfileRowControl()
        {
            InitializeComponent();
            ApplyTheme();

            // High enough for both lines of text at any display scaling
            Height = Math.Max(labelNameAge.PreferredHeight + labelLocation.PreferredHeight, picAvatar.Height)
                     + panelRow.Padding.Vertical + SearchTheme.Scale(6);

            // Clicking anywhere on the row (except the ×) views the profile again
            panelRow.Click += Row_Click;
            tableRow.Click += Row_Click;
            picAvatar.Click += Row_Click;
            labelNameAge.Click += Row_Click;
            labelLocation.Click += Row_Click;
            labelTime.Click += Row_Click;

            // Free the avatar bitmap when the row is removed
            Disposed += (sender, e) => picAvatar.Image?.Dispose();
        }

        private void ApplyTheme()
        {
            BackColor = SearchTheme.PageBackground;   // shows around the rounded corners

            panelRow.BackColor = SearchTheme.CardBackground;
            panelRow.BorderColor = SearchTheme.CardBorder;
            tableRow.BackColor = SearchTheme.CardBackground;

            picAvatar.BackColor = SearchTheme.CardBackground;
            labelNameAge.BackColor = SearchTheme.CardBackground;
            labelNameAge.ForeColor = SearchTheme.Burgundy;
            labelLocation.BackColor = SearchTheme.CardBackground;
            labelLocation.ForeColor = SearchTheme.MutedText;
            labelTime.BackColor = SearchTheme.CardBackground;
            labelTime.ForeColor = SearchTheme.MutedText;

            SearchTheme.StyleSecondaryButton(buttonDelete);
        }

        // timeText is worked out by the list, because it depends on the date group
        public void SetViewedProfile(ViewedProfile viewed, string timeText)
        {
            Viewed = viewed;

            labelNameAge.Text = viewed.Profile.Name + ", " + viewed.Profile.Age;
            labelLocation.Text = string.IsNullOrWhiteSpace(viewed.Profile.Location)
                ? "Location not set"
                : viewed.Profile.Location;
            labelTime.Text = "Viewed " + timeText;

            picAvatar.Image?.Dispose();
            picAvatar.Image = AvatarHelper.CreateAvatar(viewed.Profile, Math.Min(picAvatar.Width, picAvatar.Height));
        }

        private void Row_Click(object? sender, EventArgs e)
        {
            if (Viewed != null) RowClicked?.Invoke(this, Viewed);
        }

        private void buttonDelete_Click(object? sender, EventArgs e)
        {
            if (Viewed != null) DeleteClicked?.Invoke(this, Viewed);
        }
    }
}
