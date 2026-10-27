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
            SuspendLayout();
            // 
            // labelChangePassword
            // 
            labelChangePassword.AutoSize = true;
            labelChangePassword.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelChangePassword.Location = new Point(203, 28);
            labelChangePassword.Name = "labelChangePassword";
            labelChangePassword.Size = new Size(347, 46);
            labelChangePassword.TabIndex = 0;
            labelChangePassword.Text = "🔒Change Password";
            // 
            // labelCurrentPassword
            // 
            labelCurrentPassword.AutoSize = true;
            labelCurrentPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelCurrentPassword.Location = new Point(278, 89);
            labelCurrentPassword.Name = "labelCurrentPassword";
            labelCurrentPassword.Size = new Size(166, 25);
            labelCurrentPassword.TabIndex = 17;
            labelCurrentPassword.Text = "Current Password:";
            // 
            // labelNewPassword
            // 
            labelNewPassword.AutoSize = true;
            labelNewPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelNewPassword.Location = new Point(290, 176);
            labelNewPassword.Name = "labelNewPassword";
            labelNewPassword.Size = new Size(140, 25);
            labelNewPassword.TabIndex = 2;
            labelNewPassword.Text = "New Password:";
            // 
            // textCurrentPassword
            // 
            textCurrentPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textCurrentPassword.Location = new Point(223, 128);
            textCurrentPassword.MaxLength = 128;
            textCurrentPassword.Name = "textCurrentPassword";
            textCurrentPassword.Size = new Size(300, 31);
            textCurrentPassword.TabIndex = 17;
            textCurrentPassword.UseSystemPasswordChar = true;
            // 
            // textNewPassword
            // 
            textNewPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textNewPassword.Location = new Point(223, 214);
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
            labelConfirmNewPassword.Location = new Point(264, 261);
            labelConfirmNewPassword.Name = "labelConfirmNewPassword";
            labelConfirmNewPassword.Size = new Size(213, 25);
            labelConfirmNewPassword.TabIndex = 17;
            labelConfirmNewPassword.Text = "Confirm New Password:";
            // 
            // textConfirmNewPassword
            // 
            textConfirmNewPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textConfirmNewPassword.Location = new Point(223, 304);
            textConfirmNewPassword.MaxLength = 128;
            textConfirmNewPassword.Name = "textConfirmNewPassword";
            textConfirmNewPassword.Size = new Size(300, 31);
            textConfirmNewPassword.TabIndex = 19;
            textConfirmNewPassword.UseSystemPasswordChar = true;
            // 
            // buttonGoBackChangePassword
            // 
            buttonGoBackChangePassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBackChangePassword.Location = new Point(13, 14);
            buttonGoBackChangePassword.Name = "buttonGoBackChangePassword";
            buttonGoBackChangePassword.Size = new Size(94, 34);
            buttonGoBackChangePassword.TabIndex = 17;
            buttonGoBackChangePassword.Text = "Go Back";
            buttonGoBackChangePassword.UseVisualStyleBackColor = true;
            buttonGoBackChangePassword.Click += buttonGoBackChangePassword_Click;
            // 
            // buttonSaveNewPassword
            // 
            buttonSaveNewPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSaveNewPassword.Location = new Point(257, 393);
            buttonSaveNewPassword.Name = "buttonSaveNewPassword";
            buttonSaveNewPassword.Size = new Size(220, 45);
            buttonSaveNewPassword.TabIndex = 20;
            buttonSaveNewPassword.Text = "Save New Password";
            buttonSaveNewPassword.UseVisualStyleBackColor = true;
            buttonSaveNewPassword.Click += buttonSaveNewPassword_Click;
            // 
            // labelChangePasswordError
            // 
            labelChangePasswordError.AutoSize = true;
            labelChangePasswordError.Location = new Point(223, 351);
            labelChangePasswordError.Name = "labelChangePasswordError";
            labelChangePasswordError.Size = new Size(0, 20);
            labelChangePasswordError.TabIndex = 21;
            // 
            // checkBoxCurrentPassword
            // 
            checkBoxCurrentPassword.AutoSize = true;
            checkBoxCurrentPassword.Location = new Point(542, 134);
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
            checkBoxNewPassword.Location = new Point(542, 214);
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
            checkBoxConfirmPassword.Location = new Point(542, 310);
            checkBoxConfirmPassword.Name = "checkBoxConfirmPassword";
            checkBoxConfirmPassword.Size = new Size(132, 24);
            checkBoxConfirmPassword.TabIndex = 24;
            checkBoxConfirmPassword.Text = "Show Password";
            checkBoxConfirmPassword.UseVisualStyleBackColor = true;
            checkBoxConfirmPassword.CheckedChanged += checkBoxConfirmPassword_CheckedChanged;
            // 
            // ChangePasswordForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(checkBoxConfirmPassword);
            Controls.Add(checkBoxNewPassword);
            Controls.Add(checkBoxCurrentPassword);
            Controls.Add(labelChangePasswordError);
            Controls.Add(buttonSaveNewPassword);
            Controls.Add(buttonGoBackChangePassword);
            Controls.Add(textConfirmNewPassword);
            Controls.Add(labelConfirmNewPassword);
            Controls.Add(textNewPassword);
            Controls.Add(textCurrentPassword);
            Controls.Add(labelNewPassword);
            Controls.Add(labelCurrentPassword);
            Controls.Add(labelChangePassword);
            Name = "ChangePasswordForm";
            Text = "ChangePasswordForm";
            Load += ChangePasswordForm_Load;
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
    }
}