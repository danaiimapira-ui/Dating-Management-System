namespace DateConnect.Forms
{
    partial class GamesForm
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
            buttonGoBack = new RoundedButton();
            buttonHistory = new RoundedButton();
            labelHeaderTitle = new Label();
            panelBody = new Panel();
            flowLayoutPanelContent = new FlowLayoutPanel();
            panelHeader.SuspendLayout();
            panelBody.SuspendLayout();
            SuspendLayout();
            panelHeader.BackColor = Color.FromArgb(128, 0, 32);
            panelHeader.Controls.Add(buttonGoBack);
            panelHeader.Controls.Add(buttonHistory);
            panelHeader.Controls.Add(labelHeaderTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1060, 64);
            panelHeader.TabIndex = 0;
            buttonGoBack.BackColor = Color.FromArgb(128, 0, 32);
            buttonGoBack.BorderColor = Color.FromArgb(196, 120, 140);
            buttonGoBack.CornerRadius = 10;
            buttonGoBack.Cursor = Cursors.Hand;
            buttonGoBack.FlatStyle = FlatStyle.Flat;
            buttonGoBack.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBack.ForeColor = Color.White;
            buttonGoBack.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonGoBack.IconText = "";
            buttonGoBack.Location = new Point(24, 12);
            buttonGoBack.Name = "buttonGoBack";
            buttonGoBack.Size = new Size(140, 40);
            buttonGoBack.TabIndex = 0;
            buttonGoBack.Text = "Go back";
            buttonGoBack.UseVisualStyleBackColor = false;
            buttonGoBack.Click += buttonGoBack_Click;
            buttonHistory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHistory.BackColor = Color.FromArgb(128, 0, 32);
            buttonHistory.BorderColor = Color.FromArgb(196, 120, 140);
            buttonHistory.CornerRadius = 10;
            buttonHistory.Cursor = Cursors.Hand;
            buttonHistory.FlatStyle = FlatStyle.Flat;
            buttonHistory.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonHistory.ForeColor = Color.White;
            buttonHistory.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonHistory.IconText = "";
            buttonHistory.Location = new Point(856, 12);
            buttonHistory.Name = "buttonHistory";
            buttonHistory.Size = new Size(180, 40);
            buttonHistory.TabIndex = 1;
            buttonHistory.Text = "Game history";
            buttonHistory.UseVisualStyleBackColor = false;
            buttonHistory.Click += buttonHistory_Click;
            labelHeaderTitle.Dock = DockStyle.Fill;
            labelHeaderTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelHeaderTitle.ForeColor = Color.White;
            labelHeaderTitle.Location = new Point(0, 0);
            labelHeaderTitle.Name = "labelHeaderTitle";
            labelHeaderTitle.Size = new Size(1060, 64);
            labelHeaderTitle.TabIndex = 2;
            labelHeaderTitle.Text = "Games";
            labelHeaderTitle.TextAlign = ContentAlignment.MiddleCenter;
            panelBody.AutoScroll = true;
            panelBody.BackColor = Color.FromArgb(255, 248, 245);
            panelBody.Controls.Add(flowLayoutPanelContent);
            panelBody.Dock = DockStyle.Fill;
            panelBody.Location = new Point(0, 64);
            panelBody.Name = "panelBody";
            panelBody.Size = new Size(1060, 656);
            panelBody.TabIndex = 1;
            panelBody.Resize += panelBody_Resize;
            flowLayoutPanelContent.AutoSize = true;
            flowLayoutPanelContent.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanelContent.BackColor = Color.FromArgb(255, 248, 245);
            flowLayoutPanelContent.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelContent.Location = new Point(90, 0);
            flowLayoutPanelContent.Name = "flowLayoutPanelContent";
            flowLayoutPanelContent.Padding = new Padding(0, 20, 0, 30);
            flowLayoutPanelContent.Size = new Size(880, 50);
            flowLayoutPanelContent.TabIndex = 0;
            flowLayoutPanelContent.WrapContents = false;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1060, 720);
            Controls.Add(panelBody);
            Controls.Add(panelHeader);
            MinimumSize = new Size(780, 560);
            Name = "GamesForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Games - DateConnect";
            panelHeader.ResumeLayout(false);
            panelBody.ResumeLayout(false);
            panelBody.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private RoundedButton buttonGoBack;
        private RoundedButton buttonHistory;
        private Label labelHeaderTitle;
        private Panel panelBody;
        private FlowLayoutPanel flowLayoutPanelContent;
    }
}
