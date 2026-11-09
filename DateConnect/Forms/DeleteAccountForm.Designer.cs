namespace DateConnect
{
    partial class DeleteAccountForm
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
            buttonAccountDelete = new Button();
            buttonCancelDelete = new Button();
            labelDeleteAccount = new Label();
            labelDeleteWarning = new Label();
            textDeletePassword = new TextBox();
            buttonGoBackDelete = new Button();
            labelDeleteError = new Label();
            checkBoxDeletePassword = new CheckBox();
            labelEnterPassword = new Label();
            SuspendLayout();
            // 
            // buttonAccountDelete
            // 
            buttonAccountDelete.FlatStyle = FlatStyle.Flat;
            buttonAccountDelete.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAccountDelete.Location = new Point(378, 594);
            buttonAccountDelete.Margin = new Padding(6, 6, 6, 6);
            buttonAccountDelete.Name = "buttonAccountDelete";
            buttonAccountDelete.Size = new Size(340, 72);
            buttonAccountDelete.TabIndex = 17;
            buttonAccountDelete.Text = "Delete Account";
            buttonAccountDelete.UseVisualStyleBackColor = true;
            buttonAccountDelete.Click += buttonConfirmDelete_Click;
            // 
            // buttonCancelDelete
            // 
            buttonCancelDelete.FlatStyle = FlatStyle.Flat;
            buttonCancelDelete.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCancelDelete.Location = new Point(869, 594);
            buttonCancelDelete.Margin = new Padding(6, 6, 6, 6);
            buttonCancelDelete.Name = "buttonCancelDelete";
            buttonCancelDelete.Size = new Size(261, 72);
            buttonCancelDelete.TabIndex = 17;
            buttonCancelDelete.Text = "Cancel";
            buttonCancelDelete.UseVisualStyleBackColor = true;
            buttonCancelDelete.Click += buttonCancelDelete_Click;
            // 
            // labelDeleteAccount
            // 
            labelDeleteAccount.AutoSize = true;
            labelDeleteAccount.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDeleteAccount.Location = new Point(427, 70);
            labelDeleteAccount.Margin = new Padding(6, 0, 6, 0);
            labelDeleteAccount.Name = "labelDeleteAccount";
            labelDeleteAccount.Size = new Size(628, 89);
            labelDeleteAccount.TabIndex = 2;
            labelDeleteAccount.Text = "🗑️ Delete Account";
            labelDeleteAccount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelDeleteWarning
            // 
            labelDeleteWarning.AutoSize = true;
            labelDeleteWarning.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDeleteWarning.Location = new Point(378, 199);
            labelDeleteWarning.Margin = new Padding(6, 0, 6, 0);
            labelDeleteWarning.Name = "labelDeleteWarning";
            labelDeleteWarning.Size = new Size(832, 48);
            labelDeleteWarning.TabIndex = 17;
            labelDeleteWarning.Text = "This action is permanent and cannot be undone.";
            labelDeleteWarning.TextAlign = ContentAlignment.MiddleCenter;
            labelDeleteWarning.Click += labelDeleteWarning_Click;
            // 
            // textDeletePassword
            // 
            textDeletePassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textDeletePassword.Location = new Point(427, 435);
            textDeletePassword.Margin = new Padding(6, 6, 6, 6);
            textDeletePassword.Name = "textDeletePassword";
            textDeletePassword.Size = new Size(633, 55);
            textDeletePassword.TabIndex = 17;
            textDeletePassword.UseSystemPasswordChar = true;
            // 
            // buttonGoBackDelete
            // 
            buttonGoBackDelete.FlatStyle = FlatStyle.Flat;
            buttonGoBackDelete.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBackDelete.Location = new Point(26, 25);
            buttonGoBackDelete.Margin = new Padding(6, 6, 6, 6);
            buttonGoBackDelete.Name = "buttonGoBackDelete";
            buttonGoBackDelete.Size = new Size(200, 78);
            buttonGoBackDelete.TabIndex = 19;
            buttonGoBackDelete.Text = "Go Back";
            buttonGoBackDelete.UseVisualStyleBackColor = true;
            buttonGoBackDelete.Click += buttonGoBackDelete_Click;
            // 
            // labelDeleteError
            // 
            labelDeleteError.AutoSize = true;
            labelDeleteError.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDeleteError.Location = new Point(427, 527);
            labelDeleteError.Margin = new Padding(6, 0, 6, 0);
            labelDeleteError.Name = "labelDeleteError";
            labelDeleteError.Size = new Size(0, 41);
            labelDeleteError.TabIndex = 20;
            // 
            // checkBoxDeletePassword
            // 
            checkBoxDeletePassword.AutoSize = true;
            checkBoxDeletePassword.Location = new Point(1124, 447);
            checkBoxDeletePassword.Margin = new Padding(6, 6, 6, 6);
            checkBoxDeletePassword.Name = "checkBoxDeletePassword";
            checkBoxDeletePassword.Size = new Size(262, 45);
            checkBoxDeletePassword.TabIndex = 21;
            checkBoxDeletePassword.Text = "Show Password";
            checkBoxDeletePassword.UseVisualStyleBackColor = true;
            checkBoxDeletePassword.CheckedChanged += checkBoxDeletePassword_CheckedChanged;
            // 
            // labelEnterPassword
            // 
            labelEnterPassword.AutoSize = true;
            labelEnterPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelEnterPassword.Location = new Point(489, 318);
            labelEnterPassword.Margin = new Padding(6, 0, 6, 0);
            labelEnterPassword.Name = "labelEnterPassword";
            labelEnterPassword.Size = new Size(507, 48);
            labelEnterPassword.TabIndex = 17;
            labelEnterPassword.Text = "Enter your current password:";
            // 
            // DeleteAccountForm
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1700, 922);
            Controls.Add(checkBoxDeletePassword);
            Controls.Add(labelDeleteError);
            Controls.Add(buttonGoBackDelete);
            Controls.Add(textDeletePassword);
            Controls.Add(labelDeleteWarning);
            Controls.Add(labelEnterPassword);
            Controls.Add(labelDeleteAccount);
            Controls.Add(buttonCancelDelete);
            Controls.Add(buttonAccountDelete);
            Margin = new Padding(6, 6, 6, 6);
            Name = "DeleteAccountForm";
            Text = "DeleteAccountForm";
            Load += DeleteAccountForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonAccountDelete;
        private Button buttonCancelDelete;
        private Label labelDeleteAccount;
        private Label labelEnterPassword;
        private Label labelDeleteWarning;
        private TextBox textDeletePassword;
        private Button buttonGoBackDelete;
        private Label labelDeleteError;
        private CheckBox checkBoxDeletePassword;
    }
}