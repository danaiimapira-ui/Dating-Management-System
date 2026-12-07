using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace DateConnect.Controls
{
    // Draws a profile's interests as rounded tags. ONE control paints them all:
    // a label per tag would be up to 7 extra windows on every card, which is
    // what made scrolling the results slow.
    public class InterestTagsControl : Control
    {
        private const int MaxLines = 2;

        private string[] interests = Array.Empty<string>();

        public InterestTagsControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
        }

        // Interests are stored as "History, Art, Architecture" -> one tag each
        public void SetInterests(string? text)
        {
            interests = (text ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            Invalidate();   // "please repaint me"
        }

        // The height these tags need (one or two lines)
        public int GetNeededHeight()
        {
            if (interests.Length == 0)
            {
                return SearchTheme.CardTextFont.Height;
            }

            return ArrangeTags(Width).Max(tag => tag.Area.Bottom);
        }

        // As many tags as fit in two lines, then "+2 more" for the rest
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

        // Left to right, starting a new line when one is full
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
                        TextFormatFlags.NoPrefix);   // NoPrefix: show "&" as it is
                }
            }
        }
    }
}
