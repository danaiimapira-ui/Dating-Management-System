namespace DateConnect
{
    partial class AccountSettingsForm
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
            labelAccountSettings = new Label();
            buttonChangePassword = new Button();
            buttonDeleteAccount = new Button();
            buttonGoBackSettings = new Button();
            panelBannerAccountSettings = new Panel();
            pictureHeartBalloon4 = new PictureBox();
            pictureHeartBalloon3 = new PictureBox();
            pictureHeartBalloon2 = new PictureBox();
            pictureHeartBalloon1 = new PictureBox();
            panelAccountSettingsBottomWaves = new Panel();
            labelSubtitle = new Label();
            labelMessage = new Label();
            pictureHeartLeft = new PictureBox();
            pictureHeartRight = new PictureBox();
            panelBannerAccountSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureHeartBalloon4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureHeartBalloon3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureHeartBalloon2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureHeartBalloon1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureHeartLeft).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureHeartRight).BeginInit();
            SuspendLayout();
            // 
            // labelAccountSettings
            // 
            labelAccountSettings.Anchor = AnchorStyles.Top;
            labelAccountSettings.AutoSize = true;
            labelAccountSettings.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAccountSettings.ForeColor = Color.White;
            labelAccountSettings.Location = new Point(340, 148);
            labelAccountSettings.Name = "labelAccountSettings";
            labelAccountSettings.Size = new Size(316, 50);
            labelAccountSettings.TabIndex = 0;
            labelAccountSettings.Text = "Account Settings";
            labelAccountSettings.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonChangePassword
            // 
            buttonChangePassword.Anchor = AnchorStyles.None;
            buttonChangePassword.BackColor = Color.FromArgb(240, 153, 123);
            buttonChangePassword.FlatAppearance.BorderSize = 0;
            buttonChangePassword.FlatStyle = FlatStyle.Flat;
            buttonChangePassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonChangePassword.ForeColor = Color.White;
            buttonChangePassword.Image = Properties.Resources.settings_lock_icon;
            buttonChangePassword.ImageAlign = ContentAlignment.BottomCenter;
            buttonChangePassword.Location = new Point(141, 359);
            buttonChangePassword.Name = "buttonChangePassword";
            buttonChangePassword.Size = new Size(300, 242);
            buttonChangePassword.TabIndex = 19;
            buttonChangePassword.Text = "Change Password";
            buttonChangePassword.TextImageRelation = TextImageRelation.ImageAboveText;
            buttonChangePassword.UseVisualStyleBackColor = false;
            buttonChangePassword.Click += buttonChangePassword_Click;
            // 
            // buttonDeleteAccount
            // 
            buttonDeleteAccount.Anchor = AnchorStyles.None;
            buttonDeleteAccount.BackColor = Color.Wheat;
            buttonDeleteAccount.FlatAppearance.BorderSize = 0;
            buttonDeleteAccount.FlatStyle = FlatStyle.Flat;
            buttonDeleteAccount.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDeleteAccount.ForeColor = Color.FromArgb(140, 16, 48);
            buttonDeleteAccount.Image = Properties.Resources.delete_bin_icon2;
            buttonDeleteAccount.ImageAlign = ContentAlignment.BottomCenter;
            buttonDeleteAccount.Location = new Point(562, 359);
            buttonDeleteAccount.Name = "buttonDeleteAccount";
            buttonDeleteAccount.Size = new Size(300, 242);
            buttonDeleteAccount.TabIndex = 19;
            buttonDeleteAccount.Text = "Delete Account";
            buttonDeleteAccount.TextImageRelation = TextImageRelation.ImageAboveText;
            buttonDeleteAccount.UseVisualStyleBackColor = false;
            buttonDeleteAccount.Click += buttonDeleteAccount_Click;
            // 
            // buttonGoBackSettings
            // 
            buttonGoBackSettings.BackColor = Color.Moccasin;
            buttonGoBackSettings.FlatStyle = FlatStyle.Flat;
            buttonGoBackSettings.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBackSettings.Location = new Point(12, 12);
            buttonGoBackSettings.Name = "buttonGoBackSettings";
            buttonGoBackSettings.Size = new Size(130, 34);
            buttonGoBackSettings.TabIndex = 19;
            buttonGoBackSettings.Text = "← Go Back";
            buttonGoBackSettings.UseVisualStyleBackColor = false;
            buttonGoBackSettings.Click += buttonGoBackSettings_Click;
            // 
            // panelBannerAccountSettings
            // 
            panelBannerAccountSettings.BackColor = Color.Transparent;
            panelBannerAccountSettings.BackgroundImage = Properties.Resources.account_settings_banner;
            panelBannerAccountSettings.BackgroundImageLayout = ImageLayout.Stretch;
            panelBannerAccountSettings.Controls.Add(buttonGoBackSettings);
            panelBannerAccountSettings.Controls.Add(pictureHeartBalloon4);
            panelBannerAccountSettings.Controls.Add(pictureHeartBalloon3);
            panelBannerAccountSettings.Controls.Add(pictureHeartBalloon2);
            panelBannerAccountSettings.Controls.Add(pictureHeartBalloon1);
            panelBannerAccountSettings.Controls.Add(labelAccountSettings);
            panelBannerAccountSettings.Dock = DockStyle.Top;
            panelBannerAccountSettings.Location = new Point(0, 0);
            panelBannerAccountSettings.Name = "panelBannerAccountSettings";
            panelBannerAccountSettings.Size = new Size(1002, 238);
            panelBannerAccountSettings.TabIndex = 20;
            // 
            // pictureHeartBalloon4
            // 
            pictureHeartBalloon4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureHeartBalloon4.BackgroundImage = Properties.Resources.heart_balloon4;
            pictureHeartBalloon4.BackgroundImageLayout = ImageLayout.Zoom;
            pictureHeartBalloon4.Location = new Point(890, 74);
            pictureHeartBalloon4.Name = "pictureHeartBalloon4";
            pictureHeartBalloon4.Size = new Size(100, 100);
            pictureHeartBalloon4.TabIndex = 23;
            pictureHeartBalloon4.TabStop = false;
            // 
            // pictureHeartBalloon3
            // 
            pictureHeartBalloon3.Anchor = AnchorStyles.Top;
            pictureHeartBalloon3.BackgroundImage = Properties.Resources.heart_balloon3;
            pictureHeartBalloon3.BackgroundImageLayout = ImageLayout.Zoom;
            pictureHeartBalloon3.Location = new Point(627, 37);
            pictureHeartBalloon3.Name = "pictureHeartBalloon3";
            pictureHeartBalloon3.Size = new Size(200, 120);
            pictureHeartBalloon3.TabIndex = 22;
            pictureHeartBalloon3.TabStop = false;
            // 
            // pictureHeartBalloon2
            // 
            pictureHeartBalloon2.Anchor = AnchorStyles.Top;
            pictureHeartBalloon2.BackgroundImage = Properties.Resources.heart_balloon2;
            pictureHeartBalloon2.BackgroundImageLayout = ImageLayout.Zoom;
            pictureHeartBalloon2.Location = new Point(362, 37);
            pictureHeartBalloon2.Name = "pictureHeartBalloon2";
            pictureHeartBalloon2.Size = new Size(140, 80);
            pictureHeartBalloon2.TabIndex = 21;
            pictureHeartBalloon2.TabStop = false;
            // 
            // pictureHeartBalloon1
            // 
            pictureHeartBalloon1.BackgroundImage = Properties.Resources.heart_balloon1;
            pictureHeartBalloon1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureHeartBalloon1.Location = new Point(128, 23);
            pictureHeartBalloon1.Name = "pictureHeartBalloon1";
            pictureHeartBalloon1.Size = new Size(119, 170);
            pictureHeartBalloon1.TabIndex = 20;
            pictureHeartBalloon1.TabStop = false;
            // 
            // panelAccountSettingsBottomWaves
            // 
            panelAccountSettingsBottomWaves.BackColor = Color.Transparent;
            panelAccountSettingsBottomWaves.BackgroundImage = Properties.Resources.settings_bottom_waves;
            panelAccountSettingsBottomWaves.BackgroundImageLayout = ImageLayout.Stretch;
            panelAccountSettingsBottomWaves.Dock = DockStyle.Bottom;
            panelAccountSettingsBottomWaves.Location = new Point(0, 730);
            panelAccountSettingsBottomWaves.Name = "panelAccountSettingsBottomWaves";
            panelAccountSettingsBottomWaves.Size = new Size(1002, 90);
            panelAccountSettingsBottomWaves.TabIndex = 21;
            // 
            // labelSubtitle
            // 
            labelSubtitle.Anchor = AnchorStyles.None;
            labelSubtitle.AutoSize = true;
            labelSubtitle.BackColor = Color.Transparent;
            labelSubtitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSubtitle.ForeColor = Color.FromArgb(153, 53, 86);
            labelSubtitle.Location = new Point(389, 288);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Size = new Size(250, 31);
            labelSubtitle.TabIndex = 22;
            labelSubtitle.Text = "Manage Your Account";
            // 
            // labelMessage
            // 
            labelMessage.Anchor = AnchorStyles.None;
            labelMessage.AutoSize = true;
            labelMessage.BackColor = Color.Transparent;
            labelMessage.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMessage.ForeColor = Color.FromArgb(153, 53, 86);
            labelMessage.Location = new Point(338, 645);
            labelMessage.Name = "labelMessage";
            labelMessage.Size = new Size(318, 28);
            labelMessage.TabIndex = 23;
            labelMessage.Text = "♥ Your account, your love story ♥";
            // 
            // pictureHeartLeft
            // 
            pictureHeartLeft.Anchor = AnchorStyles.None;
            pictureHeartLeft.BackColor = Color.Transparent;
            pictureHeartLeft.BackgroundImage = Properties.Resources.left_heart;
            pictureHeartLeft.BackgroundImageLayout = ImageLayout.Stretch;
            pictureHeartLeft.Location = new Point(233, 284);
            pictureHeartLeft.Name = "pictureHeartLeft";
            pictureHeartLeft.Size = new Size(155, 49);
            pictureHeartLeft.SizeMode = PictureBoxSizeMode.Zoom;
            pictureHeartLeft.TabIndex = 24;
            pictureHeartLeft.TabStop = false;
            // 
            // pictureHeartRight
            // 
            pictureHeartRight.Anchor = AnchorStyles.None;
            pictureHeartRight.BackColor = Color.Transparent;
            pictureHeartRight.BackgroundImage = Properties.Resources.right_heart;
            pictureHeartRight.BackgroundImageLayout = ImageLayout.Stretch;
            pictureHeartRight.Location = new Point(645, 284);
            pictureHeartRight.Name = "pictureHeartRight";
            pictureHeartRight.Size = new Size(155, 49);
            pictureHeartRight.SizeMode = PictureBoxSizeMode.Zoom;
            pictureHeartRight.TabIndex = 25;
            pictureHeartRight.TabStop = false;
            // 
            // AccountSettingsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.Beige;
            ClientSize = new Size(1002, 820);
            Controls.Add(pictureHeartRight);
            Controls.Add(pictureHeartLeft);
            Controls.Add(labelMessage);
            Controls.Add(labelSubtitle);
            Controls.Add(panelAccountSettingsBottomWaves);
            Controls.Add(panelBannerAccountSettings);
            Controls.Add(buttonDeleteAccount);
            Controls.Add(buttonChangePassword);
            ForeColor = Color.FromArgb(140, 16, 48);
            MinimumSize = new Size(1020, 867);
            Name = "AccountSettingsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Account Settings - DateConnect";
            panelBannerAccountSettings.ResumeLayout(false);
            panelBannerAccountSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureHeartBalloon4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureHeartBalloon3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureHeartBalloon2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureHeartBalloon1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureHeartLeft).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureHeartRight).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelAccountSettings;
        private Button buttonChangePassword;
        private Button buttonDeleteAccount;
        private Button buttonGoBackSettings;
        private Label label6;
        private Panel panelBannerAccountSettings;
        private PictureBox pictureHeartBalloon1;
        private PictureBox pictureHeartBalloon2;
        private PictureBox pictureHeartBalloon3;
        private PictureBox pictureHeartBalloon4;
        private Panel panelAccountSettingsBottomWaves;
        private Label labelSubtitle;
        private Label labelMessage;
        private PictureBox pictureHeartLeft;
        private PictureBox pictureHeartRight;
    }
}