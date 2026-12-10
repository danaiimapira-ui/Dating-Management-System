namespace DateConnect
{
    partial class ForgotPasswordForm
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
            panelStepRequirements = new Panel();
            labelReminderText = new Label();
            labelReminderTitle = new Label();
            panelRequirementsLine = new Panel();
            labelRequirementSpecial = new Label();
            labelRequirementNumber = new Label();
            labelRequirementLowercase = new Label();
            labelRequirementUppercase = new Label();
            labelRequirementLength = new Label();
            labelRequirementsSubtitle = new Label();
            panelStepInfo = new Panel();
            labelInfoText = new Label();
            labelInfoTitle = new Label();
            panelInfoLine = new Panel();
            labelInfoStep3 = new Label();
            labelInfoStep2 = new Label();
            labelInfoStep1 = new Label();
            labelInfoSubtitle = new Label();
            labelRequirementsTitle = new Label();
            roundedPanelShield = new RoundedPanel();
            labelShieldIcon = new Label();
            roundedPanelFormCard = new RoundedPanel();
            panelStepVerify = new Panel();
            buttonContinue = new RoundedButton();
            labelVerifyError = new Label();
            labelVerifyHint = new Label();
            roundedPanelEmail = new RoundedPanel();
            textBoxEmail = new TextBox();
            labelEmailIcon = new Label();
            labelEmail = new Label();
            roundedPanelUsername = new RoundedPanel();
            textBoxUsername = new TextBox();
            labelUserIcon = new Label();
            labelUsername = new Label();
            panelStepNewPassword = new Panel();
            buttonSaveNewPassword = new RoundedButton();
            labelNewPasswordError = new Label();
            labelNewPasswordHint = new Label();
            roundedPanelConfirmPassword = new RoundedPanel();
            labelShowConfirmPassword = new Label();
            textConfirmNewPassword = new TextBox();
            labelConfirmLockIcon = new Label();
            labelConfirmPassword = new Label();
            roundedPanelNewPassword = new RoundedPanel();
            labelShowNewPassword = new Label();
            textNewPassword = new TextBox();
            labelNewLockIcon = new Label();
            labelNewPassword = new Label();
            panelCardLine = new Panel();
            labelCardTitle = new Label();
            labelSubtitle = new Label();
            labelTitle = new Label();
            panelContent.SuspendLayout();
            roundedPanelRequirementsCard.SuspendLayout();
            panelStepRequirements.SuspendLayout();
            panelStepInfo.SuspendLayout();
            roundedPanelShield.SuspendLayout();
            roundedPanelFormCard.SuspendLayout();
            panelStepVerify.SuspendLayout();
            roundedPanelEmail.SuspendLayout();
            roundedPanelUsername.SuspendLayout();
            panelStepNewPassword.SuspendLayout();
            roundedPanelConfirmPassword.SuspendLayout();
            roundedPanelNewPassword.SuspendLayout();
            SuspendLayout();
            //
            // buttonGoBack
            //
            buttonGoBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonGoBack.BackColor = Color.White;
            buttonGoBack.BorderColor = Color.FromArgb(214, 160, 178);
            buttonGoBack.CornerRadius = 10;
            buttonGoBack.Cursor = Cursors.Hand;
            buttonGoBack.FlatStyle = FlatStyle.Flat;
            buttonGoBack.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBack.ForeColor = Color.FromArgb(139, 30, 63);
            buttonGoBack.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonGoBack.IconText = "";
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
            roundedPanelRequirementsCard.Controls.Add(panelStepRequirements);
            roundedPanelRequirementsCard.Controls.Add(panelStepInfo);
            roundedPanelRequirementsCard.Controls.Add(labelRequirementsTitle);
            roundedPanelRequirementsCard.Controls.Add(roundedPanelShield);
            roundedPanelRequirementsCard.CornerRadius = 14;
            roundedPanelRequirementsCard.Location = new Point(560, 95);
            roundedPanelRequirementsCard.Name = "roundedPanelRequirementsCard";
            roundedPanelRequirementsCard.Size = new Size(340, 500);
            roundedPanelRequirementsCard.TabIndex = 3;
            //
            // panelStepRequirements
            //
            panelStepRequirements.BackColor = Color.White;
            panelStepRequirements.Controls.Add(labelReminderText);
            panelStepRequirements.Controls.Add(labelReminderTitle);
            panelStepRequirements.Controls.Add(panelRequirementsLine);
            panelStepRequirements.Controls.Add(labelRequirementSpecial);
            panelStepRequirements.Controls.Add(labelRequirementNumber);
            panelStepRequirements.Controls.Add(labelRequirementLowercase);
            panelStepRequirements.Controls.Add(labelRequirementUppercase);
            panelStepRequirements.Controls.Add(labelRequirementLength);
            panelStepRequirements.Controls.Add(labelRequirementsSubtitle);
            panelStepRequirements.Location = new Point(0, 170);
            panelStepRequirements.Name = "panelStepRequirements";
            panelStepRequirements.Size = new Size(340, 320);
            panelStepRequirements.TabIndex = 3;
            panelStepRequirements.Visible = false;
            //
            // labelRequirementsSubtitle
            //
            labelRequirementsSubtitle.AutoSize = true;
            labelRequirementsSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelRequirementsSubtitle.ForeColor = Color.FromArgb(100, 80, 88);
            labelRequirementsSubtitle.Location = new Point(24, 2);
            labelRequirementsSubtitle.Name = "labelRequirementsSubtitle";
            labelRequirementsSubtitle.TabIndex = 0;
            labelRequirementsSubtitle.Text = "Your new password must contain:";
            //
            // labelRequirementLength
            //
            labelRequirementLength.AutoSize = true;
            labelRequirementLength.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelRequirementLength.ForeColor = Color.FromArgb(70, 55, 62);
            labelRequirementLength.Location = new Point(24, 35);
            labelRequirementLength.Name = "labelRequirementLength";
            labelRequirementLength.TabIndex = 1;
            //
            // labelRequirementUppercase
            //
            labelRequirementUppercase.AutoSize = true;
            labelRequirementUppercase.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelRequirementUppercase.ForeColor = Color.FromArgb(70, 55, 62);
            labelRequirementUppercase.Location = new Point(24, 70);
            labelRequirementUppercase.Name = "labelRequirementUppercase";
            labelRequirementUppercase.TabIndex = 2;
            //
            // labelRequirementLowercase
            //
            labelRequirementLowercase.AutoSize = true;
            labelRequirementLowercase.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelRequirementLowercase.ForeColor = Color.FromArgb(70, 55, 62);
            labelRequirementLowercase.Location = new Point(24, 105);
            labelRequirementLowercase.Name = "labelRequirementLowercase";
            labelRequirementLowercase.TabIndex = 3;
            //
            // labelRequirementNumber
            //
            labelRequirementNumber.AutoSize = true;
            labelRequirementNumber.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelRequirementNumber.ForeColor = Color.FromArgb(70, 55, 62);
            labelRequirementNumber.Location = new Point(24, 140);
            labelRequirementNumber.Name = "labelRequirementNumber";
            labelRequirementNumber.TabIndex = 4;
            //
            // labelRequirementSpecial
            //
            labelRequirementSpecial.AutoSize = true;
            labelRequirementSpecial.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelRequirementSpecial.ForeColor = Color.FromArgb(70, 55, 62);
            labelRequirementSpecial.Location = new Point(24, 175);
            labelRequirementSpecial.Name = "labelRequirementSpecial";
            labelRequirementSpecial.TabIndex = 5;
            //
            // panelRequirementsLine
            //
            panelRequirementsLine.BackColor = Color.FromArgb(240, 225, 230);
            panelRequirementsLine.Location = new Point(24, 220);
            panelRequirementsLine.Name = "panelRequirementsLine";
            panelRequirementsLine.Size = new Size(292, 1);
            panelRequirementsLine.TabIndex = 6;
            //
            // labelReminderTitle
            //
            labelReminderTitle.AutoSize = true;
            labelReminderTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelReminderTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelReminderTitle.Location = new Point(24, 234);
            labelReminderTitle.Name = "labelReminderTitle";
            labelReminderTitle.TabIndex = 7;
            labelReminderTitle.Text = "Security reminder";
            //
            // labelReminderText
            //
            labelReminderText.Font = new Font("Segoe UI", 8.4F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelReminderText.ForeColor = Color.FromArgb(100, 80, 88);
            labelReminderText.Location = new Point(24, 260);
            labelReminderText.Name = "labelReminderText";
            labelReminderText.Size = new Size(292, 48);
            labelReminderText.TabIndex = 8;
            labelReminderText.Text = "Choose a strong and unique password that you do not use for other accounts.";
            //
            // panelStepInfo
            //
            panelStepInfo.BackColor = Color.White;
            panelStepInfo.Controls.Add(labelInfoText);
            panelStepInfo.Controls.Add(labelInfoTitle);
            panelStepInfo.Controls.Add(panelInfoLine);
            panelStepInfo.Controls.Add(labelInfoStep3);
            panelStepInfo.Controls.Add(labelInfoStep2);
            panelStepInfo.Controls.Add(labelInfoStep1);
            panelStepInfo.Controls.Add(labelInfoSubtitle);
            panelStepInfo.Location = new Point(0, 170);
            panelStepInfo.Name = "panelStepInfo";
            panelStepInfo.Size = new Size(340, 320);
            panelStepInfo.TabIndex = 2;
            //
            // labelInfoSubtitle
            //
            labelInfoSubtitle.AutoSize = true;
            labelInfoSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelInfoSubtitle.ForeColor = Color.FromArgb(100, 80, 88);
            labelInfoSubtitle.Location = new Point(24, 2);
            labelInfoSubtitle.Name = "labelInfoSubtitle";
            labelInfoSubtitle.TabIndex = 0;
            labelInfoSubtitle.Text = "To reset your password:";
            //
            // labelInfoStep1
            //
            labelInfoStep1.AutoSize = true;
            labelInfoStep1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelInfoStep1.ForeColor = Color.FromArgb(70, 55, 62);
            labelInfoStep1.Location = new Point(24, 35);
            labelInfoStep1.Name = "labelInfoStep1";
            labelInfoStep1.TabIndex = 1;
            labelInfoStep1.Text = "1.   Enter your username";
            //
            // labelInfoStep2
            //
            labelInfoStep2.AutoSize = true;
            labelInfoStep2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelInfoStep2.ForeColor = Color.FromArgb(70, 55, 62);
            labelInfoStep2.Location = new Point(24, 70);
            labelInfoStep2.Name = "labelInfoStep2";
            labelInfoStep2.TabIndex = 2;
            labelInfoStep2.Text = "2.   Enter your registered email";
            //
            // labelInfoStep3
            //
            labelInfoStep3.AutoSize = true;
            labelInfoStep3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelInfoStep3.ForeColor = Color.FromArgb(70, 55, 62);
            labelInfoStep3.Location = new Point(24, 105);
            labelInfoStep3.Name = "labelInfoStep3";
            labelInfoStep3.TabIndex = 3;
            labelInfoStep3.Text = "3.   Choose a new password";
            //
            // panelInfoLine
            //
            panelInfoLine.BackColor = Color.FromArgb(240, 225, 230);
            panelInfoLine.Location = new Point(24, 220);
            panelInfoLine.Name = "panelInfoLine";
            panelInfoLine.Size = new Size(292, 1);
            panelInfoLine.TabIndex = 4;
            //
            // labelInfoTitle
            //
            labelInfoTitle.AutoSize = true;
            labelInfoTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelInfoTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelInfoTitle.Location = new Point(24, 234);
            labelInfoTitle.Name = "labelInfoTitle";
            labelInfoTitle.TabIndex = 5;
            labelInfoTitle.Text = "Why we ask";
            //
            // labelInfoText
            //
            labelInfoText.Font = new Font("Segoe UI", 8.4F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelInfoText.ForeColor = Color.FromArgb(100, 80, 88);
            labelInfoText.Location = new Point(24, 260);
            labelInfoText.Name = "labelInfoText";
            labelInfoText.Size = new Size(292, 48);
            labelInfoText.TabIndex = 6;
            labelInfoText.Text = "Your username and email together prove the account is yours.";
            //
            // labelRequirementsTitle
            //
            labelRequirementsTitle.Font = new Font("Segoe UI", 13.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelRequirementsTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelRequirementsTitle.Location = new Point(0, 128);
            labelRequirementsTitle.Name = "labelRequirementsTitle";
            labelRequirementsTitle.Size = new Size(340, 34);
            labelRequirementsTitle.TabIndex = 1;
            labelRequirementsTitle.Text = "How it works";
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
            roundedPanelFormCard.Controls.Add(panelStepVerify);
            roundedPanelFormCard.Controls.Add(panelStepNewPassword);
            roundedPanelFormCard.Controls.Add(panelCardLine);
            roundedPanelFormCard.Controls.Add(labelCardTitle);
            roundedPanelFormCard.CornerRadius = 14;
            roundedPanelFormCard.Location = new Point(0, 95);
            roundedPanelFormCard.Name = "roundedPanelFormCard";
            roundedPanelFormCard.Size = new Size(540, 500);
            roundedPanelFormCard.TabIndex = 2;
            //
            // panelStepVerify
            //
            panelStepVerify.BackColor = Color.White;
            panelStepVerify.Controls.Add(buttonContinue);
            panelStepVerify.Controls.Add(labelVerifyError);
            panelStepVerify.Controls.Add(labelVerifyHint);
            panelStepVerify.Controls.Add(roundedPanelEmail);
            panelStepVerify.Controls.Add(labelEmail);
            panelStepVerify.Controls.Add(roundedPanelUsername);
            panelStepVerify.Controls.Add(labelUsername);
            panelStepVerify.Location = new Point(0, 70);
            panelStepVerify.Name = "panelStepVerify";
            panelStepVerify.Size = new Size(540, 420);
            panelStepVerify.TabIndex = 0;
            //
            // labelUsername
            //
            labelUsername.AutoSize = true;
            labelUsername.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelUsername.ForeColor = Color.FromArgb(90, 60, 72);
            labelUsername.Location = new Point(24, 12);
            labelUsername.Name = "labelUsername";
            labelUsername.TabIndex = 10;
            labelUsername.Text = "Username";
            //
            // roundedPanelUsername
            //
            roundedPanelUsername.BackColor = Color.White;
            roundedPanelUsername.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelUsername.Controls.Add(textBoxUsername);
            roundedPanelUsername.Controls.Add(labelUserIcon);
            roundedPanelUsername.CornerRadius = 10;
            roundedPanelUsername.Cursor = Cursors.IBeam;
            roundedPanelUsername.Location = new Point(26, 42);
            roundedPanelUsername.Name = "roundedPanelUsername";
            roundedPanelUsername.Size = new Size(488, 50);
            roundedPanelUsername.TabIndex = 0;
            roundedPanelUsername.Click += FieldBox_Click;
            //
            // labelUserIcon
            //
            labelUserIcon.BackColor = Color.White;
            labelUserIcon.Font = new Font("Segoe MDL2 Assets", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelUserIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelUserIcon.Location = new Point(12, 12);
            labelUserIcon.Name = "labelUserIcon";
            labelUserIcon.Size = new Size(26, 26);
            labelUserIcon.TabIndex = 1;
            labelUserIcon.Text = "";
            labelUserIcon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // textBoxUsername
            //
            textBoxUsername.BackColor = Color.White;
            textBoxUsername.BorderStyle = BorderStyle.None;
            textBoxUsername.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxUsername.Location = new Point(50, 13);
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.PlaceholderText = "Enter your username";
            textBoxUsername.Size = new Size(420, 24);
            textBoxUsername.TabIndex = 0;
            //
            // labelEmail
            //
            labelEmail.AutoSize = true;
            labelEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelEmail.ForeColor = Color.FromArgb(90, 60, 72);
            labelEmail.Location = new Point(24, 112);
            labelEmail.Name = "labelEmail";
            labelEmail.TabIndex = 11;
            labelEmail.Text = "Email";
            //
            // roundedPanelEmail
            //
            roundedPanelEmail.BackColor = Color.White;
            roundedPanelEmail.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelEmail.Controls.Add(textBoxEmail);
            roundedPanelEmail.Controls.Add(labelEmailIcon);
            roundedPanelEmail.CornerRadius = 10;
            roundedPanelEmail.Cursor = Cursors.IBeam;
            roundedPanelEmail.Location = new Point(26, 142);
            roundedPanelEmail.Name = "roundedPanelEmail";
            roundedPanelEmail.Size = new Size(488, 50);
            roundedPanelEmail.TabIndex = 1;
            roundedPanelEmail.Click += FieldBox_Click;
            //
            // labelEmailIcon
            //
            labelEmailIcon.BackColor = Color.White;
            labelEmailIcon.Font = new Font("Segoe MDL2 Assets", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelEmailIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelEmailIcon.Location = new Point(12, 12);
            labelEmailIcon.Name = "labelEmailIcon";
            labelEmailIcon.Size = new Size(26, 26);
            labelEmailIcon.TabIndex = 1;
            labelEmailIcon.Text = "";
            labelEmailIcon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // textBoxEmail
            //
            textBoxEmail.BackColor = Color.White;
            textBoxEmail.BorderStyle = BorderStyle.None;
            textBoxEmail.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxEmail.Location = new Point(50, 13);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.PlaceholderText = "name@example.com";
            textBoxEmail.Size = new Size(420, 24);
            textBoxEmail.TabIndex = 0;
            //
            // labelVerifyHint
            //
            labelVerifyHint.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelVerifyHint.ForeColor = Color.FromArgb(100, 80, 88);
            labelVerifyHint.Location = new Point(24, 204);
            labelVerifyHint.Name = "labelVerifyHint";
            labelVerifyHint.Size = new Size(490, 40);
            labelVerifyHint.TabIndex = 12;
            labelVerifyHint.Text = "Use the same email you typed when you created your account.";
            //
            // labelVerifyError
            //
            labelVerifyError.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelVerifyError.ForeColor = Color.FromArgb(200, 30, 30);
            labelVerifyError.Location = new Point(24, 302);
            labelVerifyError.Name = "labelVerifyError";
            labelVerifyError.Size = new Size(490, 40);
            labelVerifyError.TabIndex = 13;
            //
            // buttonContinue
            //
            buttonContinue.BackColor = Color.FromArgb(139, 30, 63);
            buttonContinue.CornerRadius = 10;
            buttonContinue.Cursor = Cursors.Hand;
            buttonContinue.FlatStyle = FlatStyle.Flat;
            buttonContinue.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonContinue.ForeColor = Color.White;
            buttonContinue.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonContinue.IconText = "";
            buttonContinue.Location = new Point(26, 344);
            buttonContinue.Name = "buttonContinue";
            buttonContinue.Size = new Size(488, 50);
            buttonContinue.TabIndex = 2;
            buttonContinue.Text = "Continue";
            buttonContinue.UseVisualStyleBackColor = false;
            buttonContinue.Click += ButtonContinue_Click;
            //
            // panelStepNewPassword
            //
            panelStepNewPassword.BackColor = Color.White;
            panelStepNewPassword.Controls.Add(buttonSaveNewPassword);
            panelStepNewPassword.Controls.Add(labelNewPasswordError);
            panelStepNewPassword.Controls.Add(labelNewPasswordHint);
            panelStepNewPassword.Controls.Add(roundedPanelConfirmPassword);
            panelStepNewPassword.Controls.Add(labelConfirmPassword);
            panelStepNewPassword.Controls.Add(roundedPanelNewPassword);
            panelStepNewPassword.Controls.Add(labelNewPassword);
            panelStepNewPassword.Location = new Point(0, 70);
            panelStepNewPassword.Name = "panelStepNewPassword";
            panelStepNewPassword.Size = new Size(540, 420);
            panelStepNewPassword.TabIndex = 1;
            panelStepNewPassword.Visible = false;
            //
            // labelNewPassword
            //
            labelNewPassword.AutoSize = true;
            labelNewPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelNewPassword.ForeColor = Color.FromArgb(90, 60, 72);
            labelNewPassword.Location = new Point(24, 12);
            labelNewPassword.Name = "labelNewPassword";
            labelNewPassword.TabIndex = 10;
            labelNewPassword.Text = "New password";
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
            roundedPanelNewPassword.Location = new Point(26, 42);
            roundedPanelNewPassword.Name = "roundedPanelNewPassword";
            roundedPanelNewPassword.Size = new Size(488, 50);
            roundedPanelNewPassword.TabIndex = 0;
            roundedPanelNewPassword.Click += FieldBox_Click;
            //
            // labelNewLockIcon
            //
            labelNewLockIcon.BackColor = Color.White;
            labelNewLockIcon.Font = new Font("Segoe MDL2 Assets", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelNewLockIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelNewLockIcon.Location = new Point(12, 12);
            labelNewLockIcon.Name = "labelNewLockIcon";
            labelNewLockIcon.Size = new Size(26, 26);
            labelNewLockIcon.TabIndex = 1;
            labelNewLockIcon.Text = "";
            labelNewLockIcon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // textNewPassword
            //
            textNewPassword.BackColor = Color.White;
            textNewPassword.BorderStyle = BorderStyle.None;
            textNewPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textNewPassword.Location = new Point(50, 13);
            textNewPassword.Name = "textNewPassword";
            textNewPassword.PlaceholderText = "Enter new password";
            textNewPassword.Size = new Size(380, 24);
            textNewPassword.TabIndex = 0;
            textNewPassword.UseSystemPasswordChar = true;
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
            // labelConfirmPassword
            //
            labelConfirmPassword.AutoSize = true;
            labelConfirmPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelConfirmPassword.ForeColor = Color.FromArgb(90, 60, 72);
            labelConfirmPassword.Location = new Point(24, 112);
            labelConfirmPassword.Name = "labelConfirmPassword";
            labelConfirmPassword.TabIndex = 11;
            labelConfirmPassword.Text = "Confirm new password";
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
            roundedPanelConfirmPassword.Location = new Point(26, 142);
            roundedPanelConfirmPassword.Name = "roundedPanelConfirmPassword";
            roundedPanelConfirmPassword.Size = new Size(488, 50);
            roundedPanelConfirmPassword.TabIndex = 1;
            roundedPanelConfirmPassword.Click += FieldBox_Click;
            //
            // labelConfirmLockIcon
            //
            labelConfirmLockIcon.BackColor = Color.White;
            labelConfirmLockIcon.Font = new Font("Segoe MDL2 Assets", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelConfirmLockIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelConfirmLockIcon.Location = new Point(12, 12);
            labelConfirmLockIcon.Name = "labelConfirmLockIcon";
            labelConfirmLockIcon.Size = new Size(26, 26);
            labelConfirmLockIcon.TabIndex = 1;
            labelConfirmLockIcon.Text = "";
            labelConfirmLockIcon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // textConfirmNewPassword
            //
            textConfirmNewPassword.BackColor = Color.White;
            textConfirmNewPassword.BorderStyle = BorderStyle.None;
            textConfirmNewPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textConfirmNewPassword.Location = new Point(50, 13);
            textConfirmNewPassword.Name = "textConfirmNewPassword";
            textConfirmNewPassword.PlaceholderText = "Confirm new password";
            textConfirmNewPassword.Size = new Size(380, 24);
            textConfirmNewPassword.TabIndex = 0;
            textConfirmNewPassword.UseSystemPasswordChar = true;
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
            // labelNewPasswordHint
            //
            labelNewPasswordHint.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelNewPasswordHint.ForeColor = Color.FromArgb(100, 80, 88);
            labelNewPasswordHint.Location = new Point(24, 204);
            labelNewPasswordHint.Name = "labelNewPasswordHint";
            labelNewPasswordHint.Size = new Size(490, 40);
            labelNewPasswordHint.TabIndex = 12;
            labelNewPasswordHint.Text = "You'll use this new password the next time you log in.";
            //
            // labelNewPasswordError
            //
            labelNewPasswordError.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelNewPasswordError.ForeColor = Color.FromArgb(200, 30, 30);
            labelNewPasswordError.Location = new Point(24, 302);
            labelNewPasswordError.Name = "labelNewPasswordError";
            labelNewPasswordError.Size = new Size(490, 40);
            labelNewPasswordError.TabIndex = 13;
            //
            // buttonSaveNewPassword
            //
            buttonSaveNewPassword.BackColor = Color.FromArgb(139, 30, 63);
            buttonSaveNewPassword.CornerRadius = 10;
            buttonSaveNewPassword.Cursor = Cursors.Hand;
            buttonSaveNewPassword.FlatStyle = FlatStyle.Flat;
            buttonSaveNewPassword.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSaveNewPassword.ForeColor = Color.White;
            buttonSaveNewPassword.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonSaveNewPassword.IconText = "";
            buttonSaveNewPassword.Location = new Point(26, 344);
            buttonSaveNewPassword.Name = "buttonSaveNewPassword";
            buttonSaveNewPassword.Size = new Size(488, 50);
            buttonSaveNewPassword.TabIndex = 2;
            buttonSaveNewPassword.Text = "Save New Password";
            buttonSaveNewPassword.UseVisualStyleBackColor = false;
            buttonSaveNewPassword.Click += ButtonSaveNewPassword_Click;
            //
            // panelCardLine
            //
            panelCardLine.BackColor = Color.FromArgb(240, 225, 230);
            panelCardLine.Location = new Point(26, 62);
            panelCardLine.Name = "panelCardLine";
            panelCardLine.Size = new Size(488, 1);
            panelCardLine.TabIndex = 3;
            //
            // labelCardTitle
            //
            labelCardTitle.Font = new Font("Segoe UI", 13.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelCardTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelCardTitle.Location = new Point(24, 20);
            labelCardTitle.Name = "labelCardTitle";
            labelCardTitle.Size = new Size(490, 30);
            labelCardTitle.TabIndex = 2;
            labelCardTitle.Text = "Verify your account";
            //
            // labelSubtitle
            //
            labelSubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSubtitle.ForeColor = Color.FromArgb(100, 80, 88);
            labelSubtitle.Location = new Point(1, 54);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Size = new Size(800, 23);
            labelSubtitle.TabIndex = 1;
            labelSubtitle.Text = "Prove the account is yours to set a new password.";
            //
            // labelTitle
            //
            labelTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelTitle.Location = new Point(-4, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(500, 50);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Reset Password";
            //
            // ForgotPasswordForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1100, 760);
            Controls.Add(buttonGoBack);
            Controls.Add(panelContent);
            Name = "ForgotPasswordForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reset Password - DateConnect";
            panelContent.ResumeLayout(false);
            roundedPanelRequirementsCard.ResumeLayout(false);
            panelStepRequirements.ResumeLayout(false);
            panelStepRequirements.PerformLayout();
            panelStepInfo.ResumeLayout(false);
            panelStepInfo.PerformLayout();
            roundedPanelShield.ResumeLayout(false);
            roundedPanelFormCard.ResumeLayout(false);
            panelStepVerify.ResumeLayout(false);
            panelStepVerify.PerformLayout();
            roundedPanelEmail.ResumeLayout(false);
            roundedPanelEmail.PerformLayout();
            roundedPanelUsername.ResumeLayout(false);
            roundedPanelUsername.PerformLayout();
            panelStepNewPassword.ResumeLayout(false);
            panelStepNewPassword.PerformLayout();
            roundedPanelConfirmPassword.ResumeLayout(false);
            roundedPanelConfirmPassword.PerformLayout();
            roundedPanelNewPassword.ResumeLayout(false);
            roundedPanelNewPassword.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private RoundedButton buttonGoBack;
        private Panel panelContent;
        private Label labelTitle;
        private Label labelSubtitle;
        private Label labelFooter;

        private RoundedPanel roundedPanelFormCard;
        private Label labelCardTitle;
        private Panel panelCardLine;

        private Panel panelStepVerify;
        private Label labelUsername;
        private RoundedPanel roundedPanelUsername;
        private Label labelUserIcon;
        private TextBox textBoxUsername;
        private Label labelEmail;
        private RoundedPanel roundedPanelEmail;
        private Label labelEmailIcon;
        private TextBox textBoxEmail;
        private Label labelVerifyHint;
        private Label labelVerifyError;
        private RoundedButton buttonContinue;

        private Panel panelStepNewPassword;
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
        private Label labelNewPasswordHint;
        private Label labelNewPasswordError;
        private RoundedButton buttonSaveNewPassword;

        private RoundedPanel roundedPanelRequirementsCard;
        private RoundedPanel roundedPanelShield;
        private Label labelShieldIcon;
        private Label labelRequirementsTitle;

        private Panel panelStepInfo;
        private Label labelInfoSubtitle;
        private Label labelInfoStep1;
        private Label labelInfoStep2;
        private Label labelInfoStep3;
        private Panel panelInfoLine;
        private Label labelInfoTitle;
        private Label labelInfoText;

        private Panel panelStepRequirements;
        private Label labelRequirementsSubtitle;
        private Label labelRequirementLength;
        private Label labelRequirementUppercase;
        private Label labelRequirementLowercase;
        private Label labelRequirementNumber;
        private Label labelRequirementSpecial;
        private Panel panelRequirementsLine;
        private Label labelReminderTitle;
        private Label labelReminderText;
    }
}
