using DateConnect.Models;
using System;
using System.Windows.Forms;

namespace DateConnect.Controls
{
    // Displays a previously viewed profile in the search history.
    public partial class ViewedProfileRowControl : UserControl
    {
        // Events triggered when the user selects or removes a history entry.
        public event EventHandler<ViewedProfile>? RowClicked;
        public event EventHandler<ViewedProfile>? DeleteClicked;

        public ViewedProfile? Viewed { get; private set; }

        // Initialises the profile row and applies the theme.
        public ViewedProfileRowControl()
        {
            InitializeComponent();
            ApplyTheme();

            // Adjusts the row height to fit the text and avatar.
            Height = Math.Max(labelNameAge.PreferredHeight + labelLocation.PreferredHeight, picAvatar.Height)
                     + panelRow.Padding.Vertical + SearchTheme.Scale(6);

            // Allows the user to select the profile by clicking anywhere except the delete button.
            panelRow.Click += Row_Click;
            tableRow.Click += Row_Click;
            picAvatar.Click += Row_Click;
            labelNameAge.Click += Row_Click;
            labelLocation.Click += Row_Click;
            labelTime.Click += Row_Click;
        }

        // Applies the theme colours and delete button style.
        private void ApplyTheme()
        {
            BackColor = SearchTheme.PageBackground;   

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

        // Displays the profile's name, age, location, avatar and viewing time.
        public void SetViewedProfile(ViewedProfile viewed, string timeText)
        {
            Viewed = viewed;

            labelNameAge.Text = viewed.Profile.Name + ", " + viewed.Profile.Age;
            labelLocation.Text = string.IsNullOrWhiteSpace(viewed.Profile.Location)
                ? "Location not set"
                : viewed.Profile.Location;
            labelTime.Text = "Viewed " + timeText;

            picAvatar.Image = AvatarHelper.GetAvatar(viewed.Profile, Math.Min(picAvatar.Width, picAvatar.Height));
        }

        // Raises the event to view the selected profile again.
        private void Row_Click(object? sender, EventArgs e)
        {
            if (Viewed != null) RowClicked?.Invoke(this, Viewed);
        }

        // Raises the event to remove the profile from the viewing history.
        private void buttonDelete_Click(object? sender, EventArgs e)
        {
            if (Viewed != null) DeleteClicked?.Invoke(this, Viewed);
        }
    }
}
