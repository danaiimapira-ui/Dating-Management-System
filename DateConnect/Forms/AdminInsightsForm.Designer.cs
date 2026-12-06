namespace DateConnect
{
    partial class AdminInsightsForm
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle riskHeaderCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle riskRowCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle riskAlternatingRowCellStyle = new DataGridViewCellStyle();
            panelTabs = new Panel();
            labelTabGroups = new Label();
            labelTabChurn = new Label();
            labelTabTrends = new Label();
            panelTabUnderline = new Panel();
            panelTabsLine = new Panel();
            panelTrendsArea = new Panel();
            tableLayoutPanelTrends = new TableLayoutPanel();
            roundedPanelRegistrationsCard = new RoundedPanel();
            flowLayoutPanelRegistrationRange = new FlowLayoutPanel();
            buttonRangeWeek = new RoundedButton();
            buttonRangeMonth = new RoundedButton();
            buttonRangeThreeMonths = new RoundedButton();
            buttonRangeAllTime = new RoundedButton();
            panelRegistrationsChart = new Panel();
            roundedPanelStatusCard = new RoundedPanel();
            panelStatusChart = new Panel();
            roundedPanelHeatmapCard = new RoundedPanel();
            panelHeatmapChart = new Panel();
            roundedPanelMatchTrendCard = new RoundedPanel();
            panelMatchTrendChart = new Panel();
            roundedPanelSwipeTrendCard = new RoundedPanel();
            panelSwipeTrendChart = new Panel();
            roundedPanelInterestsCard = new RoundedPanel();
            panelInterestsChart = new Panel();
            panelChurnArea = new Panel();
            roundedPanelChurnCard = new RoundedPanel();
            flowLayoutPanelChurnEvaluation = new FlowLayoutPanel();
            labelAccuracy = new Label();
            labelAreaUnderCurve = new Label();
            labelF1Score = new Label();
            tableLayoutPanelChurn = new TableLayoutPanel();
            dataGridViewRisk = new DataGridView();
            columnRiskUsername = new DataGridViewTextBoxColumn();
            columnRiskLevel = new DataGridViewTextBoxColumn();
            columnRiskLastActive = new DataGridViewTextBoxColumn();
            columnRiskReason = new DataGridViewTextBoxColumn();
            panelWarningSigns = new Panel();
            panelRiskLevels = new Panel();
            panelChurnHeader = new Panel();
            labelChurnTitle = new Label();
            labelChurnSubtitle = new Label();
            labelChurnLastRun = new Label();
            buttonRetrainChurn = new RoundedButton();
            panelMain = new Panel();
            panelMembersArea = new Panel();
            roundedPanelMembersCard = new RoundedPanel();
            DataGridViewCellStyle headerCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle rowCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle alternatingRowCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle centredCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle messagesCellStyle = new DataGridViewCellStyle();
            dataGridViewMembers = new DataGridView();
            columnUsername = new DataGridViewTextBoxColumn();
            columnAge = new DataGridViewTextBoxColumn();
            columnLikes = new DataGridViewTextBoxColumn();
            columnMessages = new DataGridViewTextBoxColumn();
            columnPhotos = new DataGridViewTextBoxColumn();
            columnStatus = new DataGridViewTextBoxColumn();
            panelMembersHeader = new Panel();
            labelMembersTitle = new Label();
            buttonCloseMembers = new RoundedButton();
            panelGroupsArea = new Panel();
            roundedPanelGroupsCard = new RoundedPanel();
            flowLayoutPanelEvaluation = new FlowLayoutPanel();
            labelDaviesBouldin = new Label();
            labelAverageDistance = new Label();
            tableLayoutPanelGroupCharts = new TableLayoutPanel();
            panelScatterChart = new Panel();
            panelComparisonChart = new Panel();
            panelGroupsChart = new Panel();
            panelGroupsHeader = new Panel();
            labelGroupsTitle = new Label();
            labelGroupsSubtitle = new Label();
            labelLastRun = new Label();
            roundedPanelGroupCount = new RoundedPanel();
            labelGroupCount = new Label();
            panelGroupCountDivider = new Panel();
            labelGroupCountValue = new Label();
            labelGroupCountArrow = new Label();
            contextMenuGroupCount = new ContextMenuStrip(components);
            buttonRerunGroups = new RoundedButton();
            panelPageHeader = new Panel();
            labelPageSubtitle = new Label();
            labelPageTitle = new Label();
            toolTipCharts = new ToolTip(components);
            panelMain.SuspendLayout();
            panelTabs.SuspendLayout();
            panelTrendsArea.SuspendLayout();
            tableLayoutPanelTrends.SuspendLayout();
            roundedPanelRegistrationsCard.SuspendLayout();
            roundedPanelStatusCard.SuspendLayout();
            roundedPanelHeatmapCard.SuspendLayout();
            roundedPanelMatchTrendCard.SuspendLayout();
            roundedPanelSwipeTrendCard.SuspendLayout();
            roundedPanelInterestsCard.SuspendLayout();
            flowLayoutPanelRegistrationRange.SuspendLayout();
            panelChurnArea.SuspendLayout();
            roundedPanelChurnCard.SuspendLayout();
            flowLayoutPanelChurnEvaluation.SuspendLayout();
            tableLayoutPanelChurn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRisk).BeginInit();
            panelChurnHeader.SuspendLayout();
            panelMembersArea.SuspendLayout();
            roundedPanelMembersCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMembers).BeginInit();
            panelMembersHeader.SuspendLayout();
            panelGroupsArea.SuspendLayout();
            roundedPanelGroupsCard.SuspendLayout();
            flowLayoutPanelEvaluation.SuspendLayout();
            tableLayoutPanelGroupCharts.SuspendLayout();
            panelGroupsHeader.SuspendLayout();
            roundedPanelGroupCount.SuspendLayout();
            panelPageHeader.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.AutoScroll = true;
            panelMain.BackColor = Color.FromArgb(255, 248, 245);
            panelMain.Controls.Add(panelTrendsArea);
            panelMain.Controls.Add(panelChurnArea);
            panelMain.Controls.Add(panelMembersArea);
            panelMain.Controls.Add(panelGroupsArea);
            panelMain.Controls.Add(panelTabs);
            panelMain.Controls.Add(panelPageHeader);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(26, 20, 26, 20);
            panelMain.Size = new Size(1100, 820);
            panelMain.TabIndex = 0;
            // 
            // panelTabs
            // 
            panelTabs.BackColor = Color.FromArgb(255, 248, 245);
            panelTabs.Controls.Add(labelTabGroups);
            panelTabs.Controls.Add(labelTabChurn);
            panelTabs.Controls.Add(labelTabTrends);
            panelTabs.Controls.Add(panelTabUnderline);
            panelTabs.Controls.Add(panelTabsLine);
            panelTabs.Dock = DockStyle.Top;
            panelTabs.Location = new Point(26, 106);
            panelTabs.Name = "panelTabs";
            panelTabs.Size = new Size(1048, 64);
            panelTabs.TabIndex = 1;
            // 
            // labelTabGroups
            // 
            labelTabGroups.Cursor = Cursors.Hand;
            labelTabGroups.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTabGroups.ForeColor = Color.FromArgb(139, 30, 63);
            labelTabGroups.Location = new Point(0, 8);
            labelTabGroups.Name = "labelTabGroups";
            labelTabGroups.Size = new Size(130, 36);
            labelTabGroups.TabIndex = 0;
            labelTabGroups.Text = "User groups";
            labelTabGroups.TextAlign = ContentAlignment.MiddleCenter;
            labelTabGroups.Click += LabelTabGroups_Click;
            // 
            // labelTabChurn
            // 
            labelTabChurn.Cursor = Cursors.Hand;
            labelTabChurn.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTabChurn.ForeColor = Color.FromArgb(130, 100, 112);
            labelTabChurn.Location = new Point(146, 8);
            labelTabChurn.Name = "labelTabChurn";
            labelTabChurn.Size = new Size(170, 36);
            labelTabChurn.TabIndex = 1;
            labelTabChurn.Text = "Churn prediction";
            labelTabChurn.TextAlign = ContentAlignment.MiddleCenter;
            labelTabChurn.Click += LabelTabChurn_Click;
            // 
            // panelTabUnderline
            // 
            panelTabUnderline.BackColor = Color.FromArgb(139, 30, 63);
            panelTabUnderline.Location = new Point(0, 44);
            panelTabUnderline.Name = "panelTabUnderline";
            panelTabUnderline.Size = new Size(130, 3);
            panelTabUnderline.TabIndex = 2;
            // 
            // panelTabsLine
            // 
            panelTabsLine.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelTabsLine.BackColor = Color.FromArgb(232, 205, 213);
            panelTabsLine.Location = new Point(0, 47);
            panelTabsLine.Name = "panelTabsLine";
            panelTabsLine.Size = new Size(1048, 1);
            panelTabsLine.TabIndex = 3;
            // 
            // labelTabTrends
            // 
            labelTabTrends.Cursor = Cursors.Hand;
            labelTabTrends.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTabTrends.ForeColor = Color.FromArgb(130, 100, 112);
            labelTabTrends.Location = new Point(332, 8);
            labelTabTrends.Name = "labelTabTrends";
            labelTabTrends.Size = new Size(110, 36);
            labelTabTrends.TabIndex = 4;
            labelTabTrends.Text = "Trends";
            labelTabTrends.TextAlign = ContentAlignment.MiddleCenter;
            labelTabTrends.Click += LabelTabTrends_Click;
            // 
            // panelTrendsArea
            // 
            panelTrendsArea.BackColor = Color.FromArgb(255, 248, 245);
            panelTrendsArea.Controls.Add(tableLayoutPanelTrends);
            panelTrendsArea.Dock = DockStyle.Top;
            panelTrendsArea.Name = "panelTrendsArea";
            panelTrendsArea.Size = new Size(1048, 1360);
            panelTrendsArea.TabIndex = 5;
            panelTrendsArea.Visible = false;
            // 
            // tableLayoutPanelTrends
            // 
            tableLayoutPanelTrends.BackColor = Color.FromArgb(255, 248, 245);
            tableLayoutPanelTrends.ColumnCount = 2;
            tableLayoutPanelTrends.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelTrends.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelTrends.Controls.Add(roundedPanelRegistrationsCard, 0, 0);
            tableLayoutPanelTrends.Controls.Add(roundedPanelStatusCard, 0, 1);
            tableLayoutPanelTrends.Controls.Add(roundedPanelHeatmapCard, 1, 1);
            tableLayoutPanelTrends.Controls.Add(roundedPanelMatchTrendCard, 0, 2);
            tableLayoutPanelTrends.Controls.Add(roundedPanelSwipeTrendCard, 1, 2);
            tableLayoutPanelTrends.Controls.Add(roundedPanelInterestsCard, 0, 3);
            tableLayoutPanelTrends.Dock = DockStyle.Fill;
            tableLayoutPanelTrends.Name = "tableLayoutPanelTrends";
            tableLayoutPanelTrends.RowCount = 4;
            tableLayoutPanelTrends.RowStyles.Add(new RowStyle(SizeType.Percent, 22F));
            tableLayoutPanelTrends.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
            tableLayoutPanelTrends.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
            tableLayoutPanelTrends.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            tableLayoutPanelTrends.SetColumnSpan(roundedPanelRegistrationsCard, 2);
            tableLayoutPanelTrends.SetColumnSpan(roundedPanelInterestsCard, 2);
            tableLayoutPanelTrends.Size = new Size(1048, 1360);
            tableLayoutPanelTrends.TabIndex = 0;
            // 
            // roundedPanelRegistrationsCard
            // 
            roundedPanelRegistrationsCard.BackColor = Color.White;
            roundedPanelRegistrationsCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelRegistrationsCard.Controls.Add(flowLayoutPanelRegistrationRange);
            roundedPanelRegistrationsCard.Controls.Add(panelRegistrationsChart);
            roundedPanelRegistrationsCard.CornerRadius = 14;
            roundedPanelRegistrationsCard.Dock = DockStyle.Fill;
            roundedPanelRegistrationsCard.Margin = new Padding(6);
            roundedPanelRegistrationsCard.Name = "roundedPanelRegistrationsCard";
            roundedPanelRegistrationsCard.Padding = new Padding(14);
            roundedPanelRegistrationsCard.TabIndex = 0;
            // 
            // flowLayoutPanelRegistrationRange
            // 
            flowLayoutPanelRegistrationRange.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            flowLayoutPanelRegistrationRange.AutoSize = true;
            flowLayoutPanelRegistrationRange.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanelRegistrationRange.BackColor = Color.White;
            flowLayoutPanelRegistrationRange.Controls.Add(buttonRangeWeek);
            flowLayoutPanelRegistrationRange.Controls.Add(buttonRangeMonth);
            flowLayoutPanelRegistrationRange.Controls.Add(buttonRangeThreeMonths);
            flowLayoutPanelRegistrationRange.Controls.Add(buttonRangeAllTime);
            flowLayoutPanelRegistrationRange.Location = new Point(630, 14);
            flowLayoutPanelRegistrationRange.Name = "flowLayoutPanelRegistrationRange";
            flowLayoutPanelRegistrationRange.Size = new Size(392, 32);
            flowLayoutPanelRegistrationRange.TabIndex = 0;
            flowLayoutPanelRegistrationRange.WrapContents = false;
            // 
            // buttonRangeWeek
            // 
            buttonRangeWeek.BackColor = Color.White;
            buttonRangeWeek.BorderColor = Color.FromArgb(223, 197, 204);
            buttonRangeWeek.CornerRadius = 8;
            buttonRangeWeek.FlatStyle = FlatStyle.Flat;
            buttonRangeWeek.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRangeWeek.ForeColor = Color.FromArgb(139, 30, 63);
            buttonRangeWeek.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonRangeWeek.IconText = "";
            buttonRangeWeek.Margin = new Padding(6, 0, 0, 0);
            buttonRangeWeek.Name = "buttonRangeWeek";
            buttonRangeWeek.Size = new Size(92, 32);
            buttonRangeWeek.TabIndex = 0;
            buttonRangeWeek.Text = "7 days";
            buttonRangeWeek.UseVisualStyleBackColor = false;
            buttonRangeWeek.Click += RegistrationRangeButton_Click;
            // 
            // buttonRangeMonth
            // 
            buttonRangeMonth.BackColor = Color.White;
            buttonRangeMonth.BorderColor = Color.FromArgb(223, 197, 204);
            buttonRangeMonth.CornerRadius = 8;
            buttonRangeMonth.FlatStyle = FlatStyle.Flat;
            buttonRangeMonth.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRangeMonth.ForeColor = Color.FromArgb(139, 30, 63);
            buttonRangeMonth.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonRangeMonth.IconText = "";
            buttonRangeMonth.Margin = new Padding(6, 0, 0, 0);
            buttonRangeMonth.Name = "buttonRangeMonth";
            buttonRangeMonth.Size = new Size(92, 32);
            buttonRangeMonth.TabIndex = 1;
            buttonRangeMonth.Text = "30 days";
            buttonRangeMonth.UseVisualStyleBackColor = false;
            buttonRangeMonth.Click += RegistrationRangeButton_Click;
            // 
            // buttonRangeThreeMonths
            // 
            buttonRangeThreeMonths.BackColor = Color.White;
            buttonRangeThreeMonths.BorderColor = Color.FromArgb(223, 197, 204);
            buttonRangeThreeMonths.CornerRadius = 8;
            buttonRangeThreeMonths.FlatStyle = FlatStyle.Flat;
            buttonRangeThreeMonths.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRangeThreeMonths.ForeColor = Color.FromArgb(139, 30, 63);
            buttonRangeThreeMonths.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonRangeThreeMonths.IconText = "";
            buttonRangeThreeMonths.Margin = new Padding(6, 0, 0, 0);
            buttonRangeThreeMonths.Name = "buttonRangeThreeMonths";
            buttonRangeThreeMonths.Size = new Size(92, 32);
            buttonRangeThreeMonths.TabIndex = 2;
            buttonRangeThreeMonths.Text = "3 months";
            buttonRangeThreeMonths.UseVisualStyleBackColor = false;
            buttonRangeThreeMonths.Click += RegistrationRangeButton_Click;
            // 
            // buttonRangeAllTime
            // 
            buttonRangeAllTime.BackColor = Color.White;
            buttonRangeAllTime.BorderColor = Color.FromArgb(223, 197, 204);
            buttonRangeAllTime.CornerRadius = 8;
            buttonRangeAllTime.FlatStyle = FlatStyle.Flat;
            buttonRangeAllTime.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRangeAllTime.ForeColor = Color.FromArgb(139, 30, 63);
            buttonRangeAllTime.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonRangeAllTime.IconText = "";
            buttonRangeAllTime.Margin = new Padding(6, 0, 0, 0);
            buttonRangeAllTime.Name = "buttonRangeAllTime";
            buttonRangeAllTime.Size = new Size(92, 32);
            buttonRangeAllTime.TabIndex = 3;
            buttonRangeAllTime.Text = "All time";
            buttonRangeAllTime.UseVisualStyleBackColor = false;
            buttonRangeAllTime.Click += RegistrationRangeButton_Click;
            // 
            // panelRegistrationsChart
            // 
            panelRegistrationsChart.BackColor = Color.White;
            panelRegistrationsChart.Dock = DockStyle.Fill;
            panelRegistrationsChart.Name = "panelRegistrationsChart";
            panelRegistrationsChart.TabIndex = 1;
            panelRegistrationsChart.Paint += PanelRegistrationsChart_Paint;
            panelRegistrationsChart.MouseMove += TrendChart_MouseMove;
            panelRegistrationsChart.MouseLeave += ChartPanel_MouseLeave;
            panelRegistrationsChart.Resize += ChartPanel_Resize;
            // 
            // roundedPanelStatusCard
            // 
            roundedPanelStatusCard.BackColor = Color.White;
            roundedPanelStatusCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelStatusCard.Controls.Add(panelStatusChart);
            roundedPanelStatusCard.CornerRadius = 14;
            roundedPanelStatusCard.Dock = DockStyle.Fill;
            roundedPanelStatusCard.Margin = new Padding(6);
            roundedPanelStatusCard.Name = "roundedPanelStatusCard";
            roundedPanelStatusCard.Padding = new Padding(14);
            roundedPanelStatusCard.TabIndex = 1;
            // 
            // panelStatusChart
            // 
            panelStatusChart.BackColor = Color.White;
            panelStatusChart.Dock = DockStyle.Fill;
            panelStatusChart.Name = "panelStatusChart";
            panelStatusChart.TabIndex = 0;
            panelStatusChart.Paint += PanelStatusChart_Paint;
            panelStatusChart.MouseMove += PanelStatusChart_MouseMove;
            panelStatusChart.MouseLeave += ChartPanel_MouseLeave;
            panelStatusChart.Resize += ChartPanel_Resize;
            panelStatusChart.MouseClick += PanelStatusChart_MouseClick;
            // 
            // roundedPanelHeatmapCard
            // 
            roundedPanelHeatmapCard.BackColor = Color.White;
            roundedPanelHeatmapCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelHeatmapCard.Controls.Add(panelHeatmapChart);
            roundedPanelHeatmapCard.CornerRadius = 14;
            roundedPanelHeatmapCard.Dock = DockStyle.Fill;
            roundedPanelHeatmapCard.Margin = new Padding(6);
            roundedPanelHeatmapCard.Name = "roundedPanelHeatmapCard";
            roundedPanelHeatmapCard.Padding = new Padding(14);
            roundedPanelHeatmapCard.TabIndex = 2;
            // 
            // panelHeatmapChart
            // 
            panelHeatmapChart.BackColor = Color.White;
            panelHeatmapChart.Dock = DockStyle.Fill;
            panelHeatmapChart.Name = "panelHeatmapChart";
            panelHeatmapChart.TabIndex = 0;
            panelHeatmapChart.Paint += PanelHeatmapChart_Paint;
            panelHeatmapChart.MouseMove += TrendChart_MouseMove;
            panelHeatmapChart.MouseLeave += ChartPanel_MouseLeave;
            panelHeatmapChart.Resize += ChartPanel_Resize;
            // 
            // roundedPanelMatchTrendCard
            // 
            roundedPanelMatchTrendCard.BackColor = Color.White;
            roundedPanelMatchTrendCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelMatchTrendCard.Controls.Add(panelMatchTrendChart);
            roundedPanelMatchTrendCard.CornerRadius = 14;
            roundedPanelMatchTrendCard.Dock = DockStyle.Fill;
            roundedPanelMatchTrendCard.Margin = new Padding(6);
            roundedPanelMatchTrendCard.Name = "roundedPanelMatchTrendCard";
            roundedPanelMatchTrendCard.Padding = new Padding(14);
            roundedPanelMatchTrendCard.TabIndex = 3;
            // 
            // panelMatchTrendChart
            // 
            panelMatchTrendChart.BackColor = Color.White;
            panelMatchTrendChart.Dock = DockStyle.Fill;
            panelMatchTrendChart.Name = "panelMatchTrendChart";
            panelMatchTrendChart.TabIndex = 0;
            panelMatchTrendChart.Paint += PanelMatchTrendChart_Paint;
            panelMatchTrendChart.MouseMove += TrendChart_MouseMove;
            panelMatchTrendChart.MouseLeave += ChartPanel_MouseLeave;
            panelMatchTrendChart.Resize += ChartPanel_Resize;
            // 
            // roundedPanelSwipeTrendCard
            // 
            roundedPanelSwipeTrendCard.BackColor = Color.White;
            roundedPanelSwipeTrendCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelSwipeTrendCard.Controls.Add(panelSwipeTrendChart);
            roundedPanelSwipeTrendCard.CornerRadius = 14;
            roundedPanelSwipeTrendCard.Dock = DockStyle.Fill;
            roundedPanelSwipeTrendCard.Margin = new Padding(6);
            roundedPanelSwipeTrendCard.Name = "roundedPanelSwipeTrendCard";
            roundedPanelSwipeTrendCard.Padding = new Padding(14);
            roundedPanelSwipeTrendCard.TabIndex = 4;
            // 
            // panelSwipeTrendChart
            // 
            panelSwipeTrendChart.BackColor = Color.White;
            panelSwipeTrendChart.Dock = DockStyle.Fill;
            panelSwipeTrendChart.Name = "panelSwipeTrendChart";
            panelSwipeTrendChart.TabIndex = 0;
            panelSwipeTrendChart.Paint += PanelSwipeTrendChart_Paint;
            panelSwipeTrendChart.MouseMove += TrendChart_MouseMove;
            panelSwipeTrendChart.MouseLeave += ChartPanel_MouseLeave;
            panelSwipeTrendChart.Resize += ChartPanel_Resize;
            // 
            // roundedPanelInterestsCard
            // 
            roundedPanelInterestsCard.BackColor = Color.White;
            roundedPanelInterestsCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelInterestsCard.Controls.Add(panelInterestsChart);
            roundedPanelInterestsCard.CornerRadius = 14;
            roundedPanelInterestsCard.Dock = DockStyle.Fill;
            roundedPanelInterestsCard.Margin = new Padding(6);
            roundedPanelInterestsCard.Name = "roundedPanelInterestsCard";
            roundedPanelInterestsCard.Padding = new Padding(14);
            roundedPanelInterestsCard.TabIndex = 5;
            // 
            // panelInterestsChart
            // 
            panelInterestsChart.BackColor = Color.White;
            panelInterestsChart.Dock = DockStyle.Fill;
            panelInterestsChart.Name = "panelInterestsChart";
            panelInterestsChart.TabIndex = 0;
            panelInterestsChart.Paint += PanelInterestsChart_Paint;
            panelInterestsChart.MouseMove += TrendChart_MouseMove;
            panelInterestsChart.MouseLeave += ChartPanel_MouseLeave;
            panelInterestsChart.Resize += ChartPanel_Resize;
            // 
            // panelChurnArea
            // 
            panelChurnArea.BackColor = Color.FromArgb(255, 248, 245);
            panelChurnArea.Controls.Add(roundedPanelChurnCard);
            panelChurnArea.Dock = DockStyle.Top;
            panelChurnArea.Location = new Point(26, 1192);
            panelChurnArea.Name = "panelChurnArea";
            panelChurnArea.Padding = new Padding(6);
            panelChurnArea.Size = new Size(1048, 628);
            panelChurnArea.TabIndex = 4;
            panelChurnArea.Visible = false;
            // 
            // roundedPanelChurnCard
            // 
            roundedPanelChurnCard.BackColor = Color.White;
            roundedPanelChurnCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelChurnCard.Controls.Add(flowLayoutPanelChurnEvaluation);
            roundedPanelChurnCard.Controls.Add(tableLayoutPanelChurn);
            roundedPanelChurnCard.Controls.Add(panelRiskLevels);
            roundedPanelChurnCard.Controls.Add(panelChurnHeader);
            roundedPanelChurnCard.CornerRadius = 14;
            roundedPanelChurnCard.Dock = DockStyle.Fill;
            roundedPanelChurnCard.Location = new Point(6, 6);
            roundedPanelChurnCard.Name = "roundedPanelChurnCard";
            roundedPanelChurnCard.Padding = new Padding(16);
            roundedPanelChurnCard.Size = new Size(1036, 616);
            roundedPanelChurnCard.TabIndex = 0;
            // 
            // flowLayoutPanelChurnEvaluation
            // 
            flowLayoutPanelChurnEvaluation.BackColor = Color.White;
            flowLayoutPanelChurnEvaluation.Controls.Add(labelAccuracy);
            flowLayoutPanelChurnEvaluation.Controls.Add(labelAreaUnderCurve);
            flowLayoutPanelChurnEvaluation.Controls.Add(labelF1Score);
            flowLayoutPanelChurnEvaluation.Dock = DockStyle.Top;
            flowLayoutPanelChurnEvaluation.Location = new Point(16, 540);
            flowLayoutPanelChurnEvaluation.Name = "flowLayoutPanelChurnEvaluation";
            flowLayoutPanelChurnEvaluation.Padding = new Padding(0, 12, 0, 0);
            flowLayoutPanelChurnEvaluation.Size = new Size(1004, 44);
            flowLayoutPanelChurnEvaluation.TabIndex = 3;
            // 
            // labelAccuracy
            // 
            labelAccuracy.AutoSize = true;
            labelAccuracy.BackColor = Color.FromArgb(253, 240, 244);
            labelAccuracy.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelAccuracy.ForeColor = Color.FromArgb(100, 80, 88);
            labelAccuracy.Margin = new Padding(0, 0, 10, 0);
            labelAccuracy.Name = "labelAccuracy";
            labelAccuracy.Padding = new Padding(8, 4, 8, 4);
            labelAccuracy.TabIndex = 0;
            labelAccuracy.Text = "Accuracy –";
            // 
            // labelAreaUnderCurve
            // 
            labelAreaUnderCurve.AutoSize = true;
            labelAreaUnderCurve.BackColor = Color.FromArgb(253, 240, 244);
            labelAreaUnderCurve.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelAreaUnderCurve.ForeColor = Color.FromArgb(100, 80, 88);
            labelAreaUnderCurve.Margin = new Padding(0, 0, 10, 0);
            labelAreaUnderCurve.Name = "labelAreaUnderCurve";
            labelAreaUnderCurve.Padding = new Padding(8, 4, 8, 4);
            labelAreaUnderCurve.TabIndex = 1;
            labelAreaUnderCurve.Text = "AUC –";
            // 
            // labelF1Score
            // 
            labelF1Score.AutoSize = true;
            labelF1Score.BackColor = Color.FromArgb(253, 240, 244);
            labelF1Score.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelF1Score.ForeColor = Color.FromArgb(100, 80, 88);
            labelF1Score.Margin = new Padding(0, 0, 10, 0);
            labelF1Score.Name = "labelF1Score";
            labelF1Score.Padding = new Padding(8, 4, 8, 4);
            labelF1Score.TabIndex = 2;
            labelF1Score.Text = "F1 score –";
            // 
            // tableLayoutPanelChurn
            // 
            tableLayoutPanelChurn.BackColor = Color.White;
            tableLayoutPanelChurn.ColumnCount = 2;
            tableLayoutPanelChurn.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tableLayoutPanelChurn.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tableLayoutPanelChurn.Controls.Add(dataGridViewRisk, 0, 0);
            tableLayoutPanelChurn.Controls.Add(panelWarningSigns, 1, 0);
            tableLayoutPanelChurn.Dock = DockStyle.Top;
            tableLayoutPanelChurn.Location = new Point(16, 210);
            tableLayoutPanelChurn.Name = "tableLayoutPanelChurn";
            tableLayoutPanelChurn.RowCount = 1;
            tableLayoutPanelChurn.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelChurn.Size = new Size(1004, 330);
            tableLayoutPanelChurn.TabIndex = 2;
            // 
            // dataGridViewRisk
            // 
            dataGridViewRisk.AllowUserToAddRows = false;
            dataGridViewRisk.AllowUserToDeleteRows = false;
            dataGridViewRisk.AllowUserToResizeRows = false;
            dataGridViewRisk.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewRisk.BackgroundColor = Color.White;
            dataGridViewRisk.BorderStyle = BorderStyle.None;
            dataGridViewRisk.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewRisk.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            riskHeaderCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            riskHeaderCellStyle.BackColor = Color.FromArgb(253, 240, 244);
            riskHeaderCellStyle.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            riskHeaderCellStyle.ForeColor = Color.FromArgb(139, 30, 63);
            riskHeaderCellStyle.Padding = new Padding(10, 0, 0, 0);
            riskHeaderCellStyle.SelectionBackColor = Color.FromArgb(253, 240, 244);
            riskHeaderCellStyle.SelectionForeColor = Color.FromArgb(139, 30, 63);
            dataGridViewRisk.ColumnHeadersDefaultCellStyle = riskHeaderCellStyle;
            dataGridViewRisk.ColumnHeadersHeight = 48;
            dataGridViewRisk.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewRisk.Columns.AddRange(new DataGridViewColumn[] { columnRiskUsername, columnRiskLevel, columnRiskLastActive, columnRiskReason });
            riskRowCellStyle.BackColor = Color.White;
            riskRowCellStyle.Font = new Font("Segoe UI", 9.6F, FontStyle.Regular, GraphicsUnit.Point, 0);
            riskRowCellStyle.ForeColor = Color.FromArgb(40, 30, 35);
            riskRowCellStyle.Padding = new Padding(10, 0, 0, 0);
            riskRowCellStyle.SelectionBackColor = Color.FromArgb(250, 228, 234);
            riskRowCellStyle.SelectionForeColor = Color.FromArgb(40, 30, 35);
            dataGridViewRisk.DefaultCellStyle = riskRowCellStyle;
            riskAlternatingRowCellStyle.BackColor = Color.FromArgb(253, 249, 250);
            riskAlternatingRowCellStyle.SelectionBackColor = Color.FromArgb(250, 228, 234);
            riskAlternatingRowCellStyle.SelectionForeColor = Color.FromArgb(40, 30, 35);
            dataGridViewRisk.AlternatingRowsDefaultCellStyle = riskAlternatingRowCellStyle;
            dataGridViewRisk.Dock = DockStyle.Fill;
            dataGridViewRisk.EnableHeadersVisualStyles = false;
            dataGridViewRisk.GridColor = Color.FromArgb(240, 225, 230);
            dataGridViewRisk.Location = new Point(0, 0);
            dataGridViewRisk.Margin = new Padding(0, 0, 6, 0);
            dataGridViewRisk.MultiSelect = false;
            dataGridViewRisk.Name = "dataGridViewRisk";
            dataGridViewRisk.ReadOnly = true;
            dataGridViewRisk.RowHeadersVisible = false;
            dataGridViewRisk.RowTemplate.Height = 46;
            dataGridViewRisk.ScrollBars = ScrollBars.Vertical;
            dataGridViewRisk.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewRisk.Size = new Size(616, 330);
            dataGridViewRisk.TabIndex = 0;
            dataGridViewRisk.CellPainting += DataGridViewRisk_CellPainting;
            // 
            // columnRiskUsername
            // 
            columnRiskUsername.FillWeight = 110F;
            columnRiskUsername.HeaderText = "Username";
            columnRiskUsername.Name = "columnRiskUsername";
            columnRiskUsername.ReadOnly = true;
            columnRiskUsername.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // columnRiskLevel
            // 
            columnRiskLevel.FillWeight = 150F;
            columnRiskLevel.HeaderText = "Risk of leaving";
            columnRiskLevel.Name = "columnRiskLevel";
            columnRiskLevel.ReadOnly = true;
            columnRiskLevel.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // columnRiskLastActive
            // 
            columnRiskLastActive.FillWeight = 100F;
            columnRiskLastActive.HeaderText = "Last active";
            columnRiskLastActive.Name = "columnRiskLastActive";
            columnRiskLastActive.ReadOnly = true;
            columnRiskLastActive.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // columnRiskReason
            // 
            columnRiskReason.FillWeight = 240F;
            columnRiskReason.HeaderText = "Main reason";
            columnRiskReason.Name = "columnRiskReason";
            columnRiskReason.ReadOnly = true;
            columnRiskReason.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // panelWarningSigns
            // 
            panelWarningSigns.BackColor = Color.White;
            panelWarningSigns.Dock = DockStyle.Fill;
            panelWarningSigns.Location = new Point(628, 0);
            panelWarningSigns.Margin = new Padding(6, 0, 0, 0);
            panelWarningSigns.Name = "panelWarningSigns";
            panelWarningSigns.Size = new Size(376, 330);
            panelWarningSigns.TabIndex = 1;
            panelWarningSigns.Paint += PanelWarningSigns_Paint;
            panelWarningSigns.Resize += ChartPanel_Resize;
            // 
            // panelRiskLevels
            // 
            panelRiskLevels.BackColor = Color.White;
            panelRiskLevels.Dock = DockStyle.Top;
            panelRiskLevels.Location = new Point(16, 90);
            panelRiskLevels.Name = "panelRiskLevels";
            panelRiskLevels.Size = new Size(1004, 136);
            panelRiskLevels.TabIndex = 1;
            panelRiskLevels.Paint += PanelRiskLevels_Paint;
            panelRiskLevels.Resize += ChartPanel_Resize;
            // 
            // panelChurnHeader
            // 
            panelChurnHeader.BackColor = Color.White;
            panelChurnHeader.Controls.Add(labelChurnTitle);
            panelChurnHeader.Controls.Add(labelChurnSubtitle);
            panelChurnHeader.Controls.Add(labelChurnLastRun);
            panelChurnHeader.Controls.Add(buttonRetrainChurn);
            panelChurnHeader.Dock = DockStyle.Top;
            panelChurnHeader.Location = new Point(16, 16);
            panelChurnHeader.Name = "panelChurnHeader";
            panelChurnHeader.Size = new Size(1004, 74);
            panelChurnHeader.TabIndex = 0;
            // 
            // labelChurnTitle
            // 
            labelChurnTitle.AutoSize = true;
            labelChurnTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelChurnTitle.ForeColor = Color.FromArgb(40, 30, 35);
            labelChurnTitle.Location = new Point(0, 5);
            labelChurnTitle.Name = "labelChurnTitle";
            labelChurnTitle.TabIndex = 0;
            labelChurnTitle.Text = "Users at risk of leaving";
            // 
            // labelChurnSubtitle
            // 
            labelChurnSubtitle.AutoSize = true;
            labelChurnSubtitle.Font = new Font("Segoe UI", 8.4F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelChurnSubtitle.ForeColor = Color.FromArgb(130, 100, 112);
            labelChurnSubtitle.Location = new Point(2, 46);
            labelChurnSubtitle.Name = "labelChurnSubtitle";
            labelChurnSubtitle.TabIndex = 1;
            labelChurnSubtitle.Text = "Predicted by logistic regression (ML.NET)";
            // 
            // labelChurnLastRun
            // 
            labelChurnLastRun.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelChurnLastRun.Font = new Font("Segoe UI", 8.4F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelChurnLastRun.ForeColor = Color.FromArgb(130, 100, 112);
            labelChurnLastRun.Location = new Point(690, 7);
            labelChurnLastRun.Name = "labelChurnLastRun";
            labelChurnLastRun.Size = new Size(186, 22);
            labelChurnLastRun.TabIndex = 2;
            labelChurnLastRun.Text = "Last trained –";
            labelChurnLastRun.TextAlign = ContentAlignment.MiddleRight;
            // 
            // buttonRetrainChurn
            // 
            buttonRetrainChurn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonRetrainChurn.BackColor = Color.FromArgb(253, 240, 244);
            buttonRetrainChurn.BorderColor = Color.FromArgb(176, 86, 112);
            buttonRetrainChurn.CornerRadius = 10;
            buttonRetrainChurn.FlatStyle = FlatStyle.Flat;
            buttonRetrainChurn.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRetrainChurn.ForeColor = Color.FromArgb(139, 30, 63);
            buttonRetrainChurn.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonRetrainChurn.IconText = "\uE72C";
            buttonRetrainChurn.Location = new Point(890, 0);
            buttonRetrainChurn.Name = "buttonRetrainChurn";
            buttonRetrainChurn.Size = new Size(114, 36);
            buttonRetrainChurn.TabIndex = 3;
            buttonRetrainChurn.Text = "Retrain";
            buttonRetrainChurn.UseVisualStyleBackColor = false;
            buttonRetrainChurn.Click += ButtonRetrainChurn_Click;
            // 
            // panelMembersArea
            // 
            panelMembersArea.BackColor = Color.FromArgb(255, 248, 245);
            panelMembersArea.Controls.Add(roundedPanelMembersCard);
            panelMembersArea.Dock = DockStyle.Top;
            panelMembersArea.Location = new Point(26, 698);
            panelMembersArea.Name = "panelMembersArea";
            panelMembersArea.Padding = new Padding(6);
            panelMembersArea.Size = new Size(1048, 420);
            panelMembersArea.TabIndex = 2;
            panelMembersArea.Visible = false;
            // 
            // roundedPanelMembersCard
            // 
            roundedPanelMembersCard.BackColor = Color.White;
            roundedPanelMembersCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelMembersCard.Controls.Add(dataGridViewMembers);
            roundedPanelMembersCard.Controls.Add(panelMembersHeader);
            roundedPanelMembersCard.CornerRadius = 14;
            roundedPanelMembersCard.Dock = DockStyle.Fill;
            roundedPanelMembersCard.Location = new Point(6, 6);
            roundedPanelMembersCard.Name = "roundedPanelMembersCard";
            roundedPanelMembersCard.Padding = new Padding(16);
            roundedPanelMembersCard.Size = new Size(1036, 408);
            roundedPanelMembersCard.TabIndex = 0;
            // 
            // dataGridViewMembers
            // 
            dataGridViewMembers.AllowUserToAddRows = false;
            dataGridViewMembers.AllowUserToDeleteRows = false;
            dataGridViewMembers.AllowUserToResizeRows = false;
            dataGridViewMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewMembers.BackgroundColor = Color.White;
            dataGridViewMembers.BorderStyle = BorderStyle.None;
            dataGridViewMembers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewMembers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerCellStyle.BackColor = Color.FromArgb(253, 240, 244);
            headerCellStyle.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerCellStyle.ForeColor = Color.FromArgb(139, 30, 63);
            headerCellStyle.Padding = new Padding(10, 0, 0, 0);
            headerCellStyle.SelectionBackColor = Color.FromArgb(253, 240, 244);
            headerCellStyle.SelectionForeColor = Color.FromArgb(139, 30, 63);
            dataGridViewMembers.ColumnHeadersDefaultCellStyle = headerCellStyle;
            dataGridViewMembers.ColumnHeadersHeight = 48;
            dataGridViewMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewMembers.Columns.AddRange(new DataGridViewColumn[] { columnUsername, columnAge, columnLikes, columnMessages, columnPhotos, columnStatus });
            rowCellStyle.BackColor = Color.White;
            rowCellStyle.Font = new Font("Segoe UI", 9.6F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rowCellStyle.ForeColor = Color.FromArgb(40, 30, 35);
            rowCellStyle.Padding = new Padding(10, 0, 0, 0);
            rowCellStyle.SelectionBackColor = Color.FromArgb(250, 228, 234);
            rowCellStyle.SelectionForeColor = Color.FromArgb(40, 30, 35);
            dataGridViewMembers.DefaultCellStyle = rowCellStyle;
            alternatingRowCellStyle.BackColor = Color.FromArgb(253, 249, 250);
            alternatingRowCellStyle.SelectionBackColor = Color.FromArgb(250, 228, 234);
            alternatingRowCellStyle.SelectionForeColor = Color.FromArgb(40, 30, 35);
            dataGridViewMembers.AlternatingRowsDefaultCellStyle = alternatingRowCellStyle;
            dataGridViewMembers.Dock = DockStyle.Fill;
            dataGridViewMembers.EnableHeadersVisualStyles = false;
            dataGridViewMembers.GridColor = Color.FromArgb(240, 225, 230);
            dataGridViewMembers.Location = new Point(16, 64);
            dataGridViewMembers.MultiSelect = false;
            dataGridViewMembers.Name = "dataGridViewMembers";
            dataGridViewMembers.ReadOnly = true;
            dataGridViewMembers.RowHeadersVisible = false;
            dataGridViewMembers.RowTemplate.Height = 46;
            dataGridViewMembers.ScrollBars = ScrollBars.Vertical;
            dataGridViewMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewMembers.Size = new Size(1004, 328);
            dataGridViewMembers.TabIndex = 1;
            dataGridViewMembers.CellPainting += DataGridViewMembers_CellPainting;
            // 
            // columnUsername
            // 
            columnUsername.FillWeight = 220F;
            columnUsername.HeaderText = "Username";
            columnUsername.Name = "columnUsername";
            columnUsername.ReadOnly = true;
            columnUsername.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // columnAge
            // 
            centredCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            centredCellStyle.Padding = new Padding(0);
            columnAge.DefaultCellStyle = centredCellStyle;
            columnAge.FillWeight = 70F;
            columnAge.HeaderText = "Age";
            columnAge.Name = "columnAge";
            columnAge.ReadOnly = true;
            columnAge.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // columnLikes
            // 
            columnLikes.DefaultCellStyle = centredCellStyle;
            columnLikes.FillWeight = 120F;
            columnLikes.HeaderText = "Likes (30 days)";
            columnLikes.Name = "columnLikes";
            columnLikes.ReadOnly = true;
            columnLikes.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // columnMessages
            // 
            messagesCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            messagesCellStyle.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            messagesCellStyle.Padding = new Padding(0);
            columnMessages.DefaultCellStyle = messagesCellStyle;
            columnMessages.FillWeight = 140F;
            columnMessages.HeaderText = "Messages (30 days)";
            columnMessages.Name = "columnMessages";
            columnMessages.ReadOnly = true;
            columnMessages.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // columnPhotos
            // 
            columnPhotos.DefaultCellStyle = centredCellStyle;
            columnPhotos.FillWeight = 80F;
            columnPhotos.HeaderText = "Photos";
            columnPhotos.Name = "columnPhotos";
            columnPhotos.ReadOnly = true;
            columnPhotos.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // columnStatus
            // 
            columnStatus.FillWeight = 120F;
            columnStatus.HeaderText = "Status";
            columnStatus.Name = "columnStatus";
            columnStatus.ReadOnly = true;
            columnStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // panelMembersHeader
            // 
            panelMembersHeader.BackColor = Color.White;
            panelMembersHeader.Controls.Add(labelMembersTitle);
            panelMembersHeader.Controls.Add(buttonCloseMembers);
            panelMembersHeader.Dock = DockStyle.Top;
            panelMembersHeader.Location = new Point(16, 16);
            panelMembersHeader.Name = "panelMembersHeader";
            panelMembersHeader.Size = new Size(1004, 48);
            panelMembersHeader.TabIndex = 0;
            // 
            // labelMembersTitle
            // 
            labelMembersTitle.AutoSize = true;
            labelMembersTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMembersTitle.ForeColor = Color.FromArgb(40, 30, 35);
            labelMembersTitle.Location = new Point(0, 4);
            labelMembersTitle.Name = "labelMembersTitle";
            labelMembersTitle.TabIndex = 0;
            labelMembersTitle.Text = "Group members";
            // 
            // buttonCloseMembers
            // 
            buttonCloseMembers.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCloseMembers.BackColor = Color.FromArgb(253, 240, 244);
            buttonCloseMembers.BorderColor = Color.FromArgb(176, 86, 112);
            buttonCloseMembers.CornerRadius = 10;
            buttonCloseMembers.FlatStyle = FlatStyle.Flat;
            buttonCloseMembers.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCloseMembers.ForeColor = Color.FromArgb(139, 30, 63);
            buttonCloseMembers.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonCloseMembers.IconText = "";
            buttonCloseMembers.Location = new Point(890, 0);
            buttonCloseMembers.Name = "buttonCloseMembers";
            buttonCloseMembers.Size = new Size(114, 36);
            buttonCloseMembers.TabIndex = 1;
            buttonCloseMembers.Text = "Close";
            buttonCloseMembers.UseVisualStyleBackColor = false;
            buttonCloseMembers.Click += ButtonCloseMembers_Click;
            // 
            // panelGroupsArea
            // 
            panelGroupsArea.BackColor = Color.FromArgb(255, 248, 245);
            panelGroupsArea.Controls.Add(roundedPanelGroupsCard);
            panelGroupsArea.Dock = DockStyle.Top;
            panelGroupsArea.Location = new Point(26, 106);
            panelGroupsArea.Name = "panelGroupsArea";
            panelGroupsArea.Padding = new Padding(6);
            panelGroupsArea.Size = new Size(1048, 624);
            panelGroupsArea.TabIndex = 1;
            // 
            // roundedPanelGroupsCard
            // 
            roundedPanelGroupsCard.BackColor = Color.White;
            roundedPanelGroupsCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelGroupsCard.Controls.Add(flowLayoutPanelEvaluation);
            roundedPanelGroupsCard.Controls.Add(tableLayoutPanelGroupCharts);
            roundedPanelGroupsCard.Controls.Add(panelGroupsChart);
            roundedPanelGroupsCard.Controls.Add(panelGroupsHeader);
            roundedPanelGroupsCard.CornerRadius = 14;
            roundedPanelGroupsCard.Dock = DockStyle.Fill;
            roundedPanelGroupsCard.Location = new Point(6, 6);
            roundedPanelGroupsCard.Name = "roundedPanelGroupsCard";
            roundedPanelGroupsCard.Padding = new Padding(16);
            roundedPanelGroupsCard.Size = new Size(1036, 612);
            roundedPanelGroupsCard.TabIndex = 0;
            // 
            // flowLayoutPanelEvaluation
            // 
            flowLayoutPanelEvaluation.BackColor = Color.White;
            flowLayoutPanelEvaluation.Controls.Add(labelDaviesBouldin);
            flowLayoutPanelEvaluation.Controls.Add(labelAverageDistance);
            flowLayoutPanelEvaluation.Dock = DockStyle.Top;
            flowLayoutPanelEvaluation.Location = new Point(16, 520);
            flowLayoutPanelEvaluation.Name = "flowLayoutPanelEvaluation";
            flowLayoutPanelEvaluation.Padding = new Padding(0, 12, 0, 0);
            flowLayoutPanelEvaluation.Size = new Size(1004, 44);
            flowLayoutPanelEvaluation.TabIndex = 3;
            // 
            // labelDaviesBouldin
            // 
            labelDaviesBouldin.AutoSize = true;
            labelDaviesBouldin.BackColor = Color.FromArgb(253, 240, 244);
            labelDaviesBouldin.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDaviesBouldin.ForeColor = Color.FromArgb(100, 80, 88);
            labelDaviesBouldin.Margin = new Padding(0, 0, 10, 0);
            labelDaviesBouldin.Name = "labelDaviesBouldin";
            labelDaviesBouldin.Padding = new Padding(8, 4, 8, 4);
            labelDaviesBouldin.TabIndex = 0;
            labelDaviesBouldin.Text = "Davies-Bouldin index –";
            // 
            // labelAverageDistance
            // 
            labelAverageDistance.AutoSize = true;
            labelAverageDistance.BackColor = Color.FromArgb(253, 240, 244);
            labelAverageDistance.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelAverageDistance.ForeColor = Color.FromArgb(100, 80, 88);
            labelAverageDistance.Margin = new Padding(0, 0, 10, 0);
            labelAverageDistance.Name = "labelAverageDistance";
            labelAverageDistance.Padding = new Padding(8, 4, 8, 4);
            labelAverageDistance.TabIndex = 1;
            labelAverageDistance.Text = "Average distance to centre –";
            // 
            // tableLayoutPanelGroupCharts
            // 
            tableLayoutPanelGroupCharts.BackColor = Color.White;
            tableLayoutPanelGroupCharts.ColumnCount = 2;
            tableLayoutPanelGroupCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelGroupCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelGroupCharts.Controls.Add(panelScatterChart, 0, 0);
            tableLayoutPanelGroupCharts.Controls.Add(panelComparisonChart, 1, 0);
            tableLayoutPanelGroupCharts.Dock = DockStyle.Top;
            tableLayoutPanelGroupCharts.Location = new Point(16, 230);
            tableLayoutPanelGroupCharts.Name = "tableLayoutPanelGroupCharts";
            tableLayoutPanelGroupCharts.RowCount = 1;
            tableLayoutPanelGroupCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelGroupCharts.Size = new Size(1004, 290);
            tableLayoutPanelGroupCharts.TabIndex = 2;
            // 
            // panelScatterChart
            // 
            panelScatterChart.BackColor = Color.White;
            panelScatterChart.Dock = DockStyle.Fill;
            panelScatterChart.Location = new Point(0, 12);
            panelScatterChart.Margin = new Padding(0, 12, 6, 0);
            panelScatterChart.Name = "panelScatterChart";
            panelScatterChart.Size = new Size(496, 278);
            panelScatterChart.TabIndex = 0;
            panelScatterChart.Paint += PanelScatterChart_Paint;
            panelScatterChart.MouseLeave += ChartPanel_MouseLeave;
            panelScatterChart.MouseMove += PanelScatterChart_MouseMove;
            panelScatterChart.Resize += ChartPanel_Resize;
            // 
            // panelComparisonChart
            // 
            panelComparisonChart.BackColor = Color.White;
            panelComparisonChart.Dock = DockStyle.Fill;
            panelComparisonChart.Location = new Point(508, 12);
            panelComparisonChart.Margin = new Padding(6, 12, 0, 0);
            panelComparisonChart.Name = "panelComparisonChart";
            panelComparisonChart.Size = new Size(496, 278);
            panelComparisonChart.TabIndex = 1;
            panelComparisonChart.Paint += PanelComparisonChart_Paint;
            panelComparisonChart.MouseLeave += ChartPanel_MouseLeave;
            panelComparisonChart.MouseMove += PanelComparisonChart_MouseMove;
            panelComparisonChart.Resize += ChartPanel_Resize;
            // 
            // panelGroupsChart
            // 
            panelGroupsChart.BackColor = Color.White;
            panelGroupsChart.Dock = DockStyle.Top;
            panelGroupsChart.Location = new Point(16, 80);
            panelGroupsChart.Name = "panelGroupsChart";
            panelGroupsChart.Size = new Size(1004, 172);
            panelGroupsChart.TabIndex = 1;
            panelGroupsChart.Paint += PanelGroupsChart_Paint;
            panelGroupsChart.MouseClick += PanelGroupsChart_MouseClick;
            panelGroupsChart.MouseMove += PanelGroupsChart_MouseMove;
            panelGroupsChart.Resize += ChartPanel_Resize;
            // 
            // panelGroupsHeader
            // 
            panelGroupsHeader.BackColor = Color.White;
            panelGroupsHeader.Controls.Add(labelGroupsTitle);
            panelGroupsHeader.Controls.Add(labelGroupsSubtitle);
            panelGroupsHeader.Controls.Add(labelLastRun);
            panelGroupsHeader.Controls.Add(roundedPanelGroupCount);
            panelGroupsHeader.Controls.Add(buttonRerunGroups);
            panelGroupsHeader.Dock = DockStyle.Top;
            panelGroupsHeader.Location = new Point(16, 16);
            panelGroupsHeader.Name = "panelGroupsHeader";
            panelGroupsHeader.Size = new Size(1004, 74);
            panelGroupsHeader.TabIndex = 0;
            // 
            // labelGroupsTitle
            // 
            labelGroupsTitle.AutoSize = true;
            labelGroupsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelGroupsTitle.ForeColor = Color.FromArgb(40, 30, 35);
            labelGroupsTitle.Location = new Point(0, 5);
            labelGroupsTitle.Name = "labelGroupsTitle";
            labelGroupsTitle.TabIndex = 0;
            labelGroupsTitle.Text = "User groups";
            // 
            // labelGroupsSubtitle
            // 
            labelGroupsSubtitle.AutoSize = true;
            labelGroupsSubtitle.Font = new Font("Segoe UI", 8.4F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelGroupsSubtitle.ForeColor = Color.FromArgb(130, 100, 112);
            labelGroupsSubtitle.Location = new Point(2, 46);
            labelGroupsSubtitle.Name = "labelGroupsSubtitle";
            labelGroupsSubtitle.TabIndex = 1;
            labelGroupsSubtitle.Text = "Users grouped by engagement using K-Means clustering";
            // 
            // labelLastRun
            // 
            labelLastRun.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelLastRun.Font = new Font("Segoe UI", 8.4F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelLastRun.ForeColor = Color.FromArgb(130, 100, 112);
            labelLastRun.Location = new Point(550, 7);
            labelLastRun.Name = "labelLastRun";
            labelLastRun.Size = new Size(180, 22);
            labelLastRun.TabIndex = 2;
            labelLastRun.Text = "Last run –";
            labelLastRun.TextAlign = ContentAlignment.MiddleRight;
            // 
            // roundedPanelGroupCount
            // 
            roundedPanelGroupCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            roundedPanelGroupCount.BackColor = Color.White;
            roundedPanelGroupCount.BorderColor = Color.FromArgb(176, 86, 112);
            roundedPanelGroupCount.Controls.Add(labelGroupCount);
            roundedPanelGroupCount.Controls.Add(panelGroupCountDivider);
            roundedPanelGroupCount.Controls.Add(labelGroupCountValue);
            roundedPanelGroupCount.Controls.Add(labelGroupCountArrow);
            roundedPanelGroupCount.CornerRadius = 10;
            roundedPanelGroupCount.Cursor = Cursors.Hand;
            roundedPanelGroupCount.Location = new Point(744, 0);
            roundedPanelGroupCount.Name = "roundedPanelGroupCount";
            roundedPanelGroupCount.Size = new Size(134, 36);
            roundedPanelGroupCount.TabIndex = 3;
            roundedPanelGroupCount.Click += GroupCountBox_Click;
            // 
            // labelGroupCount
            // 
            labelGroupCount.BackColor = Color.Transparent;
            labelGroupCount.Cursor = Cursors.Hand;
            labelGroupCount.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelGroupCount.ForeColor = Color.FromArgb(139, 30, 63);
            labelGroupCount.Location = new Point(6, 2);
            labelGroupCount.Name = "labelGroupCount";
            labelGroupCount.Size = new Size(64, 32);
            labelGroupCount.TabIndex = 0;
            labelGroupCount.Text = "Groups";
            labelGroupCount.TextAlign = ContentAlignment.MiddleCenter;
            labelGroupCount.Click += GroupCountBox_Click;
            // 
            // panelGroupCountDivider
            // 
            panelGroupCountDivider.BackColor = Color.FromArgb(176, 86, 112);
            panelGroupCountDivider.Location = new Point(72, 8);
            panelGroupCountDivider.Name = "panelGroupCountDivider";
            panelGroupCountDivider.Size = new Size(1, 20);
            panelGroupCountDivider.TabIndex = 1;
            // 
            // labelGroupCountValue
            // 
            labelGroupCountValue.BackColor = Color.Transparent;
            labelGroupCountValue.Cursor = Cursors.Hand;
            labelGroupCountValue.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelGroupCountValue.ForeColor = Color.FromArgb(139, 30, 63);
            labelGroupCountValue.Location = new Point(78, 2);
            labelGroupCountValue.Name = "labelGroupCountValue";
            labelGroupCountValue.Size = new Size(24, 32);
            labelGroupCountValue.TabIndex = 2;
            labelGroupCountValue.Text = "3";
            labelGroupCountValue.TextAlign = ContentAlignment.MiddleCenter;
            labelGroupCountValue.Click += GroupCountBox_Click;
            // 
            // labelGroupCountArrow
            // 
            labelGroupCountArrow.BackColor = Color.Transparent;
            labelGroupCountArrow.Cursor = Cursors.Hand;
            labelGroupCountArrow.Font = new Font("Segoe MDL2 Assets", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelGroupCountArrow.ForeColor = Color.FromArgb(139, 30, 63);
            labelGroupCountArrow.Location = new Point(102, 2);
            labelGroupCountArrow.Name = "labelGroupCountArrow";
            labelGroupCountArrow.Size = new Size(24, 32);
            labelGroupCountArrow.TabIndex = 3;
            labelGroupCountArrow.Text = "\uE70D";
            labelGroupCountArrow.TextAlign = ContentAlignment.MiddleCenter;
            labelGroupCountArrow.Click += GroupCountBox_Click;
            // 
            // contextMenuGroupCount
            // 
            contextMenuGroupCount.BackColor = Color.White;
            contextMenuGroupCount.Font = new Font("Segoe UI", 9.6F, FontStyle.Regular, GraphicsUnit.Point, 0);
            contextMenuGroupCount.ForeColor = Color.FromArgb(139, 30, 63);
            contextMenuGroupCount.Name = "contextMenuGroupCount";
            contextMenuGroupCount.ShowImageMargin = false;
            contextMenuGroupCount.Size = new Size(134, 4);
            // 
            // buttonRerunGroups
            // 
            buttonRerunGroups.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonRerunGroups.BackColor = Color.FromArgb(253, 240, 244);
            buttonRerunGroups.BorderColor = Color.FromArgb(176, 86, 112);
            buttonRerunGroups.CornerRadius = 10;
            buttonRerunGroups.FlatStyle = FlatStyle.Flat;
            buttonRerunGroups.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRerunGroups.ForeColor = Color.FromArgb(139, 30, 63);
            buttonRerunGroups.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonRerunGroups.IconText = "";
            buttonRerunGroups.Location = new Point(890, 0);
            buttonRerunGroups.Name = "buttonRerunGroups";
            buttonRerunGroups.Size = new Size(114, 36);
            buttonRerunGroups.TabIndex = 5;
            buttonRerunGroups.Text = "Re-run";
            buttonRerunGroups.UseVisualStyleBackColor = false;
            buttonRerunGroups.Click += ButtonRerunGroups_Click;
            // 
            // panelPageHeader
            // 
            panelPageHeader.Controls.Add(labelPageSubtitle);
            panelPageHeader.Controls.Add(labelPageTitle);
            panelPageHeader.Dock = DockStyle.Top;
            panelPageHeader.Location = new Point(26, 20);
            panelPageHeader.Name = "panelPageHeader";
            panelPageHeader.Size = new Size(1048, 86);
            panelPageHeader.TabIndex = 0;
            // 
            // labelPageSubtitle
            // 
            labelPageSubtitle.AutoSize = true;
            labelPageSubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPageSubtitle.ForeColor = Color.FromArgb(130, 100, 112);
            labelPageSubtitle.Location = new Point(4, 50);
            labelPageSubtitle.Name = "labelPageSubtitle";
            labelPageSubtitle.TabIndex = 1;
            labelPageSubtitle.Text = "Machine learning analysis of user engagement and behaviour";
            // 
            // labelPageTitle
            // 
            labelPageTitle.AutoSize = true;
            labelPageTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPageTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelPageTitle.Location = new Point(0, 0);
            labelPageTitle.Name = "labelPageTitle";
            labelPageTitle.TabIndex = 0;
            labelPageTitle.Text = "Insights";
            // 
            // AdminInsightsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1100, 820);
            Controls.Add(panelMain);
            Name = "AdminInsightsForm";
            Text = "Insights - DateConnect";
            panelMain.ResumeLayout(false);
            panelTabs.ResumeLayout(false);
            panelTrendsArea.ResumeLayout(false);
            tableLayoutPanelTrends.ResumeLayout(false);
            roundedPanelRegistrationsCard.ResumeLayout(false);
            roundedPanelRegistrationsCard.PerformLayout();
            flowLayoutPanelRegistrationRange.ResumeLayout(false);
            roundedPanelStatusCard.ResumeLayout(false);
            roundedPanelHeatmapCard.ResumeLayout(false);
            roundedPanelMatchTrendCard.ResumeLayout(false);
            roundedPanelSwipeTrendCard.ResumeLayout(false);
            roundedPanelInterestsCard.ResumeLayout(false);
            panelChurnArea.ResumeLayout(false);
            roundedPanelChurnCard.ResumeLayout(false);
            flowLayoutPanelChurnEvaluation.ResumeLayout(false);
            flowLayoutPanelChurnEvaluation.PerformLayout();
            tableLayoutPanelChurn.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewRisk).EndInit();
            panelChurnHeader.ResumeLayout(false);
            panelChurnHeader.PerformLayout();
            panelMembersArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewMembers).EndInit();
            roundedPanelMembersCard.ResumeLayout(false);
            panelMembersHeader.ResumeLayout(false);
            panelMembersHeader.PerformLayout();
            panelGroupsArea.ResumeLayout(false);
            roundedPanelGroupsCard.ResumeLayout(false);
            flowLayoutPanelEvaluation.ResumeLayout(false);
            flowLayoutPanelEvaluation.PerformLayout();
            tableLayoutPanelGroupCharts.ResumeLayout(false);
            roundedPanelGroupCount.ResumeLayout(false);
            panelGroupsHeader.ResumeLayout(false);
            panelGroupsHeader.PerformLayout();
            panelPageHeader.ResumeLayout(false);
            panelPageHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMain;
        private Panel panelPageHeader;
        private Label labelPageTitle;
        private Label labelPageSubtitle;
        private Panel panelGroupsArea;
        private RoundedPanel roundedPanelGroupsCard;
        private Panel panelGroupsHeader;
        private Label labelGroupsTitle;
        private Label labelGroupsSubtitle;
        private Label labelLastRun;
        private RoundedPanel roundedPanelGroupCount;
        private Label labelGroupCount;
        private Panel panelGroupCountDivider;
        private Label labelGroupCountValue;
        private Label labelGroupCountArrow;
        private ContextMenuStrip contextMenuGroupCount;
        private RoundedButton buttonRerunGroups;
        private Panel panelGroupsChart;
        private TableLayoutPanel tableLayoutPanelGroupCharts;
        private Panel panelScatterChart;
        private Panel panelComparisonChart;
        private FlowLayoutPanel flowLayoutPanelEvaluation;
        private Label labelDaviesBouldin;
        private Label labelAverageDistance;
        private Panel panelMembersArea;
        private RoundedPanel roundedPanelMembersCard;
        private Panel panelMembersHeader;
        private Label labelMembersTitle;
        private RoundedButton buttonCloseMembers;
        private DataGridView dataGridViewMembers;
        private DataGridViewTextBoxColumn columnUsername;
        private DataGridViewTextBoxColumn columnAge;
        private DataGridViewTextBoxColumn columnLikes;
        private DataGridViewTextBoxColumn columnMessages;
        private DataGridViewTextBoxColumn columnPhotos;
        private DataGridViewTextBoxColumn columnStatus;
        private ToolTip toolTipCharts;
        private Panel panelTabs;
        private Label labelTabGroups;
        private Label labelTabChurn;
        private Panel panelTabUnderline;
        private Panel panelTabsLine;
        private Panel panelChurnArea;
        private RoundedPanel roundedPanelChurnCard;
        private Panel panelChurnHeader;
        private Label labelChurnTitle;
        private Label labelChurnSubtitle;
        private Label labelChurnLastRun;
        private RoundedButton buttonRetrainChurn;
        private Panel panelRiskLevels;
        private TableLayoutPanel tableLayoutPanelChurn;
        private DataGridView dataGridViewRisk;
        private DataGridViewTextBoxColumn columnRiskUsername;
        private DataGridViewTextBoxColumn columnRiskLevel;
        private DataGridViewTextBoxColumn columnRiskLastActive;
        private DataGridViewTextBoxColumn columnRiskReason;
        private Panel panelWarningSigns;
        private FlowLayoutPanel flowLayoutPanelChurnEvaluation;
        private Label labelAccuracy;
        private Label labelAreaUnderCurve;
        private Label labelF1Score;
        private Label labelTabTrends;
        private Panel panelTrendsArea;
        private TableLayoutPanel tableLayoutPanelTrends;
        private RoundedPanel roundedPanelRegistrationsCard;
        private FlowLayoutPanel flowLayoutPanelRegistrationRange;
        private RoundedButton buttonRangeWeek;
        private RoundedButton buttonRangeMonth;
        private RoundedButton buttonRangeThreeMonths;
        private RoundedButton buttonRangeAllTime;
        private Panel panelRegistrationsChart;
        private RoundedPanel roundedPanelStatusCard;
        private Panel panelStatusChart;
        private RoundedPanel roundedPanelHeatmapCard;
        private Panel panelHeatmapChart;
        private RoundedPanel roundedPanelMatchTrendCard;
        private Panel panelMatchTrendChart;
        private RoundedPanel roundedPanelSwipeTrendCard;
        private Panel panelSwipeTrendChart;
        private RoundedPanel roundedPanelInterestsCard;
        private Panel panelInterestsChart;
    }
}