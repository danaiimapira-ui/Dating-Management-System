using System.Windows.Forms;

namespace DateConnect.Controls
{
    // Enables double buffering to reduce flickering when scrolling.
    public class BufferedFlowPanel : FlowLayoutPanel
    {
        public BufferedFlowPanel()
        {
            DoubleBuffered = true;
        }
    }
}
