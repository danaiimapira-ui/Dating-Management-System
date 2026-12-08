namespace DateConnect
{
    partial class BlockedAccountsForm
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
            buttonGoBack = new RoundedButton();
            panelContent = new Panel();
            labelTitle = new Label();
            labelSubtitle = new Label();
            roundedPanelListCard = new RoundedPanel();
            flowLayoutPanelBlocked = new FlowLayoutPanel();
            panelContent.SuspendLayout();
            roundedPanelListCard.SuspendLayout();
            SuspendLayout();
            // 
            // buttonGoBack
            // 
            buttonGoBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonGoBack.BackColor = Color.White;
            buttonGoBack.BorderColor = Color.FromArgb(214, 160, 178);
            buttonGoBack.CornerRadius = 10;
            buttonGoBack.Cursor = Cursors.Hand;
            buttonGoBack.FlatStyle = FlatStyle.Flat;
            buttonGoBack.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBack.ForeColor = Color.FromArgb(139, 30, 63);
            buttonGoBack.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonGoBack.IconText = "";
            buttonGoBack.Location = new Point(916, 20);
            buttonGoBack.Name = "buttonGoBack";
            buttonGoBack.Size = new Size(160, 44);
            buttonGoBack.TabIndex = 1;
            buttonGoBack.Text = "Go back";
            buttonGoBack.UseVisualStyleBackColor = false;
            buttonGoBack.Click += ButtonGoBack_Click;
            // 
            // panelContent
            // 
            panelContent.Anchor = AnchorStyles.None;
            panelContent.BackColor = Color.FromArgb(255, 248, 245);
            panelContent.Controls.Add(roundedPanelListCard);
            panelContent.Controls.Add(labelSubtitle);
            panelContent.Controls.Add(labelTitle);
            panelContent.Location = new Point(100, 60);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(900, 700);
            panelContent.TabIndex = 0;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 25.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelTitle.Location = new Point(0, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(380, 60);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Blocked accounts";
            // 
            // labelSubtitle
            // 
            labelSubtitle.AutoSize = true;
            labelSubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSubtitle.ForeColor = Color.FromArgb(100, 80, 88);
            labelSubtitle.Location = new Point(2, 60);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Size = new Size(560, 25);
            labelSubtitle.TabIndex = 1;
            labelSubtitle.Text = "People you block can't find you, see your profile or message you.";
            // 
            // roundedPanelListCard
            // 
            roundedPanelListCard.BackColor = Color.White;
            roundedPanelListCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelListCard.Controls.Add(flowLayoutPanelBlocked);
            roundedPanelListCard.CornerRadius = 14;
            roundedPanelListCard.Location = new Point(0, 108);
            roundedPanelListCard.Name = "roundedPanelListCard";
            roundedPanelListCard.Padding = new Padding(20, 12, 12, 12);
            roundedPanelListCard.Size = new Size(900, 580);
            roundedPanelListCard.TabIndex = 2;
            // 
            // flowLayoutPanelBlocked
            // 
            flowLayoutPanelBlocked.AutoScroll = true;
            flowLayoutPanelBlocked.BackColor = Color.White;
            flowLayoutPanelBlocked.Dock = DockStyle.Fill;
            flowLayoutPanelBlocked.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelBlocked.Location = new Point(20, 12);
            flowLayoutPanelBlocked.Name = "flowLayoutPanelBlocked";
            flowLayoutPanelBlocked.Size = new Size(868, 556);
            flowLayoutPanelBlocked.TabIndex = 0;
            flowLayoutPanelBlocked.WrapContents = false;
            // 
            // BlockedAccountsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1100, 820);
            Controls.Add(buttonGoBack);
            Controls.Add(panelContent);
            Name = "BlockedAccountsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Blocked accounts - DateConnect";
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            roundedPanelListCard.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private RoundedButton buttonGoBack;
        private Panel panelContent;
        private Label labelTitle;
        private Label labelSubtitle;
        private RoundedPanel roundedPanelListCard;
        private FlowLayoutPanel flowLayoutPanelBlocked;
    }
}
