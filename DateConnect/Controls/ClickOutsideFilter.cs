using System;
using System.Drawing;
using System.Windows.Forms;

namespace DateConnect.Controls
{
    // Closes a pop-up (the search dropdown, the filter card) when the user
    // clicks anywhere else.
    // An IMessageFilter sees every mouse and keyboard message in the app before
    // any control does. This one only watches for mouse clicks, and never "eats"
    // them (it returns false), so the clicked control still works as normal.
    public class ClickOutsideFilter : IMessageFilter
    {
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_RBUTTONDOWN = 0x0204;
        private const int WM_MBUTTONDOWN = 0x0207;
        private const int WM_NCLBUTTONDOWN = 0x00A1;   // title bar / window border
        private const int WM_NCRBUTTONDOWN = 0x00A4;

        private readonly Action close;
        private readonly Func<Control?[]> getInsideControls;

        // close = what to do; getInsideControls = the controls that count as "inside"
        public ClickOutsideFilter(Action close, Func<Control?[]> getInsideControls)
        {
            this.close = close;
            this.getInsideControls = getInsideControls;
        }

        // System.Windows.Forms.Message in full: the app also has a Models.Message class
        public bool PreFilterMessage(ref System.Windows.Forms.Message m)
        {
            if (m.Msg == WM_LBUTTONDOWN || m.Msg == WM_RBUTTONDOWN || m.Msg == WM_MBUTTONDOWN ||
                m.Msg == WM_NCLBUTTONDOWN || m.Msg == WM_NCRBUTTONDOWN)
            {
                if (!IsInside(Cursor.Position))   // screen coordinates
                {
                    close();
                }
            }

            return false;
        }

        private bool IsInside(Point click)
        {
            foreach (Control? control in getInsideControls())
            {
                if (control != null && !control.IsDisposed &&
                    control.RectangleToScreen(control.ClientRectangle).Contains(click))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
