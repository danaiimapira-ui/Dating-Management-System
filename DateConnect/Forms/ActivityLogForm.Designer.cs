namespace DateConnect
{
    partial class ActivityLogForm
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
            labelActivityLogSubtitle = new Label();
            labelActivityLogTitle = new Label();
            panelSearchBar = new Panel();
            roundedPanelSearchCard = new RoundedPanel();
            buttonFilterDeleted = new RoundedButton();
            buttonFilterReactivated = new RoundedButton();
            buttonFilterDeactivated = new RoundedButton();
            buttonFilterRegistered = new RoundedButton();
            buttonFilterAll = new RoundedButton();
            roundedPanelSearchBox = new RoundedPanel();
            textBoxSearch = new TextBox();
            labelSearchIcon = new Label();
            panelLog = new Panel();
            roundedPanelLogCard = new RoundedPanel();
            dataGridViewLog = new DataGridView();
            labelLogTitle = new Label();
            panelHeader.SuspendLayout();
            panelSearchBar.SuspendLayout();
            roundedPanelSearchCard.SuspendLayout();
            roundedPanelSearchBox.SuspendLayout();
            panelLog.SuspendLayout();
            roundedPanelLogCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLog).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(255, 248, 245);
            panelHeader.Controls.Add(labelActivityLogSubtitle);
            panelHeader.Controls.Add(labelActivityLogTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1100, 104);
            panelHeader.TabIndex = 0;
            // 
            // labelActivityLogSubtitle
            // 
            labelActivityLogSubtitle.AutoSize = true;
            labelActivityLogSubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelActivityLogSubtitle.ForeColor = Color.FromArgb(100, 80, 88);
            labelActivityLogSubtitle.Location = new Point(28, 70);
            labelActivityLogSubtitle.Name = "labelActivityLogSubtitle";
            labelActivityLogSubtitle.Size = new Size(292, 23);
            labelActivityLogSubtitle.TabIndex = 1;
            labelActivityLogSubtitle.Text = "Account activity across DateConnect.";
            // 
            // labelActivityLogTitle
            // 
            labelActivityLogTitle.AutoSize = true;
            labelActivityLogTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelActivityLogTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelActivityLogTitle.Location = new Point(24, 18);
            labelActivityLogTitle.Name = "labelActivityLogTitle";
            labelActivityLogTitle.Size = new Size(223, 50);
            labelActivityLogTitle.TabIndex = 0;
            labelActivityLogTitle.Text = "Activity log";
            // 
            // panelSearchBar
            // 
            panelSearchBar.BackColor = Color.FromArgb(255, 248, 245);
            panelSearchBar.Controls.Add(roundedPanelSearchCard);
            panelSearchBar.Dock = DockStyle.Top;
            panelSearchBar.Location = new Point(0, 104);
            panelSearchBar.Name = "panelSearchBar";
            panelSearchBar.Padding = new Padding(20, 0, 20, 8);
            panelSearchBar.Size = new Size(1100, 84);
            panelSearchBar.TabIndex = 1;
            // 
            // roundedPanelSearchCard
            // 
            roundedPanelSearchCard.BackColor = Color.White;
            roundedPanelSearchCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelSearchCard.Controls.Add(buttonFilterDeleted);
            roundedPanelSearchCard.Controls.Add(buttonFilterReactivated);
            roundedPanelSearchCard.Controls.Add(buttonFilterDeactivated);
            roundedPanelSearchCard.Controls.Add(buttonFilterRegistered);
            roundedPanelSearchCard.Controls.Add(buttonFilterAll);
            roundedPanelSearchCard.Controls.Add(roundedPanelSearchBox);
            roundedPanelSearchCard.CornerRadius = 14;
            roundedPanelSearchCard.Dock = DockStyle.Fill;
            roundedPanelSearchCard.Location = new Point(20, 0);
            roundedPanelSearchCard.Name = "roundedPanelSearchCard";
            roundedPanelSearchCard.Size = new Size(1060, 76);
            roundedPanelSearchCard.TabIndex = 0;
            // 
            // buttonFilterDeleted
            // 
            buttonFilterDeleted.BackColor = Color.White;
            buttonFilterDeleted.BorderColor = Color.FromArgb(223, 197, 204);
            buttonFilterDeleted.CornerRadius = 21;
            buttonFilterDeleted.DrawSlidersIcon = false;
            buttonFilterDeleted.FlatStyle = FlatStyle.Flat;
            buttonFilterDeleted.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonFilterDeleted.ForeColor = Color.FromArgb(139, 30, 63);
            buttonFilterDeleted.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonFilterDeleted.Location = new Point(878, 17);
            buttonFilterDeleted.Name = "buttonFilterDeleted";
            buttonFilterDeleted.Size = new Size(108, 42);
            buttonFilterDeleted.TabIndex = 5;
            buttonFilterDeleted.Text = "Deleted";
            buttonFilterDeleted.UseVisualStyleBackColor = false;
            buttonFilterDeleted.Click += filterButton_Click;
            // 
            // buttonFilterReactivated
            // 
            buttonFilterReactivated.BackColor = Color.White;
            buttonFilterReactivated.BorderColor = Color.FromArgb(223, 197, 204);
            buttonFilterReactivated.CornerRadius = 21;
            buttonFilterReactivated.DrawSlidersIcon = false;
            buttonFilterReactivated.FlatStyle = FlatStyle.Flat;
            buttonFilterReactivated.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonFilterReactivated.ForeColor = Color.FromArgb(139, 30, 63);
            buttonFilterReactivated.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonFilterReactivated.Location = new Point(730, 17);
            buttonFilterReactivated.Name = "buttonFilterReactivated";
            buttonFilterReactivated.Size = new Size(138, 42);
            buttonFilterReactivated.TabIndex = 4;
            buttonFilterReactivated.Text = "Reactivated";
            buttonFilterReactivated.UseVisualStyleBackColor = false;
            buttonFilterReactivated.Click += filterButton_Click;
            // 
            // buttonFilterDeactivated
            // 
            buttonFilterDeactivated.BackColor = Color.White;
            buttonFilterDeactivated.BorderColor = Color.FromArgb(223, 197, 204);
            buttonFilterDeactivated.CornerRadius = 21;
            buttonFilterDeactivated.DrawSlidersIcon = false;
            buttonFilterDeactivated.FlatStyle = FlatStyle.Flat;
            buttonFilterDeactivated.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonFilterDeactivated.ForeColor = Color.FromArgb(139, 30, 63);
            buttonFilterDeactivated.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonFilterDeactivated.Location = new Point(582, 17);
            buttonFilterDeactivated.Name = "buttonFilterDeactivated";
            buttonFilterDeactivated.Size = new Size(138, 42);
            buttonFilterDeactivated.TabIndex = 3;
            buttonFilterDeactivated.Text = "Deactivated";
            buttonFilterDeactivated.UseVisualStyleBackColor = false;
            buttonFilterDeactivated.Click += filterButton_Click;
            // 
            // buttonFilterRegistered
            // 
            buttonFilterRegistered.BackColor = Color.White;
            buttonFilterRegistered.BorderColor = Color.FromArgb(223, 197, 204);
            buttonFilterRegistered.CornerRadius = 21;
            buttonFilterRegistered.DrawSlidersIcon = false;
            buttonFilterRegistered.FlatStyle = FlatStyle.Flat;
            buttonFilterRegistered.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonFilterRegistered.ForeColor = Color.FromArgb(139, 30, 63);
            buttonFilterRegistered.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonFilterRegistered.Location = new Point(446, 17);
            buttonFilterRegistered.Name = "buttonFilterRegistered";
            buttonFilterRegistered.Size = new Size(126, 42);
            buttonFilterRegistered.TabIndex = 2;
            buttonFilterRegistered.Text = "Registered";
            buttonFilterRegistered.UseVisualStyleBackColor = false;
            buttonFilterRegistered.Click += filterButton_Click;
            // 
            // buttonFilterAll
            // 
            buttonFilterAll.BackColor = Color.FromArgb(139, 30, 63);
            buttonFilterAll.BorderColor = Color.FromArgb(139, 30, 63);
            buttonFilterAll.CornerRadius = 21;
            buttonFilterAll.DrawSlidersIcon = false;
            buttonFilterAll.FlatStyle = FlatStyle.Flat;
            buttonFilterAll.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonFilterAll.ForeColor = Color.White;
            buttonFilterAll.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonFilterAll.Location = new Point(366, 17);
            buttonFilterAll.Name = "buttonFilterAll";
            buttonFilterAll.Size = new Size(70, 42);
            buttonFilterAll.TabIndex = 1;
            buttonFilterAll.Text = "All";
            buttonFilterAll.UseVisualStyleBackColor = false;
            buttonFilterAll.Click += filterButton_Click;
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
            roundedPanelSearchBox.Click += roundedPanelSearchBox_Click;
            // 
            // textBoxSearch
            // 
            textBoxSearch.BackColor = Color.White;
            textBoxSearch.BorderStyle = BorderStyle.None;
            textBoxSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxSearch.Location = new Point(40, 10);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.PlaceholderText = "Search by username";
            textBoxSearch.Size = new Size(280, 23);
            textBoxSearch.TabIndex = 1;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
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
            labelSearchIcon.Text = "";
            labelSearchIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelLog
            // 
            panelLog.BackColor = Color.FromArgb(255, 248, 245);
            panelLog.Controls.Add(roundedPanelLogCard);
            panelLog.Dock = DockStyle.Fill;
            panelLog.Location = new Point(0, 188);
            panelLog.Name = "panelLog";
            panelLog.Padding = new Padding(20, 6, 20, 20);
            panelLog.Size = new Size(1100, 632);
            panelLog.TabIndex = 2;
            // 
            // roundedPanelLogCard
            // 
            roundedPanelLogCard.BackColor = Color.White;
            roundedPanelLogCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelLogCard.Controls.Add(dataGridViewLog);
            roundedPanelLogCard.Controls.Add(labelLogTitle);
            roundedPanelLogCard.CornerRadius = 14;
            roundedPanelLogCard.Dock = DockStyle.Fill;
            roundedPanelLogCard.Location = new Point(20, 6);
            roundedPanelLogCard.Name = "roundedPanelLogCard";
            roundedPanelLogCard.Padding = new Padding(16, 10, 16, 16);
            roundedPanelLogCard.Size = new Size(1060, 606);
            roundedPanelLogCard.TabIndex = 0;
            // 
            // dataGridViewLog
            // 
            dataGridViewLog.AllowUserToAddRows = false;
            dataGridViewLog.AllowUserToDeleteRows = false;
            dataGridViewLog.AllowUserToResizeColumns = false;
            dataGridViewLog.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(253, 249, 250);
            dataGridViewLog.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewLog.BackgroundColor = Color.White;
            dataGridViewLog.BorderStyle = BorderStyle.None;
            dataGridViewLog.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewLog.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(246, 238, 241);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(40, 30, 35);
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(246, 238, 241);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(40, 30, 35);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridViewLog.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewLog.ColumnHeadersHeight = 42;
            dataGridViewLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.6F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(60, 45, 52);
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(250, 228, 234);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(139, 30, 63);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridViewLog.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewLog.Dock = DockStyle.Fill;
            dataGridViewLog.EnableHeadersVisualStyles = false;
            dataGridViewLog.GridColor = Color.FromArgb(240, 225, 230);
            dataGridViewLog.Location = new Point(16, 56);
            dataGridViewLog.MultiSelect = false;
            dataGridViewLog.Name = "dataGridViewLog";
            dataGridViewLog.ReadOnly = true;
            dataGridViewLog.RowHeadersVisible = false;
            dataGridViewLog.RowHeadersWidth = 51;
            dataGridViewLog.RowTemplate.Height = 52;
            dataGridViewLog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewLog.Size = new Size(1028, 534);
            dataGridViewLog.TabIndex = 1;
            dataGridViewLog.CellPainting += dataGridViewLog_CellPainting;
            // 
            // labelLogTitle
            // 
            labelLogTitle.Dock = DockStyle.Top;
            labelLogTitle.Font = new Font("Segoe UI", 13.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLogTitle.ForeColor = Color.FromArgb(40, 30, 35);
            labelLogTitle.Location = new Point(16, 10);
            labelLogTitle.Name = "labelLogTitle";
            labelLogTitle.Size = new Size(1028, 46);
            labelLogTitle.TabIndex = 0;
            labelLogTitle.Text = "Account activity";
            labelLogTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ActivityLogForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1100, 820);
            Controls.Add(panelLog);
            Controls.Add(panelSearchBar);
            Controls.Add(panelHeader);
            Name = "ActivityLogForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Activity Log - DateConnect";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelSearchBar.ResumeLayout(false);
            roundedPanelSearchCard.ResumeLayout(false);
            roundedPanelSearchBox.ResumeLayout(false);
            roundedPanelSearchBox.PerformLayout();
            panelLog.ResumeLayout(false);
            roundedPanelLogCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewLog).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelActivityLogTitle;
        private Label labelActivityLogSubtitle;
        private Panel panelSearchBar;
        private RoundedPanel roundedPanelSearchCard;
        private RoundedPanel roundedPanelSearchBox;
        private Label labelSearchIcon;
        private TextBox textBoxSearch;
        private RoundedButton buttonFilterAll;
        private RoundedButton buttonFilterRegistered;
        private RoundedButton buttonFilterDeactivated;
        private RoundedButton buttonFilterReactivated;
        private RoundedButton buttonFilterDeleted;
        private Panel panelLog;
        private RoundedPanel roundedPanelLogCard;
        private Label labelLogTitle;
        private DataGridView dataGridViewLog;
    }
}