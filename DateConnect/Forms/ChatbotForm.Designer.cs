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
            flowLayoutPanelHeaderLeft = new FlowLayoutPanel();
            buttonGoBack = new RoundedButton();
            pictureBoxCupid = new PictureBox();
            labelChatbotTitle = new Label();
            panelTitleDivider = new Panel();
            labelChatbotSubtitle = new Label();
            labelStatus = new Label();
            buttonClearChat = new RoundedButton();
            flowLayoutPanelQuickButtons = new FlowLayoutPanel();
            buttonDatingAdvice = new RoundedButton();
            buttonImproveProfile = new RoundedButton();
            buttonConversationStarters = new RoundedButton();
            buttonWhyWeMatch = new RoundedButton();
            buttonSafetyTips = new RoundedButton();
            buttonAppHelp = new RoundedButton();
            buttonDateIdeas = new RoundedButton();
            panelMessageBar = new Panel();
            roundedPanelMessage = new RoundedPanel();
            buttonSend = new RoundedButton();
            textBoxMessage = new TextBox();
            panelChat = new Panel();
            panelChatClip = new Panel();
            flowLayoutPanelChat = new FlowLayoutPanel();
            chatScrollBar = new ChatScrollBar();
            panelHeader.SuspendLayout();
            flowLayoutPanelHeaderLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCupid).BeginInit();
            flowLayoutPanelQuickButtons.SuspendLayout();
            panelMessageBar.SuspendLayout();
            roundedPanelMessage.SuspendLayout();
            panelChat.SuspendLayout();
            panelChatClip.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(139, 30, 63);
            panelHeader.Controls.Add(flowLayoutPanelHeaderLeft);
            panelHeader.Controls.Add(labelStatus);
            panelHeader.Controls.Add(buttonClearChat);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1100, 100);
            panelHeader.TabIndex = 0;
            // 
            // flowLayoutPanelHeaderLeft
            // 
            flowLayoutPanelHeaderLeft.AutoSize = true;
            flowLayoutPanelHeaderLeft.BackColor = Color.FromArgb(139, 30, 63);
            flowLayoutPanelHeaderLeft.Controls.Add(buttonGoBack);
            flowLayoutPanelHeaderLeft.Controls.Add(pictureBoxCupid);
            flowLayoutPanelHeaderLeft.Controls.Add(labelChatbotTitle);
            flowLayoutPanelHeaderLeft.Controls.Add(panelTitleDivider);
            flowLayoutPanelHeaderLeft.Controls.Add(labelChatbotSubtitle);
            flowLayoutPanelHeaderLeft.Dock = DockStyle.Left;
            flowLayoutPanelHeaderLeft.Location = new Point(0, 0);
            flowLayoutPanelHeaderLeft.Name = "flowLayoutPanelHeaderLeft";
            flowLayoutPanelHeaderLeft.Padding = new Padding(12, 0, 0, 0);
            flowLayoutPanelHeaderLeft.Size = new Size(575, 100);
            flowLayoutPanelHeaderLeft.TabIndex = 0;
            flowLayoutPanelHeaderLeft.WrapContents = false;
            // 
            // buttonGoBack
            // 
            buttonGoBack.BackColor = Color.FromArgb(139, 30, 63);
            buttonGoBack.CornerRadius = 20;
            buttonGoBack.FlatStyle = FlatStyle.Flat;
            buttonGoBack.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonGoBack.ForeColor = Color.White;
            buttonGoBack.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonGoBack.IconText = "";
            buttonGoBack.Location = new Point(15, 22);
            buttonGoBack.Margin = new Padding(3, 30, 6, 0);
            buttonGoBack.Name = "buttonGoBack";
            buttonGoBack.Size = new Size(40, 40);
            buttonGoBack.TabIndex = 0;
            buttonGoBack.UseVisualStyleBackColor = false;
            buttonGoBack.Click += buttonGoBack_Click;
            // 
            // pictureBoxCupid
            // 
            pictureBoxCupid.BackColor = Color.Transparent;
            pictureBoxCupid.Image = Properties.Resources.Chatbot_Heart;
            pictureBoxCupid.Location = new Point(64, 12);
            pictureBoxCupid.Margin = new Padding(3, 10, 10, 0);
            pictureBoxCupid.Name = "pictureBoxCupid";
            pictureBoxCupid.Size = new Size(80, 80);
            pictureBoxCupid.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxCupid.TabIndex = 1;
            pictureBoxCupid.TabStop = false;
            // 
            // labelChatbotTitle
            // 
            labelChatbotTitle.AutoSize = true;
            labelChatbotTitle.Font = new Font("Georgia", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            labelChatbotTitle.ForeColor = Color.White;
            labelChatbotTitle.Location = new Point(147, 15);
            labelChatbotTitle.Margin = new Padding(3, 23, 14, 0);
            labelChatbotTitle.Name = "labelChatbotTitle";
            labelChatbotTitle.Size = new Size(145, 46);
            labelChatbotTitle.TabIndex = 2;
            labelChatbotTitle.Text = "Cupid";
            // 
            // panelTitleDivider
            // 
            panelTitleDivider.BackColor = Color.FromArgb(214, 150, 170);
            panelTitleDivider.Location = new Point(309, 24);
            panelTitleDivider.Margin = new Padding(3, 32, 16, 0);
            panelTitleDivider.Name = "panelTitleDivider";
            panelTitleDivider.Size = new Size(2, 36);
            panelTitleDivider.TabIndex = 3;
            // 
            // labelChatbotSubtitle
            // 
            labelChatbotSubtitle.AutoSize = true;
            labelChatbotSubtitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelChatbotSubtitle.ForeColor = Color.White;
            labelChatbotSubtitle.Location = new Point(330, 26);
            labelChatbotSubtitle.Margin = new Padding(3, 34, 3, 0);
            labelChatbotSubtitle.Name = "labelChatbotSubtitle";
            labelChatbotSubtitle.Size = new Size(232, 31);
            labelChatbotSubtitle.TabIndex = 4;
            labelChatbotSubtitle.Text = "Your Dating Assistant";
            // 
            // labelStatus
            // 
            labelStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelStatus.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelStatus.ForeColor = Color.FromArgb(240, 200, 212);
            labelStatus.Location = new Point(794, 38);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(136, 24);
            labelStatus.TabIndex = 1;
            labelStatus.Text = "● Offline Mode";
            labelStatus.TextAlign = ContentAlignment.MiddleRight;
            // 
            // buttonClearChat
            // 
            buttonClearChat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonClearChat.BackColor = Color.FromArgb(139, 30, 63);
            buttonClearChat.BorderColor = Color.FromArgb(240, 200, 212);
            buttonClearChat.CornerRadius = 19;
            buttonClearChat.FlatStyle = FlatStyle.Flat;
            buttonClearChat.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonClearChat.ForeColor = Color.White;
            buttonClearChat.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonClearChat.IconText = "";
            buttonClearChat.Location = new Point(944, 31);
            buttonClearChat.Name = "buttonClearChat";
            buttonClearChat.Size = new Size(136, 38);
            buttonClearChat.TabIndex = 2;
            buttonClearChat.Text = "Clear chat";
            buttonClearChat.UseVisualStyleBackColor = false;
            buttonClearChat.Click += buttonClearChat_Click;
            // 
            // flowLayoutPanelQuickButtons
            // 
            flowLayoutPanelQuickButtons.AutoSize = true;
            flowLayoutPanelQuickButtons.BackColor = Color.FromArgb(255, 248, 245);
            flowLayoutPanelQuickButtons.Controls.Add(buttonDatingAdvice);
            flowLayoutPanelQuickButtons.Controls.Add(buttonImproveProfile);
            flowLayoutPanelQuickButtons.Controls.Add(buttonConversationStarters);
            flowLayoutPanelQuickButtons.Controls.Add(buttonWhyWeMatch);
            flowLayoutPanelQuickButtons.Controls.Add(buttonSafetyTips);
            flowLayoutPanelQuickButtons.Controls.Add(buttonAppHelp);
            flowLayoutPanelQuickButtons.Controls.Add(buttonDateIdeas);
            flowLayoutPanelQuickButtons.Dock = DockStyle.Top;
            flowLayoutPanelQuickButtons.Location = new Point(0, 84);
            flowLayoutPanelQuickButtons.Name = "flowLayoutPanelQuickButtons";
            flowLayoutPanelQuickButtons.Padding = new Padding(18, 14, 18, 6);
            flowLayoutPanelQuickButtons.Size = new Size(1100, 124);
            flowLayoutPanelQuickButtons.TabIndex = 1;
            // 
            // buttonDatingAdvice
            // 
            buttonDatingAdvice.BackColor = Color.FromArgb(248, 222, 230);
            buttonDatingAdvice.CornerRadius = 21;
            buttonDatingAdvice.FlatStyle = FlatStyle.Flat;
            buttonDatingAdvice.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDatingAdvice.ForeColor = Color.FromArgb(139, 30, 63);
            buttonDatingAdvice.HoverBackColor = Color.FromArgb(242, 205, 216);
            buttonDatingAdvice.IconText = "";
            buttonDatingAdvice.Location = new Point(23, 19);
            buttonDatingAdvice.Margin = new Padding(5);
            buttonDatingAdvice.Name = "buttonDatingAdvice";
            buttonDatingAdvice.Size = new Size(172, 42);
            buttonDatingAdvice.TabIndex = 0;
            buttonDatingAdvice.Text = "Dating advice";
            buttonDatingAdvice.UseVisualStyleBackColor = false;
            // 
            // buttonImproveProfile
            // 
            buttonImproveProfile.BackColor = Color.FromArgb(248, 222, 230);
            buttonImproveProfile.CornerRadius = 21;
            buttonImproveProfile.FlatStyle = FlatStyle.Flat;
            buttonImproveProfile.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonImproveProfile.ForeColor = Color.FromArgb(139, 30, 63);
            buttonImproveProfile.HoverBackColor = Color.FromArgb(242, 205, 216);
            buttonImproveProfile.IconText = "";
            buttonImproveProfile.Location = new Point(205, 19);
            buttonImproveProfile.Margin = new Padding(5);
            buttonImproveProfile.Name = "buttonImproveProfile";
            buttonImproveProfile.Size = new Size(212, 42);
            buttonImproveProfile.TabIndex = 1;
            buttonImproveProfile.Text = "Improve my profile";
            buttonImproveProfile.UseVisualStyleBackColor = false;
            // 
            // buttonConversationStarters
            // 
            buttonConversationStarters.BackColor = Color.FromArgb(248, 222, 230);
            buttonConversationStarters.CornerRadius = 21;
            buttonConversationStarters.FlatStyle = FlatStyle.Flat;
            buttonConversationStarters.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonConversationStarters.ForeColor = Color.FromArgb(139, 30, 63);
            buttonConversationStarters.HoverBackColor = Color.FromArgb(242, 205, 216);
            buttonConversationStarters.IconText = "";
            buttonConversationStarters.Location = new Point(427, 19);
            buttonConversationStarters.Margin = new Padding(5);
            buttonConversationStarters.Name = "buttonConversationStarters";
            buttonConversationStarters.Size = new Size(238, 42);
            buttonConversationStarters.TabIndex = 2;
            buttonConversationStarters.Text = "Conversation starters";
            buttonConversationStarters.UseVisualStyleBackColor = false;
            // 
            // buttonWhyWeMatch
            // 
            buttonWhyWeMatch.BackColor = Color.FromArgb(248, 222, 230);
            buttonWhyWeMatch.CornerRadius = 21;
            buttonWhyWeMatch.FlatStyle = FlatStyle.Flat;
            buttonWhyWeMatch.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonWhyWeMatch.ForeColor = Color.FromArgb(139, 30, 63);
            buttonWhyWeMatch.HoverBackColor = Color.FromArgb(242, 205, 216);
            buttonWhyWeMatch.IconText = "";
            buttonWhyWeMatch.Location = new Point(675, 19);
            buttonWhyWeMatch.Margin = new Padding(5);
            buttonWhyWeMatch.Name = "buttonWhyWeMatch";
            buttonWhyWeMatch.Size = new Size(176, 42);
            buttonWhyWeMatch.TabIndex = 4;
            buttonWhyWeMatch.Text = "Why we match";
            buttonWhyWeMatch.UseVisualStyleBackColor = false;
            // 
            // buttonSafetyTips
            // 
            buttonSafetyTips.BackColor = Color.FromArgb(248, 222, 230);
            buttonSafetyTips.CornerRadius = 21;
            buttonSafetyTips.FlatStyle = FlatStyle.Flat;
            buttonSafetyTips.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSafetyTips.ForeColor = Color.FromArgb(139, 30, 63);
            buttonSafetyTips.HoverBackColor = Color.FromArgb(242, 205, 216);
            buttonSafetyTips.IconText = "";
            buttonSafetyTips.Location = new Point(861, 19);
            buttonSafetyTips.Margin = new Padding(5);
            buttonSafetyTips.Name = "buttonSafetyTips";
            buttonSafetyTips.Size = new Size(156, 42);
            buttonSafetyTips.TabIndex = 5;
            buttonSafetyTips.Text = "Safety tips";
            buttonSafetyTips.UseVisualStyleBackColor = false;
            // 
            // buttonAppHelp
            // 
            buttonAppHelp.BackColor = Color.FromArgb(248, 222, 230);
            buttonAppHelp.CornerRadius = 21;
            buttonAppHelp.FlatStyle = FlatStyle.Flat;
            buttonAppHelp.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAppHelp.ForeColor = Color.FromArgb(139, 30, 63);
            buttonAppHelp.HoverBackColor = Color.FromArgb(242, 205, 216);
            buttonAppHelp.IconText = "";
            buttonAppHelp.Location = new Point(23, 71);
            buttonAppHelp.Margin = new Padding(5);
            buttonAppHelp.Name = "buttonAppHelp";
            buttonAppHelp.Size = new Size(136, 42);
            buttonAppHelp.TabIndex = 6;
            buttonAppHelp.Text = "App help";
            buttonAppHelp.UseVisualStyleBackColor = false;
            // 
            // buttonDateIdeas
            // 
            buttonDateIdeas.BackColor = Color.FromArgb(248, 222, 230);
            buttonDateIdeas.CornerRadius = 21;
            buttonDateIdeas.FlatStyle = FlatStyle.Flat;
            buttonDateIdeas.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDateIdeas.ForeColor = Color.FromArgb(139, 30, 63);
            buttonDateIdeas.HoverBackColor = Color.FromArgb(242, 205, 216);
            buttonDateIdeas.IconText = "";
            buttonDateIdeas.Location = new Point(169, 71);
            buttonDateIdeas.Margin = new Padding(5);
            buttonDateIdeas.Name = "buttonDateIdeas";
            buttonDateIdeas.Size = new Size(150, 42);
            buttonDateIdeas.TabIndex = 3;
            buttonDateIdeas.Text = "Date ideas";
            buttonDateIdeas.UseVisualStyleBackColor = false;
            // 
            // panelMessageBar
            // 
            panelMessageBar.BackColor = Color.FromArgb(255, 248, 245);
            panelMessageBar.Controls.Add(roundedPanelMessage);
            panelMessageBar.Dock = DockStyle.Bottom;
            panelMessageBar.Location = new Point(0, 762);
            panelMessageBar.Name = "panelMessageBar";
            panelMessageBar.Size = new Size(1100, 88);
            panelMessageBar.TabIndex = 2;
            // 
            // roundedPanelMessage
            // 
            roundedPanelMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            roundedPanelMessage.BackColor = Color.White;
            roundedPanelMessage.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelMessage.BorderThickness = 2;
            roundedPanelMessage.Controls.Add(buttonSend);
            roundedPanelMessage.Controls.Add(textBoxMessage);
            roundedPanelMessage.CornerRadius = 29;
            roundedPanelMessage.Cursor = Cursors.IBeam;
            roundedPanelMessage.Location = new Point(20, 12);
            roundedPanelMessage.Name = "roundedPanelMessage";
            roundedPanelMessage.Size = new Size(1060, 58);
            roundedPanelMessage.TabIndex = 0;
            roundedPanelMessage.Click += roundedPanelMessage_Click;
            // 
            // buttonSend
            // 
            buttonSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSend.BackColor = Color.FromArgb(139, 30, 63);
            buttonSend.CornerRadius = 20;
            buttonSend.Cursor = Cursors.Hand;
            buttonSend.FlatStyle = FlatStyle.Flat;
            buttonSend.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonSend.ForeColor = Color.White;
            buttonSend.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonSend.IconText = "";
            buttonSend.Location = new Point(1004, 9);
            buttonSend.Name = "buttonSend";
            buttonSend.Size = new Size(40, 40);
            buttonSend.TabIndex = 1;
            buttonSend.UseVisualStyleBackColor = false;
            buttonSend.Click += buttonSend_Click;
            // 
            // textBoxMessage
            // 
            textBoxMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxMessage.BackColor = Color.White;
            textBoxMessage.BorderStyle = BorderStyle.None;
            textBoxMessage.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxMessage.Location = new Point(26, 16);
            textBoxMessage.Name = "textBoxMessage";
            textBoxMessage.PlaceholderText = "Type a message to Cupid...";
            textBoxMessage.Size = new Size(966, 25);
            textBoxMessage.TabIndex = 0;
            textBoxMessage.Enter += textBoxMessage_Enter;
            textBoxMessage.Leave += textBoxMessage_Leave;
            // 
            // panelChat
            // 
            panelChat.BackColor = Color.FromArgb(255, 248, 245);
            panelChat.Controls.Add(panelChatClip);
            panelChat.Controls.Add(chatScrollBar);
            panelChat.Dock = DockStyle.Fill;
            panelChat.Location = new Point(0, 208);
            panelChat.Name = "panelChat";
            panelChat.Padding = new Padding(20, 6, 6, 14);
            panelChat.Size = new Size(1100, 554);
            panelChat.TabIndex = 3;
            // 
            // panelChatClip
            // 
            panelChatClip.BackColor = Color.FromArgb(255, 248, 245);
            panelChatClip.Controls.Add(flowLayoutPanelChat);
            panelChatClip.Dock = DockStyle.Fill;
            panelChatClip.Location = new Point(20, 6);
            panelChatClip.Name = "panelChatClip";
            panelChatClip.Size = new Size(1062, 534);
            panelChatClip.TabIndex = 0;
            panelChatClip.Resize += panelChatClip_Resize;
            // 
            // chatScrollBar
            // 
            chatScrollBar.BackColor = Color.FromArgb(255, 248, 245);
            chatScrollBar.Dock = DockStyle.Right;
            chatScrollBar.Location = new Point(1082, 6);
            chatScrollBar.Name = "chatScrollBar";
            chatScrollBar.Size = new Size(12, 534);
            chatScrollBar.TabIndex = 1;
            // 
            // flowLayoutPanelChat
            // 
            flowLayoutPanelChat.AutoScroll = true;
            flowLayoutPanelChat.BackColor = Color.FromArgb(255, 248, 245);
            flowLayoutPanelChat.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelChat.Location = new Point(0, 0);
            flowLayoutPanelChat.Name = "flowLayoutPanelChat";
            flowLayoutPanelChat.Padding = new Padding(10);
            flowLayoutPanelChat.Size = new Size(1079, 534);
            flowLayoutPanelChat.TabIndex = 0;
            flowLayoutPanelChat.WrapContents = false;
            flowLayoutPanelChat.ClientSizeChanged += flowLayoutPanelChat_Resize;
            // 
            // ChatbotForm
            // 
            AcceptButton = buttonSend;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1100, 850);
            Controls.Add(panelChat);
            Controls.Add(panelMessageBar);
            Controls.Add(flowLayoutPanelQuickButtons);
            Controls.Add(panelHeader);
            MinimumSize = new Size(1000, 700);
            Name = "ChatbotForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ask Cupid - Date Connect";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            flowLayoutPanelHeaderLeft.ResumeLayout(false);
            flowLayoutPanelHeaderLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCupid).EndInit();
            flowLayoutPanelQuickButtons.ResumeLayout(false);
            panelMessageBar.ResumeLayout(false);
            roundedPanelMessage.ResumeLayout(false);
            roundedPanelMessage.PerformLayout();
            panelChat.ResumeLayout(false);
            panelChatClip.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelHeader;
        private FlowLayoutPanel flowLayoutPanelHeaderLeft;
        private RoundedButton buttonGoBack;
        private PictureBox pictureBoxCupid;
        private Label labelChatbotTitle;
        private Panel panelTitleDivider;
        private Label labelChatbotSubtitle;
        private Label labelStatus;
        private RoundedButton buttonClearChat;
        private FlowLayoutPanel flowLayoutPanelQuickButtons;
        private RoundedButton buttonDatingAdvice;
        private RoundedButton buttonImproveProfile;
        private RoundedButton buttonConversationStarters;
        private RoundedButton buttonWhyWeMatch;
        private RoundedButton buttonSafetyTips;
        private RoundedButton buttonAppHelp;
        private RoundedButton buttonDateIdeas;
        private Panel panelMessageBar;
        private RoundedPanel roundedPanelMessage;
        private TextBox textBoxMessage;
        private RoundedButton buttonSend;
        private Panel panelChat;
        private Panel panelChatClip;
        private ChatScrollBar chatScrollBar;
        private FlowLayoutPanel flowLayoutPanelChat;
    }
}