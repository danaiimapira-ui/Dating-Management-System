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
            panelLock.SuspendLayout();
            SuspendLayout();
            // 
            // labelChangePassword
            // 
            labelChangePassword.AutoSize = true;
            labelChangePassword.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelChangePassword.ForeColor = Color.FromArgb(216, 90, 48);
            labelChangePassword.Location = new Point(417, 12);
            labelChangePassword.Name = "labelChangePassword";
            labelChangePassword.Size = new Size(327, 50);
            labelChangePassword.TabIndex = 0;
            labelChangePassword.Text = "Change Password";
            // 
            // labelCurrentPassword
            // 
            labelCurrentPassword.AutoSize = true;
            labelCurrentPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelCurrentPassword.ForeColor = Color.FromArgb(225, 110, 75);
            labelCurrentPassword.Location = new Point(417, 103);
            labelCurrentPassword.Name = "labelCurrentPassword";
            labelCurrentPassword.Size = new Size(166, 25);
            labelCurrentPassword.TabIndex = 17;
            labelCurrentPassword.Text = "Current Password:";
            // 
            // labelNewPassword
            // 
            labelNewPassword.AutoSize = true;
            labelNewPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelNewPassword.ForeColor = Color.FromArgb(225, 110, 75);
            labelNewPassword.Location = new Point(417, 212);
            labelNewPassword.Name = "labelNewPassword";
            labelNewPassword.Size = new Size(140, 25);
            labelNewPassword.TabIndex = 2;
            labelNewPassword.Text = "New Password:";
            // 
            // textCurrentPassword
            // 
            textCurrentPassword.BackColor = Color.White;
            textCurrentPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textCurrentPassword.Location = new Point(417, 150);
            textCurrentPassword.MaxLength = 128;
            textCurrentPassword.Name = "textCurrentPassword";
            textCurrentPassword.Size = new Size(300, 31);
            textCurrentPassword.TabIndex = 17;
            textCurrentPassword.UseSystemPasswordChar = true;
            // 
            // textNewPassword
            // 
            textNewPassword.BackColor = Color.White;
            textNewPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textNewPassword.Location = new Point(417, 262);
            textNewPassword.MaxLength = 128;
            textNewPassword.Name = "textNewPassword";
            textNewPassword.Size = new Size(300, 31);
            textNewPassword.TabIndex = 17;
            textNewPassword.UseSystemPasswordChar = true;
            // 
            // labelConfirmNewPassword
            // 
            labelConfirmNewPassword.AutoSize = true;
            labelConfirmNewPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelConfirmNewPassword.ForeColor = Color.FromArgb(225, 110, 75);
            labelConfirmNewPassword.Location = new Point(417, 323);
            labelConfirmNewPassword.Name = "labelConfirmNewPassword";
            labelConfirmNewPassword.Size = new Size(213, 25);
            labelConfirmNewPassword.TabIndex = 17;
            labelConfirmNewPassword.Text = "Confirm New Password:";
            // 
            // textConfirmNewPassword
            // 
            textConfirmNewPassword.BackColor = Color.White;
            textConfirmNewPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textConfirmNewPassword.Location = new Point(417, 371);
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
            buttonSaveNewPassword.BackColor = Color.SandyBrown;
            buttonSaveNewPassword.FlatStyle = FlatStyle.Flat;
            buttonSaveNewPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSaveNewPassword.ForeColor = Color.White;
            buttonSaveNewPassword.Location = new Point(476, 464);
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
            labelChangePasswordError.Location = new Point(417, 422);
            labelChangePasswordError.Name = "labelChangePasswordError";
            labelChangePasswordError.Size = new Size(0, 23);
            labelChangePasswordError.TabIndex = 21;
            // 
            // checkBoxCurrentPassword
            // 
            checkBoxCurrentPassword.AutoSize = true;
            checkBoxCurrentPassword.ForeColor = Color.Black;
            checkBoxCurrentPassword.Location = new Point(746, 156);
            checkBoxCurrentPassword.Name = "checkBoxCurrentPassword";
            checkBoxCurrentPassword.Size = new Size(132, 24);
            checkBoxCurrentPassword.TabIndex = 22;
            checkBoxCurrentPassword.Text = "Show Password";
            checkBoxCurrentPassword.UseVisualStyleBackColor = true;
            checkBoxCurrentPassword.CheckedChanged += checkBoxCurrentPassword_CheckedChanged;
            // 
            // checkBoxNewPassword
            // 
            checkBoxNewPassword.AutoSize = true;
            checkBoxNewPassword.Location = new Point(746, 268);
            checkBoxNewPassword.Name = "checkBoxNewPassword";
            checkBoxNewPassword.Size = new Size(132, 24);
            checkBoxNewPassword.TabIndex = 23;
            checkBoxNewPassword.Text = "Show Password";
            checkBoxNewPassword.UseVisualStyleBackColor = true;
            checkBoxNewPassword.CheckedChanged += checkBoxNewPassword_CheckedChanged;
            // 
            // checkBoxConfirmPassword
            // 
            checkBoxConfirmPassword.AutoSize = true;
            checkBoxConfirmPassword.Location = new Point(746, 377);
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
            panelLock.Controls.Add(labelLockSubtitle);
            panelLock.Controls.Add(labelLockTitle);
            panelLock.Controls.Add(buttonGoBackChangePassword);
            panelLock.Dock = DockStyle.Left;
            panelLock.Location = new Point(0, 0);
            panelLock.Name = "panelLock";
            panelLock.Size = new Size(355, 649);
            panelLock.TabIndex = 25;
            // 
            // labelLockSubtitle
            // 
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
            // ChangePasswordForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(935, 649);
            Controls.Add(panelLock);
            Controls.Add(checkBoxConfirmPassword);
            Controls.Add(checkBoxNewPassword);
            Controls.Add(checkBoxCurrentPassword);
            Controls.Add(labelChangePasswordError);
            Controls.Add(buttonSaveNewPassword);
            Controls.Add(textConfirmNewPassword);
            Controls.Add(labelConfirmNewPassword);
            Controls.Add(textNewPassword);
            Controls.Add(textCurrentPassword);
            Controls.Add(labelNewPassword);
            Controls.Add(labelCurrentPassword);
            Controls.Add(labelChangePassword);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "ChangePasswordForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Change Password - DateConnect";
            Load += ChangePasswordForm_Load;
            panelLock.ResumeLayout(false);
            panelLock.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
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
    }
}