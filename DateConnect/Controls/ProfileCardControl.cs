using DateConnect.Models;
using System;
using System.Windows.Forms;

namespace DateConnect.Controls
{
    // One result card. It only DISPLAYS a profile that was already loaded;
    // it has no database code. What View / Like / Message actually do is
    // decided by whoever listens to the events below (teammates' features).
    public partial class ProfileCardControl : UserControl
    {
        // An event is a "notification" other code can subscribe to with +=.
        // EventHandler<DatingProfile> means listeners receive (sender, profile).
        public event EventHandler<DatingProfile>? ViewClicked;
        public event EventHandler<DatingProfile>? LikeClicked;
        public event EventHandler<DatingProfile>? MessageClicked;

        public DatingProfile? Profile { get; private set; }

        // Parameterless constructor so the Visual Studio designer can open it
        public ProfileCardControl()
        {
            InitializeComponent();
            ApplyTheme();
            DoubleBuffered = true;   // no flicker while scrolling
        }

        // All colours and fonts come from SearchTheme (the designer file has layout only)
        private void ApplyTheme()
        {
            BackColor = SearchTheme.PageBackground;   // shows around the rounded corners

            panelCard.BackColor = SearchTheme.CardBackground;
            panelCard.BorderColor = SearchTheme.CardBorder;
            panelCard.CornerRadius = SearchTheme.CardCornerRadius;

            picPhoto.BackColor = SearchTheme.CardBackground;
            labelNameAge.BackColor = SearchTheme.CardBackground;
            labelNameAge.ForeColor = SearchTheme.Burgundy;
            labelLocation.BackColor = SearchTheme.CardBackground;
            labelLocation.ForeColor = SearchTheme.MutedText;

            interestTags.BackColor = SearchTheme.CardBackground;

            labelNameAge.Font = SearchTheme.CardNameFont;
            labelLocation.Font = SearchTheme.CardTextFont;
            buttonView.Font = SearchTheme.CardButtonFont;
            buttonLike.Font = SearchTheme.CardButtonFont;
            buttonMessage.Font = SearchTheme.CardButtonFont;

            SearchTheme.StyleSecondaryButton(buttonView);
            SearchTheme.StylePrimaryButton(buttonLike);
            SearchTheme.StyleSecondaryButton(buttonMessage);
        }

        // Fills the card with one profile's details
        public void SetProfile(DatingProfile profile)
        {
            Profile = profile;

            labelNameAge.Text = profile.Name + ", " + profile.Age;
            labelLocation.Text = string.IsNullOrWhiteSpace(profile.Location)
                ? "Location not set"
                : profile.Location;

            picPhoto.Image = AvatarHelper.GetAvatar(profile, Math.Min(picPhoto.Width, picPhoto.Height));

            interestTags.SetInterests(profile.Interests);
        }

        // ?.Invoke only raises the event if someone is listening
        private void buttonView_Click(object? sender, EventArgs e)
        {
            if (Profile != null) ViewClicked?.Invoke(this, Profile);
        }

        private void buttonLike_Click(object? sender, EventArgs e)
        {
            if (Profile != null) LikeClicked?.Invoke(this, Profile);
        }

        private void buttonMessage_Click(object? sender, EventArgs e)
        {
            if (Profile != null) MessageClicked?.Invoke(this, Profile);
        }
    }
}
