using DateConnect.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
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
            picPhoto.Image = CreatePhoto(profile, picPhoto.Width);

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

        // Round photo if the profile has one, otherwise a pale circle with a
        // burgundy initial (same look as the admin avatar)
        private static Bitmap CreatePhoto(DatingProfile profile, int size)
        {
            Bitmap result = new Bitmap(size, size);

            using (Graphics graphics = Graphics.FromImage(result))
            using (GraphicsPath circle = new GraphicsPath())
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                circle.AddEllipse(0, 0, size - 1, size - 1);

                if (!TryDrawProfilePicture(graphics, circle, profile.ProfilePictureData, size))
                {
                    DrawInitial(graphics, circle, profile.Name, size);
                }
            }

            return result;
        }

        // Same MemoryStream + Image.FromStream approach as ProfileForm
        private static bool TryDrawProfilePicture(Graphics graphics, GraphicsPath circle,
                                                  byte[]? pictureData, int size)
        {
            if (pictureData == null || pictureData.Length == 0)
            {
                return false;
            }

            try
            {
                using (MemoryStream stream = new MemoryStream(pictureData))
                using (Image picture = Image.FromStream(stream))
                {
                    // Crop the middle square so the photo is not stretched
                    int side = Math.Min(picture.Width, picture.Height);
                    Rectangle source = new Rectangle(
                        (picture.Width - side) / 2, (picture.Height - side) / 2, side, side);

                    graphics.SetClip(circle);
                    graphics.DrawImage(picture, new Rectangle(0, 0, size, size),
                                       source, GraphicsUnit.Pixel);
                    graphics.ResetClip();
                }

                return true;
            }
            catch (ArgumentException)
            {
                // The saved bytes are not a valid image: fall back to the initial
                return false;
            }
        }

        private static void DrawInitial(Graphics graphics, GraphicsPath circle, string name, int size)
        {
            using (SolidBrush fill = new SolidBrush(SearchTheme.ChipBackground))
            {
                graphics.FillPath(fill, circle);
            }

            string initial = string.IsNullOrWhiteSpace(name)
                ? "?"
                : name.Trim().Substring(0, 1).ToUpper();

            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            using (Font font = new Font("Segoe UI", size / 2.8F, FontStyle.Bold, GraphicsUnit.Pixel))
            using (SolidBrush textBrush = new SolidBrush(SearchTheme.Burgundy))
            using (StringFormat centre = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            {
                graphics.DrawString(initial, font, textBrush,
                                    new RectangleF(0, 0, size, size), centre);
            }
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
