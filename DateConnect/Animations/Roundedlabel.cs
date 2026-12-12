using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DateConnect
{
    // Custom label with rounded corners
    public class RoundedLabel : Label
    {
        private int cornerRadius = 18;

        public RoundedLabel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
        }

        [Category("Appearance"), DefaultValue(18)]
        public int CornerRadius
        {
            get { return cornerRadius; }
            set { cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
        }

        // Draws the rounded background and wrapped text
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Color outsideColor = Parent != null ? Parent.BackColor : SystemColors.Control;
            graphics.Clear(outsideColor);

            Rectangle area = new Rectangle(0, 0, Width - 1, Height - 1);

            using (GraphicsPath path = RoundedPanel.CreateRoundedPath(area, cornerRadius))
            using (SolidBrush fillBrush = new SolidBrush(BackColor))
            {
                graphics.FillPath(fillBrush, path);
            }

            Rectangle textArea = new Rectangle(Padding.Left, Padding.Top,
                                               Width - Padding.Horizontal, Height - Padding.Vertical);

            TextRenderer.DrawText(graphics, Text, Font, textArea, ForeColor,
                TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak);
        }
    }
}