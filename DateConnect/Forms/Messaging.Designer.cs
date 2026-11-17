namespace DateConnect
{
    partial class Messaging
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
            labelMessage = new Label();
            buttonGoBack = new Button();
            panelChatList = new Panel();
            flowLayoutPanelChatList = new FlowLayoutPanel();
            labelYourChats = new Label();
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
            pictureBoxHearts1 = new PictureBox();
            pictureBoxMessagesHearts2 = new PictureBox();
            panelBanner.SuspendLayout();
            panelChatList.SuspendLayout();
            flowLayoutPanelChatList.SuspendLayout();
            panelChat.SuspendLayout();
            panelSend.SuspendLayout();
            panelChatHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxChatAvatar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHearts1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMessagesHearts2).BeginInit();
            SuspendLayout();
            // 
            // panelBanner
            // 
            panelBanner.BackColor = Color.Transparent;
            panelBanner.BackgroundImage = Properties.Resources.messages_waves;
            panelBanner.BackgroundImageLayout = ImageLayout.Stretch;
            panelBanner.Controls.Add(pictureBoxMessagesHearts2);
            panelBanner.Controls.Add(pictureBoxHearts1);
            panelBanner.Controls.Add(labelMessage);
            panelBanner.Controls.Add(buttonGoBack);
            panelBanner.Dock = DockStyle.Top;
            panelBanner.Location = new Point(0, 0);
            panelBanner.Name = "panelBanner";
            panelBanner.Size = new Size(1117, 200);
            panelBanner.TabIndex = 0;
            // 
            // labelMessage
            // 
            labelMessage.Anchor = AnchorStyles.Top;
            labelMessage.AutoSize = true;
            labelMessage.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMessage.ForeColor = Color.Firebrick;
            labelMessage.Location = new Point(470, 33);
            labelMessage.Name = "labelMessage";
            labelMessage.Size = new Size(188, 50);
            labelMessage.TabIndex = 1;
            labelMessage.Text = "Messages";
            // 
            // buttonGoBack
            // 
            buttonGoBack.BackColor = Color.Moccasin;
            buttonGoBack.FlatStyle = FlatStyle.Flat;
            buttonGoBack.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBack.Location = new Point(12, 12);
            buttonGoBack.Name = "buttonGoBack";
            buttonGoBack.Size = new Size(98, 35);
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
            panelChatList.Location = new Point(0, 200);
            panelChatList.Name = "panelChatList";
            panelChatList.Size = new Size(287, 553);
            panelChatList.TabIndex = 1;
            // 
            // flowLayoutPanelChatList
            // 
            flowLayoutPanelChatList.AutoScroll = true;
            flowLayoutPanelChatList.Controls.Add(labelYourChats);
            flowLayoutPanelChatList.Dock = DockStyle.Fill;
            flowLayoutPanelChatList.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelChatList.Location = new Point(0, 0);
            flowLayoutPanelChatList.Name = "flowLayoutPanelChatList";
            flowLayoutPanelChatList.Size = new Size(287, 553);
            flowLayoutPanelChatList.TabIndex = 1;
            flowLayoutPanelChatList.WrapContents = false;
            // 
            // labelYourChats
            // 
            labelYourChats.Anchor = AnchorStyles.Top;
            labelYourChats.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelYourChats.ForeColor = Color.Firebrick;
            labelYourChats.Location = new Point(3, 0);
            labelYourChats.Name = "labelYourChats";
            labelYourChats.Padding = new Padding(12, 0, 0, 0);
            labelYourChats.Size = new Size(284, 40);
            labelYourChats.TabIndex = 0;
            labelYourChats.Text = "Your Chats";
            labelYourChats.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelChat
            // 
            panelChat.BackColor = Color.FromArgb(255, 253, 247);
            panelChat.Controls.Add(flowLayoutPanelMessages);
            panelChat.Controls.Add(panelSend);
            panelChat.Controls.Add(panelChatHeader);
            panelChat.Dock = DockStyle.Fill;
            panelChat.Location = new Point(287, 200);
            panelChat.Name = "panelChat";
            panelChat.Size = new Size(830, 553);
            panelChat.TabIndex = 2;
            // 
            // flowLayoutPanelMessages
            // 
            flowLayoutPanelMessages.AutoScroll = true;
            flowLayoutPanelMessages.Dock = DockStyle.Fill;
            flowLayoutPanelMessages.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelMessages.Location = new Point(0, 65);
            flowLayoutPanelMessages.Name = "flowLayoutPanelMessages";
            flowLayoutPanelMessages.Padding = new Padding(12);
            flowLayoutPanelMessages.Size = new Size(830, 418);
            flowLayoutPanelMessages.TabIndex = 1;
            flowLayoutPanelMessages.WrapContents = false;
            // 
            // panelSend
            // 
            panelSend.BackColor = Color.FromArgb(255, 240, 243);
            panelSend.Controls.Add(buttonSend);
            panelSend.Controls.Add(textBoxMessage);
            panelSend.Dock = DockStyle.Bottom;
            panelSend.Location = new Point(0, 483);
            panelSend.Name = "panelSend";
            panelSend.Size = new Size(830, 70);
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
            buttonSend.Location = new Point(756, 7);
            buttonSend.Name = "buttonSend";
            buttonSend.Size = new Size(62, 62);
            buttonSend.TabIndex = 3;
            buttonSend.UseVisualStyleBackColor = false;
            // 
            // textBoxMessage
            // 
            textBoxMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxMessage.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxMessage.ForeColor = Color.Firebrick;
            textBoxMessage.Location = new Point(15, 23);
            textBoxMessage.Name = "textBoxMessage";
            textBoxMessage.PlaceholderText = "Type a message";
            textBoxMessage.Size = new Size(735, 30);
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
            panelChatHeader.Name = "panelChatHeader";
            panelChatHeader.Size = new Size(830, 65);
            panelChatHeader.TabIndex = 0;
            // 
            // labelChatSubtitle
            // 
            labelChatSubtitle.AutoSize = true;
            labelChatSubtitle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelChatSubtitle.ForeColor = Color.FromArgb(153, 53, 86);
            labelChatSubtitle.Location = new Point(72, 37);
            labelChatSubtitle.Name = "labelChatSubtitle";
            labelChatSubtitle.Size = new Size(213, 20);
            labelChatSubtitle.TabIndex = 2;
            labelChatSubtitle.Text = "♥ Choose someone on the left";
            // 
            // labelChatName
            // 
            labelChatName.AutoSize = true;
            labelChatName.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelChatName.ForeColor = Color.Firebrick;
            labelChatName.Location = new Point(66, 10);
            labelChatName.Name = "labelChatName";
            labelChatName.Size = new Size(114, 23);
            labelChatName.TabIndex = 1;
            labelChatName.Text = "Select a Chat";
            // 
            // pictureBoxChatAvatar
            // 
            pictureBoxChatAvatar.BackColor = Color.FromArgb(240, 153, 123);
            pictureBoxChatAvatar.Location = new Point(15, 10);
            pictureBoxChatAvatar.Name = "pictureBoxChatAvatar";
            pictureBoxChatAvatar.Size = new Size(45, 45);
            pictureBoxChatAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxChatAvatar.TabIndex = 0;
            pictureBoxChatAvatar.TabStop = false;
            // 
            // timerRefresh
            // 
            timerRefresh.Interval = 3000;
            // 
            // pictureBoxHearts1
            // 
            pictureBoxHearts1.Anchor = AnchorStyles.Top;
            pictureBoxHearts1.BackgroundImage = Properties.Resources.Messages_heart_left;
            pictureBoxHearts1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBoxHearts1.Location = new Point(260, 27);
            pictureBoxHearts1.Name = "pictureBoxHearts1";
            pictureBoxHearts1.Size = new Size(190, 68);
            pictureBoxHearts1.TabIndex = 2;
            pictureBoxHearts1.TabStop = false;
            // 
            // pictureBoxMessagesHearts2
            // 
            pictureBoxMessagesHearts2.Anchor = AnchorStyles.Left;
            pictureBoxMessagesHearts2.BackgroundImage = Properties.Resources.Messages_heart_right;
            pictureBoxMessagesHearts2.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBoxMessagesHearts2.Location = new Point(670, 27);
            pictureBoxMessagesHearts2.Name = "pictureBoxMessagesHearts2";
            pictureBoxMessagesHearts2.Size = new Size(190, 68);
            pictureBoxMessagesHearts2.TabIndex = 3;
            pictureBoxMessagesHearts2.TabStop = false;
            // 
            // Messaging
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            ClientSize = new Size(1117, 753);
            Controls.Add(panelChat);
            Controls.Add(panelChatList);
            Controls.Add(panelBanner);
            MinimumSize = new Size(1135, 758);
            Name = "Messaging";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Messaging - DateConnect";
            panelBanner.ResumeLayout(false);
            panelBanner.PerformLayout();
            panelChatList.ResumeLayout(false);
            flowLayoutPanelChatList.ResumeLayout(false);
            panelChat.ResumeLayout(false);
            panelSend.ResumeLayout(false);
            panelSend.PerformLayout();
            panelChatHeader.ResumeLayout(false);
            panelChatHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxChatAvatar).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHearts1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMessagesHearts2).EndInit();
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
    }
}