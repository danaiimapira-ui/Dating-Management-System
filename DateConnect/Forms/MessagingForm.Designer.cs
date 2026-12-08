namespace DateConnect
{
    partial class MessagingForm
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
            components = new System.ComponentModel.Container();
            panelChatList = new Panel();
            flowLayoutPanelChatList = new FlowLayoutPanel();
            labelYourChats = new Label();
            roundedPanelSearch = new RoundedPanel();
            labelSearchIcon = new Label();
            textBoxSearch = new TextBox();
            flowLayoutChats = new FlowLayoutPanel();
            panelChat = new Panel();
            panelChatCard = new Panel();
            panelChatHeaderLine = new Panel();
            panelSendLine = new Panel();
            labelBannerIcon = new Label();
            panelEmptyChat = new Panel();
            labelEmptyIcon = new Label();
            labelEmptyTitle = new Label();
            labelEmptySubtitle = new Label();
            flowLayoutPanelMessages = new FlowLayoutPanel();
            panelSend = new Panel();
            roundedButtonEmoji = new RoundedButton();
            buttonChatSend = new RoundedButton();
            roundedPaneChatlMessage = new RoundedPanel();
            textBoxMessage = new TextBox();
            panelChatHeader = new Panel();
            roundedPanelChatAvatar = new RoundedPanel();
            labelChatAvatarLetter = new Label();
            pictureBoxChatAvatar = new PictureBox();
            labelChatSubtitle = new Label();
            labelChatName = new Label();
            timerRefresh = new System.Windows.Forms.Timer(components);
            labelMessage = new Label();
            flowLayoutHeader = new FlowLayoutPanel();
            panelBanner = new Panel();
            roundedButtonGoBack = new RoundedButton();
            labelMessageAssistantSubtitle = new Label();
            panelChatList.SuspendLayout();
            flowLayoutPanelChatList.SuspendLayout();
            roundedPanelSearch.SuspendLayout();
            panelChat.SuspendLayout();
            panelChatCard.SuspendLayout();
            panelEmptyChat.SuspendLayout();
            panelSend.SuspendLayout();
            roundedPaneChatlMessage.SuspendLayout();
            panelChatHeader.SuspendLayout();
            roundedPanelChatAvatar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxChatAvatar).BeginInit();
            panelBanner.SuspendLayout();
            SuspendLayout();
            // 
            // panelChatList
            // 
            panelChatList.BackColor = Color.FromArgb(255, 248, 245);
            panelChatList.Controls.Add(flowLayoutPanelChatList);
            panelChatList.Dock = DockStyle.Left;
            panelChatList.Location = new Point(0, 136);
            panelChatList.Margin = new Padding(6);
            panelChatList.Name = "panelChatList";
            panelChatList.Padding = new Padding(34, 34, 17, 34);
            panelChatList.Size = new Size(661, 1408);
            panelChatList.Paint += panelChatList_Paint;
            panelChatList.TabIndex = 1;
            // 
            // flowLayoutPanelChatList
            // 
            flowLayoutPanelChatList.BackColor = Color.White;
            flowLayoutPanelChatList.Controls.Add(labelYourChats);
            flowLayoutPanelChatList.Controls.Add(roundedPanelSearch);
            flowLayoutPanelChatList.Controls.Add(flowLayoutChats);
            flowLayoutPanelChatList.Dock = DockStyle.Fill;
            flowLayoutPanelChatList.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelChatList.Location = new Point(34, 34);
            flowLayoutPanelChatList.Margin = new Padding(6);
            flowLayoutPanelChatList.Name = "flowLayoutPanelChatList";
            flowLayoutPanelChatList.Size = new Size(610, 1340);
            flowLayoutPanelChatList.Resize += flowLayoutPanelChatList_Resize;
            flowLayoutPanelChatList.TabIndex = 1;
            flowLayoutPanelChatList.WrapContents = false;
            // 
            // labelYourChats
            // 
            labelYourChats.Anchor = AnchorStyles.Top;
            labelYourChats.BackColor = Color.White;
            labelYourChats.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelYourChats.ForeColor = Color.FromArgb(128, 0, 32);
            labelYourChats.Location = new Point(6, 0);
            labelYourChats.Margin = new Padding(6, 0, 6, 0);
            labelYourChats.Name = "labelYourChats";
            labelYourChats.Padding = new Padding(26, 0, 0, 0);
            labelYourChats.Size = new Size(604, 85);
            labelYourChats.TabIndex = 0;
            labelYourChats.Text = "Conversations";
            labelYourChats.TextAlign = ContentAlignment.MiddleLeft;
            labelYourChats.Click += labelYourChats_Click;
            // 
            // roundedPanelSearch
            // 
            roundedPanelSearch.BackColor = Color.White;
            roundedPanelSearch.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelSearch.BorderThickness = 2;
            roundedPanelSearch.Controls.Add(labelSearchIcon);
            roundedPanelSearch.Controls.Add(textBoxSearch);
            roundedPanelSearch.CornerRadius = 21;
            roundedPanelSearch.Location = new Point(12, 90);
            roundedPanelSearch.Margin = new Padding(12, 5, 12, 12);
            roundedPanelSearch.Name = "roundedPanelSearch";
            roundedPanelSearch.Size = new Size(586, 85);
            roundedPanelSearch.TabIndex = 2;
            // 
            // labelSearchIcon
            // 
            labelSearchIcon.BackColor = Color.White;
            labelSearchIcon.Font = new Font("Segoe MDL2 Assets", 11F);
            labelSearchIcon.ForeColor = Color.FromArgb(130, 100, 112);
            labelSearchIcon.Location = new Point(12, 16);
            labelSearchIcon.Name = "labelSearchIcon";
            labelSearchIcon.Size = new Size(63, 52);
            labelSearchIcon.TabIndex = 1;
            labelSearchIcon.Text = "\uE721";
            labelSearchIcon.TextAlign = ContentAlignment.MiddleCenter;
            labelSearchIcon.Click += labelSearchIcon_Click;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxSearch.BackColor = Color.White;
            textBoxSearch.ForeColor = Color.FromArgb(40, 30, 35);
            textBoxSearch.BorderStyle = BorderStyle.None;
            textBoxSearch.Font = new Font("Segoe UI", 11F);
            textBoxSearch.Location = new Point(94, 16);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.PlaceholderText = "Search users or messages";
            textBoxSearch.Size = new Size(461, 49);
            textBoxSearch.TabIndex = 0;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            // 
            // flowLayoutChats
            // 
            flowLayoutChats.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            flowLayoutChats.AutoScroll = true;
            flowLayoutChats.BackColor = Color.White;
            flowLayoutChats.FlowDirection = FlowDirection.TopDown;
            flowLayoutChats.Location = new Point(3, 190);
            flowLayoutChats.Name = "flowLayoutChats";
            flowLayoutChats.Size = new Size(607, 1034);
            flowLayoutChats.TabIndex = 1;
            flowLayoutChats.WrapContents = false;
            flowLayoutChats.Paint += flowLayoutChats_Paint;
            // 
            // panelChat
            // 
            panelChat.BackColor = Color.FromArgb(255, 248, 245);
            panelChat.Controls.Add(panelChatCard);
            panelChat.Dock = DockStyle.Fill;
            panelChat.Location = new Point(661, 136);
            panelChat.Margin = new Padding(6);
            panelChat.Name = "panelChat";
            panelChat.Padding = new Padding(17, 34, 34, 34);
            panelChat.Size = new Size(1713, 1408);
            panelChat.TabIndex = 2;
            panelChat.Paint += panelChat_Paint;
            // 
            // panelChatCard
            // 
            panelChatCard.BackColor = Color.White;
            panelChatCard.Controls.Add(panelEmptyChat);
            panelChatCard.Controls.Add(flowLayoutPanelMessages);
            panelChatCard.Controls.Add(panelSend);
            panelChatCard.Controls.Add(panelChatHeader);
            panelChatCard.Dock = DockStyle.Fill;
            panelChatCard.Location = new Point(17, 34);
            panelChatCard.Name = "panelChatCard";
            panelChatCard.Size = new Size(1662, 1340);
            panelChatCard.TabIndex = 0;
            panelChatCard.Resize += panelChatCard_Resize;
            // 
            // panelEmptyChat
            // 
            panelEmptyChat.BackColor = Color.White;
            panelEmptyChat.Controls.Add(labelEmptyIcon);
            panelEmptyChat.Controls.Add(labelEmptyTitle);
            panelEmptyChat.Controls.Add(labelEmptySubtitle);
            panelEmptyChat.Dock = DockStyle.Fill;
            panelEmptyChat.Location = new Point(0, 0);
            panelEmptyChat.Name = "panelEmptyChat";
            panelEmptyChat.Size = new Size(1662, 1340);
            panelEmptyChat.TabIndex = 6;
            panelEmptyChat.Resize += panelEmptyChat_Resize;
            // 
            // labelEmptyIcon
            // 
            labelEmptyIcon.BackColor = Color.FromArgb(250, 228, 234);
            labelEmptyIcon.Font = new Font("Segoe MDL2 Assets", 22F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelEmptyIcon.ForeColor = Color.FromArgb(128, 0, 32);
            labelEmptyIcon.Location = new Point(754, 480);
            labelEmptyIcon.Name = "labelEmptyIcon";
            labelEmptyIcon.Size = new Size(153, 153);
            labelEmptyIcon.TabIndex = 0;
            labelEmptyIcon.Text = "\uE8BD";
            labelEmptyIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelEmptyTitle
            // 
            labelEmptyTitle.AutoSize = true;
            labelEmptyTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelEmptyTitle.ForeColor = Color.FromArgb(128, 0, 32);
            labelEmptyTitle.Location = new Point(680, 660);
            labelEmptyTitle.Name = "labelEmptyTitle";
            labelEmptyTitle.TabIndex = 1;
            labelEmptyTitle.Text = "Your messages";
            // 
            // labelEmptySubtitle
            // 
            labelEmptySubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelEmptySubtitle.ForeColor = Color.FromArgb(110, 100, 105);
            labelEmptySubtitle.Location = new Point(531, 740);
            labelEmptySubtitle.Name = "labelEmptySubtitle";
            labelEmptySubtitle.Size = new Size(600, 100);
            labelEmptySubtitle.TabIndex = 2;
            labelEmptySubtitle.Text = "Choose a conversation on the left to start chatting with your matches.";
            labelEmptySubtitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // flowLayoutPanelMessages
            // 
            flowLayoutPanelMessages.AutoScroll = true;
            flowLayoutPanelMessages.BackColor = Color.FromArgb(255, 248, 245);
            flowLayoutPanelMessages.Dock = DockStyle.Fill;
            flowLayoutPanelMessages.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelMessages.Location = new Point(0, 133);
            flowLayoutPanelMessages.Margin = new Padding(6);
            flowLayoutPanelMessages.Name = "flowLayoutPanelMessages";
            flowLayoutPanelMessages.Padding = new Padding(26, 25, 26, 25);
            flowLayoutPanelMessages.Size = new Size(1662, 1063);
            flowLayoutPanelMessages.TabIndex = 1;
            flowLayoutPanelMessages.WrapContents = false;
            // 
            // panelSend
            // 
            panelSend.BackColor = Color.White;
            panelSend.Controls.Add(panelSendLine);
            panelSend.Controls.Add(roundedButtonEmoji);
            panelSend.Controls.Add(buttonChatSend);
            panelSend.Controls.Add(roundedPaneChatlMessage);
            panelSend.Dock = DockStyle.Bottom;
            panelSend.Location = new Point(0, 1196);
            panelSend.Margin = new Padding(6);
            panelSend.Name = "panelSend";
            panelSend.Size = new Size(1662, 144);
            panelSend.TabIndex = 1;
            // 
            // roundedButtonEmoji
            // 
            roundedButtonEmoji.BackColor = Color.White;
            roundedButtonEmoji.BorderColor = Color.FromArgb(223, 197, 204);
            roundedButtonEmoji.BorderThickness = 2;
            roundedButtonEmoji.CornerRadius = 21;
            roundedButtonEmoji.HoverBackColor = Color.FromArgb(250, 228, 234);
            roundedButtonEmoji.Cursor = Cursors.Hand;
            roundedButtonEmoji.FlatAppearance.BorderSize = 0;
            roundedButtonEmoji.FlatStyle = FlatStyle.Flat;
            roundedButtonEmoji.Font = new Font("Segoe MDL2 Assets", 14F);
            roundedButtonEmoji.ForeColor = Color.FromArgb(128, 0, 32);
            roundedButtonEmoji.Location = new Point(23, 33);
            roundedButtonEmoji.Name = "roundedButtonEmoji";
            roundedButtonEmoji.Size = new Size(87, 82);
            roundedButtonEmoji.TabIndex = 4;
            roundedButtonEmoji.Text = "";
            roundedButtonEmoji.UseVisualStyleBackColor = false;
            roundedButtonEmoji.Click += roundedButtonEmoji_Click;
            // 
            // buttonChatSend
            // 
            buttonChatSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonChatSend.BackColor = Color.FromArgb(128, 0, 32);
            buttonChatSend.CornerRadius = 21;
            buttonChatSend.Cursor = Cursors.Hand;
            buttonChatSend.FlatStyle = FlatStyle.Flat;
            buttonChatSend.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonChatSend.ForeColor = Color.White;
            buttonChatSend.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonChatSend.IconText = "";
            buttonChatSend.Location = new Point(1539, 33);
            buttonChatSend.Margin = new Padding(6);
            buttonChatSend.Name = "buttonChatSend";
            buttonChatSend.Size = new Size(85, 82);
            buttonChatSend.TabIndex = 2;
            buttonChatSend.UseVisualStyleBackColor = false;
            buttonChatSend.Click += buttonSend_Click;
            // 
            // roundedPaneChatlMessage
            // 
            roundedPaneChatlMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            roundedPaneChatlMessage.BackColor = Color.White;
            roundedPaneChatlMessage.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPaneChatlMessage.BorderThickness = 2;
            roundedPaneChatlMessage.Controls.Add(textBoxMessage);
            roundedPaneChatlMessage.CornerRadius = 40;
            roundedPaneChatlMessage.Cursor = Cursors.IBeam;
            roundedPaneChatlMessage.Location = new Point(135, 33);
            roundedPaneChatlMessage.Margin = new Padding(6);
            roundedPaneChatlMessage.Name = "roundedPaneChatlMessage";
            roundedPaneChatlMessage.Size = new Size(1379, 82);
            roundedPaneChatlMessage.TabIndex = 3;
            // 
            // textBoxMessage
            // 
            textBoxMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxMessage.BackColor = Color.White;
            textBoxMessage.BorderStyle = BorderStyle.None;
            textBoxMessage.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxMessage.ForeColor = Color.FromArgb(40, 30, 35);
            textBoxMessage.Location = new Point(35, 20);
            textBoxMessage.Margin = new Padding(6);
            textBoxMessage.Multiline = true;
            textBoxMessage.Name = "textBoxMessage";
            textBoxMessage.PlaceholderText = "Type a message...";
            textBoxMessage.Size = new Size(1228, 51);
            textBoxMessage.TabIndex = 0;
            textBoxMessage.TextChanged += textBoxMessage_TextChanged;
            // 
            // panelSendLine
            // 
            panelSendLine.BackColor = Color.FromArgb(240, 226, 230);
            panelSendLine.Dock = DockStyle.Top;
            panelSendLine.Location = new Point(0, 0);
            panelSendLine.Name = "panelSendLine";
            panelSendLine.Size = new Size(1662, 2);
            panelSendLine.TabIndex = 5;
            // 
            // panelChatHeader
            // 
            panelChatHeader.BackColor = Color.White;
            panelChatHeader.Controls.Add(panelChatHeaderLine);
            panelChatHeader.Controls.Add(roundedPanelChatAvatar);
            panelChatHeader.Controls.Add(labelChatSubtitle);
            panelChatHeader.Controls.Add(labelChatName);
            panelChatHeader.Dock = DockStyle.Top;
            panelChatHeader.Location = new Point(0, 0);
            panelChatHeader.Margin = new Padding(6);
            panelChatHeader.Name = "panelChatHeader";
            panelChatHeader.Size = new Size(1662, 133);
            panelChatHeader.TabIndex = 0;
            // 
            // panelChatHeaderLine
            // 
            panelChatHeaderLine.BackColor = Color.FromArgb(240, 226, 230);
            panelChatHeaderLine.Dock = DockStyle.Bottom;
            panelChatHeaderLine.Location = new Point(0, 131);
            panelChatHeaderLine.Name = "panelChatHeaderLine";
            panelChatHeaderLine.Size = new Size(1662, 2);
            panelChatHeaderLine.TabIndex = 10;
            // 
            // roundedPanelChatAvatar
            // 
            roundedPanelChatAvatar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            roundedPanelChatAvatar.BackColor = Color.FromArgb(248, 214, 224);
            roundedPanelChatAvatar.Controls.Add(labelChatAvatarLetter);
            roundedPanelChatAvatar.Controls.Add(pictureBoxChatAvatar);
            roundedPanelChatAvatar.CornerRadius = 500;
            roundedPanelChatAvatar.Location = new Point(32, 31);
            roundedPanelChatAvatar.Margin = new Padding(6);
            roundedPanelChatAvatar.Name = "roundedPanelChatAvatar";
            roundedPanelChatAvatar.Size = new Size(89, 86);
            roundedPanelChatAvatar.TabIndex = 8;
            // 
            // labelChatAvatarLetter
            // 
            labelChatAvatarLetter.BackColor = Color.Transparent;
            labelChatAvatarLetter.Dock = DockStyle.Fill;
            labelChatAvatarLetter.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelChatAvatarLetter.ForeColor = Color.FromArgb(128, 0, 32);
            labelChatAvatarLetter.Location = new Point(0, 0);
            labelChatAvatarLetter.Margin = new Padding(6, 0, 6, 0);
            labelChatAvatarLetter.Name = "labelChatAvatarLetter";
            labelChatAvatarLetter.Size = new Size(89, 86);
            labelChatAvatarLetter.TabIndex = 0;
            labelChatAvatarLetter.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBoxChatAvatar
            // 
            pictureBoxChatAvatar.Dock = DockStyle.Fill;
            pictureBoxChatAvatar.Location = new Point(0, 0);
            pictureBoxChatAvatar.Name = "pictureBoxChatAvatar";
            pictureBoxChatAvatar.Size = new Size(89, 86);
            pictureBoxChatAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxChatAvatar.TabIndex = 9;
            pictureBoxChatAvatar.TabStop = false;
            pictureBoxChatAvatar.Visible = false;
            // 
            // labelChatSubtitle
            // 
            labelChatSubtitle.AutoSize = true;
            labelChatSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelChatSubtitle.ForeColor = Color.FromArgb(130, 100, 112);
            labelChatSubtitle.Location = new Point(153, 76);
            labelChatSubtitle.Margin = new Padding(6, 0, 6, 0);
            labelChatSubtitle.Name = "labelChatSubtitle";
            labelChatSubtitle.Size = new Size(432, 41);
            labelChatSubtitle.TabIndex = 2;
            labelChatSubtitle.Text = "♥ Choose someone on the left";
            // 
            // labelChatName
            // 
            labelChatName.AutoSize = true;
            labelChatName.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelChatName.ForeColor = Color.FromArgb(128, 0, 32);
            labelChatName.Location = new Point(153, 20);
            labelChatName.Margin = new Padding(6, 0, 6, 0);
            labelChatName.Name = "labelChatName";
            labelChatName.Size = new Size(245, 50);
            labelChatName.TabIndex = 1;
            labelChatName.Text = "Select a Chat";
            // 
            // timerRefresh
            // 
            timerRefresh.Interval = 3000;
            // 
            // labelMessage
            // 
            labelMessage.Dock = DockStyle.Fill;
            labelMessage.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMessage.ForeColor = Color.White;
            labelMessage.Location = new Point(0, 0);
            labelMessage.Margin = new Padding(10, 0, 10, 0);
            labelMessage.Name = "labelMessage";
            labelMessage.Size = new Size(2374, 136);
            labelMessage.TextAlign = ContentAlignment.MiddleCenter;
            labelMessage.TabIndex = 1;
            labelMessage.Text = "Messages";
            labelMessage.Click += labelMessage_Click;
            // 
            // flowLayoutHeader
            // 
            flowLayoutHeader.Anchor = AnchorStyles.Top;
            flowLayoutHeader.AutoSize = true;
            flowLayoutHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutHeader.Location = new Point(486, 46);
            flowLayoutHeader.Name = "flowLayoutHeader";
            flowLayoutHeader.Size = new Size(0, 0);
            flowLayoutHeader.TabIndex = 4;
            flowLayoutHeader.WrapContents = false;
            // 
            // panelBanner
            // 
            panelBanner.BackColor = Color.FromArgb(128, 0, 32);
            panelBanner.BackgroundImageLayout = ImageLayout.Stretch;
            panelBanner.Controls.Add(roundedButtonGoBack);
            panelBanner.Controls.Add(labelBannerIcon);
            panelBanner.Controls.Add(labelMessageAssistantSubtitle);
            panelBanner.Controls.Add(flowLayoutHeader);
            panelBanner.Controls.Add(labelMessage);
            panelBanner.Dock = DockStyle.Top;
            panelBanner.Location = new Point(0, 0);
            panelBanner.Margin = new Padding(6);
            panelBanner.Name = "panelBanner";
            panelBanner.Size = new Size(2374, 136);
            panelBanner.TabIndex = 0;
            panelBanner.Paint += panelBanner_Paint;
            // 
            // roundedButtonGoBack
            // 
            roundedButtonGoBack.BackColor = Color.FromArgb(128, 0, 32);
            roundedButtonGoBack.BorderColor = Color.FromArgb(196, 120, 140);
            roundedButtonGoBack.CornerRadius = 17;
            roundedButtonGoBack.FlatAppearance.BorderSize = 0;
            roundedButtonGoBack.FlatStyle = FlatStyle.Flat;
            roundedButtonGoBack.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular);
            roundedButtonGoBack.ForeColor = Color.White;
            roundedButtonGoBack.HoverBackColor = Color.FromArgb(96, 0, 24);
            roundedButtonGoBack.IconText = "\uE72B";
            roundedButtonGoBack.Location = new Point(51, 25);
            roundedButtonGoBack.Margin = new Padding(6);
            roundedButtonGoBack.Name = "roundedButtonGoBack";
            roundedButtonGoBack.Size = new Size(102, 85);
            roundedButtonGoBack.TabIndex = 8;
            roundedButtonGoBack.Text = "";
            roundedButtonGoBack.UseVisualStyleBackColor = false;
            roundedButtonGoBack.Click += roundedButtonGoBack_Click;
            // 
            // labelMessageAssistantSubtitle
            // 
            labelMessageAssistantSubtitle.Anchor = AnchorStyles.Top;
            labelMessageAssistantSubtitle.AutoSize = true;
            labelMessageAssistantSubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelMessageAssistantSubtitle.ForeColor = Color.FromArgb(255, 248, 245);
            labelMessageAssistantSubtitle.Location = new Point(799, 126);
            labelMessageAssistantSubtitle.Margin = new Padding(6, 0, 6, 0);
            labelMessageAssistantSubtitle.Name = "labelMessageAssistantSubtitle";
            labelMessageAssistantSubtitle.Size = new Size(610, 46);
            labelMessageAssistantSubtitle.TabIndex = 5;
            labelMessageAssistantSubtitle.Text = "Connect and get to know your matches";
            labelMessageAssistantSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            labelMessageAssistantSubtitle.Visible = false;
            // 
            // labelBannerIcon
            // 
            labelBannerIcon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelBannerIcon.Font = new Font("Segoe MDL2 Assets", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelBannerIcon.ForeColor = Color.White;
            labelBannerIcon.Location = new Point(2229, 21);
            labelBannerIcon.Name = "labelBannerIcon";
            labelBannerIcon.Size = new Size(94, 94);
            labelBannerIcon.TabIndex = 9;
            labelBannerIcon.Text = "\uE8BD";
            labelBannerIcon.TextAlign = ContentAlignment.MiddleCenter;
            labelMessageAssistantSubtitle.Click += labelAssistantSubtitle_Click;
            // 
            // MessagingForm
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(2374, 1544);
            Controls.Add(panelChat);
            Controls.Add(panelChatList);
            Controls.Add(panelBanner);
            Margin = new Padding(6);
            MinimumSize = new Size(2376, 1462);
            Name = "MessagingForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Messaging - DateConnect";
            panelChatList.ResumeLayout(false);
            flowLayoutPanelChatList.ResumeLayout(false);
            roundedPanelSearch.ResumeLayout(false);
            roundedPanelSearch.PerformLayout();
            panelChat.ResumeLayout(false);
            panelChatCard.ResumeLayout(false);
            panelEmptyChat.ResumeLayout(false);
            panelEmptyChat.PerformLayout();
            panelSend.ResumeLayout(false);
            roundedPaneChatlMessage.ResumeLayout(false);
            roundedPaneChatlMessage.PerformLayout();
            panelChatHeader.ResumeLayout(false);
            panelChatHeader.PerformLayout();
            roundedPanelChatAvatar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxChatAvatar).EndInit();
            panelBanner.ResumeLayout(false);
            panelBanner.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panelChatList;
        private Label labelYourChats;
        private FlowLayoutPanel flowLayoutPanelChatList;
        private Panel panelChat;
        private Panel panelChatHeader;
        private Label labelChatName;
        private Label labelChatSubtitle;
        private Panel panelSend;
        private FlowLayoutPanel flowLayoutPanelMessages;
        private System.Windows.Forms.Timer timerRefresh;
        private FlowLayoutPanel flowLayoutChats;
        private Label labelMessage;
        private FlowLayoutPanel flowLayoutHeader;
        private Panel panelBanner;
        private TextBox textBoxSearch;
        private Label labelSearchIcon;
        private Label labelMessageAssistantSubtitle;
        private RoundedButton roundedButtonGoBack;
        private RoundedPanel roundedPanelChatAvatar;
        private Label labelChatAvatarLetter;
        private RoundedPanel roundedPaneChatlMessage;
        private TextBox textBoxMessage;
        private RoundedButton buttonChatSend;
        private RoundedPanel roundedPanelSearch;
        private RoundedButton roundedButtonEmoji;
        private PictureBox pictureBoxChatAvatar;
        private Panel panelChatCard;
        private Panel panelChatHeaderLine;
        private Panel panelSendLine;
        private Label labelBannerIcon;
        private Panel panelEmptyChat;
        private Label labelEmptyIcon;
        private Label labelEmptyTitle;
        private Label labelEmptySubtitle;
    }
}