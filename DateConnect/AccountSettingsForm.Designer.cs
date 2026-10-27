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
            SuspendLayout();
            // 
            // labelAccountSettings
            // 
            labelAccountSettings.AutoSize = true;
            labelAccountSettings.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAccountSettings.Location = new Point(171, 24);
            labelAccountSettings.Name = "labelAccountSettings";
            labelAccountSettings.Size = new Size(348, 46);
            labelAccountSettings.TabIndex = 0;
            labelAccountSettings.Text = "⚙ Account Settings";
            labelAccountSettings.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonChangePassword
            // 
            buttonChangePassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonChangePassword.Location = new Point(244, 95);
            buttonChangePassword.Name = "buttonChangePassword";
            buttonChangePassword.Size = new Size(219, 51);
            buttonChangePassword.TabIndex = 19;
            buttonChangePassword.Text = "🔒 Change Password";
            buttonChangePassword.UseVisualStyleBackColor = true;
            buttonChangePassword.Click += buttonChangePassword_Click;
            // 
            // buttonDeleteAccount
            // 
            buttonDeleteAccount.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDeleteAccount.Location = new Point(268, 162);
            buttonDeleteAccount.Name = "buttonDeleteAccount";
            buttonDeleteAccount.Size = new Size(177, 51);
            buttonDeleteAccount.TabIndex = 19;
            buttonDeleteAccount.Text = "Delete Account";
            buttonDeleteAccount.UseVisualStyleBackColor = true;
            buttonDeleteAccount.Click += buttonDeleteAccount_Click;
            // 
            // buttonGoBackSettings
            // 
            buttonGoBackSettings.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBackSettings.Location = new Point(27, 12);
            buttonGoBackSettings.Name = "buttonGoBackSettings";
            buttonGoBackSettings.Size = new Size(100, 34);
            buttonGoBackSettings.TabIndex = 19;
            buttonGoBackSettings.Text = "Go Back";
            buttonGoBackSettings.UseVisualStyleBackColor = true;
            buttonGoBackSettings.Click += buttonGoBackSettings_Click;
            // 
            // AccountSettingsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(763, 450);
            Controls.Add(buttonGoBackSettings);
            Controls.Add(buttonDeleteAccount);
            Controls.Add(buttonChangePassword);
            Controls.Add(labelAccountSettings);
            Name = "AccountSettingsForm";
            Text = "AccountSettingsForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelAccountSettings;
        private Label labelChangePassword;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button buttonChangePassword;
        private Button buttonDeleteAccount;
        private Button buttonGoBackSettings;
        private Label label6;
    }
}