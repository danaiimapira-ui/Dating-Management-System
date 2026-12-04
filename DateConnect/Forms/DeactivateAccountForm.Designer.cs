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
            panelContent = new Panel();
            buttonGoBack = new RoundedButton();
            roundedPanelCard = new RoundedPanel();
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
            panelContent.SuspendLayout();
            roundedPanelCard.SuspendLayout();
            roundedPanelIcon.SuspendLayout();
            roundedPanelInfo.SuspendLayout();
            roundedPanelPassword.SuspendLayout();
            SuspendLayout();
            //
            // panelContent
            //
            panelContent.Anchor = AnchorStyles.None;
            panelContent.BackColor = Color.FromArgb(255, 248, 245);
            panelContent.Controls.Add(roundedPanelCard);
            panelContent.Location = new Point(190, 98);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(720, 624);
            panelContent.TabIndex = 0;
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
            buttonGoBack.IconText = "\uE72B";
            buttonGoBack.Location = new Point(916, 20);
            buttonGoBack.Name = "buttonGoBack";
            buttonGoBack.Size = new Size(160, 44);
            buttonGoBack.TabIndex = 1;
            buttonGoBack.Text = "Go back";
            buttonGoBack.UseVisualStyleBackColor = false;
            buttonGoBack.Click += buttonGoBack_Click;
            //
            // roundedPanelCard
            //
            roundedPanelCard.BackColor = Color.White;
            roundedPanelCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelCard.Controls.Add(buttonDeactivate);
            roundedPanelCard.Controls.Add(buttonCancel);
            roundedPanelCard.Controls.Add(labelError);
            roundedPanelCard.Controls.Add(roundedPanelPassword);
            roundedPanelCard.Controls.Add(labelPassword);
            roundedPanelCard.Controls.Add(roundedPanelInfo);
            roundedPanelCard.Controls.Add(labelTitle);
            roundedPanelCard.Controls.Add(roundedPanelIcon);
            roundedPanelCard.CornerRadius = 14;
            roundedPanelCard.Location = new Point(0, 0);
            roundedPanelCard.Name = "roundedPanelCard";
            roundedPanelCard.Size = new Size(720, 624);
            roundedPanelCard.TabIndex = 0;
            //
            // roundedPanelIcon
            //
            roundedPanelIcon.BackColor = Color.FromArgb(250, 228, 234);
            roundedPanelIcon.Controls.Add(labelIcon);
            roundedPanelIcon.CornerRadius = 500;
            roundedPanelIcon.Location = new Point(314, 32);
            roundedPanelIcon.Name = "roundedPanelIcon";
            roundedPanelIcon.Size = new Size(92, 92);
            roundedPanelIcon.TabIndex = 0;
            //
            // labelIcon
            //
            labelIcon.BackColor = Color.Transparent;
            labelIcon.Dock = DockStyle.Fill;
            labelIcon.Font = new Font("Segoe MDL2 Assets", 28F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelIcon.Location = new Point(0, 0);
            labelIcon.Name = "labelIcon";
            labelIcon.Size = new Size(92, 92);
            labelIcon.TabIndex = 0;
            labelIcon.Text = "";
            labelIcon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // labelTitle
            //
            labelTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelTitle.Location = new Point(40, 138);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(640, 56);
            labelTitle.TabIndex = 1;
            labelTitle.Text = "Deactivate your account?";
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            //
            // roundedPanelInfo
            //
            roundedPanelInfo.BackColor = Color.FromArgb(253, 240, 244);
            roundedPanelInfo.Controls.Add(labelInfo);
            roundedPanelInfo.CornerRadius = 12;
            roundedPanelInfo.Location = new Point(50, 204);
            roundedPanelInfo.Name = "roundedPanelInfo";
            roundedPanelInfo.Size = new Size(620, 150);
            roundedPanelInfo.TabIndex = 2;
            //
            // labelInfo
            //
            labelInfo.BackColor = Color.Transparent;
            labelInfo.Dock = DockStyle.Fill;
            labelInfo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelInfo.ForeColor = Color.FromArgb(100, 80, 88);
            labelInfo.Location = new Point(0, 0);
            labelInfo.Name = "labelInfo";
            labelInfo.Padding = new Padding(22, 20, 22, 12);
            labelInfo.Size = new Size(620, 150);
            labelInfo.TabIndex = 0;
            labelInfo.Text = "•  Your profile will be hidden from other users.\r\n•  Your matches, messages and photos are kept safe.\r\n•  Log back in any time to reactivate your account.";
            //
            // labelPassword
            //
            labelPassword.AutoSize = true;
            labelPassword.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPassword.ForeColor = Color.FromArgb(40, 30, 35);
            labelPassword.Location = new Point(48, 376);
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
            roundedPanelPassword.Location = new Point(50, 414);
            roundedPanelPassword.Name = "roundedPanelPassword";
            roundedPanelPassword.Size = new Size(620, 60);
            roundedPanelPassword.TabIndex = 4;
            roundedPanelPassword.Click += roundedPanelPassword_Click;
            //
            // textBoxPassword
            //
            textBoxPassword.BackColor = Color.White;
            textBoxPassword.BorderStyle = BorderStyle.None;
            textBoxPassword.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxPassword.ForeColor = Color.FromArgb(40, 30, 35);
            textBoxPassword.Location = new Point(18, 15);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.Size = new Size(530, 29);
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
            labelShowPassword.Font = new Font("Segoe MDL2 Assets", 17F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelShowPassword.ForeColor = Color.FromArgb(139, 30, 63);
            labelShowPassword.Location = new Point(562, 8);
            labelShowPassword.Name = "labelShowPassword";
            labelShowPassword.Size = new Size(44, 44);
            labelShowPassword.TabIndex = 1;
            labelShowPassword.Text = "";
            labelShowPassword.TextAlign = ContentAlignment.MiddleCenter;
            labelShowPassword.Click += labelShowPassword_Click;
            labelShowPassword.Paint += labelShowPassword_Paint;
            //
            // labelError
            //
            labelError.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelError.ForeColor = Color.FromArgb(200, 30, 30);
            labelError.Location = new Point(50, 482);
            labelError.Name = "labelError";
            labelError.Size = new Size(620, 30);
            labelError.TabIndex = 5;
            labelError.Text = "";
            //
            // buttonCancel
            //
            buttonCancel.BackColor = Color.White;
            buttonCancel.BorderColor = Color.FromArgb(214, 160, 178);
            buttonCancel.CornerRadius = 10;
            buttonCancel.FlatStyle = FlatStyle.Flat;
            buttonCancel.Font = new Font("Segoe UI Semibold", 12.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCancel.ForeColor = Color.FromArgb(139, 30, 63);
            buttonCancel.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonCancel.Location = new Point(50, 524);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(298, 60);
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
            buttonDeactivate.Font = new Font("Segoe UI Semibold", 12.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDeactivate.ForeColor = Color.White;
            buttonDeactivate.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonDeactivate.Location = new Point(372, 524);
            buttonDeactivate.Name = "buttonDeactivate";
            buttonDeactivate.Size = new Size(298, 60);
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
            BackColor = Color.FromArgb(255, 248, 245);
            CancelButton = buttonCancel;
            ClientSize = new Size(1100, 820);
            Controls.Add(buttonGoBack);
            Controls.Add(panelContent);
            Name = "DeactivateAccountForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Deactivate account - DateConnect";
            panelContent.ResumeLayout(false);
            roundedPanelCard.ResumeLayout(false);
            roundedPanelCard.PerformLayout();
            roundedPanelIcon.ResumeLayout(false);
            roundedPanelInfo.ResumeLayout(false);
            roundedPanelPassword.ResumeLayout(false);
            roundedPanelPassword.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelContent;
        private RoundedButton buttonGoBack;
        private RoundedPanel roundedPanelCard;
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