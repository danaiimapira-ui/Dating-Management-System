namespace DateConnect
{
    partial class MainForm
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
            labelWelcome = new Label();
            buttonLogout = new Button();
            buttonMyProfile = new Button();
            buttonMutualMatches = new Button();
            buttonMessaging = new Button();
            buttonAskCupid = new Button();
            buttonSearchHistory = new Button();
            buttonSearch = new Button();
            buttonFeed = new Button();
            txtSearch = new TextBox();
            txtAge = new TextBox();
            txtLocation = new TextBox();
            txtInterest = new TextBox();
            cmbGender = new ComboBox();
            labelUnreadMessages = new Label();
            timerUnreadMessages = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // labelWelcome
            // 
            labelWelcome.AutoSize = true;
            labelWelcome.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelWelcome.Location = new Point(472, 107);
            labelWelcome.Margin = new Padding(2, 0, 2, 0);
            labelWelcome.Name = "labelWelcome";
            labelWelcome.Size = new Size(237, 48);
            labelWelcome.TabIndex = 0;
            labelWelcome.Text = "DateConnect";
            // 
            // buttonLogout
            // 
            buttonLogout.Location = new Point(1007, 20);
            buttonLogout.Margin = new Padding(2);
            buttonLogout.Name = "buttonLogout";
            buttonLogout.Size = new Size(187, 57);
            buttonLogout.TabIndex = 1;
            buttonLogout.Text = "Logout";
            buttonLogout.UseVisualStyleBackColor = true;
            buttonLogout.Click += button1_Click;
            // 
            // buttonMyProfile
            // 
            buttonMyProfile.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonMyProfile.Location = new Point(1012, 96);
            buttonMyProfile.Margin = new Padding(6);
            buttonMyProfile.Name = "buttonMyProfile";
            buttonMyProfile.Size = new Size(200, 59);
            buttonMyProfile.TabIndex = 2;
            buttonMyProfile.Text = "My Profile";
            buttonMyProfile.UseVisualStyleBackColor = true;
            buttonMyProfile.Click += buttonMyProfile_Click;
            // 
            // buttonMutualMatches
            // 
            buttonMutualMatches.Location = new Point(910, 320);
            buttonMutualMatches.Margin = new Padding(6);
            buttonMutualMatches.Name = "buttonMutualMatches";
            buttonMutualMatches.Size = new Size(356, 79);
            buttonMutualMatches.TabIndex = 3;
            buttonMutualMatches.Text = "My mutual matches";
            buttonMutualMatches.UseVisualStyleBackColor = true;
            buttonMutualMatches.Click += buttonMutualMatches_Click;
            // 
            // buttonMessaging
            // 
            buttonMessaging.Location = new Point(1007, 217);
            buttonMessaging.Name = "buttonMessaging";
            buttonMessaging.Size = new Size(230, 58);
            buttonMessaging.TabIndex = 4;
            buttonMessaging.Text = "Messages";
            buttonMessaging.UseVisualStyleBackColor = true;
            buttonMessaging.Click += buttonMessaging_Click;
            // 
            // buttonAskCupid
            // 
            buttonAskCupid.Location = new Point(982, 440);
            buttonAskCupid.Name = "buttonAskCupid";
            buttonAskCupid.Size = new Size(230, 58);
            buttonAskCupid.TabIndex = 5;
            buttonAskCupid.Text = "Ask Cupid";
            buttonAskCupid.UseVisualStyleBackColor = true;
            buttonAskCupid.Click += buttonAskCupid_Click;
            // 
            // buttonSearchHistory
            // 
            buttonSearchHistory.Location = new Point(961, 550);
            buttonSearchHistory.Name = "buttonSearchHistory";
            buttonSearchHistory.Size = new Size(282, 67);
            buttonSearchHistory.TabIndex = 6;
            buttonSearchHistory.Text = "Search history";
            buttonSearchHistory.UseVisualStyleBackColor = true;
            buttonSearchHistory.Click += button1_Click_1;
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(111, 381);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(223, 58);
            buttonSearch.TabIndex = 7;
            buttonSearch.Text = "Search users";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // buttonFeed
            // 
            buttonFeed.Location = new Point(111, 470);
            buttonFeed.Name = "buttonFeed";
            buttonFeed.Size = new Size(223, 58);
            buttonFeed.TabIndex = 10;
            buttonFeed.Text = "Moments";
            buttonFeed.UseVisualStyleBackColor = true;
            buttonFeed.Click += buttonFeed_Click;
            // 
            // labelUnreadMessages
            // 
            labelUnreadMessages.BackColor = Color.FromArgb(139, 30, 63);
            labelUnreadMessages.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelUnreadMessages.ForeColor = Color.White;
            labelUnreadMessages.Location = new Point(1204, 204);
            labelUnreadMessages.Margin = new Padding(0);
            labelUnreadMessages.Name = "labelUnreadMessages";
            labelUnreadMessages.Size = new Size(30, 30);
            labelUnreadMessages.TabIndex = 9;
            labelUnreadMessages.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timerUnreadMessages
            // 
            timerUnreadMessages.Interval = 5000;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2584, 1617);
            Controls.Add(labelUnreadMessages);
            Controls.Add(buttonFeed);
            Controls.Add(buttonSearch);
            Controls.Add(buttonSearchHistory);
            Controls.Add(buttonAskCupid);
            Controls.Add(buttonMessaging);
            Controls.Add(buttonMutualMatches);
            Controls.Add(buttonMyProfile);
            Controls.Add(buttonLogout);
            Controls.Add(labelWelcome);
            Margin = new Padding(2);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelWelcome;
        private Button buttonLogout;
        private Button buttonMyProfile;
        private Button buttonMutualMatches;
        private Button buttonMessaging;
        private Button buttonAskCupid;
        private Button buttonSearchHistory;
        private Button buttonSearch;
        private Button buttonFeed;
        private TextBox txtSearch;
        private TextBox txtAge;
        private TextBox txtLocation;
        private TextBox txtInterest;
        private ComboBox cmbGender;
        private Label labelUnreadMessages;
        private System.Windows.Forms.Timer timerUnreadMessages;
    }
}