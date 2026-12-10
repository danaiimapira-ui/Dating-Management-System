namespace DateConnect.Forms
{
    partial class MutualMatchesForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dataGridViewPending = new DataGridView();
            tabControlMatches = new TabControl();
            tabPagePending = new TabPage();
            tabPageConfirmed = new TabPage();
            panelHeader = new Panel();
            labelMutualHeading = new Label();
            buttonRefresh = new RoundedButton();
            labelMutualAssistantSubtitle = new Label();
            roundedMutualButtonGoBack = new RoundedButton();
            labelHeading = new Label();
            labelMutualMatch = new Label();
            labelSubtitle = new Label();
            roundedMutualPanelSearch = new RoundedPanel();
            labelSearchIcon = new Label();
            textBoxSearch = new TextBox();
            roundedPanelNewMatches = new RoundedPanel();
            labelTotalNewMutualMatches = new Label();
            labelNewMatches = new Label();
            labelMutualMatchesIcon = new Label();
            roundedPanelConversations = new RoundedPanel();
            labelConversationsIcon = new Label();
            labelTotalConversations = new Label();
            labelConversations = new Label();
            roundedPanelTotalMatches = new RoundedPanel();
            labelTotalMutualMatches = new Label();
            labelTotalMatches = new Label();
            labelMutualUsersIcon = new Label();
            roundedPanelGames = new RoundedPanel();
            labelGamesIcon = new Label();
            labelGamesTitle = new Label();
            labelGamesSubtitle = new Label();
            buttonOpenGames = new RoundedButton();
            roundedPanelYourMatches = new RoundedPanel();
            dataGridViewMatches = new DataGridView();
            panelHeader.SuspendLayout();
            roundedMutualPanelSearch.SuspendLayout();
            roundedPanelNewMatches.SuspendLayout();
            roundedPanelConversations.SuspendLayout();
            roundedPanelTotalMatches.SuspendLayout();
            roundedPanelGames.SuspendLayout();
            roundedPanelYourMatches.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatches).BeginInit();
            SuspendLayout();

            // Pending Requests grid
            dataGridViewPending.AllowUserToAddRows = false;
            dataGridViewPending.AllowUserToDeleteRows = false;
            dataGridViewPending.AllowUserToResizeRows = false;

            dataGridViewPending.BackgroundColor = Color.White;
            dataGridViewPending.BorderStyle = BorderStyle.None;
            dataGridViewPending.ReadOnly = true;
            dataGridViewPending.MultiSelect = false;
            dataGridViewPending.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPending.RowHeadersVisible = false;
            dataGridViewPending.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPending.RowTemplate.Height = 64;

            dataGridViewPending.Name = "dataGridViewPending";
            // Pending Requests tab
            tabPagePending.Text = "Pending Requests";
            tabPagePending.Padding = new Padding(5);

            dataGridViewPending.Dock = DockStyle.Fill;
            tabPagePending.Controls.Add(dataGridViewPending);

            // Confirmed Matches tab
            tabPageConfirmed.Text = "Confirmed Matches";
            tabPageConfirmed.Padding = new Padding(5);

            // Main tab control
            tabControlMatches.Location = new Point(24, 288);
            tabControlMatches.Size = new Size(1012, 408);
            tabControlMatches.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            tabControlMatches.Font =
                new Font("Segoe UI", 10.2F, FontStyle.Bold);

            tabControlMatches.Controls.Add(tabPagePending);
            tabControlMatches.Controls.Add(tabPageConfirmed);
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(128, 0, 32);
            panelHeader.Controls.Add(roundedMutualButtonGoBack);
            panelHeader.Controls.Add(buttonRefresh);
            panelHeader.Controls.Add(labelHeading);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1060, 64);
            panelHeader.TabIndex = 4;
            // 
            // roundedMutualButtonGoBack
            // 
            roundedMutualButtonGoBack.BackColor = Color.FromArgb(128, 0, 32);
            roundedMutualButtonGoBack.BorderColor = Color.FromArgb(196, 120, 140);
            roundedMutualButtonGoBack.CornerRadius = 10;
            roundedMutualButtonGoBack.Cursor = Cursors.Hand;
            roundedMutualButtonGoBack.FlatAppearance.BorderSize = 0;
            roundedMutualButtonGoBack.FlatStyle = FlatStyle.Flat;
            roundedMutualButtonGoBack.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            roundedMutualButtonGoBack.ForeColor = Color.White;
            roundedMutualButtonGoBack.HoverBackColor = Color.FromArgb(96, 0, 24);
            roundedMutualButtonGoBack.IconText = "";
            roundedMutualButtonGoBack.Location = new Point(24, 12);
            roundedMutualButtonGoBack.Name = "roundedMutualButtonGoBack";
            roundedMutualButtonGoBack.Size = new Size(140, 40);
            roundedMutualButtonGoBack.TabIndex = 9;
            roundedMutualButtonGoBack.Text = "Go back";
            roundedMutualButtonGoBack.UseVisualStyleBackColor = false;
            roundedMutualButtonGoBack.Click += roundedMutualButtonGoBack_Click;
            // 
            // buttonRefresh
            // 
            buttonRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonRefresh.BackColor = Color.FromArgb(128, 0, 32);
            buttonRefresh.BorderColor = Color.FromArgb(196, 120, 140);
            buttonRefresh.CornerRadius = 10;
            buttonRefresh.Cursor = Cursors.Hand;
            buttonRefresh.FlatAppearance.BorderSize = 0;
            buttonRefresh.FlatStyle = FlatStyle.Flat;
            buttonRefresh.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            buttonRefresh.ForeColor = Color.White;
            buttonRefresh.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonRefresh.IconText = "\uE72C";
            buttonRefresh.Location = new Point(896, 12);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(140, 40);
            buttonRefresh.TabIndex = 1;
            buttonRefresh.Text = "Refresh";
            buttonRefresh.UseVisualStyleBackColor = false;
            buttonRefresh.Click += buttonRefresh_Click;
            // 
            // labelHeading
            // 
            labelHeading.BackColor = Color.Transparent;
            labelHeading.Dock = DockStyle.Fill;
            labelHeading.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            labelHeading.ForeColor = Color.White;
            labelHeading.Location = new Point(0, 0);
            labelHeading.Name = "labelHeading";
            labelHeading.Size = new Size(1060, 64);
            labelHeading.TabIndex = 0;
            labelHeading.Text = "Matches";
            labelHeading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelMutualHeading
            // 
            labelMutualHeading.AutoSize = true;
            labelMutualHeading.Font = new Font("Segoe UI", 21F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMutualHeading.ForeColor = Color.FromArgb(128, 0, 32);
            labelMutualHeading.Location = new Point(20, 78);
            labelMutualHeading.Name = "labelMutualHeading";
            labelMutualHeading.TabIndex = 11;
            labelMutualHeading.Text = "My mutual matches";
            labelMutualHeading.Click += labelMutualMessage_Click;
            // 
            // labelMutualAssistantSubtitle
            // 
            labelMutualAssistantSubtitle.AutoSize = true;
            labelMutualAssistantSubtitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelMutualAssistantSubtitle.ForeColor = Color.FromArgb(110, 100, 105);
            labelMutualAssistantSubtitle.Location = new Point(24, 128);
            labelMutualAssistantSubtitle.Name = "labelMutualAssistantSubtitle";
            labelMutualAssistantSubtitle.TabIndex = 10;
            labelMutualAssistantSubtitle.Text = "Discover your connections and start meaningful conversations.";
            labelMutualAssistantSubtitle.Click += labelMutualAssistantSubtitle_Click;
            // 
            // roundedPanelTotalMatches
            // 
            roundedPanelTotalMatches.BackColor = Color.White;
            roundedPanelTotalMatches.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelTotalMatches.Controls.Add(labelTotalMutualMatches);
            roundedPanelTotalMatches.Controls.Add(labelTotalMatches);
            roundedPanelTotalMatches.Controls.Add(labelMutualUsersIcon);
            roundedPanelTotalMatches.CornerRadius = 14;
            roundedPanelTotalMatches.Location = new Point(24, 168);
            roundedPanelTotalMatches.Name = "roundedPanelTotalMatches";
            roundedPanelTotalMatches.Size = new Size(326, 96);
            roundedPanelTotalMatches.TabIndex = 14;
            // 
            // labelTotalMatches
            // 
            labelTotalMatches.AutoSize = true;
            labelTotalMatches.BackColor = Color.White;
            labelTotalMatches.Font = new Font("Segoe UI", 9.6F);
            labelTotalMatches.ForeColor = Color.FromArgb(110, 100, 105);
            labelTotalMatches.Location = new Point(18, 14);
            labelTotalMatches.Name = "labelTotalMatches";
            labelTotalMatches.TabIndex = 6;
            labelTotalMatches.Text = "Total matches";
            // 
            // labelTotalMutualMatches
            // 
            labelTotalMutualMatches.AutoSize = true;
            labelTotalMutualMatches.BackColor = Color.White;
            labelTotalMutualMatches.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTotalMutualMatches.ForeColor = Color.FromArgb(139, 30, 63);
            labelTotalMutualMatches.Location = new Point(14, 40);
            labelTotalMutualMatches.Name = "labelTotalMutualMatches";
            labelTotalMutualMatches.TabIndex = 7;
            labelTotalMutualMatches.Text = "0";
            // 
            // labelMutualUsersIcon
            // 
            labelMutualUsersIcon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelMutualUsersIcon.BackColor = Color.FromArgb(250, 228, 234);
            labelMutualUsersIcon.Font = new Font("Segoe MDL2 Assets", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelMutualUsersIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelMutualUsersIcon.Location = new Point(268, 28);
            labelMutualUsersIcon.Name = "labelMutualUsersIcon";
            labelMutualUsersIcon.Size = new Size(40, 40);
            labelMutualUsersIcon.TabIndex = 1;
            labelMutualUsersIcon.Text = "";
            labelMutualUsersIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // roundedPanelNewMatches
            // 
            roundedPanelNewMatches.BackColor = Color.White;
            roundedPanelNewMatches.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelNewMatches.Controls.Add(labelTotalNewMutualMatches);
            roundedPanelNewMatches.Controls.Add(labelNewMatches);
            roundedPanelNewMatches.Controls.Add(labelMutualMatchesIcon);
            roundedPanelNewMatches.CornerRadius = 14;
            roundedPanelNewMatches.Location = new Point(367, 168);
            roundedPanelNewMatches.Name = "roundedPanelNewMatches";
            roundedPanelNewMatches.Size = new Size(326, 96);
            roundedPanelNewMatches.TabIndex = 12;
            // 
            // labelNewMatches
            // 
            labelNewMatches.AutoSize = true;
            labelNewMatches.BackColor = Color.White;
            labelNewMatches.Font = new Font("Segoe UI", 9.6F);
            labelNewMatches.ForeColor = Color.FromArgb(110, 100, 105);
            labelNewMatches.Location = new Point(18, 14);
            labelNewMatches.Name = "labelNewMatches";
            labelNewMatches.TabIndex = 7;
            labelNewMatches.Text = "New this week";
            labelNewMatches.Click += label1_Click;
            // 
            // labelTotalNewMutualMatches
            // 
            labelTotalNewMutualMatches.AutoSize = true;
            labelTotalNewMutualMatches.BackColor = Color.White;
            labelTotalNewMutualMatches.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTotalNewMutualMatches.ForeColor = Color.FromArgb(139, 30, 63);
            labelTotalNewMutualMatches.Location = new Point(14, 40);
            labelTotalNewMutualMatches.Name = "labelTotalNewMutualMatches";
            labelTotalNewMutualMatches.TabIndex = 8;
            labelTotalNewMutualMatches.Text = "0";
            // 
            // labelMutualMatchesIcon
            // 
            labelMutualMatchesIcon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelMutualMatchesIcon.BackColor = Color.FromArgb(250, 228, 234);
            labelMutualMatchesIcon.Font = new Font("Segoe MDL2 Assets", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelMutualMatchesIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelMutualMatchesIcon.Location = new Point(268, 28);
            labelMutualMatchesIcon.Name = "labelMutualMatchesIcon";
            labelMutualMatchesIcon.Size = new Size(40, 40);
            labelMutualMatchesIcon.TabIndex = 1;
            labelMutualMatchesIcon.Text = "";
            labelMutualMatchesIcon.TextAlign = ContentAlignment.MiddleCenter;
            labelMutualMatchesIcon.Click += labelMutualMatchesIcon_Click;
            // 
            // roundedPanelConversations
            // 
            roundedPanelConversations.BackColor = Color.White;
            roundedPanelConversations.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelConversations.Controls.Add(labelConversationsIcon);
            roundedPanelConversations.Controls.Add(labelTotalConversations);
            roundedPanelConversations.Controls.Add(labelConversations);
            roundedPanelConversations.CornerRadius = 14;
            roundedPanelConversations.Location = new Point(710, 168);
            roundedPanelConversations.Name = "roundedPanelConversations";
            roundedPanelConversations.Size = new Size(326, 96);
            roundedPanelConversations.TabIndex = 13;
            // 
            // labelConversations
            // 
            labelConversations.AutoSize = true;
            labelConversations.BackColor = Color.White;
            labelConversations.Font = new Font("Segoe UI", 9.6F);
            labelConversations.ForeColor = Color.FromArgb(110, 100, 105);
            labelConversations.Location = new Point(18, 14);
            labelConversations.Name = "labelConversations";
            labelConversations.TabIndex = 7;
            labelConversations.Text = "Conversations";
            // 
            // labelTotalConversations
            // 
            labelTotalConversations.AutoSize = true;
            labelTotalConversations.BackColor = Color.White;
            labelTotalConversations.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTotalConversations.ForeColor = Color.FromArgb(139, 30, 63);
            labelTotalConversations.Location = new Point(14, 40);
            labelTotalConversations.Name = "labelTotalConversations";
            labelTotalConversations.TabIndex = 8;
            labelTotalConversations.Text = "0";
            // 
            // labelConversationsIcon
            // 
            labelConversationsIcon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelConversationsIcon.BackColor = Color.FromArgb(250, 228, 234);
            labelConversationsIcon.Font = new Font("Segoe MDL2 Assets", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelConversationsIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelConversationsIcon.Location = new Point(268, 28);
            labelConversationsIcon.Name = "labelConversationsIcon";
            labelConversationsIcon.Size = new Size(40, 40);
            labelConversationsIcon.TabIndex = 9;
            labelConversationsIcon.Text = "";
            labelConversationsIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // roundedPanelGames
            // 
            roundedPanelGames.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            roundedPanelGames.BackColor = Color.FromArgb(250, 228, 234);
            roundedPanelGames.BorderColor = Color.FromArgb(244, 192, 209);
            roundedPanelGames.Controls.Add(buttonOpenGames);
            roundedPanelGames.Controls.Add(labelGamesSubtitle);
            roundedPanelGames.Controls.Add(labelGamesTitle);
            roundedPanelGames.Controls.Add(labelGamesIcon);
            roundedPanelGames.CornerRadius = 14;
            roundedPanelGames.Location = new Point(24, 278);
            roundedPanelGames.Name = "roundedPanelGames";
            roundedPanelGames.Size = new Size(1012, 64);
            roundedPanelGames.TabIndex = 16;
            // 
            // labelGamesIcon
            // 
            labelGamesIcon.BackColor = Color.White;
            labelGamesIcon.Font = new Font("Segoe MDL2 Assets", 14F);
            labelGamesIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelGamesIcon.Location = new Point(14, 12);
            labelGamesIcon.Name = "labelGamesIcon";
            labelGamesIcon.Size = new Size(40, 40);
            labelGamesIcon.TabIndex = 0;
            labelGamesIcon.Text = "\uE7FC";
            labelGamesIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelGamesTitle
            // 
            labelGamesTitle.AutoSize = true;
            labelGamesTitle.BackColor = Color.FromArgb(250, 228, 234);
            labelGamesTitle.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            labelGamesTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelGamesTitle.Location = new Point(66, 9);
            labelGamesTitle.Name = "labelGamesTitle";
            labelGamesTitle.TabIndex = 1;
            labelGamesTitle.Text = "Play games with your matches";
            // 
            // labelGamesSubtitle
            // 
            labelGamesSubtitle.AutoSize = true;
            labelGamesSubtitle.BackColor = Color.FromArgb(250, 228, 234);
            labelGamesSubtitle.Font = new Font("Segoe UI", 9.6F);
            labelGamesSubtitle.ForeColor = Color.FromArgb(130, 100, 112);
            labelGamesSubtitle.Location = new Point(67, 34);
            labelGamesSubtitle.Name = "labelGamesSubtitle";
            labelGamesSubtitle.TabIndex = 2;
            labelGamesSubtitle.Text = "Challenge your matches to a game";
            // 
            // buttonOpenGames
            // 
            buttonOpenGames.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonOpenGames.BackColor = Color.FromArgb(139, 30, 63);
            buttonOpenGames.BorderColor = Color.FromArgb(139, 30, 63);
            buttonOpenGames.CornerRadius = 10;
            buttonOpenGames.Cursor = Cursors.Hand;
            buttonOpenGames.FlatStyle = FlatStyle.Flat;
            buttonOpenGames.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            buttonOpenGames.ForeColor = Color.White;
            buttonOpenGames.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonOpenGames.Location = new Point(856, 12);
            buttonOpenGames.Name = "buttonOpenGames";
            buttonOpenGames.Size = new Size(140, 40);
            buttonOpenGames.TabIndex = 3;
            buttonOpenGames.Text = "Open games";
            buttonOpenGames.UseVisualStyleBackColor = false;
            buttonOpenGames.Click += buttonOpenGames_Click;
            // 
            // roundedPanelYourMatches
            // 
            roundedPanelYourMatches.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            roundedPanelYourMatches.BackColor = Color.White;
            roundedPanelYourMatches.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelYourMatches.Controls.Add(labelMutualMatch);
            roundedPanelYourMatches.Controls.Add(labelSubtitle);
            roundedPanelYourMatches.Controls.Add(dataGridViewMatches);
            roundedPanelYourMatches.Controls.Add(roundedMutualPanelSearch);
            roundedPanelYourMatches.CornerRadius = 14;
            roundedPanelYourMatches.Location = new Point(24, 356);
            roundedPanelYourMatches.Name = "roundedPanelYourMatches";
            roundedPanelYourMatches.Size = new Size(1012, 340);
            roundedPanelYourMatches.TabIndex = 15;
            // 
            // labelMutualMatch
            // 
            labelMutualMatch.AutoSize = true;
            labelMutualMatch.BackColor = Color.White;
            labelMutualMatch.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMutualMatch.ForeColor = Color.FromArgb(40, 30, 35);
            labelMutualMatch.Location = new Point(18, 16);
            labelMutualMatch.Name = "labelMutualMatch";
            labelMutualMatch.TabIndex = 5;
            labelMutualMatch.Text = "Your matches";
            labelMutualMatch.Click += labelMutualMatch_Click;
            // 
            // labelSubtitle
            // 
            labelSubtitle.AutoSize = true;
            labelSubtitle.BackColor = Color.White;
            labelSubtitle.Font = new Font("Segoe UI", 9.6F);
            labelSubtitle.ForeColor = Color.FromArgb(130, 100, 112);
            labelSubtitle.Location = new Point(20, 46);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.TabIndex = 6;
            labelSubtitle.Text = "People you have mutually liked";
            labelSubtitle.Click += labelSubtitle_Click;
            // 
            // roundedMutualPanelSearch
            // 
            roundedMutualPanelSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            roundedMutualPanelSearch.BackColor = Color.White;
            roundedMutualPanelSearch.BorderColor = Color.FromArgb(223, 197, 204);
            roundedMutualPanelSearch.Controls.Add(labelSearchIcon);
            roundedMutualPanelSearch.Controls.Add(textBoxSearch);
            roundedMutualPanelSearch.CornerRadius = 10;
            roundedMutualPanelSearch.Location = new Point(700, 20);
            roundedMutualPanelSearch.Name = "roundedMutualPanelSearch";
            roundedMutualPanelSearch.Size = new Size(294, 42);
            roundedMutualPanelSearch.TabIndex = 7;
            // 
            // labelSearchIcon
            // 
            labelSearchIcon.BackColor = Color.White;
            labelSearchIcon.Font = new Font("Segoe MDL2 Assets", 11F);
            labelSearchIcon.ForeColor = Color.FromArgb(130, 100, 112);
            labelSearchIcon.Location = new Point(10, 10);
            labelSearchIcon.Name = "labelSearchIcon";
            labelSearchIcon.Size = new Size(24, 22);
            labelSearchIcon.TabIndex = 1;
            labelSearchIcon.Text = "";
            labelSearchIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxSearch.BackColor = Color.White;
            textBoxSearch.BorderStyle = BorderStyle.None;
            textBoxSearch.Font = new Font("Segoe UI", 10.2F);
            textBoxSearch.Location = new Point(40, 10);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.PlaceholderText = "Search matches";
            textBoxSearch.Size = new Size(242, 23);
            textBoxSearch.TabIndex = 0;
            // 
            // dataGridViewMatches
            // 
            dataGridViewMatches.AllowUserToAddRows = false;
            dataGridViewMatches.AllowUserToDeleteRows = false;
            dataGridViewMatches.AllowUserToResizeRows = false;
            dataGridViewMatches.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewMatches.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewMatches.BackgroundColor = Color.White;
            dataGridViewMatches.BorderStyle = BorderStyle.None;
            dataGridViewMatches.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewMatches.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(139, 30, 63);
            dataGridViewCellStyle1.SelectionBackColor = Color.White;
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(139, 30, 63);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewMatches.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewMatches.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.2F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(40, 30, 35);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(246, 232, 237);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(139, 30, 63);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridViewMatches.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewMatches.EnableHeadersVisualStyles = false;
            dataGridViewMatches.GridColor = Color.FromArgb(240, 225, 230);
            dataGridViewMatches.Location = new Point(16, 78);
            dataGridViewMatches.MultiSelect = false;
            dataGridViewMatches.Name = "dataGridViewMatches";
            dataGridViewMatches.ReadOnly = true;
            dataGridViewMatches.RowHeadersVisible = false;
            dataGridViewMatches.RowHeadersWidth = 51;
            dataGridViewMatches.RowTemplate.Height = 64;
            dataGridViewMatches.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewMatches.Size = new Size(980, 246);
            dataGridViewMatches.TabIndex = 8;
            // 
            // MutualMatchesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1060, 720);
            Controls.Add(roundedPanelYourMatches);
            Controls.Add(roundedPanelGames);
            Controls.Add(roundedPanelTotalMatches);
            Controls.Add(roundedPanelConversations);
            Controls.Add(roundedPanelNewMatches);
            Controls.Add(labelMutualAssistantSubtitle);
            Controls.Add(labelMutualHeading);
            Controls.Add(panelHeader);
            MinimumSize = new Size(820, 600);
            Name = "MutualMatchesForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "My Mutual Matches";
            panelHeader.ResumeLayout(false);
            roundedMutualPanelSearch.ResumeLayout(false);
            roundedMutualPanelSearch.PerformLayout();
            roundedPanelNewMatches.ResumeLayout(false);
            roundedPanelNewMatches.PerformLayout();
            roundedPanelConversations.ResumeLayout(false);
            roundedPanelConversations.PerformLayout();
            roundedPanelTotalMatches.ResumeLayout(false);
            roundedPanelTotalMatches.PerformLayout();
            roundedPanelGames.ResumeLayout(false);
            roundedPanelGames.PerformLayout();
            roundedPanelYourMatches.ResumeLayout(false);
            roundedPanelYourMatches.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatches).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewMatches;
        private DataGridView dataGridViewPending;
        private TabControl tabControlMatches;
        private TabPage tabPagePending;
        private TabPage tabPageConfirmed;
        private RoundedButton buttonRefresh;
        private RoundedButton roundedMutualButtonGoBack;
        private Label labelMutualAssistantSubtitle;
        private Label labelMutualHeading;
        private Label labelMutualMatch;
        private Label labelSubtitle;
        private RoundedPanel roundedMutualPanelSearch;
        private Label labelSearchIcon;
        private TextBox textBoxSearch;
        private RoundedPanel roundedPanelNewMatches;
        private RoundedPanel roundedPanelConversations;
        private RoundedPanel roundedPanelTotalMatches;
        private Label labelMutualUsersIcon;
        private Label labelMutualMatchesIcon;
        private Label labelNewMatches;
        private Label labelTotalMatches;
        private Label labelConversations;
        private Label labelTotalNewMutualMatches;
        private Label labelTotalConversations;
        private Label labelTotalMutualMatches;
        private Label labelConversationsIcon;
        private RoundedPanel roundedPanelYourMatches;
        private RoundedPanel roundedPanelGames;
        private Label labelGamesIcon;
        private Label labelGamesTitle;
        private Label labelGamesSubtitle;
        private RoundedButton buttonOpenGames;
        private Panel panelHeader;
        private Label labelHeading;
    }
}