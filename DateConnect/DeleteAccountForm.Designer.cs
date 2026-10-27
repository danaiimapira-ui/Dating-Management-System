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
            Label labelEnterPassword;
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
            // labelEnterPassword
            // 
            labelEnterPassword.AutoSize = true;
            labelEnterPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelEnterPassword.Location = new Point(230, 155);
            labelEnterPassword.Name = "labelEnterPassword";
            labelEnterPassword.Size = new Size(258, 25);
            labelEnterPassword.TabIndex = 17;
            labelEnterPassword.Text = "Enter your current password:";
            // 
            // buttonAccountDelete
            // 
            buttonAccountDelete.FlatStyle = FlatStyle.Flat;
            buttonAccountDelete.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAccountDelete.Location = new Point(178, 290);
            buttonAccountDelete.Name = "buttonAccountDelete";
            buttonAccountDelete.Size = new Size(160, 35);
            buttonAccountDelete.TabIndex = 17;
            buttonAccountDelete.Text = "Delete Account";
            buttonAccountDelete.UseVisualStyleBackColor = true;
            buttonAccountDelete.Click += buttonConfirmDelete_Click;
            // 
            // buttonCancelDelete
            // 
            buttonCancelDelete.FlatStyle = FlatStyle.Flat;
            buttonCancelDelete.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCancelDelete.Location = new Point(409, 290);
            buttonCancelDelete.Name = "buttonCancelDelete";
            buttonCancelDelete.Size = new Size(123, 35);
            buttonCancelDelete.TabIndex = 17;
            buttonCancelDelete.Text = "Cancel";
            buttonCancelDelete.UseVisualStyleBackColor = true;
            buttonCancelDelete.Click += buttonCancelDelete_Click;
            // 
            // labelDeleteAccount
            // 
            labelDeleteAccount.AutoSize = true;
            labelDeleteAccount.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDeleteAccount.Location = new Point(201, 34);
            labelDeleteAccount.Name = "labelDeleteAccount";
            labelDeleteAccount.Size = new Size(320, 46);
            labelDeleteAccount.TabIndex = 2;
            labelDeleteAccount.Text = "🗑️ Delete Account";
            labelDeleteAccount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelDeleteWarning
            // 
            labelDeleteWarning.AutoSize = true;
            labelDeleteWarning.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDeleteWarning.Location = new Point(178, 97);
            labelDeleteWarning.Name = "labelDeleteWarning";
            labelDeleteWarning.Size = new Size(423, 25);
            labelDeleteWarning.TabIndex = 17;
            labelDeleteWarning.Text = "This action is permanent and cannot be undone.";
            labelDeleteWarning.TextAlign = ContentAlignment.MiddleCenter;
            labelDeleteWarning.Click += labelDeleteWarning_Click;
            // 
            // textDeletePassword
            // 
            textDeletePassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textDeletePassword.Location = new Point(201, 212);
            textDeletePassword.Name = "textDeletePassword";
            textDeletePassword.Size = new Size(300, 31);
            textDeletePassword.TabIndex = 17;
            textDeletePassword.UseSystemPasswordChar = true;
            // 
            // buttonGoBackDelete
            // 
            buttonGoBackDelete.FlatStyle = FlatStyle.Flat;
            buttonGoBackDelete.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBackDelete.Location = new Point(12, 12);
            buttonGoBackDelete.Name = "buttonGoBackDelete";
            buttonGoBackDelete.Size = new Size(94, 38);
            buttonGoBackDelete.TabIndex = 19;
            buttonGoBackDelete.Text = "Go Back";
            buttonGoBackDelete.UseVisualStyleBackColor = true;
            buttonGoBackDelete.Click += buttonGoBackDelete_Click;
            // 
            // labelDeleteError
            // 
            labelDeleteError.AutoSize = true;
            labelDeleteError.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDeleteError.Location = new Point(201, 257);
            labelDeleteError.Name = "labelDeleteError";
            labelDeleteError.Size = new Size(0, 20);
            labelDeleteError.TabIndex = 20;
            // 
            // checkBoxDeletePassword
            // 
            checkBoxDeletePassword.AutoSize = true;
            checkBoxDeletePassword.Location = new Point(529, 218);
            checkBoxDeletePassword.Name = "checkBoxDeletePassword";
            checkBoxDeletePassword.Size = new Size(132, 24);
            checkBoxDeletePassword.TabIndex = 21;
            checkBoxDeletePassword.Text = "Show Password";
            checkBoxDeletePassword.UseVisualStyleBackColor = true;
            checkBoxDeletePassword.CheckedChanged += checkBoxDeletePassword_CheckedChanged;
            // 
            // DeleteAccountForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(checkBoxDeletePassword);
            Controls.Add(labelDeleteError);
            Controls.Add(buttonGoBackDelete);
            Controls.Add(textDeletePassword);
            Controls.Add(labelDeleteWarning);
            Controls.Add(labelEnterPassword);
            Controls.Add(labelDeleteAccount);
            Controls.Add(buttonCancelDelete);
            Controls.Add(buttonAccountDelete);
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