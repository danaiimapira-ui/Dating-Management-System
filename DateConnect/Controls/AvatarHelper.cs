using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;

namespace DateConnect.Controls
{
    // Draws the round profile avatar. Shared by the result cards, the history
    // page and the dropdown, so they all look exactly the same.
    public static class AvatarHelper
    {
        private const int MaxCachedPhotos = 200;

        // Avatars already drawn, so each is drawn once ("cache"). Photos and
        // initials are kept apart: everyone whose name starts with E shares one E.
        private static readonly Dictionary<(int ProfileID, int PhotoHash, int Size), Bitmap> photos = new();
        private static readonly Dictionary<(string Initial, int Size), Bitmap> initials = new();

        // Round photo if the profile has one, otherwise a pale circle with a
        // burgundy initial (same look as the admin avatar).
        // The picture is SHARED: callers must not Dispose it.
        public static Bitmap GetAvatar(DatingProfile profile, int size)
        {
            return GetPhoto(profile, size) ?? GetInitial(profile.Name, size);
        }

        private static Bitmap? GetPhoto(DatingProfile profile, int size)
        {
            byte[]? pictureData = profile.ProfilePictureData;

            if (pictureData == null || pictureData.Length == 0)
            {
                return null;
            }

            // The hash changes if the user uploads a new photo, so the old
            // picture isn't shown by mistake
            HashCode hash = new HashCode();
            hash.AddBytes(pictureData);
            var key = (profile.ProfileID, hash.ToHashCode(), size);

            if (photos.TryGetValue(key, out Bitmap? cached))
            {
                return cached;
            }

            Bitmap result = new Bitmap(size, size);

            if (!Draw(result, (graphics, circle) => TryDrawProfilePicture(graphics, circle, pictureData, size)))
            {
                result.Dispose();
                return null;   // not a valid image: use the initial
            }

            // Don't keep photos forever. Not disposed here, because some may
            // still be on screen; .NET frees them once nothing uses them.
            if (photos.Count >= MaxCachedPhotos)
            {
                photos.Clear();
            }

            photos[key] = result;
            return result;
        }

        private static Bitmap GetInitial(string name, int size)
        {
            string initial = string.IsNullOrWhiteSpace(name)
                ? "?"
                : name.Trim().Substring(0, 1).ToUpper();

            if (!initials.TryGetValue((initial, size), out Bitmap? result))
            {
                result = new Bitmap(size, size);
                Draw(result, (graphics, circle) =>
                {
                    DrawInitial(graphics, circle, initial, size);
                    return true;
                });
                initials[(initial, size)] = result;
            }

            return result;
        }

        private static bool Draw(Bitmap result, Func<Graphics, GraphicsPath, bool> draw)
        {
            using (Graphics graphics = Graphics.FromImage(result))
            using (GraphicsPath circle = new GraphicsPath())
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                circle.AddEllipse(0, 0, result.Width - 1, result.Height - 1);
                return draw(graphics, circle);
            }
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

        private static void DrawInitial(Graphics graphics, GraphicsPath circle, string initial, int size)
        {
            using (SolidBrush fill = new SolidBrush(SearchTheme.ChipBackground))
            {
                graphics.FillPath(fill, circle);
            }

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
