using System.Windows.Forms;

namespace DateConnect.Controls
{
    // A FlowLayoutPanel that is double buffered: it paints to a hidden picture
    // first and shows it all at once, so scrolling doesn't flicker.
    // (DoubleBuffered is "protected", so it can only be set from a subclass.)
    public class BufferedFlowPanel : FlowLayoutPanel
    {
        public BufferedFlowPanel()
        {
            DoubleBuffered = true;
        }
    }
}
