namespace DateConnect
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            labelWelcome = new Label();
            buttonLogout = new Button();
            buttonMyProfile = new Button();
            buttonMutualMatches = new Button();
            buttonMessaging = new Button();
            buttonAskCupid = new Button();
            buttonSearchHistory = new Button();
            buttonSearch = new Button();
            buttonFeed = new Button();
            txtSearch = new TextBox();
            txtAge = new TextBox();
            txtLocation = new TextBox();
            txtInterest = new TextBox();
            cmbGender = new ComboBox();
            timerUnreadMessages = new System.Windows.Forms.Timer(components);
            panelSidebar = new Panel();
            panelHeader = new Panel();
            lblBrand = new Label();
            txtMainSearch = new TextBox();
            lblMenu = new Label();
            lblProfile = new Label();
            buttonHome = new Button();
            lblHomeTitle = new Label();
            lblHomeSubtitle = new Label();
            panelWelcome = new Panel();
            lblBannerEyebrow = new Label();
            lblWelcomeTitle = new Label();
            lblWelcomeSubtitle = new Label();
            lblWelcomeDescription = new Label();
            buttonStartMatching = new Button();
            lblTopPicksTitle = new Label();
            lblTopPicksSubtitle = new Label();
            panelSidebar.SuspendLayout();
            panelHeader.SuspendLayout();
            panelWelcome.SuspendLayout();
            SuspendLayout();
            // 
            // labelWelcome
            // 
            labelWelcome.AutoSize = true;
            labelWelcome.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelWelcome.Location = new Point(1, 285);
            labelWelcome.Margin = new Padding(1, 0, 1, 0);
            labelWelcome.Name = "labelWelcome";
            labelWelcome.Size = new Size(99, 20);
            labelWelcome.TabIndex = 0;
            labelWelcome.Text = "DateConnect";
            // 
            // buttonLogout
            // 
            buttonLogout.Location = new Point(81, 161);
            buttonLogout.Margin = new Padding(1);
            buttonLogout.Name = "buttonLogout";
            buttonLogout.Size = new Size(77, 21);
            buttonLogout.TabIndex = 1;
            buttonLogout.Text = "Logout";
            buttonLogout.UseVisualStyleBackColor = true;
            buttonLogout.Click += button1_Click;
            // 
            // buttonMyProfile
            // 
            buttonMyProfile.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonMyProfile.Location = new Point(119, 96);
            buttonMyProfile.Margin = new Padding(2);
            buttonMyProfile.Name = "buttonMyProfile";
            buttonMyProfile.Size = new Size(82, 22);
            buttonMyProfile.TabIndex = 2;
            buttonMyProfile.Text = "My Profile";
            buttonMyProfile.UseVisualStyleBackColor = true;
            buttonMyProfile.Click += buttonMyProfile_Click;
            // 
            // buttonMutualMatches
            // 
            buttonMutualMatches.Location = new Point(131, 140);
            buttonMutualMatches.Margin = new Padding(2);
            buttonMutualMatches.Name = "buttonMutualMatches";
            buttonMutualMatches.Size = new Size(147, 29);
            buttonMutualMatches.TabIndex = 3;
            buttonMutualMatches.Text = "My mutual matches";
            buttonMutualMatches.UseVisualStyleBackColor = true;
            buttonMutualMatches.Click += buttonMutualMatches_Click;
            // 
            // buttonMessaging
            // 
            buttonMessaging.Location = new Point(1007, 217);
            buttonMessaging.Name = "buttonMessaging";
            buttonMessaging.Size = new Size(95, 21);
            buttonMessaging.TabIndex = 4;
            buttonMessaging.Text = "Messages";
            buttonMessaging.UseVisualStyleBackColor = true;
            buttonMessaging.Click += buttonMessaging_Click;
            // 
            // buttonAskCupid
            // 
            buttonAskCupid.Location = new Point(161, 184);
            buttonAskCupid.Margin = new Padding(1);
            buttonAskCupid.Name = "buttonAskCupid";
            buttonAskCupid.Size = new Size(95, 21);
            buttonAskCupid.TabIndex = 5;
            buttonAskCupid.Text = "Ask Cupid";
            buttonAskCupid.UseVisualStyleBackColor = true;
            buttonAskCupid.Click += buttonAskCupid_Click;
            // 
            // buttonSearchHistory
            // 
            buttonSearchHistory.Location = new Point(106, 258);
            buttonSearchHistory.Margin = new Padding(1);
            buttonSearchHistory.Name = "buttonSearchHistory";
            buttonSearchHistory.Size = new Size(116, 25);
            buttonSearchHistory.TabIndex = 6;
            buttonSearchHistory.Text = "Search history";
            buttonSearchHistory.UseVisualStyleBackColor = true;
            buttonSearchHistory.Click += button1_Click_1;
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(161, 338);
            buttonSearch.Margin = new Padding(1);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(92, 21);
            buttonSearch.TabIndex = 7;
            buttonSearch.Text = "Search users";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(0, 0);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(100, 23);
            txtSearch.TabIndex = 0;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(0, 0);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(100, 23);
            txtAge.TabIndex = 0;
            // 
            // txtLocation
            // 
            txtLocation.Location = new Point(0, 0);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(100, 23);
            txtLocation.TabIndex = 0;
            // 
            // txtInterest
            // 
            txtInterest.Location = new Point(0, 0);
            txtInterest.Name = "txtInterest";
            txtInterest.Size = new Size(100, 23);
            txtInterest.TabIndex = 0;
            // 
            // cmbGender
            // buttonFeed
            // 
            buttonFeed.Location = new Point(111, 470);
            buttonFeed.Name = "buttonFeed";
            buttonFeed.Size = new Size(223, 58);
            buttonFeed.TabIndex = 10;
            buttonFeed.Text = "Moments";
            buttonFeed.UseVisualStyleBackColor = true;
            buttonFeed.Click += buttonFeed_Click;
            // 
            // labelUnreadMessages
            // 
            cmbGender.Location = new Point(0, 0);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(121, 23);
            cmbGender.TabIndex = 0;
            // 
            // timerUnreadMessages
            // 
            timerUnreadMessages.Interval = 5000;
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(128, 0, 32);
            panelSidebar.Controls.Add(buttonHome);
            panelSidebar.Controls.Add(buttonSearchHistory);
            panelSidebar.Controls.Add(buttonAskCupid);
            panelSidebar.Controls.Add(buttonSearch);
            panelSidebar.Controls.Add(buttonMutualMatches);
            panelSidebar.Controls.Add(buttonMyProfile);
            panelSidebar.Controls.Add(buttonLogout);
            panelSidebar.Controls.Add(labelWelcome);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 70);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(280, 679);
            panelSidebar.TabIndex = 10;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(128, 0, 32);
            panelHeader.Controls.Add(lblProfile);
            panelHeader.Controls.Add(lblMenu);
            panelHeader.Controls.Add(txtMainSearch);
            panelHeader.Controls.Add(lblBrand);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1370, 70);
            panelHeader.TabIndex = 11;
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBrand.ForeColor = SystemColors.Window;
            lblBrand.Location = new Point(101, 19);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(101, 32);
            lblBrand.TabIndex = 9;
            lblBrand.Text = "♥ Spark";
            // 
            // txtMainSearch
            // 
            txtMainSearch.BackColor = Color.White;
            txtMainSearch.Font = new Font("Segoe UI", 12F);
            txtMainSearch.Location = new Point(453, 21);
            txtMainSearch.Name = "txtMainSearch";
            txtMainSearch.Size = new Size(500, 29);
            txtMainSearch.TabIndex = 12;
            txtMainSearch.Text = "Search user...";
            // 
            // lblMenu
            // 
            lblMenu.AutoSize = true;
            lblMenu.Font = new Font("Segoe UI", 22F);
            lblMenu.ForeColor = Color.White;
            lblMenu.Location = new Point(25, 15);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(45, 41);
            lblMenu.TabIndex = 13;
            lblMenu.Text = "☰";
            // 
            // lblProfile
            // 
            lblProfile.AutoSize = true;
            lblProfile.Font = new Font("Segoe UI", 16F);
            lblProfile.ForeColor = Color.White;
            lblProfile.ImageAlign = ContentAlignment.TopRight;
            lblProfile.Location = new Point(1120, 18);
            lblProfile.Name = "lblProfile";
            lblProfile.Size = new Size(154, 30);
            lblProfile.TabIndex = 14;
            lblProfile.Text = "👤  My Profile";
            // 
            // buttonHome
            // 
            buttonHome.AutoSize = true;
            buttonHome.BackColor = Color.FromArgb(174, 48, 84);
            buttonHome.FlatAppearance.BorderSize = 0;
            buttonHome.FlatStyle = FlatStyle.Flat;
            buttonHome.Font = new Font("Segoe UI", 14F);
            buttonHome.ForeColor = Color.White;
            buttonHome.Location = new Point(15, 35);
            buttonHome.Name = "buttonHome";
            buttonHome.Padding = new Padding(20, 0, 0, 0);
            buttonHome.Size = new Size(250, 55);
            buttonHome.TabIndex = 8;
            buttonHome.Text = "Home";
            buttonHome.TextAlign = ContentAlignment.MiddleLeft;
            buttonHome.UseVisualStyleBackColor = false;
            // 
            // lblHomeTitle
            // 
            lblHomeTitle.AutoSize = true;
            lblHomeTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblHomeTitle.ForeColor = Color.DimGray;
            lblHomeTitle.Location = new Point(310, 85);
            lblHomeTitle.Name = "lblHomeTitle";
            lblHomeTitle.Size = new Size(130, 51);
            lblHomeTitle.TabIndex = 12;
            lblHomeTitle.Text = "Home";
            // 
            // lblHomeSubtitle
            // 
            lblHomeSubtitle.AutoSize = true;
            lblHomeSubtitle.Font = new Font("Segoe UI", 12F);
            lblHomeSubtitle.ForeColor = Color.Gray;
            lblHomeSubtitle.Location = new Point(310, 139);
            lblHomeSubtitle.Name = "lblHomeSubtitle";
            lblHomeSubtitle.Size = new Size(257, 21);
            lblHomeSubtitle.TabIndex = 13;
            lblHomeSubtitle.Text = "Discover. Connect. Find your match.";
            // 
            // panelWelcome
            // 
            panelWelcome.BackColor = Color.FromArgb(128, 0, 32);
            panelWelcome.Controls.Add(lblTopPicksSubtitle);
            panelWelcome.Controls.Add(lblTopPicksTitle);
            panelWelcome.Controls.Add(buttonStartMatching);
            panelWelcome.Controls.Add(lblWelcomeDescription);
            panelWelcome.Controls.Add(lblWelcomeSubtitle);
            panelWelcome.Controls.Add(lblWelcomeTitle);
            panelWelcome.Controls.Add(lblBannerEyebrow);
            panelWelcome.Location = new Point(310, 175);
            panelWelcome.Name = "panelWelcome";
            panelWelcome.Size = new Size(1040, 230);
            panelWelcome.TabIndex = 14;
            // 
            // lblBannerEyebrow
            // 
            lblBannerEyebrow.AutoSize = true;
            lblBannerEyebrow.Font = new Font("Segoe UI", 10F);
            lblBannerEyebrow.ForeColor = Color.White;
            lblBannerEyebrow.Location = new Point(50, 25);
            lblBannerEyebrow.Name = "lblBannerEyebrow";
            lblBannerEyebrow.Size = new Size(236, 19);
            lblBannerEyebrow.TabIndex = 0;
            lblBannerEyebrow.Text = "MAKE MEANINGFUL CONNECTIONS";
            // 
            // lblWelcomeTitle
            // 
            lblWelcomeTitle.AutoSize = true;
            lblWelcomeTitle.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcomeTitle.ForeColor = Color.White;
            lblWelcomeTitle.Location = new Point(50, 65);
            lblWelcomeTitle.Name = "lblWelcomeTitle";
            lblWelcomeTitle.Size = new Size(316, 50);
            lblWelcomeTitle.TabIndex = 1;
            lblWelcomeTitle.Text = "Welcome, Danai!";
            // 
            // lblWelcomeSubtitle
            // 
            lblWelcomeSubtitle.AutoSize = true;
            lblWelcomeSubtitle.Font = new Font("Segoe UI", 14F);
            lblWelcomeSubtitle.ForeColor = Color.White;
            lblWelcomeSubtitle.Location = new Point(50, 110);
            lblWelcomeSubtitle.Name = "lblWelcomeSubtitle";
            lblWelcomeSubtitle.Size = new Size(420, 25);
            lblWelcomeSubtitle.TabIndex = 2;
            lblWelcomeSubtitle.Text = "Someone special could be one connection away.";
            // 
            // lblWelcomeDescription
            // 
            lblWelcomeDescription.AutoSize = true;
            lblWelcomeDescription.Font = new Font("Segoe UI", 14F);
            lblWelcomeDescription.ForeColor = Color.White;
            lblWelcomeDescription.ImageAlign = ContentAlignment.BottomRight;
            lblWelcomeDescription.Location = new Point(50, 140);
            lblWelcomeDescription.Name = "lblWelcomeDescription";
            lblWelcomeDescription.Size = new Size(362, 25);
            lblWelcomeDescription.TabIndex = 3;
            lblWelcomeDescription.Text = "Discover people who share your interests.";
            // 
            // buttonStartMatching
            // 
            buttonStartMatching.AutoSize = true;
            buttonStartMatching.BackColor = Color.White;
            buttonStartMatching.FlatAppearance.BorderSize = 0;
            buttonStartMatching.FlatStyle = FlatStyle.Flat;
            buttonStartMatching.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonStartMatching.ForeColor = Color.FromArgb(128, 0, 32);
            buttonStartMatching.Location = new Point(50, 170);
            buttonStartMatching.Name = "buttonStartMatching";
            buttonStartMatching.Size = new Size(260, 48);
            buttonStartMatching.TabIndex = 4;
            buttonStartMatching.Text = "Start Matching";
            buttonStartMatching.UseVisualStyleBackColor = false;
            // 
            // lblTopPicksTitle
            // 
            lblTopPicksTitle.AutoSize = true;
            lblTopPicksTitle.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTopPicksTitle.ForeColor = Color.DarkGray;
            lblTopPicksTitle.Location = new Point(310, 420);
            lblTopPicksTitle.Name = "lblTopPicksTitle";
            lblTopPicksTitle.Size = new Size(252, 40);
            lblTopPicksTitle.TabIndex = 5;
            lblTopPicksTitle.Text = "Top Picks for You";
            // 
            // lblTopPicksSubtitle
            // 
            lblTopPicksSubtitle.AutoSize = true;
            lblTopPicksSubtitle.Font = new Font("Segoe UI", 12F);
            lblTopPicksSubtitle.ForeColor = Color.Gray;
            lblTopPicksSubtitle.Location = new Point(310, 455);
            lblTopPicksSubtitle.Name = "lblTopPicksSubtitle";
            lblTopPicksSubtitle.Size = new Size(293, 21);
            lblTopPicksSubtitle.TabIndex = 6;
            lblTopPicksSubtitle.Text = "People who may be compatible with you.";
            lblTopPicksSubtitle.UseMnemonic = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2584, 1617);
            Controls.Add(labelUnreadMessages);
            Controls.Add(buttonFeed);
            Controls.Add(buttonSearch);
            Controls.Add(buttonSearchHistory);
            Controls.Add(buttonAskCupid);
            ClientSize = new Size(1370, 749);
            Controls.Add(panelWelcome);
            Controls.Add(lblHomeSubtitle);
            Controls.Add(lblHomeTitle);
            Controls.Add(panelSidebar);
            Controls.Add(buttonMessaging);
            Controls.Add(panelHeader);
            Margin = new Padding(1);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            panelSidebar.ResumeLayout(false);
            panelSidebar.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelWelcome.ResumeLayout(false);
            panelWelcome.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelWelcome;
        private Button buttonLogout;
        private Button buttonMyProfile;
        private Button buttonMutualMatches;
        private Button buttonMessaging;
        private Button buttonAskCupid;
        private Button buttonSearchHistory;
        private Button buttonSearch;
        private Button buttonFeed;
        private TextBox txtSearch;
        private TextBox txtAge;
        private TextBox txtLocation;
        private TextBox txtInterest;
        private ComboBox cmbGender;
        private System.Windows.Forms.Timer timerUnreadMessages;
        private Panel panelSidebar;
        private Panel panelHeader;
        private Label lblBrand;
        private TextBox txtMainSearch;
        private Label lblMenu;
        private Label lblProfile;
        private Button buttonHome;
        private Label lblHomeTitle;
        private Label lblHomeSubtitle;
        private Panel panelWelcome;
        private Label lblWelcomeTitle;
        private Label lblBannerEyebrow;
        private Label lblWelcomeDescription;
        private Label lblWelcomeSubtitle;
        private Button buttonStartMatching;
        private Label lblTopPicksTitle;
        private Label lblTopPicksSubtitle;
    }
}