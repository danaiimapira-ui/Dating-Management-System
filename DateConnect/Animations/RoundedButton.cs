using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DateConnect
{
    // Custom button with rounded corners, hover effects and icons
    public class RoundedButton : Button
    {
        private int cornerRadius = 12;
        private Color borderColor = Color.Transparent;
        private int borderThickness = 1;
        private Color hoverBackColor = Color.Empty;
        private bool isHovering = false;
        private string iconText = "";
        private bool drawSparkleIcon = false;
        private bool drawSlidersIcon = false;
        private bool drawDotsIcon = false;

        private bool drawPhotoIcon = false;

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

        [Category("Appearance"), DefaultValue(false)]

        public bool DrawSparkleIcon
        {
            get { return drawSparkleIcon; }
            set { drawSparkleIcon = value; Invalidate(); }
        }
        [Category("Appearance"), DefaultValue(false)]
        public bool DrawSlidersIcon
        {
            get { return drawSlidersIcon; }
            set { drawSlidersIcon = value; Invalidate(); }
        }

        [Category("Appearance"), DefaultValue(false)]
        public bool DrawDotsIcon
        {
            get { return drawDotsIcon; }
            set { drawDotsIcon = value; Invalidate(); }
        }

        [Category("Appearance"), DefaultValue(false)]
        public bool DrawPhotoIcon
        {
            get { return drawPhotoIcon; }
            set { drawPhotoIcon = value; Invalidate(); }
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

        // Draws the rounded background, border, text and selected icon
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

            if (drawDotsIcon)
            {
                DrawDots(graphics);
                return;
            }

            if (iconText == "" && !drawSparkleIcon && !drawSlidersIcon && !drawPhotoIcon)
            {
                TextRenderer.DrawText(graphics, Text, Font, ClientRectangle, ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                return;
            }

            TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;

            using (Font iconFont = new Font("Segoe MDL2 Assets", Font.Size + 1, FontStyle.Regular))
            {
                string measuredIcon = drawSparkleIcon || drawSlidersIcon || drawPhotoIcon ? "\uE713" : iconText;
                Size iconSize = TextRenderer.MeasureText(graphics, measuredIcon, iconFont, Size.Empty, flags);

                if (drawSlidersIcon)
                {
                    iconSize.Width = (int)Math.Ceiling(iconSize.Height * 1.75f) + 2;
                }

                Size textSize = TextRenderer.MeasureText(graphics, Text, Font, Size.Empty, flags);
                int gap = Text == "" ? 0 : 8;
                int left = (Width - (iconSize.Width + gap + textSize.Width)) / 2;

                if (TextAlign == ContentAlignment.MiddleLeft)
                {
                    left = Padding.Left;
                }

                Rectangle iconArea = new Rectangle(left, 0, iconSize.Width, Height);
                Rectangle textArea = new Rectangle(left + iconSize.Width + gap, 0, textSize.Width + 2, Height);

                if (drawSparkleIcon)
                {
                    DrawSparkle(graphics, iconArea, iconSize.Height);
                }
                else if (drawSlidersIcon)
                {
                    DrawSliders(graphics, iconArea, iconSize.Height, fillColor);
                }
                else if (drawPhotoIcon)
                {
                    DrawPhoto(graphics, iconArea);
                }
                else
                {
                    TextRenderer.DrawText(graphics, iconText, iconFont, iconArea, ForeColor, flags);
                }

                TextRenderer.DrawText(graphics, Text, Font, textArea, ForeColor, flags);
            }
        }

        // Draws the photo icon
        private void DrawPhoto(Graphics graphics, Rectangle iconArea)
        {
            float unit = Math.Min(iconArea.Width / 20f, iconArea.Height / 36f);

            float width = 18 * unit;
            float height = 15 * unit;

            float left = iconArea.X + (iconArea.Width - width) / 2f;
            float top = iconArea.Y + (iconArea.Height - height) / 2f;

            using (Pen iconPen = new Pen(ForeColor, Math.Max(2f, 2.2f * unit)))
            using (SolidBrush iconBrush = new SolidBrush(ForeColor))
            {
                iconPen.LineJoin = LineJoin.Round;
                iconPen.StartCap = LineCap.Round;
                iconPen.EndCap = LineCap.Round;

                using (GraphicsPath framePath = RoundedPanel.CreateRoundedPath(
                    new Rectangle((int)left, (int)top, (int)width, (int)height),
                    (int)Math.Max(2, 3 * unit)))
                {
                    graphics.DrawPath(iconPen, framePath);
                }

                graphics.FillEllipse(iconBrush,
                    left + 11.5f * unit,
                    top + 3 * unit,
                    3 * unit,
                    3 * unit);

                PointF[] mountain =
                {
            new PointF(left + 2 * unit, top + height - 2.5f * unit),
            new PointF(left + 7 * unit, top + 6.5f * unit),
            new PointF(left + 11 * unit, top + 10.5f * unit),
            new PointF(left + 13 * unit, top + 8.5f * unit),
            new PointF(left + width - 2 * unit, top + height - 2.5f * unit)
        };

                graphics.DrawLines(iconPen, mountain);
            }
        }

        // Draws three vertical dots for menu buttons
        private void DrawDots(Graphics graphics)
        {
            float dotSize = Math.Max(3.5f, Height * 0.11f);
            float gap = dotSize * 0.85f;
            float centreX = Width / 2f;
            float totalHeight = dotSize * 3 + gap * 2;
            float top = (Height - totalHeight) / 2f;

            using (SolidBrush dotBrush = new SolidBrush(ForeColor))
            {
                for (int index = 0; index < 3; index++)
                {
                    graphics.FillEllipse(dotBrush, centreX - dotSize / 2f, top + index * (dotSize + gap), dotSize, dotSize);
                }
            }
        }

        // Draws the filter sliders icon
        private void DrawSliders(Graphics graphics, Rectangle iconArea, int iconHeight, Color fillColor)
        {
            float width = iconHeight * 1.75f;
            float left = iconArea.X + (iconArea.Width - width) / 2f;
            float right = left + width;
            float centreY = iconArea.Y + iconArea.Height / 2f;
            float lineGap = iconHeight * 0.42f;
            float knobRadius = iconHeight * 0.2f;
            float[] knobPositions = { 0.3f, 0.72f, 0.45f };

            using (Pen linePen = new Pen(ForeColor, 2f))
            using (Pen knobPen = new Pen(ForeColor, 1.9f))
            using (SolidBrush knobBrush = new SolidBrush(fillColor))
            {
                linePen.StartCap = LineCap.Round;
                linePen.EndCap = LineCap.Round;

                for (int index = 0; index < knobPositions.Length; index++)
                {
                    float lineY = centreY + (index - 1) * lineGap;
                    graphics.DrawLine(linePen, left, lineY, right, lineY);

                    float knobX = left + width * knobPositions[index];
                    RectangleF knob = new RectangleF(knobX - knobRadius, lineY - knobRadius, knobRadius * 2, knobRadius * 2);
                    graphics.FillEllipse(knobBrush, knob);
                    graphics.DrawEllipse(knobPen, knob);
                }
            }
        }

        // Draws the sparkle icon for the chatbot
        private void DrawSparkle(Graphics graphics, Rectangle iconArea, int iconHeight)
        {
            float centreX = iconArea.X + iconArea.Width / 2f;
            float centreY = iconArea.Y + iconArea.Height / 2f;
            float size = iconHeight * 0.55f;
            float pinch = size * 0.18f;

            PointF top = new PointF(centreX, centreY - size);
            PointF right = new PointF(centreX + size, centreY);
            PointF bottom = new PointF(centreX, centreY + size);
            PointF left = new PointF(centreX - size, centreY);

            using (GraphicsPath sparklePath = new GraphicsPath())
            using (Pen sparklePen = new Pen(ForeColor, 1.8f))
            {
                sparklePath.AddBezier(top, new PointF(centreX, centreY - pinch), new PointF(centreX + pinch, centreY), right);
                sparklePath.AddBezier(right, new PointF(centreX + pinch, centreY), new PointF(centreX, centreY + pinch), bottom);
                sparklePath.AddBezier(bottom, new PointF(centreX, centreY + pinch), new PointF(centreX - pinch, centreY), left);
                sparklePath.AddBezier(left, new PointF(centreX - pinch, centreY), new PointF(centreX, centreY - pinch), top);
                sparklePath.CloseFigure();

                sparklePen.LineJoin = LineJoin.Round;
                graphics.DrawPath(sparklePen, sparklePath);

                float circleSize = size * 0.45f;
                float circleX = centreX + size * 0.6f;
                float circleY = centreY - size * 0.6f - circleSize;

                using (Pen circlePen = new Pen(ForeColor, 1.5f))
                {
                    graphics.DrawEllipse(circlePen, circleX, circleY, circleSize, circleSize);
                }
            }
        }
    }
}