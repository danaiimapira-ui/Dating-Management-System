using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace DateConnect
{
    //Displays all of a user's photos in a scrollable grid
    public class AllPhotosForm : Form
    {
        private Panel panelClip = new Panel();
        private FlowLayoutPanel flowLayoutPanelAllPhotos = new FlowLayoutPanel();
        private ChatScrollBar photosScrollBar = new ChatScrollBar();

        // Initialises the form and adds each photo as a clickable rounded panel
        public AllPhotosForm(List<Image> photos)
        {
            Text = "All photos - DateConnect";
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(840, 600);
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            Padding = new Padding(20, 20, 6, 20);

            photosScrollBar.Dock = DockStyle.Right;
            photosScrollBar.BackColor = BackColor;

            panelClip.Dock = DockStyle.Fill;
            panelClip.BackColor = BackColor;
            panelClip.Resize += panelClip_Resize;

            flowLayoutPanelAllPhotos.AutoScroll = true;
            flowLayoutPanelAllPhotos.BackColor = BackColor;
            flowLayoutPanelAllPhotos.Location = new Point(0, 0);
            panelClip.Controls.Add(flowLayoutPanelAllPhotos);

            Controls.Add(panelClip);
            Controls.Add(photosScrollBar);

            foreach (Image photo in photos)
            {
                RoundedPanel photoPanel = new RoundedPanel();
                photoPanel.Size = new Size(180, 150);
                photoPanel.CornerRadius = 12;
                photoPanel.BackColor = Color.FromArgb(250, 228, 234);
                photoPanel.BackgroundImage = photo;
                photoPanel.Margin = new Padding(0, 0, 14, 14);
                photoPanel.Cursor = Cursors.Hand;
                photoPanel.Click += photo_Click;
                flowLayoutPanelAllPhotos.Controls.Add(photoPanel);
            }

            photosScrollBar.Attach(flowLayoutPanelAllPhotos);
        }

        // Adjusts the photo list size to hide the default scrollbar
        private void panelClip_Resize(object? sender, EventArgs e)
        {
            flowLayoutPanelAllPhotos.Size = new Size(panelClip.ClientSize.Width + SystemInformation.VerticalScrollBarWidth,
                                                     panelClip.ClientSize.Height);
        }

        // Opens the clicked photo in the photo viewer
        private void photo_Click(object? sender, EventArgs e)
        {
            RoundedPanel clickedPhoto = (RoundedPanel)sender!;

            using (PhotoViewerForm photoViewerForm = new PhotoViewerForm(clickedPhoto.BackgroundImage!))
            {
                photoViewerForm.ShowDialog(this);
            }
        }
    }
}