using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DateConnect
{
    // A button with smooth rounded corners and a hover colour
    public class RoundedButton : Button
    {
        private int cornerRadius = 12;
        private Color borderColor = Color.Transparent;
        private int borderThickness = 1;
        private Color hoverBackColor = Color.Empty;
        private bool isHovering = false;

        public RoundedButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
        }

        [Category("Appearance"), DefaultValue(12)]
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

        // Colour when the mouse is over the button (leave empty to keep the same colour)
        [Category("Appearance"), DefaultValue(typeof(Color), "")]
        public Color HoverBackColor
        {
            get { return hoverBackColor; }
            set { hoverBackColor = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            isHovering = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            isHovering = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Fill the corners with the colour behind the button
            Color outsideColor = Parent != null ? Parent.BackColor : SystemColors.Control;
            graphics.Clear(outsideColor);

            Color fillColor = BackColor;
            if (isHovering && !hoverBackColor.IsEmpty)
            {
                fillColor = hoverBackColor;
            }

            Rectangle area = new Rectangle(0, 0, Width - 1, Height - 1);

            using (GraphicsPath path = RoundedPanel.CreateRoundedPath(area, cornerRadius))
            {
                using (SolidBrush fillBrush = new SolidBrush(fillColor))
                {
                    graphics.FillPath(fillBrush, path);
                }

                if (borderThickness > 0 && borderColor.A > 0)
                {
                    using (Pen borderPen = new Pen(borderColor, borderThickness))
                    {
                        graphics.DrawPath(borderPen, path);
                    }
                }
            }

            TextRenderer.DrawText(graphics, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }
}