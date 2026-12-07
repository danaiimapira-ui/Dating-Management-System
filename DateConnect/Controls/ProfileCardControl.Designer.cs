namespace DateConnect.Controls
{
    partial class ProfileCardControl
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        // Layout only. Colours are set in ApplyTheme() (ProfileCardControl.cs)
        // from SearchTheme (fonts too), so the designer preview shows defaults.

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelCard = new RoundedPanel();
            picPhoto = new PictureBox();
            labelNameAge = new Label();
            labelLocation = new Label();
            interestTags = new InterestTagsControl();
            labelBio = new Label();
            buttonView = new RoundedButton();
            buttonLike = new RoundedButton();
            buttonMessage = new RoundedButton();
            panelCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPhoto).BeginInit();
            SuspendLayout();
            //
            // panelCard
            //
            panelCard.Controls.Add(picPhoto);
            panelCard.Controls.Add(labelNameAge);
            panelCard.Controls.Add(labelLocation);
            panelCard.Controls.Add(interestTags);
            panelCard.Controls.Add(labelBio);
            panelCard.Controls.Add(buttonView);
            panelCard.Controls.Add(buttonLike);
            panelCard.Controls.Add(buttonMessage);
            panelCard.CornerRadius = 14;
            panelCard.Dock = DockStyle.Fill;
            panelCard.Location = new Point(0, 0);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(280, 256);
            panelCard.TabIndex = 0;
            //
            // picPhoto
            //
            picPhoto.Location = new Point(14, 14);
            picPhoto.Name = "picPhoto";
            picPhoto.Size = new Size(64, 64);
            picPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            picPhoto.TabIndex = 0;
            picPhoto.TabStop = false;
            //
            // labelNameAge
            //
            labelNameAge.AutoEllipsis = true;
            labelNameAge.Location = new Point(82, 18);
            labelNameAge.Name = "labelNameAge";
            labelNameAge.Size = new Size(195, 26);
            labelNameAge.TabIndex = 1;
            labelNameAge.Text = "Name, 25";
            labelNameAge.UseMnemonic = false;
            //
            // labelLocation
            //
            labelLocation.AutoEllipsis = true;
            labelLocation.Location = new Point(82, 46);
            labelLocation.Name = "labelLocation";
            labelLocation.Size = new Size(195, 22);
            labelLocation.TabIndex = 2;
            labelLocation.Text = "Location";
            //
            // interestTags
            //
            interestTags.Location = new Point(14, 90);
            interestTags.Name = "interestTags";
            interestTags.Size = new Size(252, 58);
            interestTags.TabIndex = 3;
            //
            // labelBio
            //
            labelBio.AutoEllipsis = true;
            labelBio.Location = new Point(12, 156);
            labelBio.Name = "labelBio";
            labelBio.Size = new Size(256, 42);
            labelBio.TabIndex = 7;
            labelBio.Text = "Bio";
            labelBio.UseMnemonic = false;
            //
            // buttonView
            //
            buttonView.CornerRadius = 10;
            buttonView.Location = new Point(14, 206);
            buttonView.Name = "buttonView";
            buttonView.Size = new Size(78, 36);
            buttonView.TabIndex = 4;
            buttonView.Text = "View";
            buttonView.Click += buttonView_Click;
            //
            // buttonLike
            //
            buttonLike.CornerRadius = 10;
            buttonLike.Location = new Point(101, 206);
            buttonLike.Name = "buttonLike";
            buttonLike.Size = new Size(78, 36);
            buttonLike.TabIndex = 5;
            buttonLike.Text = "Like";
            buttonLike.Click += buttonLike_Click;
            //
            // buttonMessage
            //
            buttonMessage.CornerRadius = 10;
            buttonMessage.Location = new Point(188, 206);
            buttonMessage.Name = "buttonMessage";
            buttonMessage.Size = new Size(78, 36);
            buttonMessage.TabIndex = 6;
            buttonMessage.Text = "Message";
            buttonMessage.Click += buttonMessage_Click;
            //
            // ProfileCardControl
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelCard);
            Margin = new Padding(8);
            Name = "ProfileCardControl";
            Size = new Size(280, 256);
            panelCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picPhoto).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private RoundedPanel panelCard;
        private PictureBox picPhoto;
        private Label labelNameAge;
        private Label labelLocation;
        private InterestTagsControl interestTags;
        private Label labelBio;
        private RoundedButton buttonView;
        private RoundedButton buttonLike;
        private RoundedButton buttonMessage;
    }
}
