using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;

namespace DateConnect.Controls
{
    // Creates circular profile avatars using photos or initials.
    public static class AvatarHelper
    {
        private const int MaxCachedPhotos = 200;

        // Cache avatars to avoid drawing them repeatedly.
        private static readonly Dictionary<(int ProfileID, int PhotoHash, int Size), Bitmap> photos = new();
        private static readonly Dictionary<(string Initial, int Size), Bitmap> initials = new();

        // Returns the profile photo or the user's initial.
        // The returned bitmap is shared and must not be disposed by the caller.
        public static Bitmap GetAvatar(DatingProfile profile, int size)
        {
            return GetPhoto(profile, size) ?? GetInitial(profile.Name, size);
        }

        // Retrieves a cached profile photo or creates a new one
        private static Bitmap? GetPhoto(DatingProfile profile, int size)
        {
            byte[]? pictureData = profile.ProfilePictureData;

            if (pictureData == null || pictureData.Length == 0)
            {
                return null;
            }

            // Generate a hash to detect changes to the profile photo.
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
                return null;   
            }

            // Clear the photo cache when it reaches its limit.
            if (photos.Count >= MaxCachedPhotos)
            {
                photos.Clear();
            }

            photos[key] = result;
            return result;
        }

        // Creates or retrieves an avatar using the first letter of the name.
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

        // Prepares the circular drawing area for the avatar.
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

        // Converts the stored image data into a circular profile photo.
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
                    // Crop the centre of the photo to prevent stretching.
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
                // Fall back to the initial if the image is invalid.
                return false;
            }
        }

        // Draws the user's initial in the centre of a coloured circle.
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
