namespace DateConnect
{
    partial class AdminSettingsForm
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
            labelSettingsTitle = new Label();
            labelSettingsSubtitle = new Label();
            panelContent = new Panel();
            roundedPanelSecurityCard = new RoundedPanel();
            labelSecurityTitle = new Label();
            labelSecuritySubtitle = new Label();
            panelSecurityLine = new Panel();
            roundedPanelLockIcon = new RoundedPanel();
            labelLockIcon = new Label();
            labelChangePasswordTitle = new Label();
            labelChangePasswordText = new Label();
            buttonChangePassword = new RoundedButton();
            panelHeader.SuspendLayout();
            panelContent.SuspendLayout();
            roundedPanelSecurityCard.SuspendLayout();
            roundedPanelLockIcon.SuspendLayout();
            SuspendLayout();
            //
            // panelHeader
            //
            panelHeader.BackColor = Color.FromArgb(255, 248, 245);
            panelHeader.Controls.Add(labelSettingsSubtitle);
            panelHeader.Controls.Add(labelSettingsTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1100, 104);
            panelHeader.TabIndex = 0;
            //
            // labelSettingsTitle
            //
            labelSettingsTitle.AutoSize = true;
            labelSettingsTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSettingsTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelSettingsTitle.Location = new Point(24, 18);
            labelSettingsTitle.Name = "labelSettingsTitle";
            labelSettingsTitle.TabIndex = 0;
            labelSettingsTitle.Text = "Settings";
            //
            // labelSettingsSubtitle
            //
            labelSettingsSubtitle.AutoSize = true;
            labelSettingsSubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSettingsSubtitle.ForeColor = Color.FromArgb(100, 80, 88);
            labelSettingsSubtitle.Location = new Point(28, 70);
            labelSettingsSubtitle.Name = "labelSettingsSubtitle";
            labelSettingsSubtitle.TabIndex = 1;
            labelSettingsSubtitle.Text = "Manage the admin account.";
            //
            // panelContent
            //
            panelContent.BackColor = Color.FromArgb(255, 248, 245);
            panelContent.Controls.Add(roundedPanelSecurityCard);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(0, 104);
            panelContent.Name = "panelContent";
            panelContent.Padding = new Padding(20, 6, 20, 20);
            panelContent.Size = new Size(1100, 716);
            panelContent.TabIndex = 1;
            //
            // roundedPanelSecurityCard
            //
            roundedPanelSecurityCard.BackColor = Color.White;
            roundedPanelSecurityCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelSecurityCard.Controls.Add(buttonChangePassword);
            roundedPanelSecurityCard.Controls.Add(labelChangePasswordText);
            roundedPanelSecurityCard.Controls.Add(labelChangePasswordTitle);
            roundedPanelSecurityCard.Controls.Add(roundedPanelLockIcon);
            roundedPanelSecurityCard.Controls.Add(panelSecurityLine);
            roundedPanelSecurityCard.Controls.Add(labelSecuritySubtitle);
            roundedPanelSecurityCard.Controls.Add(labelSecurityTitle);
            roundedPanelSecurityCard.CornerRadius = 14;
            roundedPanelSecurityCard.Dock = DockStyle.Top;
            roundedPanelSecurityCard.Location = new Point(20, 6);
            roundedPanelSecurityCard.Name = "roundedPanelSecurityCard";
            roundedPanelSecurityCard.Size = new Size(1060, 200);
            roundedPanelSecurityCard.TabIndex = 0;
            //
            // labelSecurityTitle
            //
            labelSecurityTitle.AutoSize = true;
            labelSecurityTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSecurityTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelSecurityTitle.Location = new Point(26, 18);
            labelSecurityTitle.Name = "labelSecurityTitle";
            labelSecurityTitle.TabIndex = 0;
            labelSecurityTitle.Text = "Security";
            //
            // labelSecuritySubtitle
            //
            labelSecuritySubtitle.AutoSize = true;
            labelSecuritySubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSecuritySubtitle.ForeColor = Color.FromArgb(100, 80, 88);
            labelSecuritySubtitle.Location = new Point(29, 58);
            labelSecuritySubtitle.Name = "labelSecuritySubtitle";
            labelSecuritySubtitle.TabIndex = 1;
            labelSecuritySubtitle.Text = "Keep the admin account protected.";
            //
            // panelSecurityLine
            //
            panelSecurityLine.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelSecurityLine.BackColor = Color.FromArgb(240, 225, 230);
            panelSecurityLine.Location = new Point(28, 92);
            panelSecurityLine.Name = "panelSecurityLine";
            panelSecurityLine.Size = new Size(1004, 1);
            panelSecurityLine.TabIndex = 2;
            //
            // roundedPanelLockIcon
            //
            roundedPanelLockIcon.BackColor = Color.FromArgb(250, 228, 234);
            roundedPanelLockIcon.Controls.Add(labelLockIcon);
            roundedPanelLockIcon.CornerRadius = 12;
            roundedPanelLockIcon.Location = new Point(28, 112);
            roundedPanelLockIcon.Name = "roundedPanelLockIcon";
            roundedPanelLockIcon.Size = new Size(68, 68);
            roundedPanelLockIcon.TabIndex = 3;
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
            // labelChangePasswordTitle
            //
            labelChangePasswordTitle.AutoSize = true;
            labelChangePasswordTitle.Font = new Font("Segoe UI", 13.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelChangePasswordTitle.ForeColor = Color.FromArgb(40, 30, 35);
            labelChangePasswordTitle.Location = new Point(114, 116);
            labelChangePasswordTitle.Name = "labelChangePasswordTitle";
            labelChangePasswordTitle.TabIndex = 4;
            labelChangePasswordTitle.Text = "Change password";
            //
            // labelChangePasswordText
            //
            labelChangePasswordText.AutoSize = true;
            labelChangePasswordText.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelChangePasswordText.ForeColor = Color.FromArgb(100, 80, 88);
            labelChangePasswordText.Location = new Point(117, 150);
            labelChangePasswordText.Name = "labelChangePasswordText";
            labelChangePasswordText.TabIndex = 5;
            labelChangePasswordText.Text = "Update the admin password to keep the account secure.";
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
            buttonChangePassword.Location = new Point(812, 121);
            buttonChangePassword.Name = "buttonChangePassword";
            buttonChangePassword.Size = new Size(220, 50);
            buttonChangePassword.TabIndex = 6;
            buttonChangePassword.Text = "Change Password";
            buttonChangePassword.UseVisualStyleBackColor = false;
            buttonChangePassword.Click += ButtonChangePassword_Click;
            //
            // AdminSettingsForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1100, 820);
            Controls.Add(panelContent);
            Controls.Add(panelHeader);
            Name = "AdminSettingsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Settings - DateConnect";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelContent.ResumeLayout(false);
            roundedPanelSecurityCard.ResumeLayout(false);
            roundedPanelSecurityCard.PerformLayout();
            roundedPanelLockIcon.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelSettingsTitle;
        private Label labelSettingsSubtitle;
        private Panel panelContent;
        private RoundedPanel roundedPanelSecurityCard;
        private Label labelSecurityTitle;
        private Label labelSecuritySubtitle;
        private Panel panelSecurityLine;
        private RoundedPanel roundedPanelLockIcon;
        private Label labelLockIcon;
        private Label labelChangePasswordTitle;
        private Label labelChangePasswordText;
        private RoundedButton buttonChangePassword;
    }
}