using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DateConnect
{
    // A panel with smooth rounded corners, an optional border,
    // and a background photo that fills the panel without stretching
    public class RoundedPanel : Panel
    {
        private int cornerRadius = 20;
        private Color borderColor = Color.Transparent;
        private int borderThickness = 1;
        private bool shadeBottom = false;

        public RoundedPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
        }

        [Category("Appearance"), DefaultValue(20)]
        public int CornerRadius
        {
            get { return cornerRadius; }
            set { cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        [Category("Appearance"), DefaultValue(typeof(Color), "Transparent")]
        public Color BorderColor
        {
            get { return borderColor; }
            set { borderColor = value; Invalidate(); }
        }

        [Category("Appearance"), DefaultValue(1)]
        public int BorderThickness
        {
            get { return borderThickness; }
            set { borderThickness = Math.Max(0, value); Invalidate(); }
        }

        // Darkens the bottom of the photo so white text stays readable
        [Category("Appearance"), DefaultValue(false)]
        public bool ShadeBottom
        {
            get { return shadeBottom; }
            set { shadeBottom = value; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Everything is drawn in OnPaint so the corners stay rounded
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0)
            {
                return;
            }

            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Fill the corners with the colour behind the panel
            Color outsideColor = Parent != null ? Parent.BackColor : SystemColors.Control;
            graphics.Clear(outsideColor);

            Rectangle area = new Rectangle(0, 0, Width - 1, Height - 1);

            using (GraphicsPath path = CreateRoundedPath(area, cornerRadius))
            {
                if (BackgroundImage != null)
                {
                    // Draw the photo onto a picture first, then paint it inside the rounded shape
                    using (Bitmap picture = new Bitmap(Width, Height))
                    {
                        using (Graphics pictureGraphics = Graphics.FromImage(picture))
                        {
                            pictureGraphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            DrawImageToFill(pictureGraphics, BackgroundImage, Width, Height);

                            if (shadeBottom)
                            {
                                Rectangle shadeArea = new Rectangle(0, Height * 55 / 100, Width, Height * 45 / 100 + 1);

                                using (LinearGradientBrush shadeBrush = new LinearGradientBrush(
                                    shadeArea, Color.FromArgb(0, 0, 0, 0), Color.FromArgb(170, 0, 0, 0),
                                    LinearGradientMode.Vertical))
                                {
                                    pictureGraphics.FillRectangle(shadeBrush, shadeArea);
                                }
                            }
                        }

                        using (TextureBrush photoBrush = new TextureBrush(picture))
                        {
                            graphics.FillPath(photoBrush, path);
                        }
                    }
                }
                else
                {
                    using (SolidBrush fillBrush = new SolidBrush(BackColor))
                    {
                        graphics.FillPath(fillBrush, path);
                    }
                }

                if (borderThickness > 0 && borderColor.A > 0)
                {
                    using (Pen borderPen = new Pen(borderColor, borderThickness))
                    {
                        graphics.DrawPath(borderPen, path);
                    }
                }
            }
        }

        // Scales the photo so it covers the whole panel, cropping the edges instead of stretching
        private static void DrawImageToFill(Graphics graphics, Image image, int width, int height)
        {
            float scale = Math.Max((float)width / image.Width, (float)height / image.Height);
            int drawWidth = (int)(image.Width * scale);
            int drawHeight = (int)(image.Height * scale);
            int left = (width - drawWidth) / 2;
            int top = (height - drawHeight) / 2;

            graphics.DrawImage(image, left, top, drawWidth, drawHeight);
        }

        // Builds a rectangle shape with rounded corners
        public static GraphicsPath CreateRoundedPath(Rectangle area, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = Math.Min(radius * 2, Math.Min(area.Width, area.Height));

            if (diameter <= 0)
            {
                path.AddRectangle(area);
                return path;
            }

            path.AddArc(area.X, area.Y, diameter, diameter, 180, 90);
            path.AddArc(area.Right - diameter, area.Y, diameter, diameter, 270, 90);
            path.AddArc(area.Right - diameter, area.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(area.X, area.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}