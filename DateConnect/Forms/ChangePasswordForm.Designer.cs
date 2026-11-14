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
            labelChangePassword = new Label();
            labelCurrentPassword = new Label();
            labelNewPassword = new Label();
            textCurrentPassword = new TextBox();
            textNewPassword = new TextBox();
            labelConfirmNewPassword = new Label();
            textConfirmNewPassword = new TextBox();
            buttonGoBackChangePassword = new Button();
            buttonSaveNewPassword = new Button();
            labelChangePasswordError = new Label();
            checkBoxCurrentPassword = new CheckBox();
            checkBoxNewPassword = new CheckBox();
            checkBoxConfirmPassword = new CheckBox();
            panelLock = new Panel();
            labelLockSubtitle = new Label();
            labelLockTitle = new Label();
            pictureHeartDivider = new PictureBox();
            labelErrorMessage = new Label();
            panelOrangeCard = new Panel();
            panelLock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureHeartDivider).BeginInit();
            panelOrangeCard.SuspendLayout();
            SuspendLayout();
            // 
            // labelChangePassword
            // 
            labelChangePassword.Anchor = AnchorStyles.None;
            labelChangePassword.AutoSize = true;
            labelChangePassword.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelChangePassword.ForeColor = Color.FromArgb(216, 90, 48);
            labelChangePassword.Location = new Point(453, 12);
            labelChangePassword.Name = "labelChangePassword";
            labelChangePassword.Size = new Size(327, 50);
            labelChangePassword.TabIndex = 0;
            labelChangePassword.Text = "Change Password";
            // 
            // labelCurrentPassword
            // 
            labelCurrentPassword.Anchor = AnchorStyles.None;
            labelCurrentPassword.AutoSize = true;
            labelCurrentPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelCurrentPassword.ForeColor = Color.FromArgb(225, 110, 75);
            labelCurrentPassword.Location = new Point(453, 97);
            labelCurrentPassword.Name = "labelCurrentPassword";
            labelCurrentPassword.Size = new Size(166, 25);
            labelCurrentPassword.TabIndex = 17;
            labelCurrentPassword.Text = "Current Password:";
            // 
            // labelNewPassword
            // 
            labelNewPassword.Anchor = AnchorStyles.None;
            labelNewPassword.AutoSize = true;
            labelNewPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelNewPassword.ForeColor = Color.FromArgb(225, 110, 75);
            labelNewPassword.Location = new Point(453, 303);
            labelNewPassword.Name = "labelNewPassword";
            labelNewPassword.Size = new Size(140, 25);
            labelNewPassword.TabIndex = 2;
            labelNewPassword.Text = "New Password:";
            // 
            // textCurrentPassword
            // 
            textCurrentPassword.Anchor = AnchorStyles.None;
            textCurrentPassword.BackColor = Color.White;
            textCurrentPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textCurrentPassword.Location = new Point(453, 145);
            textCurrentPassword.MaxLength = 128;
            textCurrentPassword.Name = "textCurrentPassword";
            textCurrentPassword.Size = new Size(300, 31);
            textCurrentPassword.TabIndex = 17;
            textCurrentPassword.UseSystemPasswordChar = true;
            // 
            // textNewPassword
            // 
            textNewPassword.Anchor = AnchorStyles.None;
            textNewPassword.BackColor = Color.White;
            textNewPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textNewPassword.Location = new Point(453, 352);
            textNewPassword.MaxLength = 128;
            textNewPassword.Name = "textNewPassword";
            textNewPassword.Size = new Size(300, 31);
            textNewPassword.TabIndex = 17;
            textNewPassword.UseSystemPasswordChar = true;
            // 
            // labelConfirmNewPassword
            // 
            labelConfirmNewPassword.Anchor = AnchorStyles.None;
            labelConfirmNewPassword.AutoSize = true;
            labelConfirmNewPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelConfirmNewPassword.ForeColor = Color.FromArgb(225, 110, 75);
            labelConfirmNewPassword.Location = new Point(453, 200);
            labelConfirmNewPassword.Name = "labelConfirmNewPassword";
            labelConfirmNewPassword.Size = new Size(213, 25);
            labelConfirmNewPassword.TabIndex = 17;
            labelConfirmNewPassword.Text = "Confirm New Password:";
            labelConfirmNewPassword.Click += labelConfirmNewPassword_Click;
            // 
            // textConfirmNewPassword
            // 
            textConfirmNewPassword.Anchor = AnchorStyles.None;
            textConfirmNewPassword.BackColor = Color.White;
            textConfirmNewPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textConfirmNewPassword.Location = new Point(453, 248);
            textConfirmNewPassword.MaxLength = 128;
            textConfirmNewPassword.Name = "textConfirmNewPassword";
            textConfirmNewPassword.Size = new Size(300, 31);
            textConfirmNewPassword.TabIndex = 19;
            textConfirmNewPassword.UseSystemPasswordChar = true;
            // 
            // buttonGoBackChangePassword
            // 
            buttonGoBackChangePassword.BackColor = Color.Wheat;
            buttonGoBackChangePassword.FlatStyle = FlatStyle.Flat;
            buttonGoBackChangePassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBackChangePassword.ForeColor = Color.Black;
            buttonGoBackChangePassword.Location = new Point(12, 12);
            buttonGoBackChangePassword.Name = "buttonGoBackChangePassword";
            buttonGoBackChangePassword.Size = new Size(120, 34);
            buttonGoBackChangePassword.TabIndex = 17;
            buttonGoBackChangePassword.Text = "← Go Back";
            buttonGoBackChangePassword.UseVisualStyleBackColor = false;
            buttonGoBackChangePassword.Click += buttonGoBackChangePassword_Click;
            // 
            // buttonSaveNewPassword
            // 
            buttonSaveNewPassword.Anchor = AnchorStyles.None;
            buttonSaveNewPassword.BackColor = Color.SandyBrown;
            buttonSaveNewPassword.FlatStyle = FlatStyle.Flat;
            buttonSaveNewPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSaveNewPassword.ForeColor = Color.White;
            buttonSaveNewPassword.Location = new Point(488, 454);
            buttonSaveNewPassword.Name = "buttonSaveNewPassword";
            buttonSaveNewPassword.Size = new Size(320, 45);
            buttonSaveNewPassword.TabIndex = 20;
            buttonSaveNewPassword.Text = "Save New Password";
            buttonSaveNewPassword.UseVisualStyleBackColor = false;
            buttonSaveNewPassword.Click += buttonSaveNewPassword_Click;
            // 
            // labelChangePasswordError
            // 
            labelChangePasswordError.AutoSize = true;
            labelChangePasswordError.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelChangePasswordError.ForeColor = Color.Firebrick;
            labelChangePasswordError.Location = new Point(453, 443);
            labelChangePasswordError.Name = "labelChangePasswordError";
            labelChangePasswordError.Size = new Size(0, 23);
            labelChangePasswordError.TabIndex = 21;
            // 
            // checkBoxCurrentPassword
            // 
            checkBoxCurrentPassword.Anchor = AnchorStyles.None;
            checkBoxCurrentPassword.AutoSize = true;
            checkBoxCurrentPassword.ForeColor = Color.Black;
            checkBoxCurrentPassword.Location = new Point(772, 151);
            checkBoxCurrentPassword.Name = "checkBoxCurrentPassword";
            checkBoxCurrentPassword.Size = new Size(132, 24);
            checkBoxCurrentPassword.TabIndex = 22;
            checkBoxCurrentPassword.Text = "Show Password";
            checkBoxCurrentPassword.UseVisualStyleBackColor = true;
            checkBoxCurrentPassword.CheckedChanged += checkBoxCurrentPassword_CheckedChanged;
            // 
            // checkBoxNewPassword
            // 
            checkBoxNewPassword.Anchor = AnchorStyles.None;
            checkBoxNewPassword.AutoSize = true;
            checkBoxNewPassword.Location = new Point(772, 358);
            checkBoxNewPassword.Name = "checkBoxNewPassword";
            checkBoxNewPassword.Size = new Size(132, 24);
            checkBoxNewPassword.TabIndex = 23;
            checkBoxNewPassword.Text = "Show Password";
            checkBoxNewPassword.UseVisualStyleBackColor = true;
            checkBoxNewPassword.CheckedChanged += checkBoxNewPassword_CheckedChanged;
            // 
            // checkBoxConfirmPassword
            // 
            checkBoxConfirmPassword.Anchor = AnchorStyles.None;
            checkBoxConfirmPassword.AutoSize = true;
            checkBoxConfirmPassword.Location = new Point(772, 254);
            checkBoxConfirmPassword.Name = "checkBoxConfirmPassword";
            checkBoxConfirmPassword.Size = new Size(132, 24);
            checkBoxConfirmPassword.TabIndex = 24;
            checkBoxConfirmPassword.Text = "Show Password";
            checkBoxConfirmPassword.UseVisualStyleBackColor = true;
            checkBoxConfirmPassword.CheckedChanged += checkBoxConfirmPassword_CheckedChanged;
            // 
            // panelLock
            // 
            panelLock.BackColor = Color.Transparent;
            panelLock.BackgroundImage = Properties.Resources.change_password_panel;
            panelLock.BackgroundImageLayout = ImageLayout.Stretch;
            panelLock.Controls.Add(buttonGoBackChangePassword);
            panelLock.Controls.Add(labelLockSubtitle);
            panelLock.Controls.Add(labelLockTitle);
            panelLock.Location = new Point(0, 0);
            panelLock.Name = "panelLock";
            panelLock.Size = new Size(355, 649);
            panelLock.TabIndex = 25;
            // 
            // labelLockSubtitle
            // 
            labelLockSubtitle.Anchor = AnchorStyles.None;
            labelLockSubtitle.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLockSubtitle.ForeColor = Color.White;
            labelLockSubtitle.Location = new Point(33, 454);
            labelLockSubtitle.Name = "labelLockSubtitle";
            labelLockSubtitle.Size = new Size(156, 94);
            labelLockSubtitle.TabIndex = 1;
            labelLockSubtitle.Text = "Your new password is the key to your heart.";
            // 
            // labelLockTitle
            // 
            labelLockTitle.Anchor = AnchorStyles.None;
            labelLockTitle.AutoSize = true;
            labelLockTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLockTitle.ForeColor = Color.White;
            labelLockTitle.Location = new Point(33, 411);
            labelLockTitle.Name = "labelLockTitle";
            labelLockTitle.Size = new Size(205, 31);
            labelLockTitle.TabIndex = 0;
            labelLockTitle.Text = "Lock in your love!";
            labelLockTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureHeartDivider
            // 
            pictureHeartDivider.Anchor = AnchorStyles.None;
            pictureHeartDivider.BackgroundImage = Properties.Resources.heart_divider1;
            pictureHeartDivider.BackgroundImageLayout = ImageLayout.Stretch;
            pictureHeartDivider.Location = new Point(488, 531);
            pictureHeartDivider.Name = "pictureHeartDivider";
            pictureHeartDivider.Size = new Size(318, 70);
            pictureHeartDivider.TabIndex = 26;
            pictureHeartDivider.TabStop = false;
            // 
            // labelErrorMessage
            // 
            labelErrorMessage.Anchor = AnchorStyles.None;
            labelErrorMessage.AutoSize = true;
            labelErrorMessage.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelErrorMessage.ForeColor = Color.Firebrick;
            labelErrorMessage.Location = new Point(453, 411);
            labelErrorMessage.Name = "labelErrorMessage";
            labelErrorMessage.Size = new Size(0, 23);
            labelErrorMessage.TabIndex = 27;
            // 
            // panelOrangeCard
            // 
            panelOrangeCard.Anchor = AnchorStyles.None;
            panelOrangeCard.BackColor = Color.Beige;
            panelOrangeCard.Controls.Add(pictureHeartDivider);
            panelOrangeCard.Controls.Add(checkBoxNewPassword);
            panelOrangeCard.Controls.Add(checkBoxConfirmPassword);
            panelOrangeCard.Controls.Add(panelLock);
            panelOrangeCard.Controls.Add(textConfirmNewPassword);
            panelOrangeCard.Controls.Add(checkBoxCurrentPassword);
            panelOrangeCard.Controls.Add(textNewPassword);
            panelOrangeCard.Controls.Add(labelErrorMessage);
            panelOrangeCard.Controls.Add(buttonSaveNewPassword);
            panelOrangeCard.Controls.Add(labelConfirmNewPassword);
            panelOrangeCard.Controls.Add(labelChangePassword);
            panelOrangeCard.Controls.Add(labelNewPassword);
            panelOrangeCard.Controls.Add(labelChangePasswordError);
            panelOrangeCard.Controls.Add(textCurrentPassword);
            panelOrangeCard.Controls.Add(labelCurrentPassword);
            panelOrangeCard.Location = new Point(57, 56);
            panelOrangeCard.Name = "panelOrangeCard";
            panelOrangeCard.Size = new Size(991, 649);
            panelOrangeCard.TabIndex = 28;
            panelOrangeCard.Paint += panelOrangeCard_Paint;
            // 
            // ChangePasswordForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.NavajoWhite;
            BackgroundImage = Properties.Resources.ChangePassword_sky_background;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1104, 757);
            Controls.Add(panelOrangeCard);
            DoubleBuffered = true;
            MinimumSize = new Size(1000, 700);
            Name = "ChangePasswordForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Change Password - DateConnect";
            Load += ChangePasswordForm_Load;
            panelLock.ResumeLayout(false);
            panelLock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureHeartDivider).EndInit();
            panelOrangeCard.ResumeLayout(false);
            panelOrangeCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label labelChangePassword;
        private Label labelCurrentPassword;
        private Label labelNewPassword;
        private TextBox textCurrentPassword;
        private TextBox textNewPassword;
        private Label labelConfirmNewPassword;
        private TextBox textConfirmNewPassword;
        private Button buttonGoBackChangePassword;
        private Button buttonSaveNewPassword;
        private Label labelChangePasswordError;
        private CheckBox checkBoxCurrentPassword;
        private CheckBox checkBoxNewPassword;
        private CheckBox checkBoxConfirmPassword;
        private Panel panelLock;
        private Label labelLockSubtitle;
        private Label labelLockTitle;
        private PictureBox pictureHeartDivider;
        private Label labelErrorMessage;
        private Panel panelOrangeCard;
    }
}