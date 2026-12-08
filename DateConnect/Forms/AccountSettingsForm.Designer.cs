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
            buttonGoBackSettings = new RoundedButton();
            panelBody = new Panel();
            panelContent = new Panel();
            labelFooter = new Label();
            roundedPanelAccountCard = new RoundedPanel();
            buttonDeactivateAccount = new RoundedButton();
            labelDeactivateText = new Label();
            labelDeactivateTitle = new Label();
            roundedPanelDeactivateIcon = new RoundedPanel();
            labelDeactivateIcon = new Label();
            panelAccountLineMiddle = new Panel();
            buttonDeleteAccount = new RoundedButton();
            labelDeleteText = new Label();
            labelDeleteTitle = new Label();
            roundedPanelBinIcon = new RoundedPanel();
            labelBinIcon = new Label();
            panelAccountLine = new Panel();
            labelAccountManagementTitle = new Label();
            roundedPanelSecurityCard = new RoundedPanel();
            buttonChangePassword = new RoundedButton();
            labelChangePasswordText = new Label();
            labelChangePasswordTitle = new Label();
            roundedPanelLockIcon = new RoundedPanel();
            labelLockIcon = new Label();
            panelSecurityLine = new Panel();
            labelSecuritySubtitle = new Label();
            labelSecurityTitle = new Label();
            panelSecurityLineMiddle = new Panel();
            roundedPanelBlockedIcon = new RoundedPanel();
            labelBlockedIcon = new Label();
            labelBlockedTitle = new Label();
            labelBlockedText = new Label();
            buttonBlockedAccounts = new RoundedButton();
            labelSubtitle = new Label();
            labelAccountSettings = new Label();
            panelBody.SuspendLayout();
            panelContent.SuspendLayout();
            roundedPanelAccountCard.SuspendLayout();
            roundedPanelDeactivateIcon.SuspendLayout();
            roundedPanelBinIcon.SuspendLayout();
            roundedPanelSecurityCard.SuspendLayout();
            roundedPanelLockIcon.SuspendLayout();
            roundedPanelBlockedIcon.SuspendLayout();
            SuspendLayout();
            // 
            // buttonGoBackSettings
            // 
            buttonGoBackSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonGoBackSettings.BackColor = Color.White;
            buttonGoBackSettings.BorderColor = Color.FromArgb(214, 160, 178);
            buttonGoBackSettings.CornerRadius = 10;
            buttonGoBackSettings.FlatStyle = FlatStyle.Flat;
            buttonGoBackSettings.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBackSettings.ForeColor = Color.FromArgb(139, 30, 63);
            buttonGoBackSettings.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonGoBackSettings.IconText = "";
            buttonGoBackSettings.Location = new Point(900, 26);
            buttonGoBackSettings.Name = "buttonGoBackSettings";
            buttonGoBackSettings.Size = new Size(160, 44);
            buttonGoBackSettings.TabIndex = 2;
            buttonGoBackSettings.Text = "Go back";
            buttonGoBackSettings.UseVisualStyleBackColor = false;
            buttonGoBackSettings.Click += buttonGoBackSettings_Click;
            // 
            // panelBody
            // 
            panelBody.BackColor = Color.FromArgb(255, 248, 245);
            panelBody.Controls.Add(buttonGoBackSettings);
            panelBody.Controls.Add(panelContent);
            panelBody.Dock = DockStyle.Fill;
            panelBody.Location = new Point(0, 0);
            panelBody.Name = "panelBody";
            panelBody.Size = new Size(1100, 820);
            panelBody.TabIndex = 1;
            // 
            // panelContent
            // 
            panelContent.Anchor = AnchorStyles.None;
            panelContent.BackColor = Color.FromArgb(255, 248, 245);
            panelContent.Controls.Add(labelFooter);
            panelContent.Controls.Add(roundedPanelAccountCard);
            panelContent.Controls.Add(roundedPanelSecurityCard);
            panelContent.Controls.Add(labelSubtitle);
            panelContent.Controls.Add(labelAccountSettings);
            panelContent.Location = new Point(100, 20);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(900, 798);
            panelContent.TabIndex = 0;
            // 
            // labelFooter
            // 
            labelFooter.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelFooter.ForeColor = Color.FromArgb(139, 30, 63);
            labelFooter.Location = new Point(0, 762);
            labelFooter.Name = "labelFooter";
            labelFooter.Size = new Size(900, 26);
            labelFooter.TabIndex = 4;
            labelFooter.Text = "DateConnect · Account Settings";
            labelFooter.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // roundedPanelAccountCard
            // 
            roundedPanelAccountCard.BackColor = Color.White;
            roundedPanelAccountCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelAccountCard.Controls.Add(buttonDeactivateAccount);
            roundedPanelAccountCard.Controls.Add(labelDeactivateText);
            roundedPanelAccountCard.Controls.Add(labelDeactivateTitle);
            roundedPanelAccountCard.Controls.Add(roundedPanelDeactivateIcon);
            roundedPanelAccountCard.Controls.Add(panelAccountLineMiddle);
            roundedPanelAccountCard.Controls.Add(buttonDeleteAccount);
            roundedPanelAccountCard.Controls.Add(labelDeleteText);
            roundedPanelAccountCard.Controls.Add(labelDeleteTitle);
            roundedPanelAccountCard.Controls.Add(roundedPanelBinIcon);
            roundedPanelAccountCard.Controls.Add(panelAccountLine);
            roundedPanelAccountCard.Controls.Add(labelAccountManagementTitle);
            roundedPanelAccountCard.CornerRadius = 14;
            roundedPanelAccountCard.Location = new Point(0, 440);
            roundedPanelAccountCard.Name = "roundedPanelAccountCard";
            roundedPanelAccountCard.Size = new Size(900, 300);
            roundedPanelAccountCard.TabIndex = 3;
            // 
            // buttonDeactivateAccount
            // 
            buttonDeactivateAccount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonDeactivateAccount.BackColor = Color.FromArgb(139, 30, 63);
            buttonDeactivateAccount.CornerRadius = 10;
            buttonDeactivateAccount.FlatStyle = FlatStyle.Flat;
            buttonDeactivateAccount.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDeactivateAccount.ForeColor = Color.White;
            buttonDeactivateAccount.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonDeactivateAccount.Location = new Point(652, 97);
            buttonDeactivateAccount.Name = "buttonDeactivateAccount";
            buttonDeactivateAccount.Size = new Size(220, 50);
            buttonDeactivateAccount.TabIndex = 9;
            buttonDeactivateAccount.Text = "Deactivate Account";
            buttonDeactivateAccount.UseVisualStyleBackColor = false;
            buttonDeactivateAccount.Click += buttonDeactivateAccount_Click;
            // 
            // labelDeactivateText
            // 
            labelDeactivateText.AutoSize = true;
            labelDeactivateText.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDeactivateText.ForeColor = Color.FromArgb(100, 80, 88);
            labelDeactivateText.Location = new Point(117, 122);
            labelDeactivateText.Name = "labelDeactivateText";
            labelDeactivateText.Size = new Size(363, 46);
            labelDeactivateText.TabIndex = 8;
            labelDeactivateText.Text = "Temporarily hide your profile from other users.\r\nLog back in any time to reactivate it.";
            // 
            // labelDeactivateTitle
            // 
            labelDeactivateTitle.AutoSize = true;
            labelDeactivateTitle.Font = new Font("Segoe UI", 13.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDeactivateTitle.ForeColor = Color.FromArgb(40, 30, 35);
            labelDeactivateTitle.Location = new Point(114, 88);
            labelDeactivateTitle.Name = "labelDeactivateTitle";
            labelDeactivateTitle.Size = new Size(212, 30);
            labelDeactivateTitle.TabIndex = 7;
            labelDeactivateTitle.Text = "Deactivate account";
            // 
            // roundedPanelDeactivateIcon
            // 
            roundedPanelDeactivateIcon.BackColor = Color.FromArgb(250, 228, 234);
            roundedPanelDeactivateIcon.Controls.Add(labelDeactivateIcon);
            roundedPanelDeactivateIcon.CornerRadius = 12;
            roundedPanelDeactivateIcon.Location = new Point(28, 88);
            roundedPanelDeactivateIcon.Name = "roundedPanelDeactivateIcon";
            roundedPanelDeactivateIcon.Size = new Size(68, 68);
            roundedPanelDeactivateIcon.TabIndex = 6;
            // 
            // labelDeactivateIcon
            // 
            labelDeactivateIcon.BackColor = Color.Transparent;
            labelDeactivateIcon.Dock = DockStyle.Fill;
            labelDeactivateIcon.Font = new Font("Segoe MDL2 Assets", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDeactivateIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelDeactivateIcon.Location = new Point(0, 0);
            labelDeactivateIcon.Name = "labelDeactivateIcon";
            labelDeactivateIcon.Size = new Size(68, 68);
            labelDeactivateIcon.TabIndex = 0;
            labelDeactivateIcon.Text = "";
            labelDeactivateIcon.TextAlign = ContentAlignment.MiddleCenter;
            labelDeactivateIcon.Paint += labelDeactivateIcon_Paint;
            // 
            // panelAccountLineMiddle
            // 
            panelAccountLineMiddle.BackColor = Color.FromArgb(240, 225, 230);
            panelAccountLineMiddle.Location = new Point(28, 178);
            panelAccountLineMiddle.Name = "panelAccountLineMiddle";
            panelAccountLineMiddle.Size = new Size(844, 1);
            panelAccountLineMiddle.TabIndex = 10;
            // 
            // buttonDeleteAccount
            // 
            buttonDeleteAccount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonDeleteAccount.BackColor = Color.FromArgb(139, 30, 63);
            buttonDeleteAccount.CornerRadius = 10;
            buttonDeleteAccount.FlatStyle = FlatStyle.Flat;
            buttonDeleteAccount.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDeleteAccount.ForeColor = Color.White;
            buttonDeleteAccount.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonDeleteAccount.Location = new Point(652, 205);
            buttonDeleteAccount.Name = "buttonDeleteAccount";
            buttonDeleteAccount.Size = new Size(220, 50);
            buttonDeleteAccount.TabIndex = 5;
            buttonDeleteAccount.Text = "Delete Account";
            buttonDeleteAccount.UseVisualStyleBackColor = false;
            buttonDeleteAccount.Click += buttonDeleteAccount_Click;
            // 
            // labelDeleteText
            // 
            labelDeleteText.AutoSize = true;
            labelDeleteText.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDeleteText.ForeColor = Color.FromArgb(100, 80, 88);
            labelDeleteText.Location = new Point(117, 230);
            labelDeleteText.Name = "labelDeleteText";
            labelDeleteText.Size = new Size(371, 46);
            labelDeleteText.TabIndex = 4;
            labelDeleteText.Text = "Permanently delete your DateConnect account.\r\nThis action cannot be undone.";
            // 
            // labelDeleteTitle
            // 
            labelDeleteTitle.AutoSize = true;
            labelDeleteTitle.Font = new Font("Segoe UI", 13.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDeleteTitle.ForeColor = Color.FromArgb(40, 30, 35);
            labelDeleteTitle.Location = new Point(114, 196);
            labelDeleteTitle.Name = "labelDeleteTitle";
            labelDeleteTitle.Size = new Size(168, 30);
            labelDeleteTitle.TabIndex = 3;
            labelDeleteTitle.Text = "Delete account";
            // 
            // roundedPanelBinIcon
            // 
            roundedPanelBinIcon.BackColor = Color.FromArgb(250, 228, 234);
            roundedPanelBinIcon.Controls.Add(labelBinIcon);
            roundedPanelBinIcon.CornerRadius = 12;
            roundedPanelBinIcon.Location = new Point(28, 196);
            roundedPanelBinIcon.Name = "roundedPanelBinIcon";
            roundedPanelBinIcon.Size = new Size(68, 68);
            roundedPanelBinIcon.TabIndex = 2;
            // 
            // labelBinIcon
            // 
            labelBinIcon.BackColor = Color.Transparent;
            labelBinIcon.Dock = DockStyle.Fill;
            labelBinIcon.Font = new Font("Segoe MDL2 Assets", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelBinIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelBinIcon.Location = new Point(0, 0);
            labelBinIcon.Name = "labelBinIcon";
            labelBinIcon.Size = new Size(68, 68);
            labelBinIcon.TabIndex = 0;
            labelBinIcon.Text = "";
            labelBinIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelAccountLine
            // 
            panelAccountLine.BackColor = Color.FromArgb(240, 225, 230);
            panelAccountLine.Location = new Point(28, 66);
            panelAccountLine.Name = "panelAccountLine";
            panelAccountLine.Size = new Size(844, 1);
            panelAccountLine.TabIndex = 1;
            // 
            // labelAccountManagementTitle
            // 
            labelAccountManagementTitle.AutoSize = true;
            labelAccountManagementTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAccountManagementTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelAccountManagementTitle.Location = new Point(26, 18);
            labelAccountManagementTitle.Name = "labelAccountManagementTitle";
            labelAccountManagementTitle.Size = new Size(307, 38);
            labelAccountManagementTitle.TabIndex = 0;
            labelAccountManagementTitle.Text = "Account management";
            // 
            // roundedPanelSecurityCard
            // 
            roundedPanelSecurityCard.BackColor = Color.White;
            roundedPanelSecurityCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelSecurityCard.Controls.Add(buttonBlockedAccounts);
            roundedPanelSecurityCard.Controls.Add(labelBlockedText);
            roundedPanelSecurityCard.Controls.Add(labelBlockedTitle);
            roundedPanelSecurityCard.Controls.Add(roundedPanelBlockedIcon);
            roundedPanelSecurityCard.Controls.Add(panelSecurityLineMiddle);
            roundedPanelSecurityCard.Controls.Add(buttonChangePassword);
            roundedPanelSecurityCard.Controls.Add(labelChangePasswordText);
            roundedPanelSecurityCard.Controls.Add(labelChangePasswordTitle);
            roundedPanelSecurityCard.Controls.Add(roundedPanelLockIcon);
            roundedPanelSecurityCard.Controls.Add(panelSecurityLine);
            roundedPanelSecurityCard.Controls.Add(labelSecuritySubtitle);
            roundedPanelSecurityCard.Controls.Add(labelSecurityTitle);
            roundedPanelSecurityCard.CornerRadius = 14;
            roundedPanelSecurityCard.Location = new Point(0, 108);
            roundedPanelSecurityCard.Name = "roundedPanelSecurityCard";
            roundedPanelSecurityCard.Size = new Size(900, 308);
            roundedPanelSecurityCard.TabIndex = 2;
            // 
            // buttonChangePassword
            // 
            buttonChangePassword.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonChangePassword.BackColor = Color.FromArgb(139, 30, 63);
            buttonChangePassword.CornerRadius = 10;
            buttonChangePassword.FlatStyle = FlatStyle.Flat;
            buttonChangePassword.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonChangePassword.ForeColor = Color.White;
            buttonChangePassword.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonChangePassword.Location = new Point(652, 121);
            buttonChangePassword.Name = "buttonChangePassword";
            buttonChangePassword.Size = new Size(220, 50);
            buttonChangePassword.TabIndex = 5;
            buttonChangePassword.Text = "Change Password";
            buttonChangePassword.UseVisualStyleBackColor = false;
            buttonChangePassword.Click += buttonChangePassword_Click;
            // 
            // labelChangePasswordText
            // 
            labelChangePasswordText.AutoSize = true;
            labelChangePasswordText.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelChangePasswordText.ForeColor = Color.FromArgb(100, 80, 88);
            labelChangePasswordText.Location = new Point(117, 150);
            labelChangePasswordText.Name = "labelChangePasswordText";
            labelChangePasswordText.Size = new Size(406, 23);
            labelChangePasswordText.TabIndex = 4;
            labelChangePasswordText.Text = "Update your password to keep your account secure.";
            // 
            // labelChangePasswordTitle
            // 
            labelChangePasswordTitle.AutoSize = true;
            labelChangePasswordTitle.Font = new Font("Segoe UI", 13.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelChangePasswordTitle.ForeColor = Color.FromArgb(40, 30, 35);
            labelChangePasswordTitle.Location = new Point(114, 116);
            labelChangePasswordTitle.Name = "labelChangePasswordTitle";
            labelChangePasswordTitle.Size = new Size(197, 30);
            labelChangePasswordTitle.TabIndex = 3;
            labelChangePasswordTitle.Text = "Change password";
            // 
            // roundedPanelLockIcon
            // 
            roundedPanelLockIcon.BackColor = Color.FromArgb(250, 228, 234);
            roundedPanelLockIcon.Controls.Add(labelLockIcon);
            roundedPanelLockIcon.CornerRadius = 12;
            roundedPanelLockIcon.Location = new Point(28, 112);
            roundedPanelLockIcon.Name = "roundedPanelLockIcon";
            roundedPanelLockIcon.Size = new Size(68, 68);
            roundedPanelLockIcon.TabIndex = 2;
            // 
            // labelLockIcon
            // 
            labelLockIcon.BackColor = Color.Transparent;
            labelLockIcon.Dock = DockStyle.Fill;
            labelLockIcon.Font = new Font("Segoe MDL2 Assets", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelLockIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelLockIcon.Location = new Point(0, 0);
            labelLockIcon.Name = "labelLockIcon";
            labelLockIcon.Size = new Size(68, 68);
            labelLockIcon.TabIndex = 0;
            labelLockIcon.Text = "";
            labelLockIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelSecurityLineMiddle
            // 
            panelSecurityLineMiddle.BackColor = Color.FromArgb(240, 225, 230);
            panelSecurityLineMiddle.Location = new Point(28, 202);
            panelSecurityLineMiddle.Name = "panelSecurityLineMiddle";
            panelSecurityLineMiddle.Size = new Size(844, 1);
            panelSecurityLineMiddle.TabIndex = 6;
            // 
            // roundedPanelBlockedIcon
            // 
            roundedPanelBlockedIcon.BackColor = Color.FromArgb(250, 228, 234);
            roundedPanelBlockedIcon.Controls.Add(labelBlockedIcon);
            roundedPanelBlockedIcon.CornerRadius = 12;
            roundedPanelBlockedIcon.Location = new Point(28, 220);
            roundedPanelBlockedIcon.Name = "roundedPanelBlockedIcon";
            roundedPanelBlockedIcon.Size = new Size(68, 68);
            roundedPanelBlockedIcon.TabIndex = 7;
            // 
            // labelBlockedIcon
            // 
            labelBlockedIcon.BackColor = Color.Transparent;
            labelBlockedIcon.Dock = DockStyle.Fill;
            labelBlockedIcon.Font = new Font("Segoe MDL2 Assets", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelBlockedIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelBlockedIcon.Location = new Point(0, 0);
            labelBlockedIcon.Name = "labelBlockedIcon";
            labelBlockedIcon.Size = new Size(68, 68);
            labelBlockedIcon.TabIndex = 0;
            labelBlockedIcon.Text = "\uE8F8";
            labelBlockedIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelBlockedTitle
            // 
            labelBlockedTitle.AutoSize = true;
            labelBlockedTitle.Font = new Font("Segoe UI", 13.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelBlockedTitle.ForeColor = Color.FromArgb(40, 30, 35);
            labelBlockedTitle.Location = new Point(114, 224);
            labelBlockedTitle.Name = "labelBlockedTitle";
            labelBlockedTitle.Size = new Size(196, 30);
            labelBlockedTitle.TabIndex = 8;
            labelBlockedTitle.Text = "Blocked accounts";
            // 
            // labelBlockedText
            // 
            labelBlockedText.AutoSize = true;
            labelBlockedText.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelBlockedText.ForeColor = Color.FromArgb(100, 80, 88);
            labelBlockedText.Location = new Point(117, 258);
            labelBlockedText.Name = "labelBlockedText";
            labelBlockedText.Size = new Size(320, 23);
            labelBlockedText.TabIndex = 9;
            labelBlockedText.Text = "See who you've blocked and unblock them.";
            // 
            // buttonBlockedAccounts
            // 
            buttonBlockedAccounts.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonBlockedAccounts.BackColor = Color.FromArgb(139, 30, 63);
            buttonBlockedAccounts.CornerRadius = 10;
            buttonBlockedAccounts.FlatStyle = FlatStyle.Flat;
            buttonBlockedAccounts.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonBlockedAccounts.ForeColor = Color.White;
            buttonBlockedAccounts.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonBlockedAccounts.Location = new Point(652, 229);
            buttonBlockedAccounts.Name = "buttonBlockedAccounts";
            buttonBlockedAccounts.Size = new Size(220, 50);
            buttonBlockedAccounts.TabIndex = 10;
            buttonBlockedAccounts.Text = "Blocked Accounts";
            buttonBlockedAccounts.UseVisualStyleBackColor = false;
            buttonBlockedAccounts.Click += buttonBlockedAccounts_Click;
            // 
            // panelSecurityLine
            // 
            panelSecurityLine.BackColor = Color.FromArgb(240, 225, 230);
            panelSecurityLine.Location = new Point(28, 92);
            panelSecurityLine.Name = "panelSecurityLine";
            panelSecurityLine.Size = new Size(844, 1);
            panelSecurityLine.TabIndex = 2;
            // 
            // labelSecuritySubtitle
            // 
            labelSecuritySubtitle.AutoSize = true;
            labelSecuritySubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSecuritySubtitle.ForeColor = Color.FromArgb(100, 80, 88);
            labelSecuritySubtitle.Location = new Point(29, 58);
            labelSecuritySubtitle.Name = "labelSecuritySubtitle";
            labelSecuritySubtitle.Size = new Size(341, 23);
            labelSecuritySubtitle.TabIndex = 1;
            labelSecuritySubtitle.Text = "Keep your DateConnect account protected.";
            // 
            // labelSecurityTitle
            // 
            labelSecurityTitle.AutoSize = true;
            labelSecurityTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSecurityTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelSecurityTitle.Location = new Point(26, 18);
            labelSecurityTitle.Name = "labelSecurityTitle";
            labelSecurityTitle.Size = new Size(123, 38);
            labelSecurityTitle.TabIndex = 0;
            labelSecurityTitle.Text = "Security";
            // 
            // labelSubtitle
            // 
            labelSubtitle.AutoSize = true;
            labelSubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSubtitle.ForeColor = Color.FromArgb(100, 80, 88);
            labelSubtitle.Location = new Point(2, 60);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Size = new Size(196, 25);
            labelSubtitle.TabIndex = 1;
            labelSubtitle.Text = "Manage your account";
            // 
            // labelAccountSettings
            // 
            labelAccountSettings.AutoSize = true;
            labelAccountSettings.Font = new Font("Segoe UI", 25.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAccountSettings.ForeColor = Color.FromArgb(139, 30, 63);
            labelAccountSettings.Location = new Point(-4, 0);
            labelAccountSettings.Name = "labelAccountSettings";
            labelAccountSettings.Size = new Size(369, 59);
            labelAccountSettings.TabIndex = 0;
            labelAccountSettings.Text = "Account Settings";
            // 
            // AccountSettingsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1100, 820);
            Controls.Add(panelBody);
            MinimumSize = new Size(1020, 867);
            Name = "AccountSettingsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Account Settings - DateConnect";
            panelBody.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            roundedPanelAccountCard.ResumeLayout(false);
            roundedPanelAccountCard.PerformLayout();
            roundedPanelDeactivateIcon.ResumeLayout(false);
            roundedPanelBinIcon.ResumeLayout(false);
            roundedPanelSecurityCard.ResumeLayout(false);
            roundedPanelSecurityCard.PerformLayout();
            roundedPanelLockIcon.ResumeLayout(false);
            roundedPanelBlockedIcon.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private RoundedButton buttonGoBackSettings;
        private Panel panelBody;
        private Panel panelContent;
        private Label labelAccountSettings;
        private Label labelSubtitle;
        private RoundedPanel roundedPanelSecurityCard;
        private Label labelSecurityTitle;
        private Label labelSecuritySubtitle;
        private Panel panelSecurityLine;
        private RoundedPanel roundedPanelLockIcon;
        private Label labelLockIcon;
        private Label labelChangePasswordTitle;
        private Label labelChangePasswordText;
        private RoundedButton buttonChangePassword;
        private RoundedPanel roundedPanelAccountCard;
        private Label labelAccountManagementTitle;
        private Panel panelAccountLine;
        private RoundedPanel roundedPanelBinIcon;
        private Label labelBinIcon;
        private Label labelDeleteTitle;
        private Label labelDeleteText;
        private RoundedButton buttonDeleteAccount;
        private Label labelFooter;
        private RoundedPanel roundedPanelDeactivateIcon;
        private Label labelDeactivateIcon;
        private Label labelDeactivateTitle;
        private Label labelDeactivateText;
        private RoundedButton buttonDeactivateAccount;
        private Panel panelAccountLineMiddle;
        private Panel panelSecurityLineMiddle;
        private RoundedPanel roundedPanelBlockedIcon;
        private Label labelBlockedIcon;
        private Label labelBlockedTitle;
        private Label labelBlockedText;
        private RoundedButton buttonBlockedAccounts;
    }
}