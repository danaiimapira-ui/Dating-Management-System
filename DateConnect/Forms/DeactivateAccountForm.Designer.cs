namespace DateConnect
{
    partial class DeactivateAccountForm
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
            roundedPanelIcon = new RoundedPanel();
            labelIcon = new Label();
            labelTitle = new Label();
            roundedPanelInfo = new RoundedPanel();
            labelInfo = new Label();
            labelPassword = new Label();
            roundedPanelPassword = new RoundedPanel();
            textBoxPassword = new TextBox();
            labelShowPassword = new Label();
            labelError = new Label();
            buttonCancel = new RoundedButton();
            buttonDeactivate = new RoundedButton();
            roundedPanelIcon.SuspendLayout();
            roundedPanelInfo.SuspendLayout();
            roundedPanelPassword.SuspendLayout();
            SuspendLayout();
            //
            // roundedPanelIcon
            //
            roundedPanelIcon.BackColor = Color.FromArgb(250, 228, 234);
            roundedPanelIcon.Controls.Add(labelIcon);
            roundedPanelIcon.CornerRadius = 500;
            roundedPanelIcon.Location = new Point(244, 26);
            roundedPanelIcon.Name = "roundedPanelIcon";
            roundedPanelIcon.Size = new Size(72, 72);
            roundedPanelIcon.TabIndex = 0;
            //
            // labelIcon
            //
            labelIcon.BackColor = Color.Transparent;
            labelIcon.Dock = DockStyle.Fill;
            labelIcon.Font = new Font("Segoe MDL2 Assets", 22F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelIcon.Location = new Point(0, 0);
            labelIcon.Name = "labelIcon";
            labelIcon.Size = new Size(72, 72);
            labelIcon.TabIndex = 0;
            labelIcon.Text = "";
            labelIcon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // labelTitle
            //
            labelTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelTitle.Location = new Point(30, 108);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(500, 44);
            labelTitle.TabIndex = 1;
            labelTitle.Text = "Deactivate your account?";
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            //
            // roundedPanelInfo
            //
            roundedPanelInfo.BackColor = Color.FromArgb(253, 240, 244);
            roundedPanelInfo.Controls.Add(labelInfo);
            roundedPanelInfo.CornerRadius = 12;
            roundedPanelInfo.Location = new Point(40, 162);
            roundedPanelInfo.Name = "roundedPanelInfo";
            roundedPanelInfo.Size = new Size(480, 112);
            roundedPanelInfo.TabIndex = 2;
            //
            // labelInfo
            //
            labelInfo.BackColor = Color.Transparent;
            labelInfo.Dock = DockStyle.Fill;
            labelInfo.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelInfo.ForeColor = Color.FromArgb(100, 80, 88);
            labelInfo.Location = new Point(0, 0);
            labelInfo.Name = "labelInfo";
            labelInfo.Padding = new Padding(16, 14, 16, 10);
            labelInfo.Size = new Size(480, 112);
            labelInfo.TabIndex = 0;
            labelInfo.Text = "•  Your profile will be hidden from other users.\r\n•  Your matches, messages and photos are kept safe.\r\n•  Log back in any time to reactivate your account.";
            //
            // labelPassword
            //
            labelPassword.AutoSize = true;
            labelPassword.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPassword.ForeColor = Color.FromArgb(40, 30, 35);
            labelPassword.Location = new Point(38, 292);
            labelPassword.Name = "labelPassword";
            labelPassword.TabIndex = 3;
            labelPassword.Text = "Enter your password to confirm";
            //
            // roundedPanelPassword
            //
            roundedPanelPassword.BackColor = Color.White;
            roundedPanelPassword.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelPassword.Controls.Add(labelShowPassword);
            roundedPanelPassword.Controls.Add(textBoxPassword);
            roundedPanelPassword.CornerRadius = 10;
            roundedPanelPassword.Location = new Point(40, 322);
            roundedPanelPassword.Name = "roundedPanelPassword";
            roundedPanelPassword.Size = new Size(480, 50);
            roundedPanelPassword.TabIndex = 4;
            roundedPanelPassword.Click += roundedPanelPassword_Click;
            //
            // textBoxPassword
            //
            textBoxPassword.BackColor = Color.White;
            textBoxPassword.BorderStyle = BorderStyle.None;
            textBoxPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxPassword.ForeColor = Color.FromArgb(40, 30, 35);
            textBoxPassword.Location = new Point(16, 13);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.Size = new Size(404, 25);
            textBoxPassword.TabIndex = 0;
            textBoxPassword.UseSystemPasswordChar = true;
            textBoxPassword.TextChanged += textBoxPassword_TextChanged;
            textBoxPassword.Enter += textBoxPassword_Enter;
            textBoxPassword.Leave += textBoxPassword_Leave;
            //
            // labelShowPassword
            //
            labelShowPassword.BackColor = Color.White;
            labelShowPassword.Cursor = Cursors.Hand;
            labelShowPassword.Font = new Font("Segoe MDL2 Assets", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelShowPassword.ForeColor = Color.FromArgb(139, 30, 63);
            labelShowPassword.Location = new Point(430, 7);
            labelShowPassword.Name = "labelShowPassword";
            labelShowPassword.Size = new Size(36, 36);
            labelShowPassword.TabIndex = 1;
            labelShowPassword.Text = "";
            labelShowPassword.TextAlign = ContentAlignment.MiddleCenter;
            labelShowPassword.Click += labelShowPassword_Click;
            labelShowPassword.Paint += labelShowPassword_Paint;
            //
            // labelError
            //
            labelError.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelError.ForeColor = Color.FromArgb(200, 30, 30);
            labelError.Location = new Point(40, 378);
            labelError.Name = "labelError";
            labelError.Size = new Size(480, 26);
            labelError.TabIndex = 5;
            labelError.Text = "";
            //
            // buttonCancel
            //
            buttonCancel.BackColor = Color.White;
            buttonCancel.BorderColor = Color.FromArgb(214, 160, 178);
            buttonCancel.CornerRadius = 10;
            buttonCancel.FlatStyle = FlatStyle.Flat;
            buttonCancel.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCancel.ForeColor = Color.FromArgb(139, 30, 63);
            buttonCancel.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonCancel.Location = new Point(40, 414);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(228, 50);
            buttonCancel.TabIndex = 7;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = false;
            buttonCancel.Click += buttonCancel_Click;
            //
            // buttonDeactivate
            //
            buttonDeactivate.BackColor = Color.FromArgb(139, 30, 63);
            buttonDeactivate.CornerRadius = 10;
            buttonDeactivate.FlatStyle = FlatStyle.Flat;
            buttonDeactivate.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDeactivate.ForeColor = Color.White;
            buttonDeactivate.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonDeactivate.Location = new Point(292, 414);
            buttonDeactivate.Name = "buttonDeactivate";
            buttonDeactivate.Size = new Size(228, 50);
            buttonDeactivate.TabIndex = 6;
            buttonDeactivate.Text = "Deactivate";
            buttonDeactivate.UseVisualStyleBackColor = false;
            buttonDeactivate.Click += buttonDeactivate_Click;
            //
            // DeactivateAccountForm
            //
            AcceptButton = buttonDeactivate;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = buttonCancel;
            ClientSize = new Size(560, 494);
            Controls.Add(buttonDeactivate);
            Controls.Add(buttonCancel);
            Controls.Add(labelError);
            Controls.Add(roundedPanelPassword);
            Controls.Add(labelPassword);
            Controls.Add(roundedPanelInfo);
            Controls.Add(labelTitle);
            Controls.Add(roundedPanelIcon);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DeactivateAccountForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Deactivate account - DateConnect";
            roundedPanelIcon.ResumeLayout(false);
            roundedPanelInfo.ResumeLayout(false);
            roundedPanelPassword.ResumeLayout(false);
            roundedPanelPassword.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RoundedPanel roundedPanelIcon;
        private Label labelIcon;
        private Label labelTitle;
        private RoundedPanel roundedPanelInfo;
        private Label labelInfo;
        private Label labelPassword;
        private RoundedPanel roundedPanelPassword;
        private TextBox textBoxPassword;
        private Label labelShowPassword;
        private Label labelError;
        private RoundedButton buttonCancel;
        private RoundedButton buttonDeactivate;
    }
}
