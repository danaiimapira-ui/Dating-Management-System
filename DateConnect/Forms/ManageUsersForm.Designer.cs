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
            panelHeader = new Panel();
            pictureBoxManageUsers2 = new PictureBox();
            pictureBoxManageUsers1 = new PictureBox();
            labelManageUsersTitle = new Label();
            buttonGoBack = new Button();
            panelSearchBar = new Panel();
            buttonShowAllUsers = new Button();
            comboBoxSort = new ComboBox();
            labelSortBy = new Label();
            buttonSearch = new Button();
            textBoxSearch = new TextBox();
            panelBottomBar = new Panel();
            buttonDeleteUser = new Button();
            labelSearchResult = new Label();
            panelUsers = new Panel();
            dataGridViewUsers = new DataGridView();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxManageUsers2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxManageUsers1).BeginInit();
            panelSearchBar.SuspendLayout();
            panelBottomBar.SuspendLayout();
            panelUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUsers).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Transparent;
            panelHeader.BackgroundImage = Properties.Resources.waves2;
            panelHeader.BackgroundImageLayout = ImageLayout.Stretch;
            panelHeader.Controls.Add(pictureBoxManageUsers2);
            panelHeader.Controls.Add(pictureBoxManageUsers1);
            panelHeader.Controls.Add(labelManageUsersTitle);
            panelHeader.Controls.Add(buttonGoBack);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1182, 160);
            panelHeader.TabIndex = 0;
            // 
            // pictureBoxManageUsers2
            // 
            pictureBoxManageUsers2.Anchor = AnchorStyles.Top;
            pictureBoxManageUsers2.BackgroundImage = Properties.Resources.ManageUserHeart;
            pictureBoxManageUsers2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBoxManageUsers2.Location = new Point(757, 47);
            pictureBoxManageUsers2.Name = "pictureBoxManageUsers2";
            pictureBoxManageUsers2.Size = new Size(200, 60);
            pictureBoxManageUsers2.TabIndex = 3;
            pictureBoxManageUsers2.TabStop = false;
            // 
            // pictureBoxManageUsers1
            // 
            pictureBoxManageUsers1.Anchor = AnchorStyles.Top;
            pictureBoxManageUsers1.BackgroundImage = Properties.Resources.ManageUserHeart;
            pictureBoxManageUsers1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBoxManageUsers1.Location = new Point(218, 47);
            pictureBoxManageUsers1.Name = "pictureBoxManageUsers1";
            pictureBoxManageUsers1.Size = new Size(200, 60);
            pictureBoxManageUsers1.TabIndex = 2;
            pictureBoxManageUsers1.TabStop = false;
            // 
            // labelManageUsersTitle
            // 
            labelManageUsersTitle.Anchor = AnchorStyles.Top;
            labelManageUsersTitle.AutoSize = true;
            labelManageUsersTitle.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelManageUsersTitle.ForeColor = Color.Firebrick;
            labelManageUsersTitle.Location = new Point(424, 47);
            labelManageUsersTitle.Name = "labelManageUsersTitle";
            labelManageUsersTitle.Size = new Size(317, 60);
            labelManageUsersTitle.TabIndex = 1;
            labelManageUsersTitle.Text = "Manage Users";
            // 
            // buttonGoBack
            // 
            buttonGoBack.BackColor = Color.Moccasin;
            buttonGoBack.FlatStyle = FlatStyle.Flat;
            buttonGoBack.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBack.ForeColor = Color.Black;
            buttonGoBack.Location = new Point(12, 12);
            buttonGoBack.Name = "buttonGoBack";
            buttonGoBack.Size = new Size(116, 34);
            buttonGoBack.TabIndex = 0;
            buttonGoBack.Text = "Go Back";
            buttonGoBack.UseVisualStyleBackColor = false;
            buttonGoBack.Click += buttonGoBack_Click;
            // 
            // panelSearchBar
            // 
            panelSearchBar.BackColor = Color.Transparent;
            panelSearchBar.Controls.Add(buttonShowAllUsers);
            panelSearchBar.Controls.Add(comboBoxSort);
            panelSearchBar.Controls.Add(labelSortBy);
            panelSearchBar.Controls.Add(buttonSearch);
            panelSearchBar.Controls.Add(textBoxSearch);
            panelSearchBar.Dock = DockStyle.Top;
            panelSearchBar.Location = new Point(0, 160);
            panelSearchBar.Name = "panelSearchBar";
            panelSearchBar.Size = new Size(1182, 55);
            panelSearchBar.TabIndex = 1;
            // 
            // buttonShowAllUsers
            // 
            buttonShowAllUsers.BackColor = Color.FromArgb(255, 133, 166);
            buttonShowAllUsers.FlatStyle = FlatStyle.Flat;
            buttonShowAllUsers.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonShowAllUsers.Location = new Point(729, 14);
            buttonShowAllUsers.Name = "buttonShowAllUsers";
            buttonShowAllUsers.Size = new Size(151, 29);
            buttonShowAllUsers.TabIndex = 4;
            buttonShowAllUsers.Text = "Show all users";
            buttonShowAllUsers.UseVisualStyleBackColor = false;
            buttonShowAllUsers.Click += buttonShowAllUsers_Click;
            // 
            // comboBoxSort
            // 
            comboBoxSort.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSort.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            comboBoxSort.FormattingEnabled = true;
            comboBoxSort.Items.AddRange(new object[] { "Name (A-Z)", "ID", "Gender", "Age", "Location" });
            comboBoxSort.Location = new Point(538, 14);
            comboBoxSort.Name = "comboBoxSort";
            comboBoxSort.Size = new Size(153, 31);
            comboBoxSort.TabIndex = 3;
            comboBoxSort.SelectedIndexChanged += comboBoxSort_SelectedIndexChanged;
            // 
            // labelSortBy
            // 
            labelSortBy.AutoSize = true;
            labelSortBy.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSortBy.Location = new Point(440, 15);
            labelSortBy.Name = "labelSortBy";
            labelSortBy.Size = new Size(92, 28);
            labelSortBy.TabIndex = 2;
            labelSortBy.Text = "Sort by: ";
            // 
            // buttonSearch
            // 
            buttonSearch.BackColor = Color.MediumAquamarine;
            buttonSearch.FlatStyle = FlatStyle.Flat;
            buttonSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSearch.ForeColor = Color.Black;
            buttonSearch.Location = new Point(314, 15);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(94, 30);
            buttonSearch.TabIndex = 1;
            buttonSearch.Text = "Search";
            buttonSearch.UseVisualStyleBackColor = false;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxSearch.Location = new Point(12, 15);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.PlaceholderText = "Search by ID or name";
            textBoxSearch.Size = new Size(270, 30);
            textBoxSearch.TabIndex = 0;
            // 
            // panelBottomBar
            // 
            panelBottomBar.BackColor = Color.Transparent;
            panelBottomBar.Controls.Add(buttonDeleteUser);
            panelBottomBar.Controls.Add(labelSearchResult);
            panelBottomBar.Dock = DockStyle.Bottom;
            panelBottomBar.Location = new Point(0, 833);
            panelBottomBar.Name = "panelBottomBar";
            panelBottomBar.Size = new Size(1182, 70);
            panelBottomBar.TabIndex = 2;
            // 
            // buttonDeleteUser
            // 
            buttonDeleteUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonDeleteUser.BackColor = Color.Firebrick;
            buttonDeleteUser.FlatStyle = FlatStyle.Flat;
            buttonDeleteUser.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDeleteUser.ForeColor = Color.White;
            buttonDeleteUser.Location = new Point(970, 18);
            buttonDeleteUser.Name = "buttonDeleteUser";
            buttonDeleteUser.Size = new Size(200, 40);
            buttonDeleteUser.TabIndex = 1;
            buttonDeleteUser.Text = "Delete selected user";
            buttonDeleteUser.UseVisualStyleBackColor = false;
            buttonDeleteUser.Click += buttonDeleteUser_Click;
            // 
            // labelSearchResult
            // 
            labelSearchResult.AutoSize = true;
            labelSearchResult.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSearchResult.ForeColor = Color.Black;
            labelSearchResult.Location = new Point(12, 12);
            labelSearchResult.Name = "labelSearchResult";
            labelSearchResult.Size = new Size(0, 23);
            labelSearchResult.TabIndex = 0;
            // 
            // panelUsers
            // 
            panelUsers.BackColor = Color.Transparent;
            panelUsers.Controls.Add(dataGridViewUsers);
            panelUsers.Dock = DockStyle.Fill;
            panelUsers.Location = new Point(0, 215);
            panelUsers.Name = "panelUsers";
            panelUsers.Padding = new Padding(12, 10, 20, 10);
            panelUsers.Size = new Size(1182, 618);
            panelUsers.TabIndex = 4;
            // 
            // dataGridViewUsers
            // 
            dataGridViewUsers.AllowUserToAddRows = false;
            dataGridViewUsers.AllowUserToDeleteRows = false;
            dataGridViewUsers.AllowUserToResizeColumns = false;
            dataGridViewUsers.AllowUserToResizeRows = false;
            dataGridViewUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewUsers.BackgroundColor = Color.White;
            dataGridViewUsers.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(255, 133, 166);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(196, 47, 102);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewUsers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewUsers.ColumnHeadersHeight = 36;
            dataGridViewUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(255, 190, 152);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(113, 43, 19);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridViewUsers.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewUsers.Dock = DockStyle.Fill;
            dataGridViewUsers.EnableHeadersVisualStyles = false;
            dataGridViewUsers.Location = new Point(12, 10);
            dataGridViewUsers.MultiSelect = false;
            dataGridViewUsers.Name = "dataGridViewUsers";
            dataGridViewUsers.ReadOnly = true;
            dataGridViewUsers.RowHeadersVisible = false;
            dataGridViewUsers.RowHeadersWidth = 51;
            dataGridViewUsers.RowTemplate.Height = 30;
            dataGridViewUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewUsers.Size = new Size(1150, 598);
            dataGridViewUsers.TabIndex = 4;
            dataGridViewUsers.CellDoubleClick += dataGridViewUsers_CellDoubleClick;
            // 
            // ManageUsersForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            ClientSize = new Size(1182, 903);
            Controls.Add(panelUsers);
            Controls.Add(panelBottomBar);
            Controls.Add(panelSearchBar);
            Controls.Add(panelHeader);
            Name = "ManageUsersForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manage Users - DateConnect";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxManageUsers2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxManageUsers1).EndInit();
            panelSearchBar.ResumeLayout(false);
            panelSearchBar.PerformLayout();
            panelBottomBar.ResumeLayout(false);
            panelBottomBar.PerformLayout();
            panelUsers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewUsers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelManageUsersTitle;
        private Button buttonGoBack;
        private PictureBox pictureBoxManageUsers2;
        private PictureBox pictureBoxManageUsers1;
        private Panel panelSearchBar;
        private TextBox textBoxSearch;
        private Button buttonSearch;
        private Label labelSortBy;
        private ComboBox comboBoxSort;
        private Button buttonShowAllUsers;
        private Panel panelBottomBar;
        private Label labelSearchResult;
        private Button buttonDeleteUser;
        private Panel panelUsers;
        private DataGridView dataGridViewUsers;
    }
}