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
            panelBanner = new Panel();
            flowLayoutHeader = new FlowLayoutPanel();
            pictureBoxMessagesHearts2 = new PictureBox();
            pictureBoxHearts1 = new PictureBox();
            labelMessage = new Label();
            buttonGoBack = new Button();
            panelChatList = new Panel();
            flowLayoutPanelChatList = new FlowLayoutPanel();
            labelYourChats = new Label();
            flowLayoutChats = new FlowLayoutPanel();
            panelChat = new Panel();
            flowLayoutPanelMessages = new FlowLayoutPanel();
            panelSend = new Panel();
            buttonSend = new Button();
            textBoxMessage = new TextBox();
            panelChatHeader = new Panel();
            labelChatSubtitle = new Label();
            labelChatName = new Label();
            pictureBoxChatAvatar = new PictureBox();
            timerRefresh = new System.Windows.Forms.Timer(components);
            panelBanner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMessagesHearts2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHearts1).BeginInit();
            panelChatList.SuspendLayout();
            flowLayoutPanelChatList.SuspendLayout();
            panelChat.SuspendLayout();
            panelSend.SuspendLayout();
            panelChatHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxChatAvatar).BeginInit();
            SuspendLayout();
            // 
            // panelBanner
            // 
            panelBanner.BackColor = Color.Transparent;
            panelBanner.BackgroundImage = Properties.Resources.messages_waves;
            panelBanner.BackgroundImageLayout = ImageLayout.Stretch;
            panelBanner.Controls.Add(flowLayoutHeader);
            panelBanner.Controls.Add(pictureBoxMessagesHearts2);
            panelBanner.Controls.Add(pictureBoxHearts1);
            panelBanner.Controls.Add(labelMessage);
            panelBanner.Controls.Add(buttonGoBack);
            panelBanner.Dock = DockStyle.Top;
            panelBanner.Location = new Point(0, 0);
            panelBanner.Margin = new Padding(6);
            panelBanner.Name = "panelBanner";
            panelBanner.Size = new Size(2374, 410);
            panelBanner.TabIndex = 0;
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
            // pictureBoxMessagesHearts2
            // 
            pictureBoxMessagesHearts2.Anchor = AnchorStyles.None;
            pictureBoxMessagesHearts2.BackgroundImage = Properties.Resources.Messages_heart_right;
            pictureBoxMessagesHearts2.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBoxMessagesHearts2.Location = new Point(1424, 55);
            pictureBoxMessagesHearts2.Margin = new Padding(10, 0, 10, 0);
            pictureBoxMessagesHearts2.Name = "pictureBoxMessagesHearts2";
            pictureBoxMessagesHearts2.Size = new Size(404, 139);
            pictureBoxMessagesHearts2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxMessagesHearts2.TabIndex = 3;
            pictureBoxMessagesHearts2.TabStop = false;
            // 
            // pictureBoxHearts1
            // 
            pictureBoxHearts1.Anchor = AnchorStyles.None;
            pictureBoxHearts1.BackgroundImage = Properties.Resources.Messages_heart_left;
            pictureBoxHearts1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBoxHearts1.Location = new Point(552, 55);
            pictureBoxHearts1.Margin = new Padding(10, 0, 10, 0);
            pictureBoxHearts1.Name = "pictureBoxHearts1";
            pictureBoxHearts1.Size = new Size(404, 139);
            pictureBoxHearts1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxHearts1.TabIndex = 2;
            pictureBoxHearts1.TabStop = false;
            // 
            // labelMessage
            // 
            labelMessage.Anchor = AnchorStyles.None;
            labelMessage.AutoSize = true;
            labelMessage.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMessage.ForeColor = Color.Firebrick;
            labelMessage.Location = new Point(999, 68);
            labelMessage.Margin = new Padding(10, 0, 10, 0);
            labelMessage.Name = "labelMessage";
            labelMessage.Size = new Size(378, 99);
            labelMessage.TabIndex = 1;
            labelMessage.Text = "Messages";
            // 
            // buttonGoBack
            // 
            buttonGoBack.BackColor = Color.Moccasin;
            buttonGoBack.FlatStyle = FlatStyle.Flat;
            buttonGoBack.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBack.Location = new Point(26, 25);
            buttonGoBack.Margin = new Padding(6);
            buttonGoBack.Name = "buttonGoBack";
            buttonGoBack.Size = new Size(208, 72);
            buttonGoBack.TabIndex = 0;
            buttonGoBack.Text = "Go Back";
            buttonGoBack.UseVisualStyleBackColor = false;
            buttonGoBack.Click += buttonGoBack_Click;
            // 
            // panelChatList
            // 
            panelChatList.BackColor = Color.FromArgb(255, 240, 243);
            panelChatList.Controls.Add(flowLayoutPanelChatList);
            panelChatList.Dock = DockStyle.Left;
            panelChatList.Location = new Point(0, 410);
            panelChatList.Margin = new Padding(6);
            panelChatList.Name = "panelChatList";
            panelChatList.Size = new Size(610, 1134);
            panelChatList.TabIndex = 1;
            // 
            // flowLayoutPanelChatList
            // 
            flowLayoutPanelChatList.Controls.Add(labelYourChats);
            flowLayoutPanelChatList.Controls.Add(flowLayoutChats);
            flowLayoutPanelChatList.Dock = DockStyle.Fill;
            flowLayoutPanelChatList.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelChatList.Location = new Point(0, 0);
            flowLayoutPanelChatList.Margin = new Padding(6);
            flowLayoutPanelChatList.Name = "flowLayoutPanelChatList";
            flowLayoutPanelChatList.Size = new Size(610, 1134);
            flowLayoutPanelChatList.TabIndex = 1;
            flowLayoutPanelChatList.WrapContents = false;
            // 
            // labelYourChats
            // 
            labelYourChats.Anchor = AnchorStyles.Top;
            labelYourChats.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelYourChats.ForeColor = Color.Firebrick;
            labelYourChats.Location = new Point(6, 0);
            labelYourChats.Margin = new Padding(6, 0, 6, 0);
            labelYourChats.Name = "labelYourChats";
            labelYourChats.Padding = new Padding(26, 0, 0, 0);
            labelYourChats.Size = new Size(604, 82);
            labelYourChats.TabIndex = 0;
            labelYourChats.Text = "Your Chats";
            labelYourChats.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // flowLayoutChats
            // 
            flowLayoutChats.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            flowLayoutChats.AutoScroll = true;
            flowLayoutChats.FlowDirection = FlowDirection.TopDown;
            flowLayoutChats.Location = new Point(3, 85);
            flowLayoutChats.Name = "flowLayoutChats";
            flowLayoutChats.Size = new Size(610, 1049);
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
            panelChat.Location = new Point(610, 410);
            panelChat.Margin = new Padding(6);
            panelChat.Name = "panelChat";
            panelChat.Size = new Size(1764, 1134);
            panelChat.TabIndex = 2;
            // 
            // flowLayoutPanelMessages
            // 
            flowLayoutPanelMessages.AutoScroll = true;
            flowLayoutPanelMessages.Dock = DockStyle.Fill;
            flowLayoutPanelMessages.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelMessages.Location = new Point(0, 133);
            flowLayoutPanelMessages.Margin = new Padding(6);
            flowLayoutPanelMessages.Name = "flowLayoutPanelMessages";
            flowLayoutPanelMessages.Padding = new Padding(26, 25, 26, 25);
            flowLayoutPanelMessages.Size = new Size(1764, 857);
            flowLayoutPanelMessages.TabIndex = 1;
            flowLayoutPanelMessages.WrapContents = false;
            // 
            // panelSend
            // 
            panelSend.BackColor = Color.FromArgb(255, 240, 243);
            panelSend.Controls.Add(buttonSend);
            panelSend.Controls.Add(textBoxMessage);
            panelSend.Dock = DockStyle.Bottom;
            panelSend.Location = new Point(0, 990);
            panelSend.Margin = new Padding(6);
            panelSend.Name = "panelSend";
            panelSend.Size = new Size(1764, 144);
            panelSend.TabIndex = 1;
            // 
            // buttonSend
            // 
            buttonSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSend.BackColor = Color.Transparent;
            buttonSend.BackgroundImage = Properties.Resources.Message_Icon;
            buttonSend.BackgroundImageLayout = ImageLayout.Zoom;
            buttonSend.FlatAppearance.BorderSize = 0;
            buttonSend.FlatAppearance.MouseDownBackColor = Color.FromArgb(170, 45, 90);
            buttonSend.FlatAppearance.MouseOverBackColor = Color.FromArgb(190, 60, 105);
            buttonSend.FlatStyle = FlatStyle.Flat;
            buttonSend.Location = new Point(1606, 14);
            buttonSend.Margin = new Padding(6);
            buttonSend.Name = "buttonSend";
            buttonSend.Size = new Size(132, 127);
            buttonSend.TabIndex = 3;
            buttonSend.UseVisualStyleBackColor = false;
            buttonSend.Click += buttonSend_Click;
            // 
            // textBoxMessage
            // 
            textBoxMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxMessage.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxMessage.ForeColor = Color.Firebrick;
            textBoxMessage.Location = new Point(32, 35);
            textBoxMessage.Margin = new Padding(6);
            textBoxMessage.Multiline = true;
            textBoxMessage.Name = "textBoxMessage";
            textBoxMessage.PlaceholderText = "Type a message";
            textBoxMessage.Size = new Size(1557, 58);
            textBoxMessage.TabIndex = 0;
            // 
            // panelChatHeader
            // 
            panelChatHeader.BackColor = Color.FromArgb(255, 240, 243);
            panelChatHeader.Controls.Add(labelChatSubtitle);
            panelChatHeader.Controls.Add(labelChatName);
            panelChatHeader.Controls.Add(pictureBoxChatAvatar);
            panelChatHeader.Dock = DockStyle.Top;
            panelChatHeader.Location = new Point(0, 0);
            panelChatHeader.Margin = new Padding(6);
            panelChatHeader.Name = "panelChatHeader";
            panelChatHeader.Size = new Size(1764, 133);
            panelChatHeader.TabIndex = 0;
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
            // pictureBoxChatAvatar
            // 
            pictureBoxChatAvatar.BackColor = Color.FromArgb(240, 153, 123);
            pictureBoxChatAvatar.Location = new Point(32, 20);
            pictureBoxChatAvatar.Margin = new Padding(6);
            pictureBoxChatAvatar.Name = "pictureBoxChatAvatar";
            pictureBoxChatAvatar.Size = new Size(96, 92);
            pictureBoxChatAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxChatAvatar.TabIndex = 0;
            pictureBoxChatAvatar.TabStop = false;
            // 
            // timerRefresh
            // 
            timerRefresh.Interval = 3000;
            // 
            // Messaging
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
            Name = "Messaging";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Messaging - DateConnect";
            panelBanner.ResumeLayout(false);
            panelBanner.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMessagesHearts2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHearts1).EndInit();
            panelChatList.ResumeLayout(false);
            flowLayoutPanelChatList.ResumeLayout(false);
            panelChat.ResumeLayout(false);
            panelSend.ResumeLayout(false);
            panelSend.PerformLayout();
            panelChatHeader.ResumeLayout(false);
            panelChatHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxChatAvatar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelBanner;
        private Label labelMessage;
        private Button buttonGoBack;
        private Panel panelChatList;
        private Label labelYourChats;
        private FlowLayoutPanel flowLayoutPanelChatList;
        private Panel panelChat;
        private Panel panelChatHeader;
        private PictureBox pictureBoxChatAvatar;
        private Label labelChatName;
        private Label labelChatSubtitle;
        private Panel panelSend;
        private TextBox textBoxMessage;
        private FlowLayoutPanel flowLayoutPanelMessages;
        private Button buttonSend;
        private System.Windows.Forms.Timer timerRefresh;
        private PictureBox pictureBoxMessagesHearts2;
        private PictureBox pictureBoxHearts1;
        private FlowLayoutPanel flowLayoutChats;
        private FlowLayoutPanel flowLayoutHeader;
    }
}