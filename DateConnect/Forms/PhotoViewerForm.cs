using System.Drawing;
using System.Windows.Forms;

namespace DateConnect
{
    // Displays a selected photo in a separate window.
    public class PhotoViewerForm : Form
    {
        // Initialises the photo viewer with the selected image.
        private PictureBox pictureBoxPhoto = new PictureBox();

        // Scales the photo to fit the window while preserving its aspect ratio.
        public PhotoViewerForm(Image photo)
        {
            Text = "Photo - DateConnect";
            BackColor = Color.FromArgb(40, 20, 28);
            ClientSize = new Size(820, 620);
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;

            pictureBoxPhoto.Dock = DockStyle.Fill;
            pictureBoxPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxPhoto.Image = photo;

            Controls.Add(pictureBoxPhoto);
        }
    }
}