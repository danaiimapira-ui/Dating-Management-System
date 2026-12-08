namespace DateConnect.Forms
{
    partial class NotificationsForm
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
            labelBell = new Label();
            labelHeaderTitle = new Label();
            panelContent = new Panel();
            labelHeading = new Label();
            labelSubheading = new Label();
            buttonMarkAllRead = new RoundedButton();
            roundedPanelCard = new RoundedPanel();
            buttonTabAll = new RoundedButton();
            buttonTabUnread = new RoundedButton();
            buttonTabMatches = new RoundedButton();
            buttonTabMessages = new RoundedButton();
            labelUnreadCount = new Label();
            panelTabLine = new Panel();
            flowLayoutPanelNotifications = new FlowLayoutPanel();
            panelHeader.SuspendLayout();
            panelContent.SuspendLayout();
            roundedPanelCard.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(128, 0, 32);
            panelHeader.Controls.Add(buttonGoBack);
            panelHeader.Controls.Add(labelBell);
            panelHeader.Controls.Add(labelHeaderTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1060, 64);
            panelHeader.TabIndex = 1;
            // 
            // buttonGoBack
            // 
            buttonGoBack.BackColor = Color.FromArgb(128, 0, 32);
            buttonGoBack.BorderColor = Color.FromArgb(196, 120, 140);
            buttonGoBack.CornerRadius = 8;
            buttonGoBack.DrawSlidersIcon = false;
            buttonGoBack.FlatStyle = FlatStyle.Flat;
            buttonGoBack.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonGoBack.ForeColor = Color.White;
            buttonGoBack.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonGoBack.IconText = "";
            buttonGoBack.Location = new Point(24, 12);
            buttonGoBack.Name = "buttonGoBack";
            buttonGoBack.Size = new Size(48, 40);
            buttonGoBack.TabIndex = 0;
            buttonGoBack.UseVisualStyleBackColor = false;
            buttonGoBack.Click += buttonGoBack_Click;
            // 
            // labelBell
            // 
            labelBell.BackColor = Color.FromArgb(128, 0, 32);
            labelBell.Font = new Font("Segoe MDL2 Assets", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelBell.ForeColor = Color.White;
            labelBell.Location = new Point(396, 9);
            labelBell.Name = "labelBell";
            labelBell.Size = new Size(36, 44);
            labelBell.TabIndex = 1;
            labelBell.Text = "";
            labelBell.TextAlign = ContentAlignment.MiddleCenter;
            labelBell.Click += labelBell_Click;
            // 
            // labelHeaderTitle
            // 
            labelHeaderTitle.Dock = DockStyle.Fill;
            labelHeaderTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelHeaderTitle.ForeColor = Color.White;
            labelHeaderTitle.Location = new Point(0, 0);
            labelHeaderTitle.Name = "labelHeaderTitle";
            labelHeaderTitle.Size = new Size(1060, 64);
            labelHeaderTitle.TabIndex = 2;
            labelHeaderTitle.Text = "Notifications";
            labelHeaderTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.FromArgb(255, 248, 245);
            panelContent.Controls.Add(labelHeading);
            panelContent.Controls.Add(labelSubheading);
            panelContent.Controls.Add(buttonMarkAllRead);
            panelContent.Controls.Add(roundedPanelCard);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(0, 64);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1060, 656);
            panelContent.TabIndex = 0;
            // 
            // labelHeading
            // 
            labelHeading.AutoSize = true;
            labelHeading.Font = new Font("Segoe UI", 21F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelHeading.ForeColor = Color.FromArgb(128, 0, 32);
            labelHeading.Location = new Point(36, 18);
            labelHeading.Name = "labelHeading";
            labelHeading.Size = new Size(310, 47);
            labelHeading.TabIndex = 0;
            labelHeading.Text = "Your notifications";
            // 
            // labelSubheading
            // 
            labelSubheading.AutoSize = true;
            labelSubheading.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSubheading.ForeColor = Color.FromArgb(110, 100, 105);
            labelSubheading.Location = new Point(40, 70);
            labelSubheading.Name = "labelSubheading";
            labelSubheading.Size = new Size(383, 25);
            labelSubheading.TabIndex = 1;
            labelSubheading.Text = "Likes, matches, messages and account updates";
            // 
            // buttonMarkAllRead
            // 
            buttonMarkAllRead.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonMarkAllRead.BackColor = Color.White;
            buttonMarkAllRead.BorderColor = Color.FromArgb(128, 0, 32);
            buttonMarkAllRead.BorderThickness = 2;
            buttonMarkAllRead.CornerRadius = 10;
            buttonMarkAllRead.DrawSlidersIcon = false;
            buttonMarkAllRead.FlatStyle = FlatStyle.Flat;
            buttonMarkAllRead.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonMarkAllRead.ForeColor = Color.FromArgb(128, 0, 32);
            buttonMarkAllRead.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonMarkAllRead.IconText = "";
            buttonMarkAllRead.Location = new Point(826, 30);
            buttonMarkAllRead.Name = "buttonMarkAllRead";
            buttonMarkAllRead.Size = new Size(210, 46);
            buttonMarkAllRead.TabIndex = 2;
            buttonMarkAllRead.Text = "Mark all as read";
            buttonMarkAllRead.UseVisualStyleBackColor = false;
            buttonMarkAllRead.Click += buttonMarkAllRead_Click;
            // 
            // roundedPanelCard
            // 
            roundedPanelCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            roundedPanelCard.BackColor = Color.White;
            roundedPanelCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelCard.Controls.Add(buttonTabAll);
            roundedPanelCard.Controls.Add(buttonTabUnread);
            roundedPanelCard.Controls.Add(buttonTabMatches);
            roundedPanelCard.Controls.Add(buttonTabMessages);
            roundedPanelCard.Controls.Add(labelUnreadCount);
            roundedPanelCard.Controls.Add(panelTabLine);
            roundedPanelCard.Controls.Add(flowLayoutPanelNotifications);
            roundedPanelCard.CornerRadius = 14;
            roundedPanelCard.Location = new Point(24, 110);
            roundedPanelCard.Name = "roundedPanelCard";
            roundedPanelCard.Size = new Size(1012, 522);
            roundedPanelCard.TabIndex = 3;
            roundedPanelCard.Resize += roundedPanelCard_Resize;
            // 
            // buttonTabAll
            // 
            buttonTabAll.CornerRadius = 10;
            buttonTabAll.DrawSlidersIcon = false;
            buttonTabAll.FlatStyle = FlatStyle.Flat;
            buttonTabAll.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonTabAll.Location = new Point(20, 20);
            buttonTabAll.Name = "buttonTabAll";
            buttonTabAll.Size = new Size(110, 42);
            buttonTabAll.TabIndex = 0;
            buttonTabAll.Text = "All";
            buttonTabAll.Click += buttonTab_Click;
            // 
            // buttonTabUnread
            // 
            buttonTabUnread.CornerRadius = 10;
            buttonTabUnread.DrawSlidersIcon = false;
            buttonTabUnread.FlatStyle = FlatStyle.Flat;
            buttonTabUnread.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonTabUnread.Location = new Point(138, 20);
            buttonTabUnread.Name = "buttonTabUnread";
            buttonTabUnread.Size = new Size(120, 42);
            buttonTabUnread.TabIndex = 1;
            buttonTabUnread.Text = "Unread";
            buttonTabUnread.Click += buttonTab_Click;
            // 
            // buttonTabMatches
            // 
            buttonTabMatches.CornerRadius = 10;
            buttonTabMatches.DrawSlidersIcon = false;
            buttonTabMatches.FlatStyle = FlatStyle.Flat;
            buttonTabMatches.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonTabMatches.Location = new Point(266, 20);
            buttonTabMatches.Name = "buttonTabMatches";
            buttonTabMatches.Size = new Size(124, 42);
            buttonTabMatches.TabIndex = 2;
            buttonTabMatches.Text = "Matches";
            buttonTabMatches.Click += buttonTab_Click;
            // 
            // buttonTabMessages
            // 
            buttonTabMessages.CornerRadius = 10;
            buttonTabMessages.DrawSlidersIcon = false;
            buttonTabMessages.FlatStyle = FlatStyle.Flat;
            buttonTabMessages.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonTabMessages.Location = new Point(398, 20);
            buttonTabMessages.Name = "buttonTabMessages";
            buttonTabMessages.Size = new Size(136, 42);
            buttonTabMessages.TabIndex = 3;
            buttonTabMessages.Text = "Messages";
            buttonTabMessages.Click += buttonTab_Click;
            // 
            // labelUnreadCount
            // 
            labelUnreadCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelUnreadCount.AutoSize = true;
            labelUnreadCount.BackColor = Color.White;
            labelUnreadCount.Font = new Font("Segoe UI Semibold", 11.4F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelUnreadCount.ForeColor = Color.FromArgb(128, 0, 32);
            labelUnreadCount.Location = new Point(880, 29);
            labelUnreadCount.Name = "labelUnreadCount";
            labelUnreadCount.Size = new Size(88, 25);
            labelUnreadCount.TabIndex = 4;
            labelUnreadCount.Text = "0 unread";
            // 
            // panelTabLine
            // 
            panelTabLine.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelTabLine.BackColor = Color.FromArgb(232, 205, 213);
            panelTabLine.Location = new Point(20, 80);
            panelTabLine.Name = "panelTabLine";
            panelTabLine.Size = new Size(972, 1);
            panelTabLine.TabIndex = 5;
            // 
            // flowLayoutPanelNotifications
            // 
            flowLayoutPanelNotifications.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanelNotifications.AutoScroll = true;
            flowLayoutPanelNotifications.BackColor = Color.White;
            flowLayoutPanelNotifications.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelNotifications.Location = new Point(12, 90);
            flowLayoutPanelNotifications.Name = "flowLayoutPanelNotifications";
            flowLayoutPanelNotifications.Size = new Size(988, 418);
            flowLayoutPanelNotifications.TabIndex = 6;
            flowLayoutPanelNotifications.WrapContents = false;
            flowLayoutPanelNotifications.Resize += flowLayoutPanelNotifications_Resize;
            // 
            // NotificationsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1060, 720);
            Controls.Add(panelContent);
            Controls.Add(panelHeader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinimumSize = new Size(780, 540);
            Name = "NotificationsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Notifications";
            Load += NotificationsForm_Load;
            panelHeader.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            roundedPanelCard.ResumeLayout(false);
            roundedPanelCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private RoundedButton buttonGoBack;
        private Label labelBell;
        private Label labelHeaderTitle;
        private Panel panelContent;
        private Label labelHeading;
        private Label labelSubheading;
        private RoundedButton buttonMarkAllRead;
        private RoundedPanel roundedPanelCard;
        private RoundedButton buttonTabAll;
        private RoundedButton buttonTabUnread;
        private RoundedButton buttonTabMatches;
        private RoundedButton buttonTabMessages;
        private Label labelUnreadCount;
        private Panel panelTabLine;
        private FlowLayoutPanel flowLayoutPanelNotifications;
    }
}
