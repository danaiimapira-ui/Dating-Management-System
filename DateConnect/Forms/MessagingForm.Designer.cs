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
            panelChatList.BackColor = Color.FromArgb(255, 240, 243);
            panelChatList.Controls.Add(flowLayoutPanelChatList);
            panelChatList.Dock = DockStyle.Left;
            panelChatList.Location = new Point(0, 228);
            panelChatList.Margin = new Padding(6);
            panelChatList.Name = "panelChatList";
            panelChatList.Size = new Size(610, 1316);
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
            flowLayoutPanelChatList.Location = new Point(0, 0);
            flowLayoutPanelChatList.Margin = new Padding(6);
            flowLayoutPanelChatList.Name = "flowLayoutPanelChatList";
            flowLayoutPanelChatList.Size = new Size(610, 1316);
            flowLayoutPanelChatList.TabIndex = 1;
            flowLayoutPanelChatList.WrapContents = false;
            // 
            // labelYourChats
            // 
            labelYourChats.Anchor = AnchorStyles.Top;
            labelYourChats.BackColor = Color.White;
            labelYourChats.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelYourChats.ForeColor = Color.Firebrick;
            labelYourChats.Location = new Point(6, 0);
            labelYourChats.Margin = new Padding(6, 0, 6, 0);
            labelYourChats.Name = "labelYourChats";
            labelYourChats.Padding = new Padding(26, 0, 0, 0);
            labelYourChats.Size = new Size(604, 85);
            labelYourChats.TabIndex = 0;
            labelYourChats.Text = "Conversations";
            labelYourChats.TextAlign = ContentAlignment.MiddleCenter;
            labelYourChats.Click += labelYourChats_Click;
            // 
            // roundedPanelSearch
            // 
            roundedPanelSearch.BackColor = Color.WhiteSmoke;
            roundedPanelSearch.Controls.Add(labelSearchIcon);
            roundedPanelSearch.Controls.Add(textBoxSearch);
            roundedPanelSearch.Location = new Point(12, 90);
            roundedPanelSearch.Margin = new Padding(12, 5, 12, 12);
            roundedPanelSearch.Name = "roundedPanelSearch";
            roundedPanelSearch.Size = new Size(586, 85);
            roundedPanelSearch.TabIndex = 2;
            // 
            // labelSearchIcon
            // 
            labelSearchIcon.Font = new Font("Segoe UI Symbol", 11F);
            labelSearchIcon.ForeColor = Color.Gray;
            labelSearchIcon.Location = new Point(12, 16);
            labelSearchIcon.Name = "labelSearchIcon";
            labelSearchIcon.Size = new Size(63, 52);
            labelSearchIcon.TabIndex = 1;
            labelSearchIcon.Text = "🔎";
            labelSearchIcon.TextAlign = ContentAlignment.MiddleCenter;
            labelSearchIcon.Click += labelSearchIcon_Click;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxSearch.BackColor = Color.WhiteSmoke;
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
            panelChat.BackColor = Color.FromArgb(255, 253, 247);
            panelChat.Controls.Add(flowLayoutPanelMessages);
            panelChat.Controls.Add(panelSend);
            panelChat.Controls.Add(panelChatHeader);
            panelChat.Dock = DockStyle.Fill;
            panelChat.Location = new Point(610, 228);
            panelChat.Margin = new Padding(6);
            panelChat.Name = "panelChat";
            panelChat.Size = new Size(1764, 1316);
            panelChat.TabIndex = 2;
            // 
            // flowLayoutPanelMessages
            // 
            flowLayoutPanelMessages.AutoScroll = true;
            flowLayoutPanelMessages.BackColor = Color.WhiteSmoke;
            flowLayoutPanelMessages.Dock = DockStyle.Fill;
            flowLayoutPanelMessages.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelMessages.Location = new Point(0, 133);
            flowLayoutPanelMessages.Margin = new Padding(6);
            flowLayoutPanelMessages.Name = "flowLayoutPanelMessages";
            flowLayoutPanelMessages.Padding = new Padding(26, 25, 26, 25);
            flowLayoutPanelMessages.Size = new Size(1764, 1039);
            flowLayoutPanelMessages.TabIndex = 1;
            flowLayoutPanelMessages.WrapContents = false;
            // 
            // panelSend
            // 
            panelSend.BackColor = Color.White;
            panelSend.Controls.Add(roundedButtonEmoji);
            panelSend.Controls.Add(buttonChatSend);
            panelSend.Controls.Add(roundedPaneChatlMessage);
            panelSend.Dock = DockStyle.Bottom;
            panelSend.Location = new Point(0, 1172);
            panelSend.Margin = new Padding(6);
            panelSend.Name = "panelSend";
            panelSend.Size = new Size(1764, 144);
            panelSend.TabIndex = 1;
            // 
            // roundedButtonEmoji
            // 
            roundedButtonEmoji.BackColor = Color.WhiteSmoke;
            roundedButtonEmoji.CornerRadius = 20;
            roundedButtonEmoji.Cursor = Cursors.Hand;
            roundedButtonEmoji.FlatAppearance.BorderSize = 0;
            roundedButtonEmoji.FlatStyle = FlatStyle.Flat;
            roundedButtonEmoji.Font = new Font("Segoe MDL2 Assets", 14F);
            roundedButtonEmoji.ForeColor = Color.FromArgb(139, 30, 63);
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
            buttonChatSend.BackColor = Color.FromArgb(139, 30, 63);
            buttonChatSend.CornerRadius = 20;
            buttonChatSend.Cursor = Cursors.Hand;
            buttonChatSend.FlatStyle = FlatStyle.Flat;
            buttonChatSend.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonChatSend.ForeColor = Color.White;
            buttonChatSend.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonChatSend.IconText = "";
            buttonChatSend.Location = new Point(1641, 33);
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
            roundedPaneChatlMessage.BackColor = Color.WhiteSmoke;
            roundedPaneChatlMessage.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPaneChatlMessage.BorderThickness = 2;
            roundedPaneChatlMessage.Controls.Add(textBoxMessage);
            roundedPaneChatlMessage.CornerRadius = 29;
            roundedPaneChatlMessage.Cursor = Cursors.IBeam;
            roundedPaneChatlMessage.Location = new Point(135, 33);
            roundedPaneChatlMessage.Margin = new Padding(6);
            roundedPaneChatlMessage.Name = "roundedPaneChatlMessage";
            roundedPaneChatlMessage.Size = new Size(1481, 82);
            roundedPaneChatlMessage.TabIndex = 3;
            // 
            // textBoxMessage
            // 
            textBoxMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxMessage.BackColor = Color.WhiteSmoke;
            textBoxMessage.BorderStyle = BorderStyle.None;
            textBoxMessage.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxMessage.ForeColor = Color.Firebrick;
            textBoxMessage.Location = new Point(35, 20);
            textBoxMessage.Margin = new Padding(6);
            textBoxMessage.Multiline = true;
            textBoxMessage.Name = "textBoxMessage";
            textBoxMessage.PlaceholderText = "Type a message...";
            textBoxMessage.Size = new Size(1330, 51);
            textBoxMessage.TabIndex = 0;
            textBoxMessage.TextChanged += textBoxMessage_TextChanged;
            // 
            // panelChatHeader
            // 
            panelChatHeader.BackColor = Color.White;
            panelChatHeader.Controls.Add(roundedPanelChatAvatar);
            panelChatHeader.Controls.Add(labelChatSubtitle);
            panelChatHeader.Controls.Add(labelChatName);
            panelChatHeader.Dock = DockStyle.Top;
            panelChatHeader.Location = new Point(0, 0);
            panelChatHeader.Margin = new Padding(6);
            panelChatHeader.Name = "panelChatHeader";
            panelChatHeader.Size = new Size(1764, 133);
            panelChatHeader.TabIndex = 0;
            // 
            // roundedPanelChatAvatar
            // 
            roundedPanelChatAvatar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            roundedPanelChatAvatar.BackColor = Color.FromArgb(234, 220, 225);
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
            labelChatAvatarLetter.ForeColor = Color.FromArgb(139, 30, 63);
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
            labelChatSubtitle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelChatSubtitle.ForeColor = Color.FromArgb(153, 53, 86);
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
            labelChatName.ForeColor = Color.Firebrick;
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
            labelMessage.Anchor = AnchorStyles.None;
            labelMessage.AutoSize = true;
            labelMessage.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMessage.ForeColor = Color.White;
            labelMessage.Location = new Point(913, 27);
            labelMessage.Margin = new Padding(10, 0, 10, 0);
            labelMessage.Name = "labelMessage";
            labelMessage.Size = new Size(378, 99);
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
            panelBanner.BackColor = Color.FromArgb(139, 30, 63);
            panelBanner.BackgroundImageLayout = ImageLayout.Stretch;
            panelBanner.Controls.Add(roundedButtonGoBack);
            panelBanner.Controls.Add(labelMessageAssistantSubtitle);
            panelBanner.Controls.Add(flowLayoutHeader);
            panelBanner.Controls.Add(labelMessage);
            panelBanner.Dock = DockStyle.Top;
            panelBanner.Location = new Point(0, 0);
            panelBanner.Margin = new Padding(6);
            panelBanner.Name = "panelBanner";
            panelBanner.Size = new Size(2374, 228);
            panelBanner.TabIndex = 0;
            panelBanner.Paint += panelBanner_Paint;
            // 
            // roundedButtonGoBack
            // 
            roundedButtonGoBack.BackColor = Color.MistyRose;
            roundedButtonGoBack.BorderColor = Color.FromArgb(214, 160, 178);
            roundedButtonGoBack.FlatAppearance.BorderSize = 0;
            roundedButtonGoBack.FlatStyle = FlatStyle.Flat;
            roundedButtonGoBack.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            roundedButtonGoBack.ForeColor = Color.FromArgb(139, 30, 63);
            roundedButtonGoBack.HoverBackColor = Color.FromArgb(250, 228, 234);
            roundedButtonGoBack.IconText = "";
            roundedButtonGoBack.Location = new Point(57, 36);
            roundedButtonGoBack.Margin = new Padding(6);
            roundedButtonGoBack.Name = "roundedButtonGoBack";
            roundedButtonGoBack.Size = new Size(234, 90);
            roundedButtonGoBack.TabIndex = 8;
            roundedButtonGoBack.Text = "Go back";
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
            labelMessageAssistantSubtitle.Click += labelAssistantSubtitle_Click;
            // 
            // MessagingForm
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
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
    }
}