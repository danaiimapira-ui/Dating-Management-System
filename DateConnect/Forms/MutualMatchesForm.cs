using DateConnect.Data;
using DateConnect.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DateConnect.Forms
{
    public partial class MutualMatchesForm : Form
    {
        private readonly int currentProfileID;
        private DataGridView dataGridViewMatches = null!;
        private Button buttonRefresh = null!;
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
        private RoundedPanel roundedPanelMutualHeader;
        private readonly MutualMatchManager mutualMatchManager = new MutualMatchManager();

        public MutualMatchesForm(int profileID)
        {
            InitializeComponent();
            currentProfileID = profileID;

            ResizeStatisticsPanels();

            roundedPanelTotalMatches.Parent!.Resize += (sender, e) =>
            {
                ResizeStatisticsPanels();
            };

            // Load the current user's matches when the form opens
            LoadMatches();
        }

        // Display the mutual matches in the DataGridView
        private void LoadMatches()
        {
            dataGridViewMatches.DataSource = null;
            dataGridViewMatches.Columns.Clear();
            dataGridViewMatches.AutoGenerateColumns = true;
            dataGridViewMatches.DataSource = mutualMatchManager.GetMatches(currentProfileID);

            // Columns that should not be shown
            string[] hiddenColumns =
            {
                "ProfileID", "UserID", "ProfilePictureData","MinPreferredAge", "MaxPreferredAge",
                "Username", "Interests", "Bio", "Email", "LocationID", "AccountStatus"
            };

            foreach (DataGridViewColumn column in dataGridViewMatches.Columns)
            {
                if (Array.IndexOf(hiddenColumns, column.Name) >= 0 ||
                    column.Name.StartsWith("Regist", StringComparison.OrdinalIgnoreCase))
                {
                    column.Visible = false;
                }
            }

            if (dataGridViewMatches.Columns["ProfilePicture"] is DataGridViewImageColumn imageColumn)
            {
                imageColumn.HeaderText = "Profile Picture";
                imageColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                imageColumn.Width = 220;
                imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
                imageColumn.DefaultCellStyle.NullValue = null;
            }

            foreach (DataGridViewColumn column in dataGridViewMatches.Columns)
            {
                if (column.Visible && column.Name != "ProfilePicture")
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private Panel panelHeader = null!;
        private Label labelHeading = null!;

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dataGridViewMatches = new DataGridView();
            panelHeader = new Panel();
            labelMutualHeading = new Label();
            buttonRefresh = new Button();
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
            roundedPanelMutualHeader = new RoundedPanel();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatches).BeginInit();
            panelHeader.SuspendLayout();
            roundedMutualPanelSearch.SuspendLayout();
            roundedPanelNewMatches.SuspendLayout();
            roundedPanelConversations.SuspendLayout();
            roundedPanelTotalMatches.SuspendLayout();
            roundedPanelMutualHeader.SuspendLayout();
            SuspendLayout();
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
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(139, 30, 63);
            dataGridViewCellStyle1.SelectionBackColor = Color.White;
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(139, 30, 63);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewMatches.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewMatches.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(33, 33, 33);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(246, 232, 237);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(139, 30, 63);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridViewMatches.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewMatches.EnableHeadersVisualStyles = false;
            dataGridViewMatches.GridColor = Color.FromArgb(235, 235, 235);
            dataGridViewMatches.Location = new Point(46, 705);
            dataGridViewMatches.MultiSelect = false;
            dataGridViewMatches.Name = "dataGridViewMatches";
            dataGridViewMatches.ReadOnly = true;
            dataGridViewMatches.RowHeadersVisible = false;
            dataGridViewMatches.RowHeadersWidth = 102;
            dataGridViewMatches.RowTemplate.Height = 120;
            dataGridViewMatches.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewMatches.Size = new Size(1389, 399);
            dataGridViewMatches.TabIndex = 0;
            dataGridViewMatches.CellContentClick += dataGridViewMatches_CellContentClick;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(139, 30, 63);
            panelHeader.BackgroundImageLayout = ImageLayout.Stretch;
            panelHeader.Controls.Add(labelMutualHeading);
            panelHeader.Controls.Add(buttonRefresh);
            panelHeader.Controls.Add(labelMutualAssistantSubtitle);
            panelHeader.Controls.Add(roundedMutualButtonGoBack);
            panelHeader.Controls.Add(labelHeading);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1482, 190);
            panelHeader.TabIndex = 4;
            // 
            // labelMutualHeading
            // 
            labelMutualHeading.Anchor = AnchorStyles.Top;
            labelMutualHeading.AutoSize = true;
            labelMutualHeading.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMutualHeading.ForeColor = Color.White;
            labelMutualHeading.Location = new Point(363, 20);
            labelMutualHeading.Margin = new Padding(10, 0, 10, 0);
            labelMutualHeading.Name = "labelMutualHeading";
            labelMutualHeading.Size = new Size(732, 99);
            labelMutualHeading.TabIndex = 11;
            labelMutualHeading.Text = "My mutual matches";
            labelMutualHeading.Click += labelMutualMessage_Click;
            // 
            // buttonRefresh
            // 
            buttonRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonRefresh.BackColor = Color.FromArgb(139, 30, 63);
            buttonRefresh.Cursor = Cursors.Hand;
            buttonRefresh.FlatAppearance.BorderSize = 0;
            buttonRefresh.FlatStyle = FlatStyle.Flat;
            buttonRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            buttonRefresh.ForeColor = Color.White;
            buttonRefresh.Location = new Point(1249, 12);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(219, 78);
            buttonRefresh.TabIndex = 1;
            buttonRefresh.Text = "⟳ Refresh";
            buttonRefresh.UseVisualStyleBackColor = false;
            buttonRefresh.Click += buttonRefresh_Click;
            // 
            // labelMutualAssistantSubtitle
            // 
            labelMutualAssistantSubtitle.Anchor = AnchorStyles.Top;
            labelMutualAssistantSubtitle.AutoSize = true;
            labelMutualAssistantSubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelMutualAssistantSubtitle.ForeColor = Color.FromArgb(255, 248, 245);
            labelMutualAssistantSubtitle.Location = new Point(281, 131);
            labelMutualAssistantSubtitle.Margin = new Padding(6, 0, 6, 0);
            labelMutualAssistantSubtitle.Name = "labelMutualAssistantSubtitle";
            labelMutualAssistantSubtitle.Size = new Size(953, 46);
            labelMutualAssistantSubtitle.TabIndex = 10;
            labelMutualAssistantSubtitle.Text = "Discover your connections and start meaningful conversations.";
            labelMutualAssistantSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            labelMutualAssistantSubtitle.Click += labelMutualAssistantSubtitle_Click;
            // 
            // roundedMutualButtonGoBack
            // 
            roundedMutualButtonGoBack.BackColor = Color.MistyRose;
            roundedMutualButtonGoBack.BorderColor = Color.FromArgb(214, 160, 178);
            roundedMutualButtonGoBack.FlatAppearance.BorderSize = 0;
            roundedMutualButtonGoBack.FlatStyle = FlatStyle.Flat;
            roundedMutualButtonGoBack.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            roundedMutualButtonGoBack.ForeColor = Color.FromArgb(139, 30, 63);
            roundedMutualButtonGoBack.HoverBackColor = Color.FromArgb(250, 228, 234);
            roundedMutualButtonGoBack.IconText = "";
            roundedMutualButtonGoBack.Location = new Point(30, 25);
            roundedMutualButtonGoBack.Margin = new Padding(6);
            roundedMutualButtonGoBack.Name = "roundedMutualButtonGoBack";
            roundedMutualButtonGoBack.Size = new Size(234, 90);
            roundedMutualButtonGoBack.TabIndex = 9;
            roundedMutualButtonGoBack.Text = "Go back";
            roundedMutualButtonGoBack.UseVisualStyleBackColor = false;
            // 
            // labelHeading
            // 
            labelHeading.BackColor = Color.Transparent;
            labelHeading.Dock = DockStyle.Fill;
            labelHeading.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            labelHeading.ForeColor = Color.White;
            labelHeading.Location = new Point(0, 0);
            labelHeading.Name = "labelHeading";
            labelHeading.Padding = new Padding(0, 8, 0, 0);
            labelHeading.Size = new Size(1482, 190);
            labelHeading.TabIndex = 0;
            labelHeading.TextAlign = ContentAlignment.TopCenter;
            // 
            // labelMutualMatch
            // 
            labelMutualMatch.AutoSize = true;
            labelMutualMatch.BackColor = Color.White;
            labelMutualMatch.FlatStyle = FlatStyle.System;
            labelMutualMatch.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMutualMatch.ForeColor = Color.FromArgb(139, 30, 63);
            labelMutualMatch.Location = new Point(13, 14);
            labelMutualMatch.Name = "labelMutualMatch";
            labelMutualMatch.Size = new Size(205, 41);
            labelMutualMatch.TabIndex = 5;
            labelMutualMatch.Text = "Your matches";
            labelMutualMatch.Click += labelMutualMatch_Click;
            // 
            // labelSubtitle
            // 
            labelSubtitle.AutoSize = true;
            labelSubtitle.BackColor = Color.White;
            labelSubtitle.ForeColor = Color.Gray;
            labelSubtitle.Location = new Point(13, 76);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Size = new Size(430, 41);
            labelSubtitle.TabIndex = 6;
            labelSubtitle.Text = "People you have mutually liked";
            labelSubtitle.Click += labelSubtitle_Click;
            // 
            // roundedMutualPanelSearch
            // 
            roundedMutualPanelSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            roundedMutualPanelSearch.BackColor = Color.WhiteSmoke;
            roundedMutualPanelSearch.Controls.Add(labelSearchIcon);
            roundedMutualPanelSearch.Controls.Add(textBoxSearch);
            roundedMutualPanelSearch.Location = new Point(786, 32);
            roundedMutualPanelSearch.Margin = new Padding(12, 5, 12, 12);
            roundedMutualPanelSearch.Name = "roundedMutualPanelSearch";
            roundedMutualPanelSearch.Size = new Size(571, 76);
            roundedMutualPanelSearch.TabIndex = 7;
            // 
            // labelSearchIcon
            // 
            labelSearchIcon.Font = new Font("Segoe UI Symbol", 11F);
            labelSearchIcon.ForeColor = Color.Gray;
            labelSearchIcon.Location = new Point(12, 16);
            labelSearchIcon.Name = "labelSearchIcon";
            labelSearchIcon.Size = new Size(63, 52);
            labelSearchIcon.TabIndex = 1;
            labelSearchIcon.Text = "🔎";
            labelSearchIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxSearch.BackColor = Color.WhiteSmoke;
            textBoxSearch.BorderStyle = BorderStyle.None;
            textBoxSearch.Font = new Font("Segoe UI", 11F);
            textBoxSearch.Location = new Point(81, 16);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.PlaceholderText = "Search matches";
            textBoxSearch.Size = new Size(440, 49);
            textBoxSearch.TabIndex = 0;
            // 
            // roundedPanelNewMatches
            // 
            roundedPanelNewMatches.BackColor = Color.White;
            roundedPanelNewMatches.Controls.Add(labelTotalNewMutualMatches);
            roundedPanelNewMatches.Controls.Add(labelNewMatches);
            roundedPanelNewMatches.Controls.Add(labelMutualMatchesIcon);
            roundedPanelNewMatches.Location = new Point(543, 248);
            roundedPanelNewMatches.Name = "roundedPanelNewMatches";
            roundedPanelNewMatches.Size = new Size(408, 250);
            roundedPanelNewMatches.TabIndex = 12;
            // 
            // labelTotalNewMutualMatches
            // 
            labelTotalNewMutualMatches.AutoSize = true;
            labelTotalNewMutualMatches.Font = new Font("Segoe UI", 19.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTotalNewMutualMatches.ForeColor = Color.FromArgb(139, 30, 63);
            labelTotalNewMutualMatches.Location = new Point(129, 81);
            labelTotalNewMutualMatches.Margin = new Padding(6, 0, 6, 0);
            labelTotalNewMutualMatches.Name = "labelTotalNewMutualMatches";
            labelTotalNewMutualMatches.Size = new Size(75, 88);
            labelTotalNewMutualMatches.TabIndex = 8;
            labelTotalNewMutualMatches.Text = "0";
            // 
            // labelNewMatches
            // 
            labelNewMatches.AutoSize = true;
            labelNewMatches.BackColor = Color.White;
            labelNewMatches.FlatStyle = FlatStyle.System;
            labelNewMatches.Font = new Font("Segoe UI", 9F);
            labelNewMatches.ForeColor = Color.DimGray;
            labelNewMatches.Location = new Point(36, 26);
            labelNewMatches.Name = "labelNewMatches";
            labelNewMatches.Size = new Size(197, 41);
            labelNewMatches.TabIndex = 7;
            labelNewMatches.Text = "New matches";
            labelNewMatches.Click += label1_Click;
            // 
            // labelMutualMatchesIcon
            // 
            labelMutualMatchesIcon.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            labelMutualMatchesIcon.BackColor = Color.FromArgb(250, 228, 234);
            labelMutualMatchesIcon.Font = new Font("Segoe MDL2 Assets", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelMutualMatchesIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelMutualMatchesIcon.Location = new Point(333, 162);
            labelMutualMatchesIcon.Margin = new Padding(6, 0, 6, 0);
            labelMutualMatchesIcon.Name = "labelMutualMatchesIcon";
            labelMutualMatchesIcon.Size = new Size(55, 53);
            labelMutualMatchesIcon.TabIndex = 1;
            labelMutualMatchesIcon.Text = "";
            labelMutualMatchesIcon.TextAlign = ContentAlignment.MiddleCenter;
            labelMutualMatchesIcon.Click += labelMutualMatchesIcon_Click;
            // 
            // roundedPanelConversations
            // 
            roundedPanelConversations.BackColor = Color.White;
            roundedPanelConversations.Controls.Add(labelConversationsIcon);
            roundedPanelConversations.Controls.Add(labelTotalConversations);
            roundedPanelConversations.Controls.Add(labelConversations);
            roundedPanelConversations.Location = new Point(1027, 248);
            roundedPanelConversations.Name = "roundedPanelConversations";
            roundedPanelConversations.Size = new Size(408, 250);
            roundedPanelConversations.TabIndex = 13;
            // 
            // labelConversationsIcon
            // 
            labelConversationsIcon.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            labelConversationsIcon.BackColor = Color.FromArgb(250, 228, 234);
            labelConversationsIcon.Font = new Font("Segoe MDL2 Assets", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelConversationsIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelConversationsIcon.Location = new Point(321, 162);
            labelConversationsIcon.Margin = new Padding(6, 0, 6, 0);
            labelConversationsIcon.Name = "labelConversationsIcon";
            labelConversationsIcon.Size = new Size(55, 53);
            labelConversationsIcon.TabIndex = 9;
            labelConversationsIcon.Text = "";
            labelConversationsIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelTotalConversations
            // 
            labelTotalConversations.AutoSize = true;
            labelTotalConversations.Font = new Font("Segoe UI", 19.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTotalConversations.ForeColor = Color.FromArgb(139, 30, 63);
            labelTotalConversations.Location = new Point(132, 81);
            labelTotalConversations.Margin = new Padding(6, 0, 6, 0);
            labelTotalConversations.Name = "labelTotalConversations";
            labelTotalConversations.Size = new Size(75, 88);
            labelTotalConversations.TabIndex = 8;
            labelTotalConversations.Text = "0";
            // 
            // labelConversations
            // 
            labelConversations.AutoSize = true;
            labelConversations.BackColor = Color.White;
            labelConversations.FlatStyle = FlatStyle.System;
            labelConversations.Font = new Font("Segoe UI", 9F);
            labelConversations.ForeColor = Color.DimGray;
            labelConversations.Location = new Point(33, 26);
            labelConversations.Name = "labelConversations";
            labelConversations.Size = new Size(205, 41);
            labelConversations.TabIndex = 7;
            labelConversations.Text = "Conversations";
            // 
            // roundedPanelTotalMatches
            // 
            roundedPanelTotalMatches.BackColor = Color.White;
            roundedPanelTotalMatches.Controls.Add(labelTotalMutualMatches);
            roundedPanelTotalMatches.Controls.Add(labelTotalMatches);
            roundedPanelTotalMatches.Controls.Add(labelMutualUsersIcon);
            roundedPanelTotalMatches.Location = new Point(46, 248);
            roundedPanelTotalMatches.Name = "roundedPanelTotalMatches";
            roundedPanelTotalMatches.Size = new Size(412, 250);
            roundedPanelTotalMatches.TabIndex = 14;
            // 
            // labelTotalMutualMatches
            // 
            labelTotalMutualMatches.AutoSize = true;
            labelTotalMutualMatches.Font = new Font("Segoe UI", 19.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTotalMutualMatches.ForeColor = Color.FromArgb(139, 30, 63);
            labelTotalMutualMatches.Location = new Point(125, 81);
            labelTotalMutualMatches.Margin = new Padding(6, 0, 6, 0);
            labelTotalMutualMatches.Name = "labelTotalMutualMatches";
            labelTotalMutualMatches.Size = new Size(75, 88);
            labelTotalMutualMatches.TabIndex = 7;
            labelTotalMutualMatches.Text = "0";
            // 
            // labelTotalMatches
            // 
            labelTotalMatches.AutoSize = true;
            labelTotalMatches.BackColor = Color.White;
            labelTotalMatches.FlatStyle = FlatStyle.System;
            labelTotalMatches.Font = new Font("Segoe UI", 9F);
            labelTotalMatches.ForeColor = Color.DimGray;
            labelTotalMatches.Location = new Point(43, 26);
            labelTotalMatches.Name = "labelTotalMatches";
            labelTotalMatches.Size = new Size(200, 41);
            labelTotalMatches.TabIndex = 6;
            labelTotalMatches.Text = "Total matches";
            // 
            // labelMutualUsersIcon
            // 
            labelMutualUsersIcon.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            labelMutualUsersIcon.BackColor = Color.FromArgb(250, 228, 234);
            labelMutualUsersIcon.Font = new Font("Segoe MDL2 Assets", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelMutualUsersIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelMutualUsersIcon.Location = new Point(317, 162);
            labelMutualUsersIcon.Margin = new Padding(6, 0, 6, 0);
            labelMutualUsersIcon.Name = "labelMutualUsersIcon";
            labelMutualUsersIcon.Size = new Size(55, 53);
            labelMutualUsersIcon.TabIndex = 1;
            labelMutualUsersIcon.Text = "";
            labelMutualUsersIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // roundedPanelMutualHeader
            // 
            roundedPanelMutualHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            roundedPanelMutualHeader.BackColor = Color.White;
            roundedPanelMutualHeader.Controls.Add(labelMutualMatch);
            roundedPanelMutualHeader.Controls.Add(labelSubtitle);
            roundedPanelMutualHeader.Controls.Add(roundedMutualPanelSearch);
            roundedPanelMutualHeader.Location = new Point(46, 537);
            roundedPanelMutualHeader.Name = "roundedPanelMutualHeader";
            roundedPanelMutualHeader.Size = new Size(1389, 144);
            roundedPanelMutualHeader.TabIndex = 15;
            // 
            // MutualMatchesForm
            // 
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1482, 1161);
            Controls.Add(roundedPanelMutualHeader);
            Controls.Add(roundedPanelTotalMatches);
            Controls.Add(roundedPanelConversations);
            Controls.Add(roundedPanelNewMatches);
            Controls.Add(dataGridViewMatches);
            Controls.Add(panelHeader);
            Name = "MutualMatchesForm";
            Text = "My Mutual Matches";
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatches).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            roundedMutualPanelSearch.ResumeLayout(false);
            roundedMutualPanelSearch.PerformLayout();
            roundedPanelNewMatches.ResumeLayout(false);
            roundedPanelNewMatches.PerformLayout();
            roundedPanelConversations.ResumeLayout(false);
            roundedPanelConversations.PerformLayout();
            roundedPanelTotalMatches.ResumeLayout(false);
            roundedPanelTotalMatches.PerformLayout();
            roundedPanelMutualHeader.ResumeLayout(false);
            roundedPanelMutualHeader.PerformLayout();
            ResumeLayout(false);
        }

        // Reload the matches when the refresh button is clicked
        private void buttonRefresh_Click(object? sender, EventArgs e)
        {
            LoadMatches();
        }

        private void buttonViewProfile_Click(object? sender, EventArgs e)
        {
            if (dataGridViewMatches.CurrentRow?.DataBoundItem is DatingProfile profile)
            {
                using (MatchDetailsForm detailsForm = new MatchDetailsForm(profile, currentProfileID))
                {
                    detailsForm.ShowDialog(this);
                }
            }
            else
            {
                MessageBox.Show("Please select a match first.");
            }
        }

        private void ResizeStatisticsPanels()
        {
            int margin = 20;
            int spacing = 15;

            int availableWidth = roundedPanelTotalMatches.Parent!.ClientSize.Width;

            int panelWidth =
                (availableWidth - (margin * 2) - (spacing * 2)) / 3;

            if (panelWidth <= 0)
                return;

            roundedPanelTotalMatches.Width = panelWidth;
            roundedPanelNewMatches.Width = panelWidth;
            roundedPanelConversations.Width = panelWidth;

            roundedPanelTotalMatches.Left = margin;

            roundedPanelNewMatches.Left = roundedPanelTotalMatches.Right + spacing;

            roundedPanelConversations.Left = roundedPanelNewMatches.Right + spacing;
        }

        private void buttonBack_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void labelMutualMessage_Click(object sender, EventArgs e)
        {

        }

        private void labelMutualMatch_Click(object sender, EventArgs e)
        {

        }

        private void labelMutualMatchesIcon_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewMatches_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void labelSubtitle_Click(object sender, EventArgs e)
        {

        }

        private void labelMutualAssistantSubtitle_Click(object sender, EventArgs e)
        {

        }
    }
}
