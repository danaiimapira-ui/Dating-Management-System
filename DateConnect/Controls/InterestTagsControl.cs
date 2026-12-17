using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace DateConnect.Controls
{
    // Displays profile interests as rounded tags within a single control.
    public class InterestTagsControl : Control
    {
        private const int MaxLines = 2;

        private string[] interests = Array.Empty<string>();

        // Enables smooth rendering and prevents the control from receiving focus.
        public InterestTagsControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
        }

        // Splits comma-separated interests into individual tags.
        public void SetInterests(string? text)
        {
            interests = (text ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            Invalidate();   
        }

        // Calculates the height required to display the interest tags.
        public int GetNeededHeight()
        {
            if (interests.Length == 0)
            {
                return SearchTheme.CardTextFont.Height;
            }

            return ArrangeTags(Width).Max(tag => tag.Area.Bottom);
        }

        // Displays up to two lines of tags and shows the remaining count as "+X more".
        private List<(string Text, Rectangle Area)> ArrangeTags(int width)
        {
            for (int shown = interests.Length; shown > 0; shown--)
            {
                List<string> texts = interests.Take(shown).ToList();

                if (shown < interests.Length)
                {
                    texts.Add("+" + (interests.Length - shown) + " more");
                }

                List<(string Text, Rectangle Area)> tags = PlaceTags(texts, width);

                if (tags.Select(tag => tag.Area.Y).Distinct().Count() <= MaxLines)
                {
                    return tags;
                }
            }

            return PlaceTags(interests.Take(1).ToList(), width);
        }

        // Positions tags from left to right and wraps them onto a new line when needed.
        private static List<(string Text, Rectangle Area)> PlaceTags(List<string> texts, int width)
        {
            List<(string Text, Rectangle Area)> tags = new List<(string Text, Rectangle Area)>();
            int gap = SearchTheme.Scale(6);
            int x = 0, y = 0;

            foreach (string text in texts)
            {
                Size size = TextRenderer.MeasureText(text, SearchTheme.TagFont, Size.Empty, TextFormatFlags.NoPrefix);
                int tagWidth = Math.Min(size.Width + SearchTheme.Scale(12), width);
                int tagHeight = size.Height + SearchTheme.Scale(6);

                if (x > 0 && x + tagWidth > width)
                {
                    x = 0;
                    y += tagHeight + gap;
                }

                tags.Add((text, new Rectangle(x, y, tagWidth, tagHeight)));
                x += tagWidth + gap;
            }

            return tags;
        }

        // Draws the rounded interest tags or a message if no interests are listed.
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(BackColor);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (interests.Length == 0)
            {
                TextRenderer.DrawText(e.Graphics, "No interests listed", SearchTheme.CardTextFont,
                                      Point.Empty, SearchTheme.MutedText);
                return;
            }

            using (SolidBrush fill = new SolidBrush(SearchTheme.ChipBackground))
            {
                foreach ((string text, Rectangle area) in ArrangeTags(Width))
                {
                    Rectangle shape = new Rectangle(area.X, area.Y, area.Width - 1, area.Height - 1);

                    using (GraphicsPath path = RoundedPanel.CreateRoundedPath(shape, SearchTheme.Scale(12)))
                    {
                        e.Graphics.FillPath(fill, path);
                    }

                    TextRenderer.DrawText(e.Graphics, text, SearchTheme.TagFont, area,
                        SearchTheme.Burgundy,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                        TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis |
                        TextFormatFlags.NoPrefix);  
                }
            }
        }
    }
}
