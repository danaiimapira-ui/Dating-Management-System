namespace DateConnect.Forms
{
    partial class MatchDetailsForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelName = new Label();
            labelLocation = new Label();
            labelGender = new Label();
            labelInterests = new Label();
            labelBio = new Label();
            pictureBoxProfile = new PictureBox();
            buttonUnmatch = new Button();
            buttonBack = new Button();
            pictureBox1 = new PictureBox();
            panelProfile = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBoxProfile).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelProfile.SuspendLayout();
            SuspendLayout();
            // 
            // labelName
            // 
            labelName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelName.AutoSize = true;
            labelName.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelName.Location = new Point(338, 36);
            labelName.Name = "labelName";
            labelName.Size = new Size(109, 41);
            labelName.TabIndex = 0;
            labelName.Text = "Name:";
            // 
            // labelLocation
            // 
            labelLocation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelLocation.AutoSize = true;
            labelLocation.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLocation.Location = new Point(338, 121);
            labelLocation.Name = "labelLocation";
            labelLocation.Size = new Size(146, 41);
            labelLocation.TabIndex = 1;
            labelLocation.Text = "Location:";
            // 
            // labelGender
            // 
            labelGender.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelGender.AutoSize = true;
            labelGender.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelGender.Location = new Point(338, 203);
            labelGender.Name = "labelGender";
            labelGender.Size = new Size(129, 41);
            labelGender.TabIndex = 2;
            labelGender.Text = "Gender:";
            // 
            // labelInterests
            // 
            labelInterests.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelInterests.AutoSize = true;
            labelInterests.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelInterests.Location = new Point(34, 321);
            labelInterests.Name = "labelInterests";
            labelInterests.Size = new Size(148, 41);
            labelInterests.TabIndex = 3;
            labelInterests.Text = "Interests:";
            // 
            // labelBio
            // 
            labelBio.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelBio.AutoSize = true;
            labelBio.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelBio.Location = new Point(34, 449);
            labelBio.Name = "labelBio";
            labelBio.Size = new Size(165, 41);
            labelBio.TabIndex = 4;
            labelBio.Text = "About me:";
            // 
            // pictureBoxProfile
            // 
            pictureBoxProfile.Location = new Point(34, 17);
            pictureBoxProfile.Name = "pictureBoxProfile";
            pictureBoxProfile.Size = new Size(250, 227);
            pictureBoxProfile.TabIndex = 5;
            pictureBoxProfile.TabStop = false;
            // 
            // buttonUnmatch
            // 
            buttonUnmatch.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonUnmatch.BackColor = Color.Firebrick;
            buttonUnmatch.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonUnmatch.ForeColor = Color.White;
            buttonUnmatch.Location = new Point(967, 613);
            buttonUnmatch.Name = "buttonUnmatch";
            buttonUnmatch.Size = new Size(174, 61);
            buttonUnmatch.TabIndex = 6;
            buttonUnmatch.Text = "Unmatch";
            buttonUnmatch.UseVisualStyleBackColor = false;
            buttonUnmatch.Click += buttonUnmatch_Click;
            // 
            // buttonBack
            // 
            buttonBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonBack.Location = new Point(1167, 613);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(174, 61);
            buttonBack.TabIndex = 7;
            buttonBack.Text = "Back";
            buttonBack.UseVisualStyleBackColor = true;
            buttonBack.Click += buttonBack_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.BackgroundImage = Properties.Resources.profile_placeholder;
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Location = new Point(34, 17);
            pictureBox1.Margin = new Padding(6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Padding = new Padding(11, 10, 11, 10);
            pictureBox1.Size = new Size(250, 227);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 21;
            pictureBox1.TabStop = false;
            // 
            // panelProfile
            // 
            panelProfile.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelProfile.Controls.Add(buttonUnmatch);
            panelProfile.Controls.Add(labelBio);
            panelProfile.Controls.Add(buttonBack);
            panelProfile.Controls.Add(labelInterests);
            panelProfile.Controls.Add(pictureBox1);
            panelProfile.Controls.Add(labelName);
            panelProfile.Controls.Add(labelLocation);
            panelProfile.Controls.Add(pictureBoxProfile);
            panelProfile.Controls.Add(labelGender);
            panelProfile.Location = new Point(-2, 0);
            panelProfile.Name = "panelProfile";
            panelProfile.Size = new Size(1372, 710);
            panelProfile.TabIndex = 22;
            // 
            // MatchDetailsForm
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cornsilk;
            ClientSize = new Size(1369, 710);
            Controls.Add(panelProfile);
            Name = "MatchDetailsForm";
            Text = "MatchDetailsForm";
            ((System.ComponentModel.ISupportInitialize)pictureBoxProfile).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelProfile.ResumeLayout(false);
            panelProfile.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label labelName;
        private Label labelLocation;
        private Label labelGender;
        private Label labelInterests;
        private Label labelBio;
        private PictureBox pictureBoxProfile;
        private Button buttonUnmatch;
        private Button buttonBack;
        private PictureBox pictureBox1;
        private Panel panelProfile;
    }
}