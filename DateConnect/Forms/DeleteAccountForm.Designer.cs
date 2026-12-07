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
            buttonGoBackDelete = new RoundedButton();
            panelDeleteAccount = new Panel();
            roundedPanelCard = new RoundedPanel();
            roundedPanelBinIcon = new RoundedPanel();
            labelBinIcon = new Label();
            labelDeleteAccount = new Label();
            roundedPanelWarning = new RoundedPanel();
            labelWarningIcon = new Label();
            panelWarningLine = new Panel();
            labelDeleteWarning = new Label();
            labelEnterPassword = new Label();
            roundedPanelPassword = new RoundedPanel();
            labelLockIcon = new Label();
            textDeletePassword = new TextBox();
            labelShowPassword = new Label();
            labelDeleteError = new Label();
            buttonCancelDelete = new RoundedButton();
            buttonAccountDelete = new RoundedButton();
            panelDeleteAccount.SuspendLayout();
            roundedPanelCard.SuspendLayout();
            roundedPanelBinIcon.SuspendLayout();
            roundedPanelWarning.SuspendLayout();
            roundedPanelPassword.SuspendLayout();
            SuspendLayout();
            //
            // buttonGoBackDelete
            //
            buttonGoBackDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonGoBackDelete.BackColor = Color.White;
            buttonGoBackDelete.BorderColor = Color.FromArgb(214, 160, 178);
            buttonGoBackDelete.CornerRadius = 10;
            buttonGoBackDelete.FlatStyle = FlatStyle.Flat;
            buttonGoBackDelete.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBackDelete.ForeColor = Color.FromArgb(139, 30, 63);
            buttonGoBackDelete.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonGoBackDelete.IconText = "";
            buttonGoBackDelete.Location = new Point(916, 20);
            buttonGoBackDelete.Name = "buttonGoBackDelete";
            buttonGoBackDelete.Size = new Size(160, 44);
            buttonGoBackDelete.TabIndex = 1;
            buttonGoBackDelete.Text = "Go back";
            buttonGoBackDelete.UseVisualStyleBackColor = false;
            buttonGoBackDelete.Click += buttonGoBackDelete_Click;
            //
            // panelDeleteAccount
            //
            panelDeleteAccount.Anchor = AnchorStyles.None;
            panelDeleteAccount.BackColor = Color.FromArgb(255, 248, 245);
            panelDeleteAccount.Controls.Add(roundedPanelCard);
            panelDeleteAccount.Location = new Point(190, 98);
            panelDeleteAccount.Name = "panelDeleteAccount";
            panelDeleteAccount.Size = new Size(720, 624);
            panelDeleteAccount.TabIndex = 0;
            //
            // roundedPanelCard
            //
            roundedPanelCard.BackColor = Color.White;
            roundedPanelCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelCard.Controls.Add(buttonAccountDelete);
            roundedPanelCard.Controls.Add(buttonCancelDelete);
            roundedPanelCard.Controls.Add(labelDeleteError);
            roundedPanelCard.Controls.Add(roundedPanelPassword);
            roundedPanelCard.Controls.Add(labelEnterPassword);
            roundedPanelCard.Controls.Add(roundedPanelWarning);
            roundedPanelCard.Controls.Add(labelDeleteAccount);
            roundedPanelCard.Controls.Add(roundedPanelBinIcon);
            roundedPanelCard.CornerRadius = 14;
            roundedPanelCard.Location = new Point(0, 0);
            roundedPanelCard.Name = "roundedPanelCard";
            roundedPanelCard.Size = new Size(720, 624);
            roundedPanelCard.TabIndex = 0;
            //
            // roundedPanelBinIcon
            //
            roundedPanelBinIcon.BackColor = Color.FromArgb(250, 228, 234);
            roundedPanelBinIcon.Controls.Add(labelBinIcon);
            roundedPanelBinIcon.CornerRadius = 500;
            roundedPanelBinIcon.Location = new Point(314, 32);
            roundedPanelBinIcon.Name = "roundedPanelBinIcon";
            roundedPanelBinIcon.Size = new Size(92, 92);
            roundedPanelBinIcon.TabIndex = 0;
            //
            // labelBinIcon
            //
            labelBinIcon.BackColor = Color.Transparent;
            labelBinIcon.Dock = DockStyle.Fill;
            labelBinIcon.Font = new Font("Segoe MDL2 Assets", 28F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelBinIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelBinIcon.Location = new Point(0, 0);
            labelBinIcon.Name = "labelBinIcon";
            labelBinIcon.Size = new Size(92, 92);
            labelBinIcon.TabIndex = 0;
            labelBinIcon.Text = "";
            labelBinIcon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // labelDeleteAccount
            //
            labelDeleteAccount.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDeleteAccount.ForeColor = Color.FromArgb(139, 30, 63);
            labelDeleteAccount.Location = new Point(40, 138);
            labelDeleteAccount.Name = "labelDeleteAccount";
            labelDeleteAccount.Size = new Size(640, 56);
            labelDeleteAccount.TabIndex = 1;
            labelDeleteAccount.Text = "Delete your account?";
            labelDeleteAccount.TextAlign = ContentAlignment.MiddleCenter;
            //
            // roundedPanelWarning
            //
            roundedPanelWarning.BackColor = Color.FromArgb(252, 230, 235);
            roundedPanelWarning.Controls.Add(labelDeleteWarning);
            roundedPanelWarning.Controls.Add(panelWarningLine);
            roundedPanelWarning.Controls.Add(labelWarningIcon);
            roundedPanelWarning.CornerRadius = 12;
            roundedPanelWarning.Location = new Point(50, 204);
            roundedPanelWarning.Name = "roundedPanelWarning";
            roundedPanelWarning.Size = new Size(620, 150);
            roundedPanelWarning.TabIndex = 2;
            //
            // labelWarningIcon
            //
            labelWarningIcon.BackColor = Color.Transparent;
            labelWarningIcon.Font = new Font("Segoe MDL2 Assets", 26F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelWarningIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelWarningIcon.Location = new Point(18, 40);
            labelWarningIcon.Name = "labelWarningIcon";
            labelWarningIcon.Size = new Size(70, 70);
            labelWarningIcon.TabIndex = 0;
            labelWarningIcon.Text = "";
            labelWarningIcon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // panelWarningLine
            //
            panelWarningLine.BackColor = Color.FromArgb(214, 160, 178);
            panelWarningLine.Location = new Point(102, 24);
            panelWarningLine.Name = "panelWarningLine";
            panelWarningLine.Size = new Size(1, 102);
            panelWarningLine.TabIndex = 1;
            //
            // labelDeleteWarning
            //
            labelDeleteWarning.BackColor = Color.Transparent;
            labelDeleteWarning.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDeleteWarning.ForeColor = Color.FromArgb(100, 40, 60);
            labelDeleteWarning.Location = new Point(118, 0);
            labelDeleteWarning.Name = "labelDeleteWarning";
            labelDeleteWarning.Padding = new Padding(0, 0, 14, 0);
            labelDeleteWarning.Size = new Size(502, 150);
            labelDeleteWarning.TabIndex = 2;
            labelDeleteWarning.Text = "•  Your profile, photos, matches and messages will be\r\n    permanently deleted.\r\n•  This action cannot be undone.";
            labelDeleteWarning.TextAlign = ContentAlignment.MiddleLeft;
            //
            // labelEnterPassword
            //
            labelEnterPassword.AutoSize = true;
            labelEnterPassword.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelEnterPassword.ForeColor = Color.FromArgb(40, 30, 35);
            labelEnterPassword.Location = new Point(48, 376);
            labelEnterPassword.Name = "labelEnterPassword";
            labelEnterPassword.TabIndex = 3;
            labelEnterPassword.Text = "Enter your password to confirm";
            //
            // roundedPanelPassword
            //
            roundedPanelPassword.BackColor = Color.White;
            roundedPanelPassword.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelPassword.Controls.Add(labelShowPassword);
            roundedPanelPassword.Controls.Add(textDeletePassword);
            roundedPanelPassword.Controls.Add(labelLockIcon);
            roundedPanelPassword.CornerRadius = 10;
            roundedPanelPassword.Location = new Point(50, 414);
            roundedPanelPassword.Name = "roundedPanelPassword";
            roundedPanelPassword.Size = new Size(620, 60);
            roundedPanelPassword.TabIndex = 4;
            roundedPanelPassword.Click += roundedPanelPassword_Click;
            //
            // labelLockIcon
            //
            labelLockIcon.BackColor = Color.White;
            labelLockIcon.Font = new Font("Segoe MDL2 Assets", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelLockIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelLockIcon.Location = new Point(14, 12);
            labelLockIcon.Name = "labelLockIcon";
            labelLockIcon.Size = new Size(36, 36);
            labelLockIcon.TabIndex = 0;
            labelLockIcon.Text = "";
            labelLockIcon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // textDeletePassword
            //
            textDeletePassword.BackColor = Color.White;
            textDeletePassword.BorderStyle = BorderStyle.None;
            textDeletePassword.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textDeletePassword.ForeColor = Color.FromArgb(40, 30, 35);
            textDeletePassword.Location = new Point(62, 15);
            textDeletePassword.Name = "textDeletePassword";
            textDeletePassword.PlaceholderText = "Enter your password";
            textDeletePassword.Size = new Size(490, 29);
            textDeletePassword.TabIndex = 1;
            textDeletePassword.UseSystemPasswordChar = true;
            textDeletePassword.TextChanged += textDeletePassword_TextChanged;
            textDeletePassword.Enter += textDeletePassword_Enter;
            textDeletePassword.Leave += textDeletePassword_Leave;
            //
            // labelShowPassword
            //
            labelShowPassword.BackColor = Color.White;
            labelShowPassword.Cursor = Cursors.Hand;
            labelShowPassword.Font = new Font("Segoe MDL2 Assets", 17F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelShowPassword.ForeColor = Color.FromArgb(139, 30, 63);
            labelShowPassword.Location = new Point(562, 8);
            labelShowPassword.Name = "labelShowPassword";
            labelShowPassword.Size = new Size(44, 44);
            labelShowPassword.TabIndex = 2;
            labelShowPassword.Text = "";
            labelShowPassword.TextAlign = ContentAlignment.MiddleCenter;
            labelShowPassword.Click += labelShowPassword_Click;
            labelShowPassword.Paint += labelShowPassword_Paint;
            //
            // labelDeleteError
            //
            labelDeleteError.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDeleteError.ForeColor = Color.FromArgb(200, 30, 30);
            labelDeleteError.Location = new Point(50, 482);
            labelDeleteError.Name = "labelDeleteError";
            labelDeleteError.Size = new Size(620, 30);
            labelDeleteError.TabIndex = 5;
            labelDeleteError.Text = "";
            //
            // buttonCancelDelete
            //
            buttonCancelDelete.BackColor = Color.White;
            buttonCancelDelete.BorderColor = Color.FromArgb(214, 160, 178);
            buttonCancelDelete.CornerRadius = 10;
            buttonCancelDelete.FlatStyle = FlatStyle.Flat;
            buttonCancelDelete.Font = new Font("Segoe UI Semibold", 12.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCancelDelete.ForeColor = Color.FromArgb(139, 30, 63);
            buttonCancelDelete.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonCancelDelete.Location = new Point(50, 524);
            buttonCancelDelete.Name = "buttonCancelDelete";
            buttonCancelDelete.Size = new Size(298, 60);
            buttonCancelDelete.TabIndex = 7;
            buttonCancelDelete.Text = "Cancel";
            buttonCancelDelete.UseVisualStyleBackColor = false;
            buttonCancelDelete.Click += buttonCancelDelete_Click;
            //
            // buttonAccountDelete
            //
            buttonAccountDelete.BackColor = Color.FromArgb(139, 30, 63);
            buttonAccountDelete.CornerRadius = 10;
            buttonAccountDelete.FlatStyle = FlatStyle.Flat;
            buttonAccountDelete.Font = new Font("Segoe UI Semibold", 12.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAccountDelete.ForeColor = Color.White;
            buttonAccountDelete.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonAccountDelete.Location = new Point(372, 524);
            buttonAccountDelete.Name = "buttonAccountDelete";
            buttonAccountDelete.Size = new Size(298, 60);
            buttonAccountDelete.TabIndex = 6;
            buttonAccountDelete.Text = "Delete Account";
            buttonAccountDelete.UseVisualStyleBackColor = false;
            buttonAccountDelete.Click += buttonConfirmDelete_Click;
            //
            // DeleteAccountForm
            //
            AcceptButton = buttonAccountDelete;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            CancelButton = buttonCancelDelete;
            ClientSize = new Size(1100, 820);
            Controls.Add(buttonGoBackDelete);
            Controls.Add(panelDeleteAccount);
            Name = "DeleteAccountForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Delete Account - DateConnect";
            panelDeleteAccount.ResumeLayout(false);
            roundedPanelCard.ResumeLayout(false);
            roundedPanelCard.PerformLayout();
            roundedPanelBinIcon.ResumeLayout(false);
            roundedPanelWarning.ResumeLayout(false);
            roundedPanelPassword.ResumeLayout(false);
            roundedPanelPassword.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private RoundedButton buttonGoBackDelete;
        private Panel panelDeleteAccount;
        private RoundedPanel roundedPanelCard;
        private RoundedPanel roundedPanelBinIcon;
        private Label labelBinIcon;
        private Label labelDeleteAccount;
        private RoundedPanel roundedPanelWarning;
        private Label labelWarningIcon;
        private Panel panelWarningLine;
        private Label labelDeleteWarning;
        private Label labelEnterPassword;
        private RoundedPanel roundedPanelPassword;
        private Label labelLockIcon;
        private TextBox textDeletePassword;
        private Label labelShowPassword;
        private Label labelDeleteError;
        private RoundedButton buttonCancelDelete;
        private RoundedButton buttonAccountDelete;
    }
}