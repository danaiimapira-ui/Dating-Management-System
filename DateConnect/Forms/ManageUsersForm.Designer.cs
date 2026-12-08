namespace DateConnect
{
    partial class ManageUsersForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panelHeader = new Panel();
            labelManageUsersTitle = new Label();
            panelSearchBar = new Panel();
            roundedPanelSearchCard = new RoundedPanel();
            roundedPanelSearchBox = new RoundedPanel();
            labelSearchIcon = new Label();
            textBoxSearch = new TextBox();
            buttonSearch = new RoundedButton();
            labelSortBy = new Label();
            roundedPanelSort = new RoundedPanel();
            labelSortArrow = new Label();
            comboBoxSort = new ComboBox();
            buttonShowAllUsers = new RoundedButton();
            panelBottomBar = new Panel();
            labelSearchResult = new Label();
            buttonViewProfile = new RoundedButton();
            buttonDeleteUser = new RoundedButton();
            buttonBanUser = new RoundedButton();
            panelUsers = new Panel();
            roundedPanelUsersCard = new RoundedPanel();
            labelRegisteredUsers = new Label();
            dataGridViewUsers = new DataGridView();
            panelHeader.SuspendLayout();
            panelSearchBar.SuspendLayout();
            roundedPanelSearchCard.SuspendLayout();
            roundedPanelSearchBox.SuspendLayout();
            roundedPanelSort.SuspendLayout();
            panelBottomBar.SuspendLayout();
            panelUsers.SuspendLayout();
            roundedPanelUsersCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUsers).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(255, 248, 245);
            panelHeader.Controls.Add(labelManageUsersTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1100, 74);
            panelHeader.TabIndex = 0;
            // 
            // labelManageUsersTitle
            // 
            labelManageUsersTitle.AutoSize = true;
            labelManageUsersTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelManageUsersTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelManageUsersTitle.Location = new Point(24, 18);
            labelManageUsersTitle.Name = "labelManageUsersTitle";
            labelManageUsersTitle.TabIndex = 0;
            labelManageUsersTitle.Text = "User management";
            // 
            // panelSearchBar
            // 
            panelSearchBar.BackColor = Color.FromArgb(255, 248, 245);
            panelSearchBar.Controls.Add(roundedPanelSearchCard);
            panelSearchBar.Dock = DockStyle.Top;
            panelSearchBar.Location = new Point(0, 74);
            panelSearchBar.Name = "panelSearchBar";
            panelSearchBar.Padding = new Padding(20, 0, 20, 8);
            panelSearchBar.Size = new Size(1100, 84);
            panelSearchBar.TabIndex = 1;
            // 
            // roundedPanelSearchCard
            // 
            roundedPanelSearchCard.BackColor = Color.White;
            roundedPanelSearchCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelSearchCard.Controls.Add(buttonShowAllUsers);
            roundedPanelSearchCard.Controls.Add(roundedPanelSort);
            roundedPanelSearchCard.Controls.Add(labelSortBy);
            roundedPanelSearchCard.Controls.Add(buttonSearch);
            roundedPanelSearchCard.Controls.Add(roundedPanelSearchBox);
            roundedPanelSearchCard.CornerRadius = 14;
            roundedPanelSearchCard.Dock = DockStyle.Fill;
            roundedPanelSearchCard.Location = new Point(20, 0);
            roundedPanelSearchCard.Name = "roundedPanelSearchCard";
            roundedPanelSearchCard.Size = new Size(1060, 76);
            roundedPanelSearchCard.TabIndex = 0;
            // 
            // roundedPanelSearchBox
            // 
            roundedPanelSearchBox.BackColor = Color.White;
            roundedPanelSearchBox.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelSearchBox.Controls.Add(textBoxSearch);
            roundedPanelSearchBox.Controls.Add(labelSearchIcon);
            roundedPanelSearchBox.CornerRadius = 10;
            roundedPanelSearchBox.Location = new Point(16, 17);
            roundedPanelSearchBox.Name = "roundedPanelSearchBox";
            roundedPanelSearchBox.Size = new Size(330, 42);
            roundedPanelSearchBox.TabIndex = 0;
            // 
            // labelSearchIcon
            // 
            labelSearchIcon.BackColor = Color.White;
            labelSearchIcon.Font = new Font("Segoe MDL2 Assets", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSearchIcon.ForeColor = Color.FromArgb(130, 100, 112);
            labelSearchIcon.Location = new Point(10, 10);
            labelSearchIcon.Name = "labelSearchIcon";
            labelSearchIcon.Size = new Size(24, 22);
            labelSearchIcon.TabIndex = 0;
            labelSearchIcon.Text = "\uE721";
            labelSearchIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBoxSearch
            // 
            textBoxSearch.BackColor = Color.White;
            textBoxSearch.BorderStyle = BorderStyle.None;
            textBoxSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxSearch.Location = new Point(40, 10);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.PlaceholderText = "Search by ID, name or username";
            textBoxSearch.Size = new Size(280, 23);
            textBoxSearch.TabIndex = 1;
            // 
            // buttonSearch
            // 
            buttonSearch.BackColor = Color.FromArgb(139, 30, 63);
            buttonSearch.CornerRadius = 10;
            buttonSearch.FlatStyle = FlatStyle.Flat;
            buttonSearch.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSearch.ForeColor = Color.White;
            buttonSearch.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonSearch.Location = new Point(358, 17);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(110, 42);
            buttonSearch.TabIndex = 1;
            buttonSearch.Text = "Search";
            buttonSearch.UseVisualStyleBackColor = false;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // labelSortBy
            // 
            labelSortBy.AutoSize = true;
            labelSortBy.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSortBy.ForeColor = Color.FromArgb(40, 30, 35);
            labelSortBy.Location = new Point(492, 27);
            labelSortBy.Name = "labelSortBy";
            labelSortBy.TabIndex = 2;
            labelSortBy.Text = "Sort by";
            // 
            // roundedPanelSort
            // 
            roundedPanelSort.BackColor = Color.White;
            roundedPanelSort.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelSort.Controls.Add(labelSortArrow);
            roundedPanelSort.Controls.Add(comboBoxSort);
            roundedPanelSort.CornerRadius = 10;
            roundedPanelSort.Cursor = Cursors.Hand;
            roundedPanelSort.Location = new Point(560, 16);
            roundedPanelSort.Name = "roundedPanelSort";
            roundedPanelSort.Size = new Size(210, 44);
            roundedPanelSort.TabIndex = 3;
            roundedPanelSort.Click += labelSortArrow_Click;
            // 
            // labelSortArrow
            // 
            labelSortArrow.BackColor = Color.White;
            labelSortArrow.Cursor = Cursors.Hand;
            labelSortArrow.Font = new Font("Segoe MDL2 Assets", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSortArrow.ForeColor = Color.FromArgb(139, 30, 63);
            labelSortArrow.Location = new Point(172, 6);
            labelSortArrow.Name = "labelSortArrow";
            labelSortArrow.Size = new Size(32, 32);
            labelSortArrow.TabIndex = 1;
            labelSortArrow.Text = "\uE70D";
            labelSortArrow.TextAlign = ContentAlignment.MiddleCenter;
            labelSortArrow.Click += labelSortArrow_Click;
            // 
            // comboBoxSort
            // 
            comboBoxSort.BackColor = Color.White;
            comboBoxSort.Cursor = Cursors.Hand;
            comboBoxSort.DrawMode = DrawMode.OwnerDrawFixed;
            comboBoxSort.DropDownHeight = 250;
            comboBoxSort.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSort.DropDownWidth = 210;
            comboBoxSort.FlatStyle = FlatStyle.Flat;
            comboBoxSort.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxSort.FormattingEnabled = true;
            comboBoxSort.IntegralHeight = false;
            comboBoxSort.ItemHeight = 40;
            comboBoxSort.Items.AddRange(new object[] { "Name (A-Z)", "ID", "Gender", "Age", "Location", "Status" });
            comboBoxSort.Location = new Point(8, 3);
            comboBoxSort.Name = "comboBoxSort";
            comboBoxSort.Size = new Size(196, 38);
            comboBoxSort.TabIndex = 0;
            comboBoxSort.DrawItem += comboBoxSort_DrawItem;
            comboBoxSort.DropDown += comboBoxSort_DropDown;
            comboBoxSort.DropDownClosed += comboBoxSort_DropDownClosed;
            comboBoxSort.SelectedIndexChanged += comboBoxSort_SelectedIndexChanged;
            // 
            // buttonShowAllUsers
            // 
            buttonShowAllUsers.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonShowAllUsers.BackColor = Color.White;
            buttonShowAllUsers.BorderColor = Color.FromArgb(223, 197, 204);
            buttonShowAllUsers.CornerRadius = 10;
            buttonShowAllUsers.FlatStyle = FlatStyle.Flat;
            buttonShowAllUsers.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonShowAllUsers.ForeColor = Color.FromArgb(40, 30, 35);
            buttonShowAllUsers.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonShowAllUsers.Location = new Point(884, 17);
            buttonShowAllUsers.Name = "buttonShowAllUsers";
            buttonShowAllUsers.Size = new Size(160, 42);
            buttonShowAllUsers.TabIndex = 4;
            buttonShowAllUsers.Text = "Show all users";
            buttonShowAllUsers.UseVisualStyleBackColor = false;
            buttonShowAllUsers.Click += buttonShowAllUsers_Click;
            // 
            // panelBottomBar
            // 
            panelBottomBar.BackColor = Color.FromArgb(255, 248, 245);
            panelBottomBar.Controls.Add(buttonBanUser);
            panelBottomBar.Controls.Add(buttonViewProfile);
            panelBottomBar.Controls.Add(buttonDeleteUser);
            panelBottomBar.Controls.Add(labelSearchResult);
            panelBottomBar.Dock = DockStyle.Bottom;
            panelBottomBar.Location = new Point(0, 746);
            panelBottomBar.Name = "panelBottomBar";
            panelBottomBar.Size = new Size(1100, 74);
            panelBottomBar.TabIndex = 2;
            // 
            // labelSearchResult
            // 
            labelSearchResult.AutoSize = true;
            labelSearchResult.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSearchResult.ForeColor = Color.FromArgb(130, 100, 112);
            labelSearchResult.Location = new Point(24, 26);
            labelSearchResult.Name = "labelSearchResult";
            labelSearchResult.TabIndex = 0;
            // 
            // buttonViewProfile
            // 
            buttonViewProfile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonViewProfile.BackColor = Color.FromArgb(139, 30, 63);
            buttonViewProfile.CornerRadius = 10;
            buttonViewProfile.FlatStyle = FlatStyle.Flat;
            buttonViewProfile.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonViewProfile.ForeColor = Color.White;
            buttonViewProfile.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonViewProfile.Location = new Point(706, 14);
            buttonViewProfile.Name = "buttonViewProfile";
            buttonViewProfile.Size = new Size(150, 44);
            buttonViewProfile.TabIndex = 1;
            buttonViewProfile.Text = "View profile";
            buttonViewProfile.UseVisualStyleBackColor = false;
            buttonViewProfile.Click += buttonViewProfile_Click;
            // 
            // buttonDeleteUser
            // 
            buttonDeleteUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonDeleteUser.BackColor = Color.White;
            buttonDeleteUser.BorderColor = Color.FromArgb(178, 34, 34);
            buttonDeleteUser.CornerRadius = 10;
            buttonDeleteUser.FlatStyle = FlatStyle.Flat;
            buttonDeleteUser.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDeleteUser.ForeColor = Color.FromArgb(178, 34, 34);
            buttonDeleteUser.HoverBackColor = Color.FromArgb(252, 235, 235);
            buttonDeleteUser.Location = new Point(870, 14);
            buttonDeleteUser.Name = "buttonDeleteUser";
            buttonDeleteUser.Size = new Size(206, 44);
            buttonDeleteUser.TabIndex = 2;
            buttonDeleteUser.Text = "Delete selected user";
            buttonDeleteUser.UseVisualStyleBackColor = false;
            buttonDeleteUser.Click += buttonDeleteUser_Click;
            // 
            // buttonBanUser
            // 
            buttonBanUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonBanUser.BackColor = Color.White;
            buttonBanUser.BorderColor = Color.FromArgb(139, 30, 63);
            buttonBanUser.CornerRadius = 10;
            buttonBanUser.FlatStyle = FlatStyle.Flat;
            buttonBanUser.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonBanUser.ForeColor = Color.FromArgb(139, 30, 63);
            buttonBanUser.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonBanUser.Location = new Point(556, 14);
            buttonBanUser.Name = "buttonBanUser";
            buttonBanUser.Size = new Size(136, 44);
            buttonBanUser.TabIndex = 3;
            buttonBanUser.Text = "Ban user";
            buttonBanUser.UseVisualStyleBackColor = false;
            buttonBanUser.Click += buttonBanUser_Click;
            // 
            // panelUsers
            // 
            panelUsers.BackColor = Color.FromArgb(255, 248, 245);
            panelUsers.Controls.Add(roundedPanelUsersCard);
            panelUsers.Dock = DockStyle.Fill;
            panelUsers.Location = new Point(0, 158);
            panelUsers.Name = "panelUsers";
            panelUsers.Padding = new Padding(20, 6, 20, 0);
            panelUsers.Size = new Size(1100, 588);
            panelUsers.TabIndex = 3;
            // 
            // roundedPanelUsersCard
            // 
            roundedPanelUsersCard.BackColor = Color.White;
            roundedPanelUsersCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelUsersCard.Controls.Add(dataGridViewUsers);
            roundedPanelUsersCard.Controls.Add(labelRegisteredUsers);
            roundedPanelUsersCard.CornerRadius = 14;
            roundedPanelUsersCard.Dock = DockStyle.Fill;
            roundedPanelUsersCard.Location = new Point(20, 6);
            roundedPanelUsersCard.Name = "roundedPanelUsersCard";
            roundedPanelUsersCard.Padding = new Padding(16, 10, 16, 16);
            roundedPanelUsersCard.Size = new Size(1060, 582);
            roundedPanelUsersCard.TabIndex = 0;
            // 
            // labelRegisteredUsers
            // 
            labelRegisteredUsers.Dock = DockStyle.Top;
            labelRegisteredUsers.Font = new Font("Segoe UI", 13.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelRegisteredUsers.ForeColor = Color.FromArgb(40, 30, 35);
            labelRegisteredUsers.Location = new Point(16, 10);
            labelRegisteredUsers.Name = "labelRegisteredUsers";
            labelRegisteredUsers.Size = new Size(1028, 46);
            labelRegisteredUsers.TabIndex = 0;
            labelRegisteredUsers.Text = "Registered users";
            labelRegisteredUsers.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dataGridViewUsers
            // 
            dataGridViewUsers.AllowUserToAddRows = false;
            dataGridViewUsers.AllowUserToDeleteRows = false;
            dataGridViewUsers.AllowUserToResizeColumns = false;
            dataGridViewUsers.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(253, 249, 250);
            dataGridViewUsers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewUsers.BackgroundColor = Color.White;
            dataGridViewUsers.BorderStyle = BorderStyle.None;
            dataGridViewUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewUsers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(246, 238, 241);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(40, 30, 35);
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(246, 238, 241);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(40, 30, 35);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridViewUsers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewUsers.ColumnHeadersHeight = 42;
            dataGridViewUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.6F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(60, 45, 52);
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(250, 228, 234);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(139, 30, 63);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridViewUsers.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewUsers.Dock = DockStyle.Fill;
            dataGridViewUsers.EnableHeadersVisualStyles = false;
            dataGridViewUsers.GridColor = Color.FromArgb(240, 225, 230);
            dataGridViewUsers.Location = new Point(16, 56);
            dataGridViewUsers.MultiSelect = false;
            dataGridViewUsers.Name = "dataGridViewUsers";
            dataGridViewUsers.ReadOnly = true;
            dataGridViewUsers.RowHeadersVisible = false;
            dataGridViewUsers.RowHeadersWidth = 51;
            dataGridViewUsers.RowTemplate.Height = 48;
            dataGridViewUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewUsers.Size = new Size(1028, 510);
            dataGridViewUsers.TabIndex = 1;
            dataGridViewUsers.CellDoubleClick += dataGridViewUsers_CellDoubleClick;
            dataGridViewUsers.CellFormatting += dataGridViewUsers_CellFormatting;
            // 
            // ManageUsersForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1100, 820);
            Controls.Add(panelUsers);
            Controls.Add(panelBottomBar);
            Controls.Add(panelSearchBar);
            Controls.Add(panelHeader);
            Name = "ManageUsersForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "User Management - DateConnect";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelSearchBar.ResumeLayout(false);
            roundedPanelSearchCard.ResumeLayout(false);
            roundedPanelSearchCard.PerformLayout();
            roundedPanelSearchBox.ResumeLayout(false);
            roundedPanelSearchBox.PerformLayout();
            roundedPanelSort.ResumeLayout(false);
            panelBottomBar.ResumeLayout(false);
            panelBottomBar.PerformLayout();
            panelUsers.ResumeLayout(false);
            roundedPanelUsersCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewUsers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelManageUsersTitle;
        private Panel panelSearchBar;
        private RoundedPanel roundedPanelSearchCard;
        private RoundedPanel roundedPanelSearchBox;
        private Label labelSearchIcon;
        private TextBox textBoxSearch;
        private RoundedButton buttonSearch;
        private Label labelSortBy;
        private RoundedPanel roundedPanelSort;
        private Label labelSortArrow;
        private ComboBox comboBoxSort;
        private RoundedButton buttonShowAllUsers;
        private Panel panelBottomBar;
        private Label labelSearchResult;
        private RoundedButton buttonViewProfile;
        private RoundedButton buttonDeleteUser;
        private RoundedButton buttonBanUser;
        private Panel panelUsers;
        private RoundedPanel roundedPanelUsersCard;
        private Label labelRegisteredUsers;
        private DataGridView dataGridViewUsers;
    }
}