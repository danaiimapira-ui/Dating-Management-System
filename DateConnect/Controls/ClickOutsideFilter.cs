using System;
using System.Drawing;
using System.Windows.Forms;

namespace DateConnect.Controls
{
    // Closes a pop-up when the user clicks outside it.
    public class ClickOutsideFilter : IMessageFilter
    {
        // Windows mouse button messages.
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_RBUTTONDOWN = 0x0204;
        private const int WM_MBUTTONDOWN = 0x0207;
        private const int WM_NCLBUTTONDOWN = 0x00A1;   
        private const int WM_NCRBUTTONDOWN = 0x00A4;

        private readonly Action close;
        private readonly Func<Control?[]> getInsideControls;

        // Sets the closing action and the controls considered inside the pop-up.
        public ClickOutsideFilter(Action close, Func<Control?[]> getInsideControls)
        {
            this.close = close;
            this.getInsideControls = getInsideControls;
        }

        // Detects mouse clicks and closes the pop-up if the click is outside.
        public bool PreFilterMessage(ref System.Windows.Forms.Message m)
        {
            if (m.Msg == WM_LBUTTONDOWN || m.Msg == WM_RBUTTONDOWN || m.Msg == WM_MBUTTONDOWN ||
                m.Msg == WM_NCLBUTTONDOWN || m.Msg == WM_NCRBUTTONDOWN)
            {
                if (!IsInside(Cursor.Position))  
                {
                    close();
                }
            }

            return false;
        }

        // Checks whether the click is within any of the specified controls.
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
