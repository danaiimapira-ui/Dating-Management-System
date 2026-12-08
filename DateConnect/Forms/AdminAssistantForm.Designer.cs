namespace DateConnect
{
    partial class AdminAssistantForm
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
            labelAssistantSubtitle = new Label();
            labelAssistantTitle = new Label();
            panelStarIcon = new Panel();
            buttonClearChat = new RoundedButton();
            panelSuggestions = new Panel();
            buttonSuggestionStatistics = new RoundedButton();
            buttonSuggestionDeactivated = new RoundedButton();
            buttonSuggestionUsers = new RoundedButton();
            flowLayoutPanelChat = new FlowLayoutPanel();
            panelBottom = new Panel();
            buttonSend = new RoundedButton();
            roundedPanelMessage = new RoundedPanel();
            textBoxMessage = new TextBox();
            panelHeader.SuspendLayout();
            panelSuggestions.SuspendLayout();
            panelBottom.SuspendLayout();
            roundedPanelMessage.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(255, 248, 245);
            panelHeader.Controls.Add(labelAssistantSubtitle);
            panelHeader.Controls.Add(labelAssistantTitle);
            panelHeader.Controls.Add(panelStarIcon);
            panelHeader.Controls.Add(buttonClearChat);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1100, 104);
            panelHeader.TabIndex = 0;
            // 
            // labelAssistantSubtitle
            // 
            labelAssistantSubtitle.AutoSize = true;
            labelAssistantSubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelAssistantSubtitle.ForeColor = Color.FromArgb(100, 80, 88);
            labelAssistantSubtitle.Location = new Point(100, 70);
            labelAssistantSubtitle.Name = "labelAssistantSubtitle";
            labelAssistantSubtitle.Size = new Size(368, 23);
            labelAssistantSubtitle.TabIndex = 1;
            labelAssistantSubtitle.Text = "Insights on users, profiles and platform activity.";
            labelAssistantSubtitle.Click += labelAssistantSubtitle_Click;
            // 
            // labelAssistantTitle
            // 
            labelAssistantTitle.AutoSize = true;
            labelAssistantTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAssistantTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelAssistantTitle.Location = new Point(96, 18);
            labelAssistantTitle.Name = "labelAssistantTitle";
            labelAssistantTitle.Size = new Size(536, 50);
            labelAssistantTitle.TabIndex = 0;
            labelAssistantTitle.Text = "DateConnect Admin Assistant";
            // 
            // panelStarIcon
            // 
            panelStarIcon.BackColor = Color.FromArgb(255, 248, 245);
            panelStarIcon.Location = new Point(24, 24);
            panelStarIcon.Name = "panelStarIcon";
            panelStarIcon.Size = new Size(58, 58);
            panelStarIcon.TabIndex = 2;
            panelStarIcon.Paint += PanelStarIcon_Paint;
            // 
            // buttonClearChat
            // 
            buttonClearChat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonClearChat.BackColor = Color.White;
            buttonClearChat.BorderColor = Color.FromArgb(214, 160, 178);
            buttonClearChat.CornerRadius = 10;
            buttonClearChat.DrawSlidersIcon = false;
            buttonClearChat.FlatStyle = FlatStyle.Flat;
            buttonClearChat.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonClearChat.ForeColor = Color.FromArgb(139, 30, 63);
            buttonClearChat.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonClearChat.IconText = "";
            buttonClearChat.Location = new Point(936, 32);
            buttonClearChat.Name = "buttonClearChat";
            buttonClearChat.Size = new Size(140, 42);
            buttonClearChat.TabIndex = 3;
            buttonClearChat.Text = "Clear chat";
            buttonClearChat.UseVisualStyleBackColor = false;
            buttonClearChat.Click += ButtonClearChat_Click;
            // 
            // panelSuggestions
            // 
            panelSuggestions.BackColor = Color.FromArgb(255, 248, 245);
            panelSuggestions.Controls.Add(buttonSuggestionStatistics);
            panelSuggestions.Controls.Add(buttonSuggestionDeactivated);
            panelSuggestions.Controls.Add(buttonSuggestionUsers);
            panelSuggestions.Dock = DockStyle.Top;
            panelSuggestions.Location = new Point(0, 104);
            panelSuggestions.Name = "panelSuggestions";
            panelSuggestions.Size = new Size(1100, 56);
            panelSuggestions.TabIndex = 1;
            // 
            // buttonSuggestionStatistics
            // 
            buttonSuggestionStatistics.BackColor = Color.FromArgb(253, 240, 244);
            buttonSuggestionStatistics.BorderColor = Color.FromArgb(214, 160, 178);
            buttonSuggestionStatistics.CornerRadius = 10;
            buttonSuggestionStatistics.DrawSlidersIcon = false;
            buttonSuggestionStatistics.FlatStyle = FlatStyle.Flat;
            buttonSuggestionStatistics.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonSuggestionStatistics.ForeColor = Color.FromArgb(139, 30, 63);
            buttonSuggestionStatistics.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonSuggestionStatistics.Location = new Point(548, 6);
            buttonSuggestionStatistics.Name = "buttonSuggestionStatistics";
            buttonSuggestionStatistics.Size = new Size(240, 42);
            buttonSuggestionStatistics.TabIndex = 2;
            buttonSuggestionStatistics.Text = "Show profile statistics";
            buttonSuggestionStatistics.UseVisualStyleBackColor = false;
            buttonSuggestionStatistics.Click += ButtonSuggestion_Click;
            // 
            // buttonSuggestionDeactivated
            // 
            buttonSuggestionDeactivated.BackColor = Color.FromArgb(253, 240, 244);
            buttonSuggestionDeactivated.BorderColor = Color.FromArgb(214, 160, 178);
            buttonSuggestionDeactivated.CornerRadius = 10;
            buttonSuggestionDeactivated.DrawSlidersIcon = false;
            buttonSuggestionDeactivated.FlatStyle = FlatStyle.Flat;
            buttonSuggestionDeactivated.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonSuggestionDeactivated.ForeColor = Color.FromArgb(139, 30, 63);
            buttonSuggestionDeactivated.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonSuggestionDeactivated.Location = new Point(276, 6);
            buttonSuggestionDeactivated.Name = "buttonSuggestionDeactivated";
            buttonSuggestionDeactivated.Size = new Size(260, 42);
            buttonSuggestionDeactivated.TabIndex = 1;
            buttonSuggestionDeactivated.Text = "Who deactivated this week?";
            buttonSuggestionDeactivated.UseVisualStyleBackColor = false;
            buttonSuggestionDeactivated.Click += ButtonSuggestion_Click;
            // 
            // buttonSuggestionUsers
            // 
            buttonSuggestionUsers.BackColor = Color.FromArgb(253, 240, 244);
            buttonSuggestionUsers.BorderColor = Color.FromArgb(214, 160, 178);
            buttonSuggestionUsers.CornerRadius = 10;
            buttonSuggestionUsers.DrawSlidersIcon = false;
            buttonSuggestionUsers.FlatStyle = FlatStyle.Flat;
            buttonSuggestionUsers.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonSuggestionUsers.ForeColor = Color.FromArgb(139, 30, 63);
            buttonSuggestionUsers.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonSuggestionUsers.Location = new Point(24, 6);
            buttonSuggestionUsers.Name = "buttonSuggestionUsers";
            buttonSuggestionUsers.Size = new Size(240, 42);
            buttonSuggestionUsers.TabIndex = 0;
            buttonSuggestionUsers.Text = "How many users are there?";
            buttonSuggestionUsers.UseVisualStyleBackColor = false;
            buttonSuggestionUsers.Click += ButtonSuggestion_Click;
            // 
            // flowLayoutPanelChat
            // 
            flowLayoutPanelChat.AutoScroll = true;
            flowLayoutPanelChat.BackColor = Color.FromArgb(253, 240, 244);
            flowLayoutPanelChat.Dock = DockStyle.Fill;
            flowLayoutPanelChat.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelChat.Location = new Point(0, 160);
            flowLayoutPanelChat.Name = "flowLayoutPanelChat";
            flowLayoutPanelChat.Padding = new Padding(24, 16, 24, 16);
            flowLayoutPanelChat.Size = new Size(1100, 568);
            flowLayoutPanelChat.TabIndex = 2;
            flowLayoutPanelChat.WrapContents = false;
            flowLayoutPanelChat.Resize += FlowLayoutPanelChat_Resize;
            // 
            // panelBottom
            // 
            panelBottom.BackColor = Color.FromArgb(255, 248, 245);
            panelBottom.Controls.Add(buttonSend);
            panelBottom.Controls.Add(roundedPanelMessage);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 728);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(1100, 92);
            panelBottom.TabIndex = 3;
            // 
            // buttonSend
            // 
            buttonSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSend.BackColor = Color.FromArgb(139, 30, 63);
            buttonSend.DrawSlidersIcon = false;
            buttonSend.FlatStyle = FlatStyle.Flat;
            buttonSend.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSend.ForeColor = Color.White;
            buttonSend.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonSend.IconText = "";
            buttonSend.Location = new Point(940, 16);
            buttonSend.Name = "buttonSend";
            buttonSend.Size = new Size(136, 58);
            buttonSend.TabIndex = 1;
            buttonSend.Text = "Send";
            buttonSend.UseVisualStyleBackColor = false;
            buttonSend.Click += ButtonSend_Click;
            // 
            // roundedPanelMessage
            // 
            roundedPanelMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            roundedPanelMessage.BackColor = Color.White;
            roundedPanelMessage.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelMessage.Controls.Add(textBoxMessage);
            roundedPanelMessage.CornerRadius = 12;
            roundedPanelMessage.Location = new Point(24, 16);
            roundedPanelMessage.Name = "roundedPanelMessage";
            roundedPanelMessage.Size = new Size(904, 58);
            roundedPanelMessage.TabIndex = 0;
            roundedPanelMessage.Click += RoundedPanelMessage_Click;
            // 
            // textBoxMessage
            // 
            textBoxMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxMessage.BackColor = Color.White;
            textBoxMessage.BorderStyle = BorderStyle.None;
            textBoxMessage.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxMessage.ForeColor = Color.FromArgb(40, 30, 35);
            textBoxMessage.Location = new Point(18, 15);
            textBoxMessage.MaxLength = 300;
            textBoxMessage.Name = "textBoxMessage";
            textBoxMessage.PlaceholderText = "Ask about users and data...";
            textBoxMessage.Size = new Size(868, 27);
            textBoxMessage.TabIndex = 0;
            textBoxMessage.Enter += TextBoxMessage_Enter;
            textBoxMessage.KeyDown += TextBoxMessage_KeyDown;
            textBoxMessage.Leave += TextBoxMessage_Leave;
            // 
            // AdminAssistantForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1100, 820);
            Controls.Add(flowLayoutPanelChat);
            Controls.Add(panelSuggestions);
            Controls.Add(panelBottom);
            Controls.Add(panelHeader);
            Name = "AdminAssistantForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin assistant - DateConnect";
            Load += AdminAssistantForm_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelSuggestions.ResumeLayout(false);
            panelBottom.ResumeLayout(false);
            roundedPanelMessage.ResumeLayout(false);
            roundedPanelMessage.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Panel panelStarIcon;
        private RoundedButton buttonClearChat;
        private Label labelAssistantTitle;
        private Label labelAssistantSubtitle;
        private Panel panelSuggestions;
        private RoundedButton buttonSuggestionUsers;
        private RoundedButton buttonSuggestionDeactivated;
        private RoundedButton buttonSuggestionStatistics;
        private FlowLayoutPanel flowLayoutPanelChat;
        private Panel panelBottom;
        private RoundedPanel roundedPanelMessage;
        private TextBox textBoxMessage;
        private RoundedButton buttonSend;
    }
}