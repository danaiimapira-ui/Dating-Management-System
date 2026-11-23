namespace DateConnect
{
    partial class ChatbotForm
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
            panelHeader = new Panel();
            buttonClearChat = new Button();
            pictureBoxCupid = new PictureBox();
            labelStatus = new Label();
            labelChatbotTitle = new Label();
            buttonGoBack = new Button();
            flowLayoutPanelQuickButtons = new FlowLayoutPanel();
            buttonDatingAdvice = new Button();
            buttonImproveProfile = new Button();
            buttonConversationStarters = new Button();
            buttonWhyWeMatch = new Button();
            buttonSafetyTips = new Button();
            buttonAppHelp = new Button();
            buttonDateIdeas = new Button();
            panelMessageBar = new Panel();
            buttonSend = new Button();
            textBoxMessage = new TextBox();
            panelChat = new Panel();
            flowLayoutPanelChat = new FlowLayoutPanel();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCupid).BeginInit();
            flowLayoutPanelQuickButtons.SuspendLayout();
            panelMessageBar.SuspendLayout();
            panelChat.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Transparent;
            panelHeader.BackgroundImage = Properties.Resources.chatbot_pink_waves;
            panelHeader.BackgroundImageLayout = ImageLayout.Stretch;
            panelHeader.Controls.Add(buttonClearChat);
            panelHeader.Controls.Add(pictureBoxCupid);
            panelHeader.Controls.Add(labelStatus);
            panelHeader.Controls.Add(labelChatbotTitle);
            panelHeader.Controls.Add(buttonGoBack);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(993, 180);
            panelHeader.TabIndex = 0;
            // 
            // buttonClearChat
            // 
            buttonClearChat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonClearChat.BackColor = Color.SeaShell;
            buttonClearChat.FlatStyle = FlatStyle.Flat;
            buttonClearChat.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonClearChat.Location = new Point(887, 12);
            buttonClearChat.Name = "buttonClearChat";
            buttonClearChat.Size = new Size(94, 29);
            buttonClearChat.TabIndex = 4;
            buttonClearChat.Text = "Clear Chat";
            buttonClearChat.UseVisualStyleBackColor = false;
            buttonClearChat.Click += buttonClearChat_Click;
            // 
            // pictureBoxCupid
            // 
            pictureBoxCupid.Anchor = AnchorStyles.Top;
            pictureBoxCupid.BackgroundImage = Properties.Resources.Cupid_Chatbot;
            pictureBoxCupid.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBoxCupid.Location = new Point(333, 24);
            pictureBoxCupid.Name = "pictureBoxCupid";
            pictureBoxCupid.Size = new Size(135, 135);
            pictureBoxCupid.TabIndex = 3;
            pictureBoxCupid.TabStop = false;
            // 
            // labelStatus
            // 
            labelStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelStatus.AutoSize = true;
            labelStatus.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelStatus.ForeColor = Color.DimGray;
            labelStatus.Location = new Point(869, 62);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(112, 20);
            labelStatus.TabIndex = 2;
            labelStatus.Text = "● Offline Mode";
            // 
            // labelChatbotTitle
            // 
            labelChatbotTitle.Anchor = AnchorStyles.Top;
            labelChatbotTitle.AutoSize = true;
            labelChatbotTitle.BackColor = Color.Transparent;
            labelChatbotTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelChatbotTitle.ForeColor = Color.Firebrick;
            labelChatbotTitle.Location = new Point(481, 62);
            labelChatbotTitle.Name = "labelChatbotTitle";
            labelChatbotTitle.Size = new Size(181, 46);
            labelChatbotTitle.TabIndex = 1;
            labelChatbotTitle.Text = "Ask Cupid";
            // 
            // buttonGoBack
            // 
            buttonGoBack.BackColor = Color.Moccasin;
            buttonGoBack.FlatStyle = FlatStyle.Flat;
            buttonGoBack.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBack.Location = new Point(12, 12);
            buttonGoBack.Name = "buttonGoBack";
            buttonGoBack.Size = new Size(110, 34);
            buttonGoBack.TabIndex = 0;
            buttonGoBack.Text = "Go Back";
            buttonGoBack.UseVisualStyleBackColor = false;
            buttonGoBack.Click += buttonGoBack_Click;
            // 
            // flowLayoutPanelQuickButtons
            // 
            flowLayoutPanelQuickButtons.AutoSize = true;
            flowLayoutPanelQuickButtons.BackColor = Color.Transparent;
            flowLayoutPanelQuickButtons.Controls.Add(buttonDatingAdvice);
            flowLayoutPanelQuickButtons.Controls.Add(buttonImproveProfile);
            flowLayoutPanelQuickButtons.Controls.Add(buttonConversationStarters);
            flowLayoutPanelQuickButtons.Controls.Add(buttonWhyWeMatch);
            flowLayoutPanelQuickButtons.Controls.Add(buttonSafetyTips);
            flowLayoutPanelQuickButtons.Controls.Add(buttonAppHelp);
            flowLayoutPanelQuickButtons.Controls.Add(buttonDateIdeas);
            flowLayoutPanelQuickButtons.Dock = DockStyle.Top;
            flowLayoutPanelQuickButtons.Location = new Point(0, 180);
            flowLayoutPanelQuickButtons.Name = "flowLayoutPanelQuickButtons";
            flowLayoutPanelQuickButtons.Padding = new Padding(10, 8, 10, 4);
            flowLayoutPanelQuickButtons.Size = new Size(993, 52);
            flowLayoutPanelQuickButtons.TabIndex = 1;
            // 
            // buttonDatingAdvice
            // 
            buttonDatingAdvice.AutoSize = true;
            buttonDatingAdvice.BackColor = Color.White;
            buttonDatingAdvice.FlatStyle = FlatStyle.Flat;
            buttonDatingAdvice.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDatingAdvice.ForeColor = Color.FromArgb(114, 36, 62);
            buttonDatingAdvice.Location = new Point(14, 12);
            buttonDatingAdvice.Margin = new Padding(4);
            buttonDatingAdvice.Name = "buttonDatingAdvice";
            buttonDatingAdvice.Size = new Size(116, 32);
            buttonDatingAdvice.TabIndex = 0;
            buttonDatingAdvice.Text = "Dating advice";
            buttonDatingAdvice.UseVisualStyleBackColor = false;
            // 
            // buttonImproveProfile
            // 
            buttonImproveProfile.AutoSize = true;
            buttonImproveProfile.BackColor = Color.White;
            buttonImproveProfile.FlatStyle = FlatStyle.Flat;
            buttonImproveProfile.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonImproveProfile.ForeColor = Color.FromArgb(114, 36, 62);
            buttonImproveProfile.Location = new Point(138, 12);
            buttonImproveProfile.Margin = new Padding(4);
            buttonImproveProfile.Name = "buttonImproveProfile";
            buttonImproveProfile.Size = new Size(156, 32);
            buttonImproveProfile.TabIndex = 1;
            buttonImproveProfile.Text = "Improve my profile";
            buttonImproveProfile.UseVisualStyleBackColor = false;
            // 
            // buttonConversationStarters
            // 
            buttonConversationStarters.AutoSize = true;
            buttonConversationStarters.BackColor = Color.White;
            buttonConversationStarters.FlatStyle = FlatStyle.Flat;
            buttonConversationStarters.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonConversationStarters.ForeColor = Color.FromArgb(114, 36, 62);
            buttonConversationStarters.Location = new Point(302, 12);
            buttonConversationStarters.Margin = new Padding(4);
            buttonConversationStarters.Name = "buttonConversationStarters";
            buttonConversationStarters.Size = new Size(171, 32);
            buttonConversationStarters.TabIndex = 2;
            buttonConversationStarters.Text = "Conversation starters";
            buttonConversationStarters.UseVisualStyleBackColor = false;
            // 
            // buttonWhyWeMatch
            // 
            buttonWhyWeMatch.AutoSize = true;
            buttonWhyWeMatch.BackColor = Color.White;
            buttonWhyWeMatch.FlatStyle = FlatStyle.Flat;
            buttonWhyWeMatch.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonWhyWeMatch.ForeColor = Color.FromArgb(114, 36, 62);
            buttonWhyWeMatch.Location = new Point(481, 12);
            buttonWhyWeMatch.Margin = new Padding(4);
            buttonWhyWeMatch.Name = "buttonWhyWeMatch";
            buttonWhyWeMatch.Size = new Size(125, 32);
            buttonWhyWeMatch.TabIndex = 4;
            buttonWhyWeMatch.Text = "Why we match";
            buttonWhyWeMatch.UseVisualStyleBackColor = false;
            // 
            // buttonSafetyTips
            // 
            buttonSafetyTips.AutoSize = true;
            buttonSafetyTips.BackColor = Color.White;
            buttonSafetyTips.FlatStyle = FlatStyle.Flat;
            buttonSafetyTips.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSafetyTips.ForeColor = Color.FromArgb(114, 36, 62);
            buttonSafetyTips.Location = new Point(614, 12);
            buttonSafetyTips.Margin = new Padding(4);
            buttonSafetyTips.Name = "buttonSafetyTips";
            buttonSafetyTips.Size = new Size(116, 32);
            buttonSafetyTips.TabIndex = 5;
            buttonSafetyTips.Text = "Safety tips";
            buttonSafetyTips.UseVisualStyleBackColor = false;
            // 
            // buttonAppHelp
            // 
            buttonAppHelp.AutoSize = true;
            buttonAppHelp.BackColor = Color.White;
            buttonAppHelp.FlatStyle = FlatStyle.Flat;
            buttonAppHelp.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAppHelp.ForeColor = Color.FromArgb(114, 36, 62);
            buttonAppHelp.Location = new Point(738, 12);
            buttonAppHelp.Margin = new Padding(4);
            buttonAppHelp.Name = "buttonAppHelp";
            buttonAppHelp.Size = new Size(116, 32);
            buttonAppHelp.TabIndex = 6;
            buttonAppHelp.Text = "App help";
            buttonAppHelp.UseVisualStyleBackColor = false;
            // 
            // buttonDateIdeas
            // 
            buttonDateIdeas.AutoSize = true;
            buttonDateIdeas.BackColor = Color.White;
            buttonDateIdeas.FlatStyle = FlatStyle.Flat;
            buttonDateIdeas.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDateIdeas.ForeColor = Color.FromArgb(114, 36, 62);
            buttonDateIdeas.Location = new Point(862, 12);
            buttonDateIdeas.Margin = new Padding(4);
            buttonDateIdeas.Name = "buttonDateIdeas";
            buttonDateIdeas.Size = new Size(116, 32);
            buttonDateIdeas.TabIndex = 3;
            buttonDateIdeas.Text = "Date ideas";
            buttonDateIdeas.UseVisualStyleBackColor = false;
            // 
            // panelMessageBar
            // 
            panelMessageBar.BackColor = Color.FromArgb(255, 215, 225);
            panelMessageBar.Controls.Add(buttonSend);
            panelMessageBar.Controls.Add(textBoxMessage);
            panelMessageBar.Dock = DockStyle.Bottom;
            panelMessageBar.Location = new Point(0, 883);
            panelMessageBar.Name = "panelMessageBar";
            panelMessageBar.Size = new Size(993, 70);
            panelMessageBar.TabIndex = 2;
            // 
            // buttonSend
            // 
            buttonSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSend.BackColor = Color.Transparent;
            buttonSend.BackgroundImage = Properties.Resources.Chatbot_send_message_icon;
            buttonSend.BackgroundImageLayout = ImageLayout.Zoom;
            buttonSend.FlatAppearance.BorderSize = 0;
            buttonSend.FlatAppearance.MouseDownBackColor = Color.Transparent;
            buttonSend.FlatAppearance.MouseOverBackColor = Color.Transparent;
            buttonSend.FlatStyle = FlatStyle.Flat;
            buttonSend.Location = new Point(924, 10);
            buttonSend.Name = "buttonSend";
            buttonSend.Size = new Size(50, 50);
            buttonSend.TabIndex = 1;
            buttonSend.UseVisualStyleBackColor = false;
            buttonSend.Click += buttonSend_Click;
            // 
            // textBoxMessage
            // 
            textBoxMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxMessage.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxMessage.Location = new Point(14, 20);
            textBoxMessage.Name = "textBoxMessage";
            textBoxMessage.PlaceholderText = "Type a message";
            textBoxMessage.Size = new Size(893, 31);
            textBoxMessage.TabIndex = 0;
            // 
            // panelChat
            // 
            panelChat.BackColor = Color.Transparent;
            panelChat.Controls.Add(flowLayoutPanelChat);
            panelChat.Dock = DockStyle.Fill;
            panelChat.Location = new Point(0, 232);
            panelChat.Name = "panelChat";
            panelChat.Padding = new Padding(15, 5, 15, 10);
            panelChat.Size = new Size(993, 651);
            panelChat.TabIndex = 3;
            // 
            // flowLayoutPanelChat
            // 
            flowLayoutPanelChat.AutoScroll = true;
            flowLayoutPanelChat.BackColor = Color.FromArgb(255, 245, 248);
            flowLayoutPanelChat.Dock = DockStyle.Fill;
            flowLayoutPanelChat.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelChat.Location = new Point(15, 5);
            flowLayoutPanelChat.Name = "flowLayoutPanelChat";
            flowLayoutPanelChat.Padding = new Padding(10);
            flowLayoutPanelChat.Size = new Size(963, 636);
            flowLayoutPanelChat.TabIndex = 0;
            flowLayoutPanelChat.WrapContents = false;
            flowLayoutPanelChat.Resize += flowLayoutPanelChat_Resize;
            // 
            // ChatbotForm
            // 
            AcceptButton = buttonSend;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            ClientSize = new Size(993, 953);
            Controls.Add(panelChat);
            Controls.Add(panelMessageBar);
            Controls.Add(flowLayoutPanelQuickButtons);
            Controls.Add(panelHeader);
            MinimumSize = new Size(800, 650);
            Name = "ChatbotForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ask Cupid - Date Connect";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCupid).EndInit();
            flowLayoutPanelQuickButtons.ResumeLayout(false);
            flowLayoutPanelQuickButtons.PerformLayout();
            panelMessageBar.ResumeLayout(false);
            panelMessageBar.PerformLayout();
            panelChat.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelHeader;
        private Button buttonGoBack;
        private Label labelChatbotTitle;
        private Label labelStatus;
        private FlowLayoutPanel flowLayoutPanelQuickButtons;
        private Button buttonDatingAdvice;
        private Button buttonImproveProfile;
        private Button buttonConversationStarters;
        private Button buttonWhyWeMatch;
        private Button buttonSafetyTips;
        private Button buttonAppHelp;
        private Button buttonDateIdeas;
        private Panel panelMessageBar;
        private TextBox textBoxMessage;
        private Button buttonSend;
        private Panel panelChat;
        private FlowLayoutPanel flowLayoutPanelChat;
        private PictureBox pictureBoxCupid;
        private Button buttonClearChat;
    }
}