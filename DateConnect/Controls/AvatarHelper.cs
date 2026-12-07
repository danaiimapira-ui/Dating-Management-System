using DateConnect.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;

namespace DateConnect.Controls
{
    // Draws the round profile avatar. Shared by ProfileCardControl and
    // ViewedProfileRowControl so both look exactly the same.
    // (Moved here unchanged from ProfileCardControl.)
    public static class AvatarHelper
    {
        // Round photo if the profile has one, otherwise a pale circle with a
        // burgundy initial (same look as the admin avatar)
        public static Bitmap CreateAvatar(DatingProfile profile, int size)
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
    }
}
