namespace DateConnect
{
    partial class ReportsForm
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
            panelHeader = new Panel();
            labelReportsTitle = new Label();
            labelReportsSubtitle = new Label();
            panelTabs = new Panel();
            buttonPending = new RoundedButton();
            buttonReviewed = new RoundedButton();
            buttonAll = new RoundedButton();
            labelSummary = new Label();
            flowLayoutPanelReports = new FlowLayoutPanel();
            panelHeader.SuspendLayout();
            panelTabs.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(255, 248, 245);
            panelHeader.Controls.Add(labelReportsSubtitle);
            panelHeader.Controls.Add(labelReportsTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1100, 104);
            panelHeader.TabIndex = 0;
            // 
            // labelReportsTitle
            // 
            labelReportsTitle.AutoSize = true;
            labelReportsTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelReportsTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelReportsTitle.Location = new Point(24, 18);
            labelReportsTitle.Name = "labelReportsTitle";
            labelReportsTitle.TabIndex = 0;
            labelReportsTitle.Text = "Reports";
            // 
            // labelReportsSubtitle
            // 
            labelReportsSubtitle.AutoSize = true;
            labelReportsSubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelReportsSubtitle.ForeColor = Color.FromArgb(130, 100, 112);
            labelReportsSubtitle.Location = new Point(28, 70);
            labelReportsSubtitle.Name = "labelReportsSubtitle";
            labelReportsSubtitle.TabIndex = 1;
            labelReportsSubtitle.Text = "Accounts reported by users. Ban an account or dismiss the report.";
            // 
            // panelTabs
            // 
            panelTabs.BackColor = Color.FromArgb(255, 248, 245);
            panelTabs.Controls.Add(labelSummary);
            panelTabs.Controls.Add(buttonAll);
            panelTabs.Controls.Add(buttonReviewed);
            panelTabs.Controls.Add(buttonPending);
            panelTabs.Dock = DockStyle.Top;
            panelTabs.Location = new Point(0, 104);
            panelTabs.Name = "panelTabs";
            panelTabs.Size = new Size(1100, 64);
            panelTabs.TabIndex = 1;
            // 
            // buttonPending
            // 
            buttonPending.BackColor = Color.FromArgb(139, 30, 63);
            buttonPending.BorderColor = Color.FromArgb(139, 30, 63);
            buttonPending.CornerRadius = 10;
            buttonPending.Cursor = Cursors.Hand;
            buttonPending.FlatStyle = FlatStyle.Flat;
            buttonPending.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonPending.ForeColor = Color.White;
            buttonPending.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonPending.IconText = "";
            buttonPending.Location = new Point(24, 10);
            buttonPending.Name = "buttonPending";
            buttonPending.Size = new Size(150, 42);
            buttonPending.TabIndex = 0;
            buttonPending.Text = "Pending";
            buttonPending.UseVisualStyleBackColor = false;
            buttonPending.Click += ButtonPending_Click;
            // 
            // buttonReviewed
            // 
            buttonReviewed.BackColor = Color.White;
            buttonReviewed.BorderColor = Color.FromArgb(223, 197, 204);
            buttonReviewed.CornerRadius = 10;
            buttonReviewed.Cursor = Cursors.Hand;
            buttonReviewed.FlatStyle = FlatStyle.Flat;
            buttonReviewed.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonReviewed.ForeColor = Color.FromArgb(139, 30, 63);
            buttonReviewed.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonReviewed.IconText = "";
            buttonReviewed.Location = new Point(184, 10);
            buttonReviewed.Name = "buttonReviewed";
            buttonReviewed.Size = new Size(130, 42);
            buttonReviewed.TabIndex = 1;
            buttonReviewed.Text = "Reviewed";
            buttonReviewed.UseVisualStyleBackColor = false;
            buttonReviewed.Click += ButtonReviewed_Click;
            // 
            // buttonAll
            // 
            buttonAll.BackColor = Color.White;
            buttonAll.BorderColor = Color.FromArgb(223, 197, 204);
            buttonAll.CornerRadius = 10;
            buttonAll.Cursor = Cursors.Hand;
            buttonAll.FlatStyle = FlatStyle.Flat;
            buttonAll.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAll.ForeColor = Color.FromArgb(139, 30, 63);
            buttonAll.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonAll.IconText = "";
            buttonAll.Location = new Point(324, 10);
            buttonAll.Name = "buttonAll";
            buttonAll.Size = new Size(90, 42);
            buttonAll.TabIndex = 2;
            buttonAll.Text = "All";
            buttonAll.UseVisualStyleBackColor = false;
            buttonAll.Click += ButtonAll_Click;
            // 
            // labelSummary
            // 
            labelSummary.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelSummary.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSummary.ForeColor = Color.FromArgb(130, 100, 112);
            labelSummary.Location = new Point(676, 20);
            labelSummary.Name = "labelSummary";
            labelSummary.Size = new Size(400, 24);
            labelSummary.TabIndex = 3;
            labelSummary.TextAlign = ContentAlignment.MiddleRight;
            // 
            // flowLayoutPanelReports
            // 
            flowLayoutPanelReports.AutoScroll = true;
            flowLayoutPanelReports.BackColor = Color.FromArgb(255, 248, 245);
            flowLayoutPanelReports.Dock = DockStyle.Fill;
            flowLayoutPanelReports.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelReports.Location = new Point(0, 168);
            flowLayoutPanelReports.Name = "flowLayoutPanelReports";
            flowLayoutPanelReports.Padding = new Padding(24, 4, 24, 24);
            flowLayoutPanelReports.Size = new Size(1100, 652);
            flowLayoutPanelReports.TabIndex = 2;
            flowLayoutPanelReports.WrapContents = false;
            flowLayoutPanelReports.Resize += FlowLayoutPanelReports_Resize;
            // 
            // ReportsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1100, 820);
            Controls.Add(flowLayoutPanelReports);
            Controls.Add(panelTabs);
            Controls.Add(panelHeader);
            Name = "ReportsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reports - DateConnect";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelTabs.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelReportsTitle;
        private Label labelReportsSubtitle;
        private Panel panelTabs;
        private RoundedButton buttonPending;
        private RoundedButton buttonReviewed;
        private RoundedButton buttonAll;
        private Label labelSummary;
        private FlowLayoutPanel flowLayoutPanelReports;
    }
}
