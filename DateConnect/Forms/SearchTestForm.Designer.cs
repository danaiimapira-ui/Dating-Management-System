namespace DateConnect.Forms
{
    partial class SearchTestForm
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

        // Layout only. Colours are set in ApplyTheme() (SearchTestForm.cs)
        // from SearchTheme, so the designer preview shows default colours.

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelTopBar = new Panel();
            buttonMenu = new RoundedButton();
            labelLogo = new Label();
            navSearchBar = new DateConnect.Controls.NavSearchBar();
            buttonMyProfile = new RoundedButton();
            panelSidebar = new Panel();
            buttonHome = new RoundedButton();
            buttonStartMatching = new RoundedButton();
            buttonMutualMatches = new RoundedButton();
            buttonMessages = new RoundedButton();
            buttonAskCupid = new RoundedButton();
            buttonSearchHistory = new RoundedButton();
            buttonLogout = new RoundedButton();
            panelContent = new Panel();
            panelHome = new Panel();
            labelHomeTitle = new Label();
            labelHomeSubtitle = new Label();
            panelTopBar.SuspendLayout();
            panelSidebar.SuspendLayout();
            panelContent.SuspendLayout();
            panelHome.SuspendLayout();
            SuspendLayout();
            //
            // panelTopBar
            //
            panelTopBar.Controls.Add(buttonMenu);
            panelTopBar.Controls.Add(labelLogo);
            panelTopBar.Controls.Add(navSearchBar);
            panelTopBar.Controls.Add(buttonMyProfile);
            panelTopBar.Dock = DockStyle.Top;
            panelTopBar.Location = new Point(0, 0);
            panelTopBar.Name = "panelTopBar";
            panelTopBar.Size = new Size(1200, 64);
            panelTopBar.TabIndex = 0;
            //
            // buttonMenu
            //
            buttonMenu.CornerRadius = 10;
            buttonMenu.Font = new Font("Segoe MDL2 Assets", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonMenu.Location = new Point(12, 10);
            buttonMenu.Name = "buttonMenu";
            buttonMenu.Size = new Size(44, 44);
            buttonMenu.TabIndex = 0;
            buttonMenu.Text = "\uE700";
            //
            // labelLogo
            //
            labelLogo.AutoSize = true;
            labelLogo.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLogo.Location = new Point(66, 14);
            labelLogo.Name = "labelLogo";
            labelLogo.Text = "\u2665 DateConnect";
            //
            // navSearchBar  (stretches with the bar: anchored left and right)
            //
            navSearchBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            navSearchBar.Location = new Point(300, 12);
            navSearchBar.Name = "navSearchBar";
            navSearchBar.Size = new Size(650, 40);
            navSearchBar.TabIndex = 1;
            //
            // buttonMyProfile
            //
            buttonMyProfile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonMyProfile.CornerRadius = 10;
            buttonMyProfile.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonMyProfile.IconText = "\uE77B";
            buttonMyProfile.Location = new Point(990, 10);
            buttonMyProfile.Name = "buttonMyProfile";
            buttonMyProfile.Size = new Size(190, 44);
            buttonMyProfile.TabIndex = 2;
            buttonMyProfile.Text = "My Profile  \u25BE";
            //
            // panelSidebar
            //
            panelSidebar.Controls.Add(buttonHome);
            panelSidebar.Controls.Add(buttonStartMatching);
            panelSidebar.Controls.Add(buttonMutualMatches);
            panelSidebar.Controls.Add(buttonMessages);
            panelSidebar.Controls.Add(buttonAskCupid);
            panelSidebar.Controls.Add(buttonSearchHistory);
            panelSidebar.Controls.Add(buttonLogout);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(240, 696);
            panelSidebar.TabIndex = 1;
            //
            // buttonHome
            //
            buttonHome.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            buttonHome.CornerRadius = 10;
            buttonHome.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonHome.IconText = "\uE80F";
            buttonHome.Location = new Point(12, 20);
            buttonHome.Name = "buttonHome";
            buttonHome.Padding = new Padding(16, 0, 0, 0);
            buttonHome.Size = new Size(216, 46);
            buttonHome.TabIndex = 0;
            buttonHome.Text = "Home";
            buttonHome.TextAlign = ContentAlignment.MiddleLeft;
            buttonHome.Click += buttonHome_Click;
            //
            // buttonStartMatching
            //
            buttonStartMatching.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            buttonStartMatching.CornerRadius = 10;
            buttonStartMatching.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonStartMatching.IconText = "\uEB51";
            buttonStartMatching.Location = new Point(12, 74);
            buttonStartMatching.Name = "buttonStartMatching";
            buttonStartMatching.Padding = new Padding(16, 0, 0, 0);
            buttonStartMatching.Size = new Size(216, 46);
            buttonStartMatching.TabIndex = 1;
            buttonStartMatching.Text = "Start Matching";
            buttonStartMatching.TextAlign = ContentAlignment.MiddleLeft;
            //
            // buttonMutualMatches
            //
            buttonMutualMatches.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            buttonMutualMatches.CornerRadius = 10;
            buttonMutualMatches.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonMutualMatches.IconText = "\uE716";
            buttonMutualMatches.Location = new Point(12, 128);
            buttonMutualMatches.Name = "buttonMutualMatches";
            buttonMutualMatches.Padding = new Padding(16, 0, 0, 0);
            buttonMutualMatches.Size = new Size(216, 46);
            buttonMutualMatches.TabIndex = 2;
            buttonMutualMatches.Text = "Mutual Matches";
            buttonMutualMatches.TextAlign = ContentAlignment.MiddleLeft;
            //
            // buttonMessages
            //
            buttonMessages.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            buttonMessages.CornerRadius = 10;
            buttonMessages.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonMessages.IconText = "\uE8BD";
            buttonMessages.Location = new Point(12, 182);
            buttonMessages.Name = "buttonMessages";
            buttonMessages.Padding = new Padding(16, 0, 0, 0);
            buttonMessages.Size = new Size(216, 46);
            buttonMessages.TabIndex = 3;
            buttonMessages.Text = "Messages";
            buttonMessages.TextAlign = ContentAlignment.MiddleLeft;
            //
            // buttonAskCupid
            //
            buttonAskCupid.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            buttonAskCupid.CornerRadius = 10;
            buttonAskCupid.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAskCupid.DrawSparkleIcon = true;
            buttonAskCupid.Location = new Point(12, 236);
            buttonAskCupid.Name = "buttonAskCupid";
            buttonAskCupid.Padding = new Padding(16, 0, 0, 0);
            buttonAskCupid.Size = new Size(216, 46);
            buttonAskCupid.TabIndex = 4;
            buttonAskCupid.Text = "Ask Cupid";
            buttonAskCupid.TextAlign = ContentAlignment.MiddleLeft;
            //
            // buttonSearchHistory
            //
            buttonSearchHistory.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            buttonSearchHistory.CornerRadius = 10;
            buttonSearchHistory.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSearchHistory.IconText = "\uE81C";
            buttonSearchHistory.Location = new Point(12, 290);
            buttonSearchHistory.Name = "buttonSearchHistory";
            buttonSearchHistory.Padding = new Padding(16, 0, 0, 0);
            buttonSearchHistory.Size = new Size(216, 46);
            buttonSearchHistory.TabIndex = 5;
            buttonSearchHistory.Text = "Search History";
            buttonSearchHistory.TextAlign = ContentAlignment.MiddleLeft;
            buttonSearchHistory.Click += buttonSearchHistory_Click;
            //
            // buttonLogout
            //
            buttonLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;   // stays at the bottom when the window grows
            buttonLogout.CornerRadius = 10;
            buttonLogout.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonLogout.IconText = "\uE7E8";
            buttonLogout.Location = new Point(12, 630);
            buttonLogout.Name = "buttonLogout";
            buttonLogout.Padding = new Padding(16, 0, 0, 0);
            buttonLogout.Size = new Size(216, 46);
            buttonLogout.TabIndex = 6;
            buttonLogout.Text = "Logout";
            buttonLogout.TextAlign = ContentAlignment.MiddleLeft;
            //
            // panelContent  (SearchNavigator shows the search pages in here)
            //
            panelContent.Controls.Add(panelHome);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Name = "panelContent";
            panelContent.TabIndex = 2;
            //
            // panelHome  (placeholder for the teammate's Home page)
            //
            panelHome.Controls.Add(labelHomeTitle);
            panelHome.Controls.Add(labelHomeSubtitle);
            panelHome.Dock = DockStyle.Fill;
            panelHome.Name = "panelHome";
            panelHome.TabIndex = 0;
            //
            // labelHomeTitle
            //
            labelHomeTitle.AutoSize = true;
            labelHomeTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelHomeTitle.Location = new Point(32, 20);
            labelHomeTitle.Name = "labelHomeTitle";
            labelHomeTitle.Text = "Home";
            //
            // labelHomeSubtitle
            //
            labelHomeSubtitle.AutoSize = true;
            labelHomeSubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelHomeSubtitle.Location = new Point(36, 72);
            labelHomeSubtitle.Name = "labelHomeSubtitle";
            labelHomeSubtitle.Text = "Home page placeholder: your teammate's page goes here.";
            //
            // SearchTestForm
            //
            // Docking order: the control added LAST is docked first, so the top
            // bar spans the full width, the sidebar sits below it on the left,
            // and the content panel fills the rest.
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 760);
            Controls.Add(panelContent);
            Controls.Add(panelSidebar);
            Controls.Add(panelTopBar);
            MinimumSize = new Size(900, 600);
            Name = "SearchTestForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Search test form (DEBUG only)";
            panelTopBar.ResumeLayout(false);
            panelTopBar.PerformLayout();
            panelSidebar.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelHome.ResumeLayout(false);
            panelHome.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTopBar;
        private RoundedButton buttonMenu;
        private Label labelLogo;
        private DateConnect.Controls.NavSearchBar navSearchBar;
        private RoundedButton buttonMyProfile;
        private Panel panelSidebar;
        private RoundedButton buttonHome;
        private RoundedButton buttonStartMatching;
        private RoundedButton buttonMutualMatches;
        private RoundedButton buttonMessages;
        private RoundedButton buttonAskCupid;
        private RoundedButton buttonSearchHistory;
        private RoundedButton buttonLogout;
        private Panel panelContent;
        private Panel panelHome;
        private Label labelHomeTitle;
        private Label labelHomeSubtitle;
    }
}
