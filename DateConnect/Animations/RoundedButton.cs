using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DateConnect
{
    public class RoundedButton : Button
    {
        private int cornerRadius = 12;
        private Color borderColor = Color.Transparent;
        private int borderThickness = 1;
        private Color hoverBackColor = Color.Empty;
        private bool isHovering = false;
        private string iconText = "";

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

        [Category("Appearance"), DefaultValue(typeof(Color), "")]
        public Color HoverBackColor
        {
            get { return hoverBackColor; }
            set { hoverBackColor = value; Invalidate(); }
        }

        [Category("Appearance"), DefaultValue("")]
        public string IconText
        {
            get { return iconText; }
            set { iconText = value ?? ""; Invalidate(); }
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

            if (iconText == "")
            {
                TextRenderer.DrawText(graphics, Text, Font, ClientRectangle, ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                return;
            }

            TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;

            using (Font iconFont = new Font("Segoe MDL2 Assets", Font.Size + 1, FontStyle.Regular))
            {
                Size iconSize = TextRenderer.MeasureText(graphics, iconText, iconFont, Size.Empty, flags);
                Size textSize = TextRenderer.MeasureText(graphics, Text, Font, Size.Empty, flags);
                int gap = Text == "" ? 0 : 8;
                int left = (Width - (iconSize.Width + gap + textSize.Width)) / 2;

                if (TextAlign == ContentAlignment.MiddleLeft)
                {
                    left = Padding.Left;
                }

                Rectangle iconArea = new Rectangle(left, 0, iconSize.Width, Height);
                Rectangle textArea = new Rectangle(left + iconSize.Width + gap, 0, textSize.Width + 2, Height);

                TextRenderer.DrawText(graphics, iconText, iconFont, iconArea, ForeColor, flags);
                TextRenderer.DrawText(graphics, Text, Font, textArea, ForeColor, flags);
            }
        }
    }
}