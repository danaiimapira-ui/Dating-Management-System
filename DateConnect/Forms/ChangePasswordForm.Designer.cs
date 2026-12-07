namespace DateConnect
{
    partial class ChangePasswordForm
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
            buttonGoBack = new RoundedButton();
            panelContent = new Panel();
            labelFooter = new Label();
            roundedPanelRequirementsCard = new RoundedPanel();
            labelReminderText = new Label();
            labelReminderTitle = new Label();
            panelRequirementsLine = new Panel();
            labelRequirementSpecial = new Label();
            labelRequirementNumber = new Label();
            labelRequirementLowercase = new Label();
            labelRequirementUppercase = new Label();
            labelRequirementLength = new Label();
            labelRequirementsSubtitle = new Label();
            labelRequirementsTitle = new Label();
            roundedPanelShield = new RoundedPanel();
            labelShieldIcon = new Label();
            roundedPanelFormCard = new RoundedPanel();
            buttonSaveNewPassword = new RoundedButton();
            labelErrorMessage = new Label();
            roundedPanelCurrentPassword = new RoundedPanel();
            labelShowCurrentPassword = new Label();
            textCurrentPassword = new TextBox();
            labelCurrentLockIcon = new Label();
            labelCurrentPassword = new Label();
            roundedPanelNewPassword = new RoundedPanel();
            labelShowNewPassword = new Label();
            textNewPassword = new TextBox();
            labelNewLockIcon = new Label();
            labelNewPassword = new Label();
            roundedPanelConfirmPassword = new RoundedPanel();
            labelShowConfirmPassword = new Label();
            textConfirmNewPassword = new TextBox();
            labelConfirmLockIcon = new Label();
            labelConfirmPassword = new Label();
            panelCardLine = new Panel();
            labelCardTitle = new Label();
            labelSubtitle = new Label();
            labelTitle = new Label();
            panelContent.SuspendLayout();
            roundedPanelRequirementsCard.SuspendLayout();
            roundedPanelShield.SuspendLayout();
            roundedPanelFormCard.SuspendLayout();
            roundedPanelCurrentPassword.SuspendLayout();
            roundedPanelNewPassword.SuspendLayout();
            roundedPanelConfirmPassword.SuspendLayout();
            SuspendLayout();
            // 
            // buttonGoBack
            // 
            buttonGoBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonGoBack.BackColor = Color.White;
            buttonGoBack.BorderColor = Color.FromArgb(214, 160, 178);
            buttonGoBack.CornerRadius = 10;
            buttonGoBack.FlatStyle = FlatStyle.Flat;
            buttonGoBack.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBack.ForeColor = Color.FromArgb(139, 30, 63);
            buttonGoBack.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonGoBack.IconText = "";
            buttonGoBack.Location = new Point(916, 20);
            buttonGoBack.Name = "buttonGoBack";
            buttonGoBack.Size = new Size(160, 44);
            buttonGoBack.TabIndex = 1;
            buttonGoBack.Text = "Go back";
            buttonGoBack.UseVisualStyleBackColor = false;
            buttonGoBack.Click += ButtonGoBack_Click;
            // 
            // panelContent
            // 
            panelContent.Anchor = AnchorStyles.None;
            panelContent.BackColor = Color.FromArgb(255, 248, 245);
            panelContent.Controls.Add(labelFooter);
            panelContent.Controls.Add(roundedPanelRequirementsCard);
            panelContent.Controls.Add(roundedPanelFormCard);
            panelContent.Controls.Add(labelSubtitle);
            panelContent.Controls.Add(labelTitle);
            panelContent.Location = new Point(100, 60);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(900, 640);
            panelContent.TabIndex = 0;
            // 
            // labelFooter
            // 
            labelFooter.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelFooter.ForeColor = Color.FromArgb(139, 30, 63);
            labelFooter.Location = new Point(0, 608);
            labelFooter.Name = "labelFooter";
            labelFooter.Size = new Size(900, 26);
            labelFooter.TabIndex = 4;
            labelFooter.Text = "DateConnect · Account Security";
            labelFooter.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // roundedPanelRequirementsCard
            // 
            roundedPanelRequirementsCard.BackColor = Color.White;
            roundedPanelRequirementsCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelRequirementsCard.Controls.Add(labelReminderText);
            roundedPanelRequirementsCard.Controls.Add(labelReminderTitle);
            roundedPanelRequirementsCard.Controls.Add(panelRequirementsLine);
            roundedPanelRequirementsCard.Controls.Add(labelRequirementSpecial);
            roundedPanelRequirementsCard.Controls.Add(labelRequirementNumber);
            roundedPanelRequirementsCard.Controls.Add(labelRequirementLowercase);
            roundedPanelRequirementsCard.Controls.Add(labelRequirementUppercase);
            roundedPanelRequirementsCard.Controls.Add(labelRequirementLength);
            roundedPanelRequirementsCard.Controls.Add(labelRequirementsSubtitle);
            roundedPanelRequirementsCard.Controls.Add(labelRequirementsTitle);
            roundedPanelRequirementsCard.Controls.Add(roundedPanelShield);
            roundedPanelRequirementsCard.CornerRadius = 14;
            roundedPanelRequirementsCard.Location = new Point(560, 95);
            roundedPanelRequirementsCard.Name = "roundedPanelRequirementsCard";
            roundedPanelRequirementsCard.Size = new Size(340, 500);
            roundedPanelRequirementsCard.TabIndex = 3;
            // 
            // labelReminderText
            // 
            labelReminderText.Font = new Font("Segoe UI", 8.4F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelReminderText.ForeColor = Color.FromArgb(100, 80, 88);
            labelReminderText.Location = new Point(24, 430);
            labelReminderText.Name = "labelReminderText";
            labelReminderText.Size = new Size(292, 48);
            labelReminderText.TabIndex = 10;
            labelReminderText.Text = "Choose a strong and unique password that you do not use for other accounts.";
            // 
            // labelReminderTitle
            // 
            labelReminderTitle.AutoSize = true;
            labelReminderTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelReminderTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelReminderTitle.Location = new Point(24, 404);
            labelReminderTitle.Name = "labelReminderTitle";
            labelReminderTitle.Size = new Size(133, 20);
            labelReminderTitle.TabIndex = 9;
            labelReminderTitle.Text = "Security reminder";
            // 
            // panelRequirementsLine
            // 
            panelRequirementsLine.BackColor = Color.FromArgb(240, 225, 230);
            panelRequirementsLine.Location = new Point(24, 390);
            panelRequirementsLine.Name = "panelRequirementsLine";
            panelRequirementsLine.Size = new Size(292, 1);
            panelRequirementsLine.TabIndex = 8;
            // 
            // labelRequirementSpecial
            // 
            labelRequirementSpecial.AutoSize = true;
            labelRequirementSpecial.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelRequirementSpecial.ForeColor = Color.FromArgb(70, 55, 62);
            labelRequirementSpecial.Location = new Point(24, 345);
            labelRequirementSpecial.Name = "labelRequirementSpecial";
            labelRequirementSpecial.Size = new Size(0, 23);
            labelRequirementSpecial.TabIndex = 7;
            // 
            // labelRequirementNumber
            // 
            labelRequirementNumber.AutoSize = true;
            labelRequirementNumber.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelRequirementNumber.ForeColor = Color.FromArgb(70, 55, 62);
            labelRequirementNumber.Location = new Point(24, 310);
            labelRequirementNumber.Name = "labelRequirementNumber";
            labelRequirementNumber.Size = new Size(0, 23);
            labelRequirementNumber.TabIndex = 6;
            // 
            // labelRequirementLowercase
            // 
            labelRequirementLowercase.AutoSize = true;
            labelRequirementLowercase.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelRequirementLowercase.ForeColor = Color.FromArgb(70, 55, 62);
            labelRequirementLowercase.Location = new Point(24, 275);
            labelRequirementLowercase.Name = "labelRequirementLowercase";
            labelRequirementLowercase.Size = new Size(0, 23);
            labelRequirementLowercase.TabIndex = 5;
            // 
            // labelRequirementUppercase
            // 
            labelRequirementUppercase.AutoSize = true;
            labelRequirementUppercase.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelRequirementUppercase.ForeColor = Color.FromArgb(70, 55, 62);
            labelRequirementUppercase.Location = new Point(24, 240);
            labelRequirementUppercase.Name = "labelRequirementUppercase";
            labelRequirementUppercase.Size = new Size(0, 23);
            labelRequirementUppercase.TabIndex = 4;
            // 
            // labelRequirementLength
            // 
            labelRequirementLength.AutoSize = true;
            labelRequirementLength.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelRequirementLength.ForeColor = Color.FromArgb(70, 55, 62);
            labelRequirementLength.Location = new Point(24, 205);
            labelRequirementLength.Name = "labelRequirementLength";
            labelRequirementLength.Size = new Size(0, 23);
            labelRequirementLength.TabIndex = 3;
            // 
            // labelRequirementsSubtitle
            // 
            labelRequirementsSubtitle.AutoSize = true;
            labelRequirementsSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelRequirementsSubtitle.ForeColor = Color.FromArgb(100, 80, 88);
            labelRequirementsSubtitle.Location = new Point(24, 172);
            labelRequirementsSubtitle.Name = "labelRequirementsSubtitle";
            labelRequirementsSubtitle.Size = new Size(228, 20);
            labelRequirementsSubtitle.TabIndex = 2;
            labelRequirementsSubtitle.Text = "Your new password must contain:";
            // 
            // labelRequirementsTitle
            // 
            labelRequirementsTitle.Font = new Font("Segoe UI", 13.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelRequirementsTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelRequirementsTitle.Location = new Point(0, 128);
            labelRequirementsTitle.Name = "labelRequirementsTitle";
            labelRequirementsTitle.Size = new Size(340, 34);
            labelRequirementsTitle.TabIndex = 1;
            labelRequirementsTitle.Text = "Password requirements";
            labelRequirementsTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // roundedPanelShield
            // 
            roundedPanelShield.BackColor = Color.FromArgb(250, 228, 234);
            roundedPanelShield.Controls.Add(labelShieldIcon);
            roundedPanelShield.CornerRadius = 500;
            roundedPanelShield.Location = new Point(125, 26);
            roundedPanelShield.Name = "roundedPanelShield";
            roundedPanelShield.Size = new Size(90, 90);
            roundedPanelShield.TabIndex = 0;
            // 
            // labelShieldIcon
            // 
            labelShieldIcon.BackColor = Color.Transparent;
            labelShieldIcon.Dock = DockStyle.Fill;
            labelShieldIcon.Font = new Font("Segoe MDL2 Assets", 28F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelShieldIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelShieldIcon.Location = new Point(0, 0);
            labelShieldIcon.Name = "labelShieldIcon";
            labelShieldIcon.Size = new Size(90, 90);
            labelShieldIcon.TabIndex = 0;
            labelShieldIcon.Text = "";
            labelShieldIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // roundedPanelFormCard
            // 
            roundedPanelFormCard.BackColor = Color.White;
            roundedPanelFormCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelFormCard.Controls.Add(buttonSaveNewPassword);
            roundedPanelFormCard.Controls.Add(labelErrorMessage);
            roundedPanelFormCard.Controls.Add(roundedPanelCurrentPassword);
            roundedPanelFormCard.Controls.Add(labelCurrentPassword);
            roundedPanelFormCard.Controls.Add(roundedPanelNewPassword);
            roundedPanelFormCard.Controls.Add(labelNewPassword);
            roundedPanelFormCard.Controls.Add(roundedPanelConfirmPassword);
            roundedPanelFormCard.Controls.Add(labelConfirmPassword);
            roundedPanelFormCard.Controls.Add(panelCardLine);
            roundedPanelFormCard.Controls.Add(labelCardTitle);
            roundedPanelFormCard.CornerRadius = 14;
            roundedPanelFormCard.Location = new Point(0, 95);
            roundedPanelFormCard.Name = "roundedPanelFormCard";
            roundedPanelFormCard.Size = new Size(540, 500);
            roundedPanelFormCard.TabIndex = 2;
            // 
            // buttonSaveNewPassword
            // 
            buttonSaveNewPassword.BackColor = Color.FromArgb(139, 30, 63);
            buttonSaveNewPassword.CornerRadius = 10;
            buttonSaveNewPassword.FlatStyle = FlatStyle.Flat;
            buttonSaveNewPassword.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSaveNewPassword.ForeColor = Color.White;
            buttonSaveNewPassword.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonSaveNewPassword.Location = new Point(26, 414);
            buttonSaveNewPassword.Name = "buttonSaveNewPassword";
            buttonSaveNewPassword.Size = new Size(488, 50);
            buttonSaveNewPassword.TabIndex = 9;
            buttonSaveNewPassword.Text = "Save New Password";
            buttonSaveNewPassword.UseVisualStyleBackColor = false;
            buttonSaveNewPassword.Click += ButtonSaveNewPassword_Click;
            // 
            // labelErrorMessage
            // 
            labelErrorMessage.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelErrorMessage.ForeColor = Color.FromArgb(200, 30, 30);
            labelErrorMessage.Location = new Point(24, 372);
            labelErrorMessage.Name = "labelErrorMessage";
            labelErrorMessage.Size = new Size(490, 40);
            labelErrorMessage.TabIndex = 8;
            // 
            // roundedPanelCurrentPassword
            // 
            roundedPanelCurrentPassword.BackColor = Color.White;
            roundedPanelCurrentPassword.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelCurrentPassword.Controls.Add(labelShowCurrentPassword);
            roundedPanelCurrentPassword.Controls.Add(textCurrentPassword);
            roundedPanelCurrentPassword.Controls.Add(labelCurrentLockIcon);
            roundedPanelCurrentPassword.CornerRadius = 10;
            roundedPanelCurrentPassword.Cursor = Cursors.IBeam;
            roundedPanelCurrentPassword.Location = new Point(26, 112);
            roundedPanelCurrentPassword.Name = "roundedPanelCurrentPassword";
            roundedPanelCurrentPassword.Size = new Size(488, 50);
            roundedPanelCurrentPassword.TabIndex = 3;
            roundedPanelCurrentPassword.Click += PasswordBox_Click;
            // 
            // labelShowCurrentPassword
            // 
            labelShowCurrentPassword.BackColor = Color.White;
            labelShowCurrentPassword.Cursor = Cursors.Hand;
            labelShowCurrentPassword.Font = new Font("Segoe MDL2 Assets", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelShowCurrentPassword.ForeColor = Color.FromArgb(130, 100, 112);
            labelShowCurrentPassword.Location = new Point(440, 7);
            labelShowCurrentPassword.Name = "labelShowCurrentPassword";
            labelShowCurrentPassword.Size = new Size(36, 36);
            labelShowCurrentPassword.TabIndex = 2;
            labelShowCurrentPassword.Text = "";
            labelShowCurrentPassword.TextAlign = ContentAlignment.MiddleCenter;
            labelShowCurrentPassword.Click += LabelShowPassword_Click;
            labelShowCurrentPassword.Paint += LabelShowPassword_Paint;
            // 
            // textCurrentPassword
            // 
            textCurrentPassword.BackColor = Color.White;
            textCurrentPassword.BorderStyle = BorderStyle.None;
            textCurrentPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textCurrentPassword.Location = new Point(50, 13);
            textCurrentPassword.MaxLength = 128;
            textCurrentPassword.Name = "textCurrentPassword";
            textCurrentPassword.PlaceholderText = "Enter current password";
            textCurrentPassword.Size = new Size(380, 24);
            textCurrentPassword.TabIndex = 2;
            textCurrentPassword.UseSystemPasswordChar = true;
            // 
            // labelCurrentLockIcon
            // 
            labelCurrentLockIcon.BackColor = Color.White;
            labelCurrentLockIcon.Font = new Font("Segoe MDL2 Assets", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelCurrentLockIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelCurrentLockIcon.Location = new Point(12, 12);
            labelCurrentLockIcon.Name = "labelCurrentLockIcon";
            labelCurrentLockIcon.Size = new Size(26, 26);
            labelCurrentLockIcon.TabIndex = 0;
            labelCurrentLockIcon.Text = "";
            labelCurrentLockIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelCurrentPassword
            // 
            labelCurrentPassword.AutoSize = true;
            labelCurrentPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelCurrentPassword.ForeColor = Color.FromArgb(90, 60, 72);
            labelCurrentPassword.Location = new Point(24, 82);
            labelCurrentPassword.Name = "labelCurrentPassword";
            labelCurrentPassword.Size = new Size(144, 23);
            labelCurrentPassword.TabIndex = 2;
            labelCurrentPassword.Text = "Current password";
            // 
            // roundedPanelNewPassword
            // 
            roundedPanelNewPassword.BackColor = Color.White;
            roundedPanelNewPassword.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelNewPassword.Controls.Add(labelShowNewPassword);
            roundedPanelNewPassword.Controls.Add(textNewPassword);
            roundedPanelNewPassword.Controls.Add(labelNewLockIcon);
            roundedPanelNewPassword.CornerRadius = 10;
            roundedPanelNewPassword.Cursor = Cursors.IBeam;
            roundedPanelNewPassword.Location = new Point(26, 212);
            roundedPanelNewPassword.Name = "roundedPanelNewPassword";
            roundedPanelNewPassword.Size = new Size(488, 50);
            roundedPanelNewPassword.TabIndex = 5;
            roundedPanelNewPassword.Click += PasswordBox_Click;
            // 
            // labelShowNewPassword
            // 
            labelShowNewPassword.BackColor = Color.White;
            labelShowNewPassword.Cursor = Cursors.Hand;
            labelShowNewPassword.Font = new Font("Segoe MDL2 Assets", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelShowNewPassword.ForeColor = Color.FromArgb(130, 100, 112);
            labelShowNewPassword.Location = new Point(440, 7);
            labelShowNewPassword.Name = "labelShowNewPassword";
            labelShowNewPassword.Size = new Size(36, 36);
            labelShowNewPassword.TabIndex = 2;
            labelShowNewPassword.Text = "";
            labelShowNewPassword.TextAlign = ContentAlignment.MiddleCenter;
            labelShowNewPassword.Click += LabelShowPassword_Click;
            labelShowNewPassword.Paint += LabelShowPassword_Paint;
            // 
            // textNewPassword
            // 
            textNewPassword.BackColor = Color.White;
            textNewPassword.BorderStyle = BorderStyle.None;
            textNewPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textNewPassword.Location = new Point(50, 13);
            textNewPassword.MaxLength = 128;
            textNewPassword.Name = "textNewPassword";
            textNewPassword.PlaceholderText = "Enter new password";
            textNewPassword.Size = new Size(380, 24);
            textNewPassword.TabIndex = 4;
            textNewPassword.UseSystemPasswordChar = true;
            // 
            // labelNewLockIcon
            // 
            labelNewLockIcon.BackColor = Color.White;
            labelNewLockIcon.Font = new Font("Segoe MDL2 Assets", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelNewLockIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelNewLockIcon.Location = new Point(12, 12);
            labelNewLockIcon.Name = "labelNewLockIcon";
            labelNewLockIcon.Size = new Size(26, 26);
            labelNewLockIcon.TabIndex = 0;
            labelNewLockIcon.Text = "";
            labelNewLockIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelNewPassword
            // 
            labelNewPassword.AutoSize = true;
            labelNewPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelNewPassword.ForeColor = Color.FromArgb(90, 60, 72);
            labelNewPassword.Location = new Point(24, 182);
            labelNewPassword.Name = "labelNewPassword";
            labelNewPassword.Size = new Size(120, 23);
            labelNewPassword.TabIndex = 4;
            labelNewPassword.Text = "New password";
            // 
            // roundedPanelConfirmPassword
            // 
            roundedPanelConfirmPassword.BackColor = Color.White;
            roundedPanelConfirmPassword.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelConfirmPassword.Controls.Add(labelShowConfirmPassword);
            roundedPanelConfirmPassword.Controls.Add(textConfirmNewPassword);
            roundedPanelConfirmPassword.Controls.Add(labelConfirmLockIcon);
            roundedPanelConfirmPassword.CornerRadius = 10;
            roundedPanelConfirmPassword.Cursor = Cursors.IBeam;
            roundedPanelConfirmPassword.Location = new Point(26, 312);
            roundedPanelConfirmPassword.Name = "roundedPanelConfirmPassword";
            roundedPanelConfirmPassword.Size = new Size(488, 50);
            roundedPanelConfirmPassword.TabIndex = 7;
            roundedPanelConfirmPassword.Click += PasswordBox_Click;
            // 
            // labelShowConfirmPassword
            // 
            labelShowConfirmPassword.BackColor = Color.White;
            labelShowConfirmPassword.Cursor = Cursors.Hand;
            labelShowConfirmPassword.Font = new Font("Segoe MDL2 Assets", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelShowConfirmPassword.ForeColor = Color.FromArgb(130, 100, 112);
            labelShowConfirmPassword.Location = new Point(440, 7);
            labelShowConfirmPassword.Name = "labelShowConfirmPassword";
            labelShowConfirmPassword.Size = new Size(36, 36);
            labelShowConfirmPassword.TabIndex = 2;
            labelShowConfirmPassword.Text = "";
            labelShowConfirmPassword.TextAlign = ContentAlignment.MiddleCenter;
            labelShowConfirmPassword.Click += LabelShowPassword_Click;
            labelShowConfirmPassword.Paint += LabelShowPassword_Paint;
            // 
            // textConfirmNewPassword
            // 
            textConfirmNewPassword.BackColor = Color.White;
            textConfirmNewPassword.BorderStyle = BorderStyle.None;
            textConfirmNewPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textConfirmNewPassword.Location = new Point(50, 13);
            textConfirmNewPassword.MaxLength = 128;
            textConfirmNewPassword.Name = "textConfirmNewPassword";
            textConfirmNewPassword.PlaceholderText = "Confirm new password";
            textConfirmNewPassword.Size = new Size(380, 24);
            textConfirmNewPassword.TabIndex = 6;
            textConfirmNewPassword.UseSystemPasswordChar = true;
            // 
            // labelConfirmLockIcon
            // 
            labelConfirmLockIcon.BackColor = Color.White;
            labelConfirmLockIcon.Font = new Font("Segoe MDL2 Assets", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelConfirmLockIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelConfirmLockIcon.Location = new Point(12, 12);
            labelConfirmLockIcon.Name = "labelConfirmLockIcon";
            labelConfirmLockIcon.Size = new Size(26, 26);
            labelConfirmLockIcon.TabIndex = 0;
            labelConfirmLockIcon.Text = "";
            labelConfirmLockIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelConfirmPassword
            // 
            labelConfirmPassword.AutoSize = true;
            labelConfirmPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelConfirmPassword.ForeColor = Color.FromArgb(90, 60, 72);
            labelConfirmPassword.Location = new Point(24, 282);
            labelConfirmPassword.Name = "labelConfirmPassword";
            labelConfirmPassword.Size = new Size(183, 23);
            labelConfirmPassword.TabIndex = 6;
            labelConfirmPassword.Text = "Confirm new password";
            // 
            // panelCardLine
            // 
            panelCardLine.BackColor = Color.FromArgb(240, 225, 230);
            panelCardLine.Location = new Point(26, 62);
            panelCardLine.Name = "panelCardLine";
            panelCardLine.Size = new Size(488, 1);
            panelCardLine.TabIndex = 1;
            // 
            // labelCardTitle
            // 
            labelCardTitle.AutoSize = true;
            labelCardTitle.Font = new Font("Segoe UI", 13.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelCardTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelCardTitle.Location = new Point(24, 20);
            labelCardTitle.Name = "labelCardTitle";
            labelCardTitle.Size = new Size(240, 30);
            labelCardTitle.TabIndex = 0;
            labelCardTitle.Text = "Password information";
            // 
            // labelSubtitle
            // 
            labelSubtitle.AutoSize = true;
            labelSubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSubtitle.ForeColor = Color.FromArgb(100, 80, 88);
            labelSubtitle.Location = new Point(1, 54);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Size = new Size(417, 23);
            labelSubtitle.TabIndex = 1;
            labelSubtitle.Text = "Keep your account protected with a strong password.";
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelTitle.Location = new Point(-4, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(327, 50);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Change Password";
            // 
            // ChangePasswordForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1100, 760);
            Controls.Add(buttonGoBack);
            Controls.Add(panelContent);
            Name = "ChangePasswordForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Change Password - DateConnect";
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            roundedPanelRequirementsCard.ResumeLayout(false);
            roundedPanelRequirementsCard.PerformLayout();
            roundedPanelShield.ResumeLayout(false);
            roundedPanelFormCard.ResumeLayout(false);
            roundedPanelFormCard.PerformLayout();
            roundedPanelCurrentPassword.ResumeLayout(false);
            roundedPanelCurrentPassword.PerformLayout();
            roundedPanelNewPassword.ResumeLayout(false);
            roundedPanelNewPassword.PerformLayout();
            roundedPanelConfirmPassword.ResumeLayout(false);
            roundedPanelConfirmPassword.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private RoundedButton buttonGoBack;
        private Panel panelContent;
        private Label labelTitle;
        private Label labelSubtitle;
        private RoundedPanel roundedPanelFormCard;
        private Label labelCardTitle;
        private Panel panelCardLine;
        private Label labelCurrentPassword;
        private RoundedPanel roundedPanelCurrentPassword;
        private Label labelCurrentLockIcon;
        private TextBox textCurrentPassword;
        private Label labelShowCurrentPassword;
        private Label labelNewPassword;
        private RoundedPanel roundedPanelNewPassword;
        private Label labelNewLockIcon;
        private TextBox textNewPassword;
        private Label labelShowNewPassword;
        private Label labelConfirmPassword;
        private RoundedPanel roundedPanelConfirmPassword;
        private Label labelConfirmLockIcon;
        private TextBox textConfirmNewPassword;
        private Label labelShowConfirmPassword;
        private Label labelErrorMessage;
        private RoundedButton buttonSaveNewPassword;
        private Label labelSecureNote;
        private RoundedPanel roundedPanelRequirementsCard;
        private RoundedPanel roundedPanelShield;
        private Label labelShieldIcon;
        private Label labelRequirementsTitle;
        private Label labelRequirementsSubtitle;
        private Label labelRequirementLength;
        private Label labelRequirementUppercase;
        private Label labelRequirementLowercase;
        private Label labelRequirementNumber;
        private Label labelRequirementSpecial;
        private Panel panelRequirementsLine;
        private Label labelReminderTitle;
        private Label labelReminderText;
        private Label labelFooter;
    }
}