using System.Drawing;
using System.Windows.Forms;

namespace DateConnect
{
    public class PhotoViewerForm : Form
    {
        private PictureBox pictureBoxPhoto = new PictureBox();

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