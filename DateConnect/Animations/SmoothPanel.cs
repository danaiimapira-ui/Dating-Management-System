using System.Windows.Forms;

namespace DateConnect
{
    // Panel that reduces flickering
    public class SmoothPanel : Panel
    {
        public SmoothPanel()
        {
            DoubleBuffered = true;
        }
    }
}