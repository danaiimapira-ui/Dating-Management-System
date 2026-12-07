using DateConnect.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace DateConnect.Controls
{
    // One result card. It only DISPLAYS a profile that was already loaded;
    // it has no database code. What View / Like / Message actually do is
    // decided by whoever listens to the events below (teammates' features).
    public partial class ProfileCardControl : UserControl
    {
        private const int MaxTags = 6;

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

            // Free the photo bitmap when the card is removed
            Disposed += (sender, e) => picPhoto.Image?.Dispose();
        }

        // All colours come from SearchTheme (the designer file has layout only)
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

            // RoundedLabel paints its corners in its parent's colour, so the
            // tag area must have the card's real colour (not Transparent)
            flpTags.BackColor = SearchTheme.CardBackground;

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

            picPhoto.Image?.Dispose();
            picPhoto.Image = AvatarHelper.CreateAvatar(profile, picPhoto.Width);

            ShowInterestTags(profile.Interests);
        }

        // Interests are stored as "History, Art, Architecture" -> one tag each
        private void ShowInterestTags(string? interests)
        {
            flpTags.SuspendLayout();
            flpTags.Controls.Clear();

            string[] tags = (interests ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (string tag in tags.Take(MaxTags))
            {
                flpTags.Controls.Add(CreateTag(tag));
            }

            if (tags.Length > MaxTags)
            {
                flpTags.Controls.Add(CreateTag("+" + (tags.Length - MaxTags) + " more"));
            }

            if (tags.Length == 0)
            {
                flpTags.Controls.Add(new Label
                {
                    Text = "No interests listed",
                    AutoSize = true,
                    ForeColor = SearchTheme.MutedText,
                    BackColor = SearchTheme.CardBackground
                });
            }

            flpTags.ResumeLayout();
        }

        private static RoundedLabel CreateTag(string text)
        {
            return new RoundedLabel
            {
                Text = text,
                AutoSize = true,
                CornerRadius = 12,
                BackColor = SearchTheme.ChipBackground,
                ForeColor = SearchTheme.Burgundy,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                Padding = new Padding(8, 3, 8, 3),
                Margin = new Padding(0, 0, 6, 6)
            };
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
