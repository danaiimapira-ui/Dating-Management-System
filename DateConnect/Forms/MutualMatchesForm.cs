using DateConnect.Data;
using DateConnect.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;

namespace DateConnect.Forms
{
    public partial class MutualMatchesForm : Form
    {
        private readonly int currentProfileID;
        private DataGridView dataGridViewMatches = null!;
        private DataGridView dataGridViewPending = null!;
        private TabControl tabControlMatches = null!;
        private TabPage tabPagePending = null!;
        private TabPage tabPageConfirmed = null!;
        private List<DatingProfile> allMatches = new List<DatingProfile>();
        private Button buttonRefresh = null!;
        private RoundedButton roundedMutualButtonGoBack = null!;
        private Label labelMutualAssistantSubtitle = null!;
        private Label labelMutualHeading = null!;
        private Label labelMutualMatch = null!;
        private Label labelSubtitle = null!;
        private RoundedPanel roundedMutualPanelSearch = null!;
        private Label labelSearchIcon = null!;
        private TextBox textBoxSearch = null!;
        private RoundedPanel roundedPanelNewMatches = null!;
        private RoundedPanel roundedPanelConversations = null!;
        private RoundedPanel roundedPanelTotalMatches = null!;
        private Label labelMutualUsersIcon = null!;
        private Label labelMutualMatchesIcon = null!;
        private Label labelNewMatches = null!;
        private Label labelTotalMatches = null!;
        private Label labelConversations = null!;
        private Label labelTotalNewMutualMatches = null!;
        private Label labelTotalConversations = null!;
        private Label labelTotalMutualMatches = null!;
        private Label labelConversationsIcon = null!;
        private RoundedPanel roundedPanelYourMatches = null!;
        private DataGridView dataGridViewMatches = null!;
        private readonly MutualMatchManager mutualMatchManager = new MutualMatchManager();
        private readonly MatchRequestManager requestManager = new MatchRequestManager();

        public MutualMatchesForm(int profileID)
        {
            InitializeComponent();
            currentProfileID = profileID;

            // Load the current user's matches and pending requests when the form opens
            dataGridViewMatches.CellPainting += dataGridViewMatches_CellPainting;
            dataGridViewMatches.CellClick += dataGridViewMatches_CellClick;

            textBoxSearch.TextChanged += textBoxSearch_TextChanged;

            StyleMatchesGrid();

            // Apply circular backgrounds to the statistics icons
            MakeIconCircular(labelMutualUsersIcon);
            MakeIconCircular(labelMutualMatchesIcon);
            MakeIconCircular(labelConversationsIcon);

            ResizeStatisticsPanels();

            roundedPanelTotalMatches.Parent!.Resize += (sender, e) =>
            {
                ResizeStatisticsPanels();
            };

            // Load the current user's matches when the form opens
            LoadMatches();
            LoadPendingRequests();
        }

        // Display the mutual matches in the DataGridView
        private void LoadMatches()
        {
            List<DatingProfile> matches = mutualMatchManager.GetMatches(currentProfileID);

            // Store all mutual matches for searching
            allMatches = matches;

            dataGridViewMatches.DataSource = null;
            dataGridViewMatches.Columns.Clear();
            dataGridViewMatches.AutoGenerateColumns = true;
            dataGridViewMatches.DataSource = matches;

            dataGridViewMatches.DataSource =
                mutualMatchManager.GetMatches(currentProfileID);

            ConfigureProfileGrid(dataGridViewMatches);
        }


        // Display both sent and received pending requests.
        private void LoadPendingRequests()
        {
            dataGridViewPending.DataSource = null;
            dataGridViewPending.Columns.Clear();

            try
            {
                using (DateConnectDbContext context =
                    new DateConnectDbContext())
                {
                    DatingProfile? currentProfile =
                        context.Profiles.FirstOrDefault(
                            profile => profile.ProfileID == currentProfileID);

                    if (currentProfile == null)
                    {
                        MessageBox.Show("Your profile could not be found.");
                        return;
                    }

                    int currentUserID = currentProfile.UserID;

                    // Retrieve both sent and received pending requests.
                    var pendingRequests = context.MatchRequests
                        .Where(request =>
                            request.Status == "PENDING" &&
                            (request.SenderUserID == currentUserID ||
                             request.ReceiverUserID == currentUserID))
                        .OrderByDescending(request => request.CreatedAt)
                        .ToList();

                    // Get the other user's ID from each request.
                    List<int> otherUserIDs = pendingRequests
                        .Select(request =>
                            request.SenderUserID == currentUserID
                                ? request.ReceiverUserID
                                : request.SenderUserID)
                        .Distinct()
                        .ToList();

                    // Retrieve the corresponding profiles.
                    var pendingProfiles = context.Profiles
                        .Where(profile => otherUserIDs.Contains(profile.UserID))
                        .ToList();

                    dataGridViewPending.AutoGenerateColumns = true;
                    dataGridViewPending.DataSource = pendingProfiles;

                    ConfigureProfileGrid(dataGridViewPending);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load pending requests: " + ex.Message,
                    "Pending Requests Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ConfigureProfileGrid(DataGridView grid)
        {
            string[] hiddenColumns =
            {
        "ProfileID", "UserID", "ProfilePictureData",
        "MinPreferredAge", "MaxPreferredAge",
        "Username", "Interests", "Bio", "Email",
        "LocationID", "AccountStatus"
    };

            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (Array.IndexOf(hiddenColumns, column.Name) >= 0 ||
                    column.Name.StartsWith(
                        "Regist", StringComparison.OrdinalIgnoreCase))
                {
                    column.Visible = false;
                }
            }

            if (grid.Columns["ProfilePicture"] is DataGridViewImageColumn imageColumn)
            if (dataGridViewMatches.Columns["ProfilePicture"]
                is DataGridViewImageColumn imageColumn)
            {
                imageColumn.HeaderText = "Profile";
                imageColumn.DisplayIndex = 0;
                imageColumn.AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.None;

                imageColumn.Width = 120;
                imageColumn.MinimumWidth = 120;

                imageColumn.HeaderCell.Style.WrapMode =
                    DataGridViewTriState.False;

                imageColumn.ImageLayout =
                    DataGridViewImageCellLayout.Zoom;

                imageColumn.DefaultCellStyle.NullValue = null;
                imageColumn.DefaultCellStyle.Padding =
                    new Padding(10);
            }

            if (dataGridViewMatches.Columns["Name"]
                is DataGridViewColumn nameColumn)
            {
                nameColumn.HeaderText = "";
                nameColumn.DisplayIndex = 1;
                nameColumn.AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill;

                nameColumn.FillWeight = 180;

                nameColumn.DefaultCellStyle.Font =
                    new Font("Segoe UI", 11F, FontStyle.Bold);
            }

            if (dataGridViewMatches.Columns["Age"]
                is DataGridViewColumn ageColumn)
            {
                ageColumn.DisplayIndex = 2;
                ageColumn.AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill;
                ageColumn.FillWeight = 50;
            }

            if (dataGridViewMatches.Columns["Gender"]
                is DataGridViewColumn genderColumn)
            {
                genderColumn.DisplayIndex = 3;
                genderColumn.AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill;
                genderColumn.FillWeight = 75;
            }

            if (dataGridViewMatches.Columns["Location"]
                is DataGridViewColumn locationColumn)
            {
                locationColumn.DisplayIndex = 4;
                locationColumn.AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill;
                locationColumn.FillWeight = 120;
            }

            // Configure the matched date column
            if (dataGridViewMatches.Columns["MatchedAt"]
                is DataGridViewColumn matchedOnColumn)
            {
                matchedOnColumn.HeaderText = "Matched on";
                matchedOnColumn.DisplayIndex = 5;

                matchedOnColumn.DefaultCellStyle.Format =
                    "d MMM yyyy";

                matchedOnColumn.DefaultCellStyle.NullValue =
                    "Unknown";

                matchedOnColumn.AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill;

                matchedOnColumn.FillWeight = 100;
            }

            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (column.Visible && column.Name != "ProfilePicture")
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
            }

            // Update the total number of mutual matches
            labelTotalMutualMatches.Text =
                matches.Count.ToString();

            // Count mutual matches created within the last seven days
            labelTotalNewMutualMatches.Text = matches
                .Count(datingProfile =>
                    datingProfile.MatchedAt.HasValue &&
                    datingProfile.MatchedAt.Value >= DateTime.UtcNow.AddDays(-7))
                .ToString();

            // Update the number of existing conversations
            labelTotalConversations.Text =
                mutualMatchManager
                    .GetConversationCount(currentProfileID, matches)
                    .ToString();

            // Set the height of each match row
            foreach (DataGridViewRow row in dataGridViewMatches.Rows)
            {
                row.Height = 140;
            }

            dataGridViewMatches.ClearSelection();
        }


        private Panel panelHeader = null!;
        private Label labelHeading = null!;

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dataGridViewMatches = new DataGridView();
            dataGridViewPending = new DataGridView();
            tabControlMatches = new TabControl();
            tabPagePending = new TabPage();
            tabPageConfirmed = new TabPage();
            panelHeader = new Panel();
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
            roundedPanelYourMatches = new RoundedPanel();
            dataGridViewMatches = new DataGridView();
            panelHeader.SuspendLayout();
            roundedMutualPanelSearch.SuspendLayout();
            roundedPanelNewMatches.SuspendLayout();
            roundedPanelConversations.SuspendLayout();
            roundedPanelTotalMatches.SuspendLayout();
            roundedPanelYourMatches.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatches).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewMatches
            // 
            dataGridViewMatches.AllowUserToAddRows = false;
            dataGridViewMatches.AllowUserToDeleteRows = false;
            dataGridViewMatches.AllowUserToResizeRows = false;
            dataGridViewMatches.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewMatches.BackgroundColor = Color.FromArgb(245, 222, 179);
            dataGridViewMatches.BorderStyle = BorderStyle.None;
            dataGridViewMatches.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dataGridViewMatches.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 222, 179);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(101, 67, 33);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(245, 222, 179);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(101, 67, 33);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewMatches.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewMatches.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(245, 222, 179);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(101, 67, 33);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(230, 195, 140);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(101, 67, 33);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridViewMatches.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewMatches.EnableHeadersVisualStyles = false;
            dataGridViewMatches.Location = new Point(50, 610);
            dataGridViewMatches.MultiSelect = false;
            dataGridViewMatches.Name = "dataGridViewMatches";
            dataGridViewMatches.ReadOnly = true;
            dataGridViewMatches.RowHeadersVisible = false;
            dataGridViewMatches.RowHeadersWidth = 102;
            dataGridViewMatches.RowTemplate.Height = 100;
            dataGridViewMatches.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewMatches.Size = new Size(1385, 260);
            dataGridViewMatches.TabIndex = 0;
            // Pending Requests grid
            dataGridViewPending.AllowUserToAddRows = false;
            dataGridViewPending.AllowUserToDeleteRows = false;
            dataGridViewPending.AllowUserToResizeRows = false;
            dataGridViewPending.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewPending.BackgroundColor = Color.FromArgb(245, 222, 179);
            dataGridViewPending.BorderStyle = BorderStyle.None;
            dataGridViewPending.ReadOnly = true;
            dataGridViewPending.MultiSelect = false;
            dataGridViewPending.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPending.RowHeadersVisible = false;
            dataGridViewPending.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPending.RowTemplate.Height = 100;
            dataGridViewPending.Location = new Point(50, 335);
            dataGridViewPending.Size = new Size(1385, 220);
            dataGridViewPending.Name = "dataGridViewPending";
            // Pending Requests tab
            tabPagePending.Text = "Pending Requests";
            tabPagePending.Padding = new Padding(5);

            dataGridViewPending.Dock = DockStyle.Fill;
            tabPagePending.Controls.Add(dataGridViewPending);

            // Confirmed Matches tab
            tabPageConfirmed.Text = "Confirmed Matches";
            tabPageConfirmed.Padding = new Padding(5);

            dataGridViewMatches.Dock = DockStyle.Fill;
            tabPageConfirmed.Controls.Add(dataGridViewMatches);

            // Main tab control
            tabControlMatches.Location = new Point(50, 300);
            tabControlMatches.Size = new Size(1385, 570);
            tabControlMatches.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            tabControlMatches.Font =
                new Font("Segoe UI", 12F, FontStyle.Bold);

            tabControlMatches.Controls.Add(tabPagePending);
            tabControlMatches.Controls.Add(tabPageConfirmed);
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
            buttonRefresh.Location = new Point(1251, 25);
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
            roundedMutualButtonGoBack.Click += roundedMutualButtonGoBack_Click;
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
            labelMutualMatch.Location = new Point(28, 29);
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
            labelSubtitle.Location = new Point(28, 91);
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
            roundedMutualPanelSearch.Location = new Point(771, 47);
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
            labelMutualMatchesIcon.Location = new Point(314, 162);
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
            // roundedPanelYourMatches
            // 
            roundedPanelYourMatches.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            roundedPanelYourMatches.BackColor = Color.White;
            roundedPanelYourMatches.Controls.Add(labelMutualMatch);
            roundedPanelYourMatches.Controls.Add(labelSubtitle);
            roundedPanelYourMatches.Controls.Add(dataGridViewMatches);
            roundedPanelYourMatches.Controls.Add(roundedMutualPanelSearch);
            roundedPanelYourMatches.Location = new Point(46, 537);
            roundedPanelYourMatches.Name = "roundedPanelYourMatches";
            roundedPanelYourMatches.Padding = new Padding(15);
            roundedPanelYourMatches.Size = new Size(1389, 578);
            roundedPanelYourMatches.TabIndex = 15;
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
            dataGridViewMatches.GridColor = Color.FromArgb(238, 238, 238);
            dataGridViewMatches.Location = new Point(20, 155);
            dataGridViewMatches.MultiSelect = false;
            dataGridViewMatches.Name = "dataGridViewMatches";
            dataGridViewMatches.ReadOnly = true;
            dataGridViewMatches.RowHeadersVisible = false;
            dataGridViewMatches.RowHeadersWidth = 102;
            dataGridViewMatches.RowTemplate.Height = 120;
            dataGridViewMatches.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewMatches.Size = new Size(1349, 403);
            dataGridViewMatches.TabIndex = 8;
            // 
            // MutualMatchesForm
            // 
            BackColor = Color.FromArgb(250, 250, 210);
            ClientSize = new Size(1482, 932);
            Controls.Add(buttonBack);
            Controls.Add(buttonViewProfile);
            Controls.Add(buttonRefresh);
            Controls.Add(tabControlMatches);
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1482, 1161);
            Controls.Add(roundedPanelYourMatches);
            Controls.Add(roundedPanelTotalMatches);
            Controls.Add(roundedPanelConversations);
            Controls.Add(roundedPanelNewMatches);
            Controls.Add(panelHeader);
            Name = "MutualMatchesForm";
            Text = "My Mutual Matches";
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
            roundedPanelYourMatches.ResumeLayout(false);
            roundedPanelYourMatches.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatches).EndInit();
            ResumeLayout(false);
        }

        // Reload the matches when the refresh button is clicked
        private void buttonRefresh_Click(object? sender, EventArgs e)
        {
            LoadPendingRequests();
            LoadMatches();
        }

        private void buttonBack_Click(object? sender, EventArgs e)
        {
            Close();
            textBoxSearch.Clear();

            LoadMatches();
        }

        // Filter mutual matches based on the search text
        private void textBoxSearch_TextChanged(object? sender, EventArgs e)
        {
            string searchText = textBoxSearch.Text.Trim();

            List<DatingProfile> filteredMatches = allMatches
                .Where(datingProfile =>
                    datingProfile.Name.Contains(
                        searchText, StringComparison.OrdinalIgnoreCase) ||
                    datingProfile.Location.Contains(
                        searchText, StringComparison.OrdinalIgnoreCase) ||
                    datingProfile.Gender.Contains(
                        searchText, StringComparison.OrdinalIgnoreCase) ||
                    datingProfile.Age.ToString().Contains(searchText))
                .ToList();

            dataGridViewMatches.DataSource = filteredMatches;
            dataGridViewMatches.ClearSelection();
        }

        // Open the selected mutual match's details
        private void dataGridViewMatches_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            // Ignore clicks on column headers
            if (e.RowIndex < 0)
                return;

            // Retrieve the selected mutual match
            if (dataGridViewMatches.Rows[e.RowIndex].DataBoundItem
                is DatingProfile selectedProfile)
            {
                using MatchDetailsForm detailsForm =
                    new MatchDetailsForm(selectedProfile, currentProfileID);

                detailsForm.ShowDialog(this);

                // Refresh mutual matches after closing the details form
                LoadMatches();
            }
        }

        private void buttonViewProfile_Click(object? sender, EventArgs e)
        {
            DatingProfile? profile = null;

            // Check which tab is currently selected.
            if (tabControlMatches.SelectedTab == tabPagePending)
            {
                profile = dataGridViewPending.CurrentRow?.DataBoundItem
                    as DatingProfile;
            }
            else if (tabControlMatches.SelectedTab == tabPageConfirmed)
            {
                profile = dataGridViewMatches.CurrentRow?.DataBoundItem
                    as DatingProfile;
            }

            if (profile == null)
            {
                MessageBox.Show("Please select a profile first.");
                return;
            }

            using (MatchDetailsForm detailsForm =
                new MatchDetailsForm(profile, currentProfileID))
            {
                detailsForm.ShowDialog(this);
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

        private void dataGridViewMatches_CellPainting(
            object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dataGridViewMatches.Columns[e.ColumnIndex].Name
                != "ProfilePicture")
                return;

            if (e.Graphics == null)
                return;

            e.PaintBackground(e.CellBounds, true);

            int pictureSize = Math.Min(
                90,
                Math.Min(e.CellBounds.Width - 20,
                        e.CellBounds.Height - 20));

            if (pictureSize <= 0)
                return;

            int x = e.CellBounds.X +
                (e.CellBounds.Width - pictureSize) / 2;

            int y = e.CellBounds.Y +
                (e.CellBounds.Height - pictureSize) / 2;

            Rectangle pictureBounds =
                new Rectangle(x, y, pictureSize, pictureSize);

            GraphicsState graphicsState = e.Graphics.Save();

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using GraphicsPath path = new GraphicsPath();
            path.AddEllipse(pictureBounds);

            if (e.Value is Image profilePicture)
            {
                e.Graphics.SetClip(path);

                float scale = Math.Max(
                    (float)pictureSize / profilePicture.Width,
                    (float)pictureSize / profilePicture.Height);

                float width = profilePicture.Width * scale;
                float height = profilePicture.Height * scale;

                e.Graphics.DrawImage(
                    profilePicture,
                    x + (pictureSize - width) / 2,
                    y + (pictureSize - height) / 2,
                    width,
                    height);
            }
            else
            {
                using SolidBrush backgroundBrush =
                    new SolidBrush(ColorTranslator.FromHtml("#F6E8ED"));

                e.Graphics.FillEllipse(backgroundBrush, pictureBounds);

                string name = Convert.ToString(
                    dataGridViewMatches.Rows[e.RowIndex]
                    .Cells["Name"].Value) ?? "";

                string initial = string.IsNullOrWhiteSpace(name)
                    ? "?"
                    : name.Trim().Substring(0, 1).ToUpper();

                TextRenderer.DrawText(
                    e.Graphics,
                    initial,
                    dataGridViewMatches.Font,
                    pictureBounds,
                    ColorTranslator.FromHtml("#8B1E3F"),
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter);
            }

            e.Graphics.Restore(graphicsState);

            e.Paint(e.CellBounds, DataGridViewPaintParts.Border);

            e.Handled = true;
        }

        private void StyleMatchesGrid()
        {
            dataGridViewMatches.BackgroundColor = Color.White;
            dataGridViewMatches.BorderStyle = BorderStyle.None;

            dataGridViewMatches.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dataGridViewMatches.GridColor =
                ColorTranslator.FromHtml("#EEEEEE");

            dataGridViewMatches.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            dataGridViewMatches.EnableHeadersVisualStyles = false;

            dataGridViewMatches.ColumnHeadersDefaultCellStyle.BackColor =
                Color.White;

            dataGridViewMatches.ColumnHeadersDefaultCellStyle.ForeColor =
                ColorTranslator.FromHtml("#8B1E3F");

            dataGridViewMatches.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Regular);

            dataGridViewMatches.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dataGridViewMatches.ColumnHeadersHeight = 65;

            // Add spacing below the column headings
            dataGridViewMatches.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(0, 0, 0, 10);

            dataGridViewMatches.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dataGridViewMatches.DefaultCellStyle.BackColor =
                Color.White;

            dataGridViewMatches.DefaultCellStyle.ForeColor =
                Color.FromArgb(40, 40, 40);

            dataGridViewMatches.DefaultCellStyle.SelectionBackColor =
                ColorTranslator.FromHtml("#F6E8ED");

            dataGridViewMatches.DefaultCellStyle.SelectionForeColor =
                ColorTranslator.FromHtml("#8B1E3F");

            dataGridViewMatches.DefaultCellStyle.Font =
                new Font("Segoe UI", 10F);

            dataGridViewMatches.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;

            dataGridViewMatches.RowTemplate.Height = 140;

            dataGridViewMatches.RowHeadersVisible = false;
            dataGridViewMatches.AllowUserToResizeRows = false;

            dataGridViewMatches.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridViewMatches.Cursor = Cursors.Hand;
        }

        private void roundedMutualButtonGoBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Make the statistics icons circular
        private void MakeIconCircular(Label iconLabel)
        {
            iconLabel.AutoSize = false;
            iconLabel.Size = new Size(65, 65);
            iconLabel.TextAlign = ContentAlignment.MiddleCenter;

            using GraphicsPath graphicsPath = new GraphicsPath();

            graphicsPath.AddEllipse(
                0, 0, iconLabel.Width, iconLabel.Height);

            iconLabel.Region = new Region(graphicsPath);
        }
    }
}
