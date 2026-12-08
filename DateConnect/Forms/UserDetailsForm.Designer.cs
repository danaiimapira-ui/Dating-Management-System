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
            buttonBlockedUsers = new RoundedButton();
            buttonClose = new RoundedButton();
            labelUserTitle = new Label();
            tableLayoutPanelDetails = new TableLayoutPanel();
            tableLayoutPanelLeft = new TableLayoutPanel();
            tableLayoutPanelRight = new TableLayoutPanel();
            panelUserInfo = new RoundedPanel();
            roundedPanelProfilePicture = new RoundedPanel();
            labelDefaultPicture = new Label();
            labelNameAge = new Label();
            labelUsernameID = new Label();
            roundedPanelAccountCard = new RoundedPanel();
            labelAccountTitle = new Label();
            flowLayoutPanelDetails = new FlowLayoutPanel();
            panelAbout = new RoundedPanel();
            labelInterestsTitle = new Label();
            flowLayoutPanelInterests = new FlowLayoutPanel();
            panelAboutLine = new Panel();
            labelBioTitle = new Label();
            labelBio = new Label();
            roundedPanelPhotosCard = new RoundedPanel();
            labelPhotosTitle = new Label();
            flowLayoutPanelPhotos = new FlowLayoutPanel();
            roundedPanelActivityCard = new RoundedPanel();
            panelActivityChart = new Panel();
            labelActivityTitle = new Label();
            panelHeader.SuspendLayout();
            tableLayoutPanelDetails.SuspendLayout();
            tableLayoutPanelLeft.SuspendLayout();
            tableLayoutPanelRight.SuspendLayout();
            panelUserInfo.SuspendLayout();
            roundedPanelAccountCard.SuspendLayout();
            panelAbout.SuspendLayout();
            roundedPanelPhotosCard.SuspendLayout();
            roundedPanelActivityCard.SuspendLayout();
            panelActivityChart.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(255, 248, 245);
            panelHeader.Controls.Add(labelUserTitle);
            panelHeader.Controls.Add(buttonClose);
            panelHeader.Controls.Add(buttonBlockedUsers);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1180, 96);
            panelHeader.TabIndex = 0;
            // 
            // buttonClose
            // 
            buttonClose.BackColor = Color.FromArgb(248, 222, 230);
            buttonClose.CornerRadius = 12;
            buttonClose.FlatStyle = FlatStyle.Flat;
            buttonClose.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonClose.ForeColor = Color.FromArgb(139, 30, 63);
            buttonClose.HoverBackColor = Color.FromArgb(242, 205, 216);
            buttonClose.IconText = "\uE72B";
            buttonClose.Location = new Point(26, 26);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(46, 46);
            buttonClose.TabIndex = 0;
            buttonClose.UseVisualStyleBackColor = false;
            buttonClose.Click += buttonClose_Click;
            // 
            // buttonBlockedUsers
            // 
            buttonBlockedUsers.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonBlockedUsers.BackColor = Color.White;
            buttonBlockedUsers.BorderColor = Color.FromArgb(223, 197, 204);
            buttonBlockedUsers.CornerRadius = 10;
            buttonBlockedUsers.Cursor = Cursors.Hand;
            buttonBlockedUsers.FlatStyle = FlatStyle.Flat;
            buttonBlockedUsers.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonBlockedUsers.ForeColor = Color.FromArgb(139, 30, 63);
            buttonBlockedUsers.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonBlockedUsers.IconText = "\uE8F8";
            buttonBlockedUsers.Location = new Point(954, 28);
            buttonBlockedUsers.Name = "buttonBlockedUsers";
            buttonBlockedUsers.Size = new Size(200, 44);
            buttonBlockedUsers.TabIndex = 2;
            buttonBlockedUsers.Text = "Blocked users";
            buttonBlockedUsers.UseVisualStyleBackColor = false;
            buttonBlockedUsers.Click += buttonBlockedUsers_Click;
            // 
            // labelUserTitle
            // 
            labelUserTitle.AutoSize = true;
            labelUserTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelUserTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelUserTitle.Location = new Point(86, 22);
            labelUserTitle.Name = "labelUserTitle";
            labelUserTitle.TabIndex = 1;
            labelUserTitle.Text = "User details";
            // 
            // tableLayoutPanelDetails
            // 
            tableLayoutPanelDetails.BackColor = Color.FromArgb(255, 248, 245);
            tableLayoutPanelDetails.ColumnCount = 2;
            tableLayoutPanelDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tableLayoutPanelDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            tableLayoutPanelDetails.Controls.Add(tableLayoutPanelLeft, 0, 0);
            tableLayoutPanelDetails.Controls.Add(tableLayoutPanelRight, 1, 0);
            tableLayoutPanelDetails.Dock = DockStyle.Fill;
            tableLayoutPanelDetails.Location = new Point(0, 96);
            tableLayoutPanelDetails.Margin = new Padding(0);
            tableLayoutPanelDetails.Name = "tableLayoutPanelDetails";
            tableLayoutPanelDetails.Padding = new Padding(20, 0, 20, 20);
            tableLayoutPanelDetails.RowCount = 1;
            tableLayoutPanelDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelDetails.Size = new Size(1180, 664);
            tableLayoutPanelDetails.TabIndex = 1;
            // 
            // tableLayoutPanelLeft
            // 
            tableLayoutPanelLeft.BackColor = Color.FromArgb(255, 248, 245);
            tableLayoutPanelLeft.ColumnCount = 1;
            tableLayoutPanelLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelLeft.Controls.Add(panelUserInfo, 0, 0);
            tableLayoutPanelLeft.Controls.Add(roundedPanelAccountCard, 0, 1);
            tableLayoutPanelLeft.Dock = DockStyle.Fill;
            tableLayoutPanelLeft.Location = new Point(20, 0);
            tableLayoutPanelLeft.Margin = new Padding(0);
            tableLayoutPanelLeft.Name = "tableLayoutPanelLeft";
            tableLayoutPanelLeft.RowCount = 2;
            tableLayoutPanelLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 300F));
            tableLayoutPanelLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelLeft.Size = new Size(387, 644);
            tableLayoutPanelLeft.TabIndex = 0;
            // 
            // tableLayoutPanelRight
            // 
            tableLayoutPanelRight.BackColor = Color.FromArgb(255, 248, 245);
            tableLayoutPanelRight.ColumnCount = 1;
            tableLayoutPanelRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelRight.Controls.Add(panelAbout, 0, 0);
            tableLayoutPanelRight.Controls.Add(roundedPanelPhotosCard, 0, 1);
            tableLayoutPanelRight.Controls.Add(roundedPanelActivityCard, 0, 2);
            tableLayoutPanelRight.Dock = DockStyle.Fill;
            tableLayoutPanelRight.Location = new Point(407, 0);
            tableLayoutPanelRight.Margin = new Padding(0);
            tableLayoutPanelRight.Name = "tableLayoutPanelRight";
            tableLayoutPanelRight.RowCount = 3;
            tableLayoutPanelRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 236F));
            tableLayoutPanelRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 176F));
            tableLayoutPanelRight.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelRight.Size = new Size(753, 644);
            tableLayoutPanelRight.TabIndex = 1;
            // 
            // panelUserInfo
            // 
            panelUserInfo.BackColor = Color.White;
            panelUserInfo.BorderColor = Color.FromArgb(232, 205, 213);
            panelUserInfo.Controls.Add(labelUsernameID);
            panelUserInfo.Controls.Add(labelNameAge);
            panelUserInfo.Controls.Add(roundedPanelProfilePicture);
            panelUserInfo.CornerRadius = 14;
            panelUserInfo.Dock = DockStyle.Fill;
            panelUserInfo.Margin = new Padding(6);
            panelUserInfo.Name = "panelUserInfo";
            panelUserInfo.Size = new Size(375, 288);
            panelUserInfo.TabIndex = 0;
            // 
            // roundedPanelProfilePicture
            // 
            roundedPanelProfilePicture.Anchor = AnchorStyles.Top;
            roundedPanelProfilePicture.BackColor = Color.FromArgb(253, 236, 242);
            roundedPanelProfilePicture.BorderColor = Color.FromArgb(244, 143, 177);
            roundedPanelProfilePicture.BorderThickness = 6;
            roundedPanelProfilePicture.Controls.Add(labelDefaultPicture);
            roundedPanelProfilePicture.CornerRadius = 500;
            roundedPanelProfilePicture.Location = new Point(103, 18);
            roundedPanelProfilePicture.Name = "roundedPanelProfilePicture";
            roundedPanelProfilePicture.Size = new Size(168, 168);
            roundedPanelProfilePicture.TabIndex = 0;
            // 
            // labelDefaultPicture
            // 
            labelDefaultPicture.BackColor = Color.FromArgb(253, 236, 242);
            labelDefaultPicture.Font = new Font("Segoe MDL2 Assets", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDefaultPicture.ForeColor = Color.FromArgb(214, 72, 122);
            labelDefaultPicture.Location = new Point(36, 36);
            labelDefaultPicture.Name = "labelDefaultPicture";
            labelDefaultPicture.Size = new Size(96, 96);
            labelDefaultPicture.TabIndex = 0;
            labelDefaultPicture.Text = "\uE77B";
            labelDefaultPicture.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelNameAge
            // 
            labelNameAge.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelNameAge.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelNameAge.ForeColor = Color.FromArgb(139, 30, 63);
            labelNameAge.Location = new Point(10, 196);
            labelNameAge.Name = "labelNameAge";
            labelNameAge.Size = new Size(355, 42);
            labelNameAge.TabIndex = 1;
            labelNameAge.Text = "Name";
            labelNameAge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelUsernameID
            // 
            labelUsernameID.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelUsernameID.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelUsernameID.ForeColor = Color.FromArgb(130, 100, 112);
            labelUsernameID.Location = new Point(10, 240);
            labelUsernameID.Name = "labelUsernameID";
            labelUsernameID.Size = new Size(355, 26);
            labelUsernameID.TabIndex = 2;
            labelUsernameID.Text = "@username · ID";
            labelUsernameID.TextAlign = ContentAlignment.TopCenter;
            // 
            // roundedPanelAccountCard
            // 
            roundedPanelAccountCard.BackColor = Color.White;
            roundedPanelAccountCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelAccountCard.Controls.Add(flowLayoutPanelDetails);
            roundedPanelAccountCard.Controls.Add(labelAccountTitle);
            roundedPanelAccountCard.CornerRadius = 14;
            roundedPanelAccountCard.Dock = DockStyle.Fill;
            roundedPanelAccountCard.Margin = new Padding(6);
            roundedPanelAccountCard.Name = "roundedPanelAccountCard";
            roundedPanelAccountCard.Size = new Size(375, 332);
            roundedPanelAccountCard.TabIndex = 1;
            // 
            // labelAccountTitle
            // 
            labelAccountTitle.AutoSize = true;
            labelAccountTitle.Font = new Font("Segoe UI", 13.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAccountTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelAccountTitle.Location = new Point(18, 14);
            labelAccountTitle.Name = "labelAccountTitle";
            labelAccountTitle.TabIndex = 0;
            labelAccountTitle.Text = "Account information";
            // 
            // flowLayoutPanelDetails
            // 
            flowLayoutPanelDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanelDetails.BackColor = Color.White;
            flowLayoutPanelDetails.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelDetails.Location = new Point(16, 56);
            flowLayoutPanelDetails.Name = "flowLayoutPanelDetails";
            flowLayoutPanelDetails.Size = new Size(343, 262);
            flowLayoutPanelDetails.TabIndex = 1;
            flowLayoutPanelDetails.WrapContents = false;
            flowLayoutPanelDetails.Resize += flowLayoutPanelDetails_Resize;
            // 
            // panelAbout
            // 
            panelAbout.BackColor = Color.White;
            panelAbout.BorderColor = Color.FromArgb(232, 205, 213);
            panelAbout.Controls.Add(labelBio);
            panelAbout.Controls.Add(labelBioTitle);
            panelAbout.Controls.Add(panelAboutLine);
            panelAbout.Controls.Add(flowLayoutPanelInterests);
            panelAbout.Controls.Add(labelInterestsTitle);
            panelAbout.CornerRadius = 14;
            panelAbout.Dock = DockStyle.Fill;
            panelAbout.Margin = new Padding(6);
            panelAbout.Name = "panelAbout";
            panelAbout.Size = new Size(741, 224);
            panelAbout.TabIndex = 0;
            // 
            // labelInterestsTitle
            // 
            labelInterestsTitle.AutoSize = true;
            labelInterestsTitle.Font = new Font("Segoe UI", 13.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelInterestsTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelInterestsTitle.Location = new Point(18, 12);
            labelInterestsTitle.Name = "labelInterestsTitle";
            labelInterestsTitle.TabIndex = 0;
            labelInterestsTitle.Text = "Interests";
            // 
            // flowLayoutPanelInterests
            // 
            flowLayoutPanelInterests.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanelInterests.BackColor = Color.White;
            flowLayoutPanelInterests.Location = new Point(18, 48);
            flowLayoutPanelInterests.Name = "flowLayoutPanelInterests";
            flowLayoutPanelInterests.Size = new Size(705, 82);
            flowLayoutPanelInterests.TabIndex = 1;
            // 
            // panelAboutLine
            // 
            panelAboutLine.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelAboutLine.BackColor = Color.FromArgb(240, 225, 230);
            panelAboutLine.Location = new Point(20, 134);
            panelAboutLine.Name = "panelAboutLine";
            panelAboutLine.Size = new Size(701, 1);
            panelAboutLine.TabIndex = 2;
            // 
            // labelBioTitle
            // 
            labelBioTitle.AutoSize = true;
            labelBioTitle.Font = new Font("Segoe UI", 13.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelBioTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelBioTitle.Location = new Point(18, 140);
            labelBioTitle.Name = "labelBioTitle";
            labelBioTitle.TabIndex = 3;
            labelBioTitle.Text = "Biography";
            // 
            // labelBio
            // 
            labelBio.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelBio.AutoEllipsis = true;
            labelBio.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelBio.ForeColor = Color.FromArgb(70, 55, 62);
            labelBio.Location = new Point(20, 174);
            labelBio.Name = "labelBio";
            labelBio.Size = new Size(701, 44);
            labelBio.TabIndex = 4;
            labelBio.Text = "Bio here";
            // 
            // roundedPanelPhotosCard
            // 
            roundedPanelPhotosCard.BackColor = Color.White;
            roundedPanelPhotosCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelPhotosCard.Controls.Add(flowLayoutPanelPhotos);
            roundedPanelPhotosCard.Controls.Add(labelPhotosTitle);
            roundedPanelPhotosCard.CornerRadius = 14;
            roundedPanelPhotosCard.Dock = DockStyle.Fill;
            roundedPanelPhotosCard.Margin = new Padding(6);
            roundedPanelPhotosCard.Name = "roundedPanelPhotosCard";
            roundedPanelPhotosCard.Size = new Size(741, 164);
            roundedPanelPhotosCard.TabIndex = 1;
            // 
            // labelPhotosTitle
            // 
            labelPhotosTitle.AutoSize = true;
            labelPhotosTitle.Font = new Font("Segoe UI", 13.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPhotosTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelPhotosTitle.Location = new Point(18, 12);
            labelPhotosTitle.Name = "labelPhotosTitle";
            labelPhotosTitle.TabIndex = 0;
            labelPhotosTitle.Text = "Photos";
            // 
            // flowLayoutPanelPhotos
            // 
            flowLayoutPanelPhotos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanelPhotos.BackColor = Color.White;
            flowLayoutPanelPhotos.Location = new Point(18, 50);
            flowLayoutPanelPhotos.Name = "flowLayoutPanelPhotos";
            flowLayoutPanelPhotos.Size = new Size(705, 100);
            flowLayoutPanelPhotos.TabIndex = 1;
            flowLayoutPanelPhotos.WrapContents = false;
            // 
            // roundedPanelActivityCard
            // 
            roundedPanelActivityCard.BackColor = Color.White;
            roundedPanelActivityCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelActivityCard.Controls.Add(panelActivityChart);
            roundedPanelActivityCard.CornerRadius = 14;
            roundedPanelActivityCard.Dock = DockStyle.Fill;
            roundedPanelActivityCard.Margin = new Padding(6);
            roundedPanelActivityCard.Name = "roundedPanelActivityCard";
            roundedPanelActivityCard.Padding = new Padding(10);
            roundedPanelActivityCard.Size = new Size(741, 220);
            roundedPanelActivityCard.TabIndex = 2;
            // 
            // panelActivityChart
            // 
            panelActivityChart.BackColor = Color.White;
            panelActivityChart.Controls.Add(labelActivityTitle);
            panelActivityChart.Dock = DockStyle.Fill;
            panelActivityChart.Location = new Point(10, 10);
            panelActivityChart.Name = "panelActivityChart";
            panelActivityChart.Size = new Size(721, 200);
            panelActivityChart.TabIndex = 0;
            panelActivityChart.Paint += panelActivityChart_Paint;
            panelActivityChart.Resize += panelActivityChart_Resize;
            // 
            // labelActivityTitle
            // 
            labelActivityTitle.AutoSize = true;
            labelActivityTitle.Font = new Font("Segoe UI", 13.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelActivityTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelActivityTitle.Location = new Point(6, 4);
            labelActivityTitle.Name = "labelActivityTitle";
            labelActivityTitle.TabIndex = 0;
            labelActivityTitle.Text = "Messages sent in the last 7 days";
            // 
            // UserDetailsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1180, 760);
            Controls.Add(tableLayoutPanelDetails);
            Controls.Add(panelHeader);
            MinimumSize = new Size(1100, 760);
            Name = "UserDetailsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "User Details - DateConnect";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            tableLayoutPanelDetails.ResumeLayout(false);
            tableLayoutPanelLeft.ResumeLayout(false);
            tableLayoutPanelRight.ResumeLayout(false);
            panelUserInfo.ResumeLayout(false);
            panelUserInfo.PerformLayout();
            roundedPanelAccountCard.ResumeLayout(false);
            roundedPanelAccountCard.PerformLayout();
            panelAbout.ResumeLayout(false);
            panelAbout.PerformLayout();
            roundedPanelPhotosCard.ResumeLayout(false);
            roundedPanelPhotosCard.PerformLayout();
            roundedPanelActivityCard.ResumeLayout(false);
            panelActivityChart.ResumeLayout(false);
            panelActivityChart.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private RoundedButton buttonClose;
        private RoundedButton buttonBlockedUsers;
        private Label labelUserTitle;
        private TableLayoutPanel tableLayoutPanelDetails;
        private TableLayoutPanel tableLayoutPanelLeft;
        private TableLayoutPanel tableLayoutPanelRight;
        private RoundedPanel panelUserInfo;
        private RoundedPanel roundedPanelProfilePicture;
        private Label labelDefaultPicture;
        private Label labelNameAge;
        private Label labelUsernameID;
        private RoundedPanel roundedPanelAccountCard;
        private Label labelAccountTitle;
        private FlowLayoutPanel flowLayoutPanelDetails;
        private RoundedPanel panelAbout;
        private Label labelInterestsTitle;
        private FlowLayoutPanel flowLayoutPanelInterests;
        private Panel panelAboutLine;
        private Label labelBioTitle;
        private Label labelBio;
        private RoundedPanel roundedPanelPhotosCard;
        private Label labelPhotosTitle;
        private FlowLayoutPanel flowLayoutPanelPhotos;
        private RoundedPanel roundedPanelActivityCard;
        private Panel panelActivityChart;
        private Label labelActivityTitle;
    }
}