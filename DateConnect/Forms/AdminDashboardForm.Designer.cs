namespace DateConnect
{
    partial class AdminDashboardForm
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
            panelAdminDashboardWaves = new Panel();
            pictureBoxAdminDashboard2 = new PictureBox();
            pictureBoxAdminDashboard1 = new PictureBox();
            buttonManageUsers = new Button();
            labelAdminTitle = new Label();
            buttonLogout = new Button();
            tableLayoutPanelStatistics = new TableLayoutPanel();
            panelStatistics1 = new Panel();
            labelTotalUsers = new Label();
            labelUsersTitle = new Label();
            panelMintStrip1 = new Panel();
            panelStatistics4 = new Panel();
            labelLastSearch = new Label();
            labelSearchTitle = new Label();
            panelPeachStrip2 = new Panel();
            panelStatistics2 = new Panel();
            labelTotalMatches = new Label();
            labelMatchesTitle = new Label();
            panelPeachStrip1 = new Panel();
            panelStatistics3 = new Panel();
            labelTreeHeight = new Label();
            labelTreeTitle = new Label();
            panelMintStrip2 = new Panel();
            tableLayoutPanelCharts = new TableLayoutPanel();
            panelAgeChart = new Panel();
            labelAgeChartTitle = new Label();
            panelGenderChart = new Panel();
            labelGenderChartTitle = new Label();
            panelLocationChart = new Panel();
            labelLocationChartTitle = new Label();
            panelMessagesChart = new Panel();
            labelMessagesChartTitle = new Label();
            panelBottomWaves = new Panel();
            panelAdminDashboardWaves.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAdminDashboard2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAdminDashboard1).BeginInit();
            tableLayoutPanelStatistics.SuspendLayout();
            panelStatistics1.SuspendLayout();
            panelStatistics4.SuspendLayout();
            panelStatistics2.SuspendLayout();
            panelStatistics3.SuspendLayout();
            tableLayoutPanelCharts.SuspendLayout();
            panelAgeChart.SuspendLayout();
            panelGenderChart.SuspendLayout();
            panelLocationChart.SuspendLayout();
            panelMessagesChart.SuspendLayout();
            SuspendLayout();
            // 
            // panelAdminDashboardWaves
            // 
            panelAdminDashboardWaves.BackColor = Color.Transparent;
            panelAdminDashboardWaves.BackgroundImage = Properties.Resources.waves2;
            panelAdminDashboardWaves.BackgroundImageLayout = ImageLayout.Stretch;
            panelAdminDashboardWaves.Controls.Add(pictureBoxAdminDashboard2);
            panelAdminDashboardWaves.Controls.Add(pictureBoxAdminDashboard1);
            panelAdminDashboardWaves.Controls.Add(buttonManageUsers);
            panelAdminDashboardWaves.Controls.Add(labelAdminTitle);
            panelAdminDashboardWaves.Controls.Add(buttonLogout);
            panelAdminDashboardWaves.Dock = DockStyle.Top;
            panelAdminDashboardWaves.Location = new Point(0, 0);
            panelAdminDashboardWaves.Name = "panelAdminDashboardWaves";
            panelAdminDashboardWaves.Size = new Size(1096, 160);
            panelAdminDashboardWaves.TabIndex = 0;
            // 
            // pictureBoxAdminDashboard2
            // 
            pictureBoxAdminDashboard2.Anchor = AnchorStyles.Top;
            pictureBoxAdminDashboard2.BackgroundImage = Properties.Resources.AdminDashboardHeart1;
            pictureBoxAdminDashboard2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBoxAdminDashboard2.Location = new Point(719, 56);
            pictureBoxAdminDashboard2.Name = "pictureBoxAdminDashboard2";
            pictureBoxAdminDashboard2.Size = new Size(195, 62);
            pictureBoxAdminDashboard2.TabIndex = 4;
            pictureBoxAdminDashboard2.TabStop = false;
            // 
            // pictureBoxAdminDashboard1
            // 
            pictureBoxAdminDashboard1.Anchor = AnchorStyles.Top;
            pictureBoxAdminDashboard1.BackgroundImage = Properties.Resources.AdminDashboardHeart;
            pictureBoxAdminDashboard1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBoxAdminDashboard1.Location = new Point(175, 56);
            pictureBoxAdminDashboard1.Name = "pictureBoxAdminDashboard1";
            pictureBoxAdminDashboard1.Size = new Size(195, 62);
            pictureBoxAdminDashboard1.TabIndex = 3;
            pictureBoxAdminDashboard1.TabStop = false;
            // 
            // buttonManageUsers
            // 
            buttonManageUsers.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonManageUsers.BackColor = Color.Moccasin;
            buttonManageUsers.FlatStyle = FlatStyle.Flat;
            buttonManageUsers.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonManageUsers.Location = new Point(943, 12);
            buttonManageUsers.Name = "buttonManageUsers";
            buttonManageUsers.Size = new Size(141, 34);
            buttonManageUsers.TabIndex = 2;
            buttonManageUsers.Text = "Manage Users";
            buttonManageUsers.UseVisualStyleBackColor = false;
            buttonManageUsers.Click += buttonManageUsers_Click;
            // 
            // labelAdminTitle
            // 
            labelAdminTitle.Anchor = AnchorStyles.Top;
            labelAdminTitle.AutoSize = true;
            labelAdminTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAdminTitle.ForeColor = Color.Firebrick;
            labelAdminTitle.Location = new Point(376, 68);
            labelAdminTitle.Name = "labelAdminTitle";
            labelAdminTitle.Size = new Size(337, 50);
            labelAdminTitle.TabIndex = 1;
            labelAdminTitle.Text = "Admin Dashboard";
            // 
            // buttonLogout
            // 
            buttonLogout.BackColor = Color.Moccasin;
            buttonLogout.FlatStyle = FlatStyle.Flat;
            buttonLogout.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonLogout.Location = new Point(12, 12);
            buttonLogout.Name = "buttonLogout";
            buttonLogout.Size = new Size(110, 34);
            buttonLogout.TabIndex = 0;
            buttonLogout.Text = "Logout";
            buttonLogout.UseVisualStyleBackColor = false;
            buttonLogout.Click += buttonLogout_Click;
            // 
            // tableLayoutPanelStatistics
            // 
            tableLayoutPanelStatistics.ColumnCount = 4;
            tableLayoutPanelStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanelStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanelStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanelStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanelStatistics.Controls.Add(panelStatistics1, 0, 0);
            tableLayoutPanelStatistics.Controls.Add(panelStatistics4, 3, 0);
            tableLayoutPanelStatistics.Controls.Add(panelStatistics2, 1, 0);
            tableLayoutPanelStatistics.Controls.Add(panelStatistics3, 2, 0);
            tableLayoutPanelStatistics.Dock = DockStyle.Top;
            tableLayoutPanelStatistics.Location = new Point(0, 160);
            tableLayoutPanelStatistics.Name = "tableLayoutPanelStatistics";
            tableLayoutPanelStatistics.Padding = new Padding(20, 10, 20, 0);
            tableLayoutPanelStatistics.RowCount = 1;
            tableLayoutPanelStatistics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelStatistics.Size = new Size(1096, 160);
            tableLayoutPanelStatistics.TabIndex = 1;
            // 
            // panelStatistics1
            // 
            panelStatistics1.BackColor = Color.White;
            panelStatistics1.Controls.Add(labelTotalUsers);
            panelStatistics1.Controls.Add(labelUsersTitle);
            panelStatistics1.Controls.Add(panelMintStrip1);
            panelStatistics1.Dock = DockStyle.Fill;
            panelStatistics1.ForeColor = Color.Black;
            panelStatistics1.Location = new Point(30, 20);
            panelStatistics1.Margin = new Padding(10);
            panelStatistics1.Name = "panelStatistics1";
            panelStatistics1.Size = new Size(244, 130);
            panelStatistics1.TabIndex = 0;
            // 
            // labelTotalUsers
            // 
            labelTotalUsers.AutoSize = true;
            labelTotalUsers.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTotalUsers.ForeColor = Color.FromArgb(31, 138, 112);
            labelTotalUsers.Location = new Point(13, 60);
            labelTotalUsers.Name = "labelTotalUsers";
            labelTotalUsers.Size = new Size(43, 50);
            labelTotalUsers.TabIndex = 2;
            labelTotalUsers.Text = "0";
            // 
            // labelUsersTitle
            // 
            labelUsersTitle.AutoSize = true;
            labelUsersTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelUsersTitle.ForeColor = Color.Black;
            labelUsersTitle.Location = new Point(13, 21);
            labelUsersTitle.Name = "labelUsersTitle";
            labelUsersTitle.Size = new Size(116, 28);
            labelUsersTitle.TabIndex = 1;
            labelUsersTitle.Text = "Total Users";
            // 
            // panelMintStrip1
            // 
            panelMintStrip1.BackColor = Color.FromArgb(60, 208, 170);
            panelMintStrip1.Dock = DockStyle.Top;
            panelMintStrip1.Location = new Point(0, 0);
            panelMintStrip1.Name = "panelMintStrip1";
            panelMintStrip1.Size = new Size(244, 10);
            panelMintStrip1.TabIndex = 0;
            // 
            // panelStatistics4
            // 
            panelStatistics4.BackColor = Color.White;
            panelStatistics4.Controls.Add(labelLastSearch);
            panelStatistics4.Controls.Add(labelSearchTitle);
            panelStatistics4.Controls.Add(panelPeachStrip2);
            panelStatistics4.Dock = DockStyle.Fill;
            panelStatistics4.Location = new Point(822, 20);
            panelStatistics4.Margin = new Padding(10);
            panelStatistics4.Name = "panelStatistics4";
            panelStatistics4.Size = new Size(244, 130);
            panelStatistics4.TabIndex = 3;
            // 
            // labelLastSearch
            // 
            labelLastSearch.AutoSize = true;
            labelLastSearch.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLastSearch.ForeColor = Color.FromArgb(200, 100, 46);
            labelLastSearch.Location = new Point(13, 60);
            labelLastSearch.Name = "labelLastSearch";
            labelLastSearch.Size = new Size(43, 50);
            labelLastSearch.TabIndex = 2;
            labelLastSearch.Text = "0";
            // 
            // labelSearchTitle
            // 
            labelSearchTitle.AutoSize = true;
            labelSearchTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSearchTitle.Location = new Point(13, 21);
            labelSearchTitle.Name = "labelSearchTitle";
            labelSearchTitle.Size = new Size(166, 28);
            labelSearchTitle.TabIndex = 1;
            labelSearchTitle.Text = "Last search time";
            // 
            // panelPeachStrip2
            // 
            panelPeachStrip2.BackColor = Color.FromArgb(255, 190, 152);
            panelPeachStrip2.Dock = DockStyle.Top;
            panelPeachStrip2.Location = new Point(0, 0);
            panelPeachStrip2.Name = "panelPeachStrip2";
            panelPeachStrip2.Size = new Size(244, 10);
            panelPeachStrip2.TabIndex = 0;
            // 
            // panelStatistics2
            // 
            panelStatistics2.BackColor = Color.White;
            panelStatistics2.Controls.Add(labelTotalMatches);
            panelStatistics2.Controls.Add(labelMatchesTitle);
            panelStatistics2.Controls.Add(panelPeachStrip1);
            panelStatistics2.Dock = DockStyle.Fill;
            panelStatistics2.Location = new Point(294, 20);
            panelStatistics2.Margin = new Padding(10);
            panelStatistics2.Name = "panelStatistics2";
            panelStatistics2.Size = new Size(244, 130);
            panelStatistics2.TabIndex = 1;
            // 
            // labelTotalMatches
            // 
            labelTotalMatches.AutoSize = true;
            labelTotalMatches.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTotalMatches.ForeColor = Color.FromArgb(200, 100, 46);
            labelTotalMatches.Location = new Point(13, 60);
            labelTotalMatches.Name = "labelTotalMatches";
            labelTotalMatches.Size = new Size(43, 50);
            labelTotalMatches.TabIndex = 2;
            labelTotalMatches.Text = "0";
            // 
            // labelMatchesTitle
            // 
            labelMatchesTitle.AutoSize = true;
            labelMatchesTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMatchesTitle.ForeColor = Color.Black;
            labelMatchesTitle.Location = new Point(13, 21);
            labelMatchesTitle.Name = "labelMatchesTitle";
            labelMatchesTitle.Size = new Size(145, 28);
            labelMatchesTitle.TabIndex = 1;
            labelMatchesTitle.Text = "Total Matches";
            // 
            // panelPeachStrip1
            // 
            panelPeachStrip1.BackColor = Color.FromArgb(255, 190, 152);
            panelPeachStrip1.Dock = DockStyle.Top;
            panelPeachStrip1.Location = new Point(0, 0);
            panelPeachStrip1.Name = "panelPeachStrip1";
            panelPeachStrip1.Size = new Size(244, 10);
            panelPeachStrip1.TabIndex = 0;
            // 
            // panelStatistics3
            // 
            panelStatistics3.BackColor = Color.White;
            panelStatistics3.Controls.Add(labelTreeHeight);
            panelStatistics3.Controls.Add(labelTreeTitle);
            panelStatistics3.Controls.Add(panelMintStrip2);
            panelStatistics3.Dock = DockStyle.Fill;
            panelStatistics3.Location = new Point(558, 20);
            panelStatistics3.Margin = new Padding(10);
            panelStatistics3.Name = "panelStatistics3";
            panelStatistics3.Size = new Size(244, 130);
            panelStatistics3.TabIndex = 2;
            // 
            // labelTreeHeight
            // 
            labelTreeHeight.AutoSize = true;
            labelTreeHeight.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTreeHeight.ForeColor = Color.FromArgb(31, 138, 112);
            labelTreeHeight.Location = new Point(13, 60);
            labelTreeHeight.Name = "labelTreeHeight";
            labelTreeHeight.Size = new Size(43, 50);
            labelTreeHeight.TabIndex = 2;
            labelTreeHeight.Text = "0";
            // 
            // labelTreeTitle
            // 
            labelTreeTitle.AutoSize = true;
            labelTreeTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTreeTitle.Location = new Point(13, 21);
            labelTreeTitle.Name = "labelTreeTitle";
            labelTreeTitle.Size = new Size(191, 28);
            labelTreeTitle.TabIndex = 1;
            labelTreeTitle.Text = "Profile Tree Height";
            // 
            // panelMintStrip2
            // 
            panelMintStrip2.BackColor = Color.FromArgb(60, 208, 170);
            panelMintStrip2.Dock = DockStyle.Top;
            panelMintStrip2.Location = new Point(0, 0);
            panelMintStrip2.Name = "panelMintStrip2";
            panelMintStrip2.Size = new Size(244, 10);
            panelMintStrip2.TabIndex = 0;
            // 
            // tableLayoutPanelCharts
            // 
            tableLayoutPanelCharts.ColumnCount = 2;
            tableLayoutPanelCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelCharts.Controls.Add(panelAgeChart, 0, 0);
            tableLayoutPanelCharts.Controls.Add(panelGenderChart, 1, 0);
            tableLayoutPanelCharts.Controls.Add(panelLocationChart, 0, 1);
            tableLayoutPanelCharts.Controls.Add(panelMessagesChart, 1, 1);
            tableLayoutPanelCharts.Dock = DockStyle.Top;
            tableLayoutPanelCharts.Location = new Point(0, 320);
            tableLayoutPanelCharts.Name = "tableLayoutPanelCharts";
            tableLayoutPanelCharts.Padding = new Padding(20, 0, 20, 20);
            tableLayoutPanelCharts.RowCount = 2;
            tableLayoutPanelCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanelCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanelCharts.Size = new Size(1096, 620);
            tableLayoutPanelCharts.TabIndex = 2;
            // 
            // panelAgeChart
            // 
            panelAgeChart.BackColor = Color.White;
            panelAgeChart.Controls.Add(labelAgeChartTitle);
            panelAgeChart.Dock = DockStyle.Fill;
            panelAgeChart.Location = new Point(30, 10);
            panelAgeChart.Margin = new Padding(10);
            panelAgeChart.Name = "panelAgeChart";
            panelAgeChart.Size = new Size(508, 280);
            panelAgeChart.TabIndex = 0;
            panelAgeChart.Paint += panelAgeChart_Paint;
            panelAgeChart.Resize += panelAgeChart_Resize;
            // 
            // labelAgeChartTitle
            // 
            labelAgeChartTitle.AutoSize = true;
            labelAgeChartTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAgeChartTitle.ForeColor = Color.Black;
            labelAgeChartTitle.Location = new Point(15, 15);
            labelAgeChartTitle.Name = "labelAgeChartTitle";
            labelAgeChartTitle.Size = new Size(165, 23);
            labelAgeChartTitle.TabIndex = 0;
            labelAgeChartTitle.Text = "Users by age group";
            // 
            // panelGenderChart
            // 
            panelGenderChart.BackColor = Color.White;
            panelGenderChart.Controls.Add(labelGenderChartTitle);
            panelGenderChart.Dock = DockStyle.Fill;
            panelGenderChart.Location = new Point(558, 10);
            panelGenderChart.Margin = new Padding(10);
            panelGenderChart.Name = "panelGenderChart";
            panelGenderChart.Size = new Size(508, 280);
            panelGenderChart.TabIndex = 1;
            panelGenderChart.Paint += panelGenderChart_Paint;
            panelGenderChart.Resize += panelGenderChart_Resize;
            // 
            // labelGenderChartTitle
            // 
            labelGenderChartTitle.AutoSize = true;
            labelGenderChartTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelGenderChartTitle.Location = new Point(15, 15);
            labelGenderChartTitle.Name = "labelGenderChartTitle";
            labelGenderChartTitle.Size = new Size(75, 23);
            labelGenderChartTitle.TabIndex = 0;
            labelGenderChartTitle.Text = "Genders";
            // 
            // panelLocationChart
            // 
            panelLocationChart.BackColor = Color.White;
            panelLocationChart.Controls.Add(labelLocationChartTitle);
            panelLocationChart.Dock = DockStyle.Fill;
            panelLocationChart.Location = new Point(30, 310);
            panelLocationChart.Margin = new Padding(10);
            panelLocationChart.Name = "panelLocationChart";
            panelLocationChart.Size = new Size(508, 280);
            panelLocationChart.TabIndex = 2;
            panelLocationChart.Paint += panelLocationChart_Paint;
            panelLocationChart.Resize += panelLocationChart_Resize;
            // 
            // labelLocationChartTitle
            // 
            labelLocationChartTitle.AutoSize = true;
            labelLocationChartTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLocationChartTitle.Location = new Point(15, 15);
            labelLocationChartTitle.Name = "labelLocationChartTitle";
            labelLocationChartTitle.Size = new Size(134, 23);
            labelLocationChartTitle.TabIndex = 0;
            labelLocationChartTitle.Text = "Top 5 Locations";
            // 
            // panelMessagesChart
            // 
            panelMessagesChart.BackColor = Color.White;
            panelMessagesChart.Controls.Add(labelMessagesChartTitle);
            panelMessagesChart.Dock = DockStyle.Fill;
            panelMessagesChart.Location = new Point(558, 310);
            panelMessagesChart.Margin = new Padding(10);
            panelMessagesChart.Name = "panelMessagesChart";
            panelMessagesChart.Size = new Size(508, 280);
            panelMessagesChart.TabIndex = 3;
            panelMessagesChart.Paint += panelMessagesChart_Paint;
            panelMessagesChart.Resize += panelMessagesChart_Resize;
            // 
            // labelMessagesChartTitle
            // 
            labelMessagesChartTitle.AutoSize = true;
            labelMessagesChartTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMessagesChartTitle.Location = new Point(15, 15);
            labelMessagesChartTitle.Name = "labelMessagesChartTitle";
            labelMessagesChartTitle.Size = new Size(225, 23);
            labelMessagesChartTitle.TabIndex = 0;
            labelMessagesChartTitle.Text = "Messages in the last 7 days";
            // 
            // panelBottomWaves
            // 
            panelBottomWaves.BackColor = Color.Transparent;
            panelBottomWaves.BackgroundImage = Properties.Resources.admin_bottom_waves;
            panelBottomWaves.BackgroundImageLayout = ImageLayout.Stretch;
            panelBottomWaves.Dock = DockStyle.Top;
            panelBottomWaves.Location = new Point(0, 940);
            panelBottomWaves.Name = "panelBottomWaves";
            panelBottomWaves.Size = new Size(1096, 110);
            panelBottomWaves.TabIndex = 3;
            // 
            // AdminDashboardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.Beige;
            ClientSize = new Size(1117, 1048);
            Controls.Add(panelBottomWaves);
            Controls.Add(tableLayoutPanelCharts);
            Controls.Add(tableLayoutPanelStatistics);
            Controls.Add(panelAdminDashboardWaves);
            MinimumSize = new Size(1135, 758);
            Name = "AdminDashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AdminDashboardForm - DateConnect";
            Resize += AdminDashboardForm_Resize;
            panelAdminDashboardWaves.ResumeLayout(false);
            panelAdminDashboardWaves.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAdminDashboard2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAdminDashboard1).EndInit();
            tableLayoutPanelStatistics.ResumeLayout(false);
            panelStatistics1.ResumeLayout(false);
            panelStatistics1.PerformLayout();
            panelStatistics4.ResumeLayout(false);
            panelStatistics4.PerformLayout();
            panelStatistics2.ResumeLayout(false);
            panelStatistics2.PerformLayout();
            panelStatistics3.ResumeLayout(false);
            panelStatistics3.PerformLayout();
            tableLayoutPanelCharts.ResumeLayout(false);
            panelAgeChart.ResumeLayout(false);
            panelAgeChart.PerformLayout();
            panelGenderChart.ResumeLayout(false);
            panelGenderChart.PerformLayout();
            panelLocationChart.ResumeLayout(false);
            panelLocationChart.PerformLayout();
            panelMessagesChart.ResumeLayout(false);
            panelMessagesChart.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelAdminDashboardWaves;
        private Button buttonLogout;
        private Label labelAdminTitle;
        private Button buttonManageUsers;
        private TableLayoutPanel tableLayoutPanelStatistics;
        private Panel panelStatistics1;
        private Panel panelStatistics2;
        private Panel panelStatistics3;
        private Panel panelStatistics4;
        private Panel panelMintStrip1;
        private Panel panelMintStrip2;
        private Panel panelPeachStrip2;
        private Panel panelPeachStrip1;
        private Label labelUsersTitle;
        private Label labelTotalUsers;
        private Label labelMatchesTitle;
        private Label labelTotalMatches;
        private Label labelTreeHeight;
        private Label labelTreeTitle;
        private Label labelLastSearch;
        private Label labelSearchTitle;
        private TableLayoutPanel tableLayoutPanelCharts;
        private Panel panelAgeChart;
        private Label labelAgeChartTitle;
        private Panel panelGenderChart;
        private Label labelGenderChartTitle;
        private Panel panelLocationChart;
        private Label labelLocationChartTitle;
        private Panel panelMessagesChart;
        private Label labelMessagesChartTitle;
        private PictureBox pictureBoxAdminDashboard2;
        private PictureBox pictureBoxAdminDashboard1;
        private Panel panelBottomWaves;
    }
}