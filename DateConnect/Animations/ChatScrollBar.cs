using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Security.Policy;
using System.Windows.Forms;

namespace DateConnect
{
    // Custom scrollbar for the chat panel
    public class ChatScrollBar : Control
    {
        private const int BarWidth = 8;
        private const int EndGap = 4;

        private readonly Color trackColor = Color.FromArgb(240, 214, 223);
        private readonly Color thumbColor = Color.FromArgb(139, 30, 63);
        private readonly Color thumbHoverColor = Color.FromArgb(112, 22, 50);

        private ScrollableControl? chatPanel;
        private bool isHovering = false;
        private bool isDragging = false;
        private int dragStartMouseY;
        private int dragStartScroll;

        public ChatScrollBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            Width = 12;
            Cursor = Cursors.Hand;
        }

        public void Attach(ScrollableControl panel)
        {
            chatPanel = panel;
            chatPanel.Scroll += ChatPanel_Scroll;
            chatPanel.MouseWheel += ChatPanel_MouseWheel;
            chatPanel.Layout += ChatPanel_Layout;
            chatPanel.Resize += ChatPanel_Resize;
        }

        private void ChatPanel_Scroll(object? sender, ScrollEventArgs e) { Invalidate(); }
        private void ChatPanel_MouseWheel(object? sender, MouseEventArgs e) { Invalidate(); }
        private void ChatPanel_Layout(object? sender, LayoutEventArgs e) { Invalidate(); }
        private void ChatPanel_Resize(object? sender, EventArgs e) { Invalidate(); }

        private int GetMaximumScroll()
        {
            if (chatPanel == null)
            {
                return 0;
            }

            return Math.Max(0, chatPanel.DisplayRectangle.Height - chatPanel.ClientSize.Height);
        }

        // Calculates the size and position of the scrollbar thumb
        private Rectangle GetThumbArea()
        {
            int maximumScroll = GetMaximumScroll();

            if (chatPanel == null || maximumScroll == 0)
            {
                return Rectangle.Empty;
            }

            int trackHeight = Height - EndGap * 2;
            int contentHeight = chatPanel.DisplayRectangle.Height;
            int thumbHeight = Math.Max(30, trackHeight * chatPanel.ClientSize.Height / contentHeight);

            int scrolled = Math.Min(-chatPanel.AutoScrollPosition.Y, maximumScroll);
            int thumbTop = EndGap + (trackHeight - thumbHeight) * scrolled / maximumScroll;

            return new Rectangle((Width - BarWidth) / 2, thumbTop, BarWidth, thumbHeight);
        }

        private void ScrollChatTo(int scrollPosition)
        {
            if (chatPanel == null)
            {
                return;
            }

            scrollPosition = Math.Max(0, Math.Min(scrollPosition, GetMaximumScroll()));
            chatPanel.AutoScrollPosition = new Point(0, scrollPosition);
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            Rectangle thumb = GetThumbArea();
            if (chatPanel == null || thumb.IsEmpty)
            {
                return;
            }

            if (!thumb.Contains(e.Location))
            {
                int trackSpace = Height - EndGap * 2 - thumb.Height;
                int wantedTop = e.Y - thumb.Height / 2 - EndGap;
                ScrollChatTo(wantedTop * GetMaximumScroll() / Math.Max(1, trackSpace));
            }

            isDragging = true;
            dragStartMouseY = e.Y;
            dragStartScroll = -chatPanel.AutoScrollPosition.Y;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (!isDragging)
            {
                return;
            }

            Rectangle thumb = GetThumbArea();
            int trackSpace = Height - EndGap * 2 - thumb.Height;
            if (thumb.IsEmpty || trackSpace <= 0)
            {
                return;
            }

            int mouseMoved = e.Y - dragStartMouseY;
            ScrollChatTo(dragStartScroll + mouseMoved * GetMaximumScroll() / trackSpace);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            isDragging = false;
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            isHovering = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            isHovering = false;
            Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);

            if (chatPanel != null)
            {
                ScrollChatTo(-chatPanel.AutoScrollPosition.Y - e.Delta);
            }
        }

        // Draws the rounded scrollbar and its thumb
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Color outsideColor = Parent != null ? Parent.BackColor : BackColor;
            graphics.Clear(outsideColor);

            Rectangle thumb = GetThumbArea();

            if (thumb.IsEmpty)
            {
                return;
            }

            Rectangle track = new Rectangle((Width - BarWidth) / 2, EndGap, BarWidth, Height - EndGap * 2);

            using (GraphicsPath trackPath = RoundedPanel.CreateRoundedPath(track, BarWidth / 2))
            using (SolidBrush trackBrush = new SolidBrush(trackColor))
            {
                graphics.FillPath(trackBrush, trackPath);
            }

            Color currentThumbColor = isHovering || isDragging ? thumbHoverColor : thumbColor;

            using (GraphicsPath thumbPath = RoundedPanel.CreateRoundedPath(thumb, BarWidth / 2))
            using (SolidBrush thumbBrush = new SolidBrush(currentThumbColor))
            {
                graphics.FillPath(thumbBrush, thumbPath);
            }
        }
    }
}