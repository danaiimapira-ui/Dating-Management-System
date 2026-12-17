using DateConnect.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DateConnect.Controls
{
    // Displays a user's profile and provides View, Like and Message actions.
    public partial class ProfileCardControl : UserControl
    {
        // Events triggered when the user clicks a profile action button.
        public event EventHandler<DatingProfile>? ViewClicked;
        public event EventHandler<DatingProfile>? LikeClicked;
        public event EventHandler<DatingProfile>? MessageClicked;

        public DatingProfile? Profile { get; private set; }

        private CardMatchState matchState = CardMatchState.None;

        // Initialises the profile card and reduces flickering when scrolling.
        public ProfileCardControl()
        {
            InitializeComponent();
            ApplyTheme();
            DoubleBuffered = true;   
        }

        // Applies the theme colours, fonts and button styles to the profile card.
        private void ApplyTheme()
        {
            BackColor = SearchTheme.PageBackground;   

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

        // Displays the profile details, photo, interests and biography.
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

            // Positions the biography below the interest tags and allows two lines.
            labelBio.Text = (profile.Bio ?? "").Trim();
            labelBio.Visible = labelBio.Text != "";
            labelBio.Top = interestTags.Bottom + SearchTheme.Scale(8);
            labelBio.Height = TextRenderer.MeasureText("A\nA", labelBio.Font).Height + SearchTheme.Scale(2);
        }

        // Updates the action buttons based on the current match status.
        public void SetMatchState(CardMatchState state)
        {
            matchState = state;

            // Hides the Like and Message buttons on the user's own profile.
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
                // Displays the existing match status without a hover effect.
                buttonLike.Text = state == CardMatchState.Matched ? "Matched" : "Liked \u2713";
                SearchTheme.StyleSecondaryButton(buttonLike);
                buttonLike.BackColor = SearchTheme.ChipBackground;
                buttonLike.HoverBackColor = SearchTheme.ChipBackground;
                buttonLike.ForeColor = SearchTheme.Burgundy;
                buttonLike.Cursor = Cursors.Default;
            }
        }

        // Checks whether the user can like the displayed profile.
        private bool CanLike()
        {
            return matchState == CardMatchState.None || matchState == CardMatchState.LikedYou;
        }

        // Shortens long names to fit the label while keeping the age visible.
        private string FitName(string name, int age)
        {
            // Removes extra spaces from the name.
            string fullName = string.Join(" ", name.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            string text = fullName + ", " + age;

            for (int length = fullName.Length - 1; length > 0 && !Fits(text); length--)
            {
                text = fullName.Substring(0, length).TrimEnd() + "..., " + age;
            }

            return text;
        }

        // Checks whether the text fits within the name and age label.
        private bool Fits(string text)
        {
            return TextRenderer.MeasureText(text, labelNameAge.Font, Size.Empty,
                                            TextFormatFlags.NoPrefix).Width <= labelNameAge.Width;
        }

        // Raises the event to view the selected profile.
        private void buttonView_Click(object? sender, EventArgs e)
        {
            if (Profile != null) ViewClicked?.Invoke(this, Profile);
        }

        // Raises the Like event if the profile can be liked.
        private void buttonLike_Click(object? sender, EventArgs e)
        {
            if (Profile != null && CanLike()) LikeClicked?.Invoke(this, Profile);
        }

        // Raises the event to message the selected profile.
        private void buttonMessage_Click(object? sender, EventArgs e)
        {
            if (Profile != null) MessageClicked?.Invoke(this, Profile);
        }
    }
}
