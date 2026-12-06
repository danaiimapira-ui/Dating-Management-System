using DateConnect.Data;
using DateConnect.Models;
using System;
using System.Drawing;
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
        private Button buttonRefresh = null!;
        private Button buttonViewProfile = null!;
        private Button buttonBack = null!;
        private readonly MutualMatchManager mutualMatchManager = new MutualMatchManager();
        private readonly MatchRequestManager requestManager = new MatchRequestManager();

        public MutualMatchesForm(int profileID)
        {
            InitializeComponent();
            currentProfileID = profileID;

            // Load the current user's matches and pending requests when the form opens
            LoadMatches();
            LoadPendingRequests();
        }

        // Display the mutual matches in the DataGridView
        private void LoadMatches()
        {
            dataGridViewMatches.DataSource = null;
            dataGridViewMatches.Columns.Clear();
            dataGridViewMatches.AutoGenerateColumns = true;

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
            {
                imageColumn.HeaderText = "Profile Picture";
                imageColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                imageColumn.Width = 220;
                imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
                imageColumn.DefaultCellStyle.NullValue = null;
            }

            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (column.Visible && column.Name != "ProfilePicture")
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
            }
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
            labelHeading = new Label();
            buttonBack = new Button();
            buttonRefresh = new Button();
            buttonViewProfile = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatches).BeginInit();
            panelHeader.SuspendLayout();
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
            panelHeader.BackgroundImage = Properties.Resources.waves2;
            panelHeader.BackgroundImageLayout = ImageLayout.Stretch;
            panelHeader.Controls.Add(labelHeading);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1482, 190);
            panelHeader.TabIndex = 4;
            // 
            // labelHeading
            // 
            labelHeading.BackColor = Color.Transparent;
            labelHeading.Dock = DockStyle.Fill;
            labelHeading.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            labelHeading.ForeColor = Color.Firebrick;
            labelHeading.Location = new Point(0, 0);
            labelHeading.Name = "labelHeading";
            labelHeading.Padding = new Padding(0, 8, 0, 0);
            labelHeading.Size = new Size(1482, 190);
            labelHeading.TabIndex = 0;
            labelHeading.Text = "My Mutual Matches";
            labelHeading.TextAlign = ContentAlignment.TopCenter;
            // 
            // buttonBack
            // 
            buttonBack.BackColor = Color.Thistle;
            buttonBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonBack.Location = new Point(50, 196);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(229, 78);
            buttonBack.TabIndex = 3;
            buttonBack.Text = "← Go Back";
            buttonBack.UseVisualStyleBackColor = false;
            buttonBack.Click += buttonBack_Click;
            // 
            // buttonRefresh
            // 
            buttonRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonRefresh.BackColor = Color.Pink;
            buttonRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRefresh.Location = new Point(854, 196);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(254, 78);
            buttonRefresh.TabIndex = 1;
            buttonRefresh.Text = "Refresh";
            buttonRefresh.UseVisualStyleBackColor = false;
            buttonRefresh.Click += buttonRefresh_Click;
            // 
            // buttonViewProfile
            // 
            buttonViewProfile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonViewProfile.BackColor = Color.Pink;
            buttonViewProfile.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonViewProfile.Location = new Point(1158, 196);
            buttonViewProfile.Name = "buttonViewProfile";
            buttonViewProfile.Size = new Size(277, 78);
            buttonViewProfile.TabIndex = 2;
            buttonViewProfile.Text = "View Profile";
            buttonViewProfile.UseVisualStyleBackColor = false;
            buttonViewProfile.Click += buttonViewProfile_Click;
            // 
            // MutualMatchesForm
            // 
            BackColor = Color.FromArgb(250, 250, 210);
            ClientSize = new Size(1482, 932);
            Controls.Add(buttonBack);
            Controls.Add(buttonViewProfile);
            Controls.Add(buttonRefresh);
            Controls.Add(tabControlMatches);
            Controls.Add(panelHeader);
            Name = "MutualMatchesForm";
            Text = "My Mutual Matches";
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatches).EndInit();
            panelHeader.ResumeLayout(false);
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

    }
}
