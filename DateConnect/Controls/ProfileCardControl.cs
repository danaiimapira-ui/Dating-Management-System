using DateConnect.Models;
using System;
using System.Drawing;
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

        private CardMatchState matchState = CardMatchState.None;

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
            labelBio.BackColor = SearchTheme.CardBackground;
            labelBio.ForeColor = SearchTheme.MutedText;

            labelNameAge.Font = SearchTheme.CardNameFont;
            labelLocation.Font = SearchTheme.CardTextFont;
            labelBio.Font = SearchTheme.SmallFont;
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

            labelNameAge.Text = FitName(profile.Name, profile.Age);
            labelLocation.Text = string.IsNullOrWhiteSpace(profile.Location)
                ? "Location not set"
                : profile.Location;

            picPhoto.Image = AvatarHelper.GetAvatar(profile, Math.Min(picPhoto.Width, picPhoto.Height));

            interestTags.SetInterests(profile.Interests);
            interestTags.Height = interestTags.GetNeededHeight();

            // Two lines of bio straight under the tags, however many lines of
            // tags there are. The card itself always has the same height.
            labelBio.Text = (profile.Bio ?? "").Trim();
            labelBio.Visible = labelBio.Text != "";
            labelBio.Top = interestTags.Bottom + SearchTheme.Scale(8);
            labelBio.Height = TextRenderer.MeasureText("A\nA", labelBio.Font).Height + SearchTheme.Scale(2);
        }

        // Shows on the buttons how the user and this person stand
        public void SetMatchState(CardMatchState state)
        {
            matchState = state;

            // You can't like or message yourself
            buttonLike.Visible = state != CardMatchState.OwnProfile;
            buttonMessage.Visible = state != CardMatchState.OwnProfile;

            if (CanLike())
            {
                buttonLike.Text = state == CardMatchState.LikedYou ? "Like back" : "Like";
                SearchTheme.StylePrimaryButton(buttonLike);
                buttonLike.Cursor = Cursors.Hand;
            }
            else
            {
                // Pale, and no hover effect: it shows something, but does nothing
                buttonLike.Text = state == CardMatchState.Matched ? "Matched" : "Liked \u2713";
                SearchTheme.StyleSecondaryButton(buttonLike);
                buttonLike.BackColor = SearchTheme.ChipBackground;
                buttonLike.HoverBackColor = SearchTheme.ChipBackground;
                buttonLike.ForeColor = SearchTheme.Burgundy;
                buttonLike.Cursor = Cursors.Default;
            }
        }

        private bool CanLike()
        {
            return matchState == CardMatchState.None || matchState == CardMatchState.LikedYou;
        }

        // "Elijah Mikaelson, 32", or "Elijah Mikae..., 32" if that is too wide:
        // only the name is shortened, so the age always shows
        private string FitName(string name, int age)
        {
            // Some names have double spaces: Split + Join leaves single ones
            string fullName = string.Join(" ", name.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            string text = fullName + ", " + age;

            for (int length = fullName.Length - 1; length > 0 && !Fits(text); length--)
            {
                text = fullName.Substring(0, length).TrimEnd() + "..., " + age;
            }

            return text;
        }

        private bool Fits(string text)
        {
            return TextRenderer.MeasureText(text, labelNameAge.Font, Size.Empty,
                                            TextFormatFlags.NoPrefix).Width <= labelNameAge.Width;
        }

        // ?.Invoke only raises the event if someone is listening
        private void buttonView_Click(object? sender, EventArgs e)
        {
            if (Profile != null) ViewClicked?.Invoke(this, Profile);
        }

        private void buttonLike_Click(object? sender, EventArgs e)
        {
            if (Profile != null && CanLike()) LikeClicked?.Invoke(this, Profile);
        }

        private void buttonMessage_Click(object? sender, EventArgs e)
        {
            if (Profile != null) MessageClicked?.Invoke(this, Profile);
        }
    }
}
