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
        private const int MaxTags = 6;

        private readonly List<string> tags = new List<string>();

        public InterestTagsControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
        }

        // Interests are stored as "History, Art, Architecture" -> one tag each
        public void SetInterests(string? interests)
        {
            string[] all = (interests ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            tags.Clear();
            tags.AddRange(all.Take(MaxTags));

            if (all.Length > MaxTags)
            {
                tags.Add("+" + (all.Length - MaxTags) + " more");
            }

            Invalidate();   // "please repaint me"
        }

        // Where each tag goes: left to right, starting a new line when one is full
        private List<Rectangle> GetTagAreas(int width)
        {
            List<Rectangle> areas = new List<Rectangle>();
            int gap = SearchTheme.Scale(6);
            int x = 0, y = 0;

            foreach (string tag in tags)
            {
                Size text = TextRenderer.MeasureText(tag, SearchTheme.TagFont);
                int tagWidth = Math.Min(text.Width + SearchTheme.Scale(12), width);
                int tagHeight = text.Height + SearchTheme.Scale(6);

                if (x > 0 && x + tagWidth > width)
                {
                    x = 0;
                    y += tagHeight + gap;
                }

                areas.Add(new Rectangle(x, y, tagWidth, tagHeight));
                x += tagWidth + gap;
            }

            return areas;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(BackColor);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (tags.Count == 0)
            {
                TextRenderer.DrawText(e.Graphics, "No interests listed", SearchTheme.CardTextFont,
                                      Point.Empty, SearchTheme.MutedText);
                return;
            }

            List<Rectangle> areas = GetTagAreas(Width);

            using (SolidBrush fill = new SolidBrush(SearchTheme.ChipBackground))
            {
                for (int i = 0; i < tags.Count; i++)
                {
                    Rectangle shape = new Rectangle(areas[i].X, areas[i].Y,
                                                    areas[i].Width - 1, areas[i].Height - 1);

                    using (GraphicsPath path = RoundedPanel.CreateRoundedPath(shape, SearchTheme.Scale(12)))
                    {
                        e.Graphics.FillPath(fill, path);
                    }

                    TextRenderer.DrawText(e.Graphics, tags[i], SearchTheme.TagFont, areas[i],
                        SearchTheme.Burgundy,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                        TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis |
                        TextFormatFlags.NoPrefix);   // NoPrefix: show "&" as it is
                }
            }
        }
    }
}
