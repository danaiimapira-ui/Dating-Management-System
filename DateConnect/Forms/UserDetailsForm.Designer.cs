namespace DateConnect
{
    partial class UserDetailsForm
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
            panelHeader = new Panel();
            buttonClose = new Button();
            labelUserTitle = new Label();
            tableLayoutPanelDetails = new TableLayoutPanel();
            panelUserInfo = new Panel();
            flowLayoutPanelDetails = new FlowLayoutPanel();
            labelUsernameID = new Label();
            labelNameAge = new Label();
            pictureBoxProfilePicture = new PictureBox();
            panelAbout = new Panel();
            panelActivityChart = new Panel();
            labelActivityTitle = new Label();
            flowLayoutPanelPhotos = new FlowLayoutPanel();
            labelPhotosTitle = new Label();
            labelBio = new Label();
            labelBioTitle = new Label();
            labelInterests = new Label();
            labelInterestsTitle = new Label();
            panelHeader.SuspendLayout();
            tableLayoutPanelDetails.SuspendLayout();
            panelUserInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxProfilePicture).BeginInit();
            panelAbout.SuspendLayout();
            panelActivityChart.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(255, 209, 220);
            panelHeader.BackgroundImageLayout = ImageLayout.None;
            panelHeader.Controls.Add(buttonClose);
            panelHeader.Controls.Add(labelUserTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(905, 90);
            panelHeader.TabIndex = 0;
            // 
            // buttonClose
            // 
            buttonClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonClose.BackColor = Color.Moccasin;
            buttonClose.FlatStyle = FlatStyle.Flat;
            buttonClose.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonClose.Location = new Point(768, 31);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(94, 32);
            buttonClose.TabIndex = 1;
            buttonClose.Text = "Close";
            buttonClose.UseVisualStyleBackColor = false;
            buttonClose.Click += buttonClose_Click;
            // 
            // labelUserTitle
            // 
            labelUserTitle.AutoSize = true;
            labelUserTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelUserTitle.ForeColor = Color.Firebrick;
            labelUserTitle.Location = new Point(35, 29);
            labelUserTitle.Name = "labelUserTitle";
            labelUserTitle.Size = new Size(170, 38);
            labelUserTitle.TabIndex = 0;
            labelUserTitle.Text = "User profile";
            // 
            // tableLayoutPanelDetails
            // 
            tableLayoutPanelDetails.ColumnCount = 2;
            tableLayoutPanelDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tableLayoutPanelDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableLayoutPanelDetails.Controls.Add(panelUserInfo, 0, 0);
            tableLayoutPanelDetails.Controls.Add(panelAbout, 1, 0);
            tableLayoutPanelDetails.Dock = DockStyle.Fill;
            tableLayoutPanelDetails.Location = new Point(0, 90);
            tableLayoutPanelDetails.Name = "tableLayoutPanelDetails";
            tableLayoutPanelDetails.Padding = new Padding(15, 0, 15, 0);
            tableLayoutPanelDetails.RowCount = 1;
            tableLayoutPanelDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelDetails.Size = new Size(905, 425);
            tableLayoutPanelDetails.TabIndex = 1;
            // 
            // panelUserInfo
            // 
            panelUserInfo.BackColor = Color.White;
            panelUserInfo.Controls.Add(flowLayoutPanelDetails);
            panelUserInfo.Controls.Add(labelUsernameID);
            panelUserInfo.Controls.Add(labelNameAge);
            panelUserInfo.Controls.Add(pictureBoxProfilePicture);
            panelUserInfo.Dock = DockStyle.Fill;
            panelUserInfo.Location = new Point(25, 10);
            panelUserInfo.Margin = new Padding(10, 10, 10, 10);
            panelUserInfo.Name = "panelUserInfo";
            panelUserInfo.Size = new Size(330, 405);
            panelUserInfo.TabIndex = 0;
            // 
            // flowLayoutPanelDetails
            // 
            flowLayoutPanelDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanelDetails.AutoScroll = true;
            flowLayoutPanelDetails.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelDetails.Location = new Point(43, 278);
            flowLayoutPanelDetails.Name = "flowLayoutPanelDetails";
            flowLayoutPanelDetails.Size = new Size(249, 86);
            flowLayoutPanelDetails.TabIndex = 3;
            flowLayoutPanelDetails.WrapContents = false;
            // 
            // labelUsernameID
            // 
            labelUsernameID.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelUsernameID.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelUsernameID.ForeColor = Color.DimGray;
            labelUsernameID.Location = new Point(114, 230);
            labelUsernameID.Name = "labelUsernameID";
            labelUsernameID.Size = new Size(102, 23);
            labelUsernameID.TabIndex = 2;
            labelUsernameID.Text = "@username · ID";
            labelUsernameID.TextAlign = ContentAlignment.TopCenter;
            // 
            // labelNameAge
            // 
            labelNameAge.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelNameAge.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelNameAge.Location = new Point(120, 194);
            labelNameAge.Name = "labelNameAge";
            labelNameAge.Size = new Size(86, 28);
            labelNameAge.TabIndex = 1;
            labelNameAge.Text = "Name, Age";
            labelNameAge.TextAlign = ContentAlignment.TopCenter;
            // 
            // pictureBoxProfilePicture
            // 
            pictureBoxProfilePicture.Anchor = AnchorStyles.Top;
            pictureBoxProfilePicture.BackColor = Color.White;
            pictureBoxProfilePicture.BackgroundImage = Properties.Resources.User_Details__Profile;
            pictureBoxProfilePicture.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBoxProfilePicture.Location = new Point(85, 31);
            pictureBoxProfilePicture.Name = "pictureBoxProfilePicture";
            pictureBoxProfilePicture.Size = new Size(150, 150);
            pictureBoxProfilePicture.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxProfilePicture.TabIndex = 0;
            pictureBoxProfilePicture.TabStop = false;
            // 
            // panelAbout
            // 
            panelAbout.BackColor = Color.White;
            panelAbout.Controls.Add(panelActivityChart);
            panelAbout.Controls.Add(flowLayoutPanelPhotos);
            panelAbout.Controls.Add(labelPhotosTitle);
            panelAbout.Controls.Add(labelBio);
            panelAbout.Controls.Add(labelBioTitle);
            panelAbout.Controls.Add(labelInterests);
            panelAbout.Controls.Add(labelInterestsTitle);
            panelAbout.Dock = DockStyle.Fill;
            panelAbout.Location = new Point(375, 10);
            panelAbout.Margin = new Padding(10, 10, 10, 10);
            panelAbout.Name = "panelAbout";
            panelAbout.Size = new Size(505, 405);
            panelAbout.TabIndex = 1;
            // 
            // panelActivityChart
            // 
            panelActivityChart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelActivityChart.BackColor = Color.FromArgb(251, 234, 240);
            panelActivityChart.Controls.Add(labelActivityTitle);
            panelActivityChart.Location = new Point(20, 434);
            panelActivityChart.Name = "panelActivityChart";
            panelActivityChart.Size = new Size(466, 0);
            panelActivityChart.TabIndex = 6;
            panelActivityChart.Paint += panelActivityChart_Paint;
            panelActivityChart.Resize += panelActivityChart_Resize;
            // 
            // labelActivityTitle
            // 
            labelActivityTitle.AutoSize = true;
            labelActivityTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelActivityTitle.Location = new Point(9, 9);
            labelActivityTitle.Name = "labelActivityTitle";
            labelActivityTitle.Size = new Size(263, 23);
            labelActivityTitle.TabIndex = 0;
            labelActivityTitle.Text = "Messages sent in the last 7 days";
            // 
            // flowLayoutPanelPhotos
            // 
            flowLayoutPanelPhotos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanelPhotos.AutoScroll = true;
            flowLayoutPanelPhotos.Location = new Point(20, 316);
            flowLayoutPanelPhotos.Name = "flowLayoutPanelPhotos";
            flowLayoutPanelPhotos.Size = new Size(466, 102);
            flowLayoutPanelPhotos.TabIndex = 5;
            flowLayoutPanelPhotos.WrapContents = false;
            // 
            // labelPhotosTitle
            // 
            labelPhotosTitle.AutoSize = true;
            labelPhotosTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPhotosTitle.Location = new Point(20, 278);
            labelPhotosTitle.Name = "labelPhotosTitle";
            labelPhotosTitle.Size = new Size(64, 23);
            labelPhotosTitle.TabIndex = 4;
            labelPhotosTitle.Text = "Photos";
            // 
            // labelBio
            // 
            labelBio.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelBio.Location = new Point(20, 180);
            labelBio.Name = "labelBio";
            labelBio.Size = new Size(514, 75);
            labelBio.TabIndex = 3;
            labelBio.Text = "Bio here";
            // 
            // labelBioTitle
            // 
            labelBioTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelBioTitle.AutoSize = true;
            labelBioTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelBioTitle.Location = new Point(20, 140);
            labelBioTitle.Name = "labelBioTitle";
            labelBioTitle.Size = new Size(36, 23);
            labelBioTitle.TabIndex = 2;
            labelBioTitle.Text = "Bio";
            // 
            // labelInterests
            // 
            labelInterests.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelInterests.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelInterests.Location = new Point(20, 54);
            labelInterests.Name = "labelInterests";
            labelInterests.Size = new Size(466, 75);
            labelInterests.TabIndex = 1;
            labelInterests.Text = "Interests here";
            // 
            // labelInterestsTitle
            // 
            labelInterestsTitle.AutoSize = true;
            labelInterestsTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelInterestsTitle.Location = new Point(20, 20);
            labelInterestsTitle.Name = "labelInterestsTitle";
            labelInterestsTitle.Size = new Size(78, 23);
            labelInterestsTitle.TabIndex = 0;
            labelInterestsTitle.Text = "Interests";
            // 
            // UserDetailsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            ClientSize = new Size(905, 515);
            Controls.Add(tableLayoutPanelDetails);
            Controls.Add(panelHeader);
            Name = "UserDetailsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "User Details - DateConnect";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            tableLayoutPanelDetails.ResumeLayout(false);
            panelUserInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxProfilePicture).EndInit();
            panelAbout.ResumeLayout(false);
            panelAbout.PerformLayout();
            panelActivityChart.ResumeLayout(false);
            panelActivityChart.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelUserTitle;
        private Button buttonClose;
        private TableLayoutPanel tableLayoutPanelDetails;
        private Panel panelUserInfo;
        private PictureBox pictureBoxProfilePicture;
        private Label labelNameAge;
        private Label labelUsernameID;
        private Panel panelAbout;
        private Label labelInterestsTitle;
        private Label labelInterests;
        private Label labelBioTitle;
        private Label labelBio;
        private Label labelPhotosTitle;
        private FlowLayoutPanel flowLayoutPanelPhotos;
        private Panel panelActivityChart;
        private Label labelActivityTitle;
        private FlowLayoutPanel flowLayoutPanelDetails;
    }
}