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
            panelBanner = new Panel();
            panelDeleteAccount = new Panel();
            pictureBoxBinIcon = new PictureBox();
            panelBottomWaves = new Panel();
            pictureBoxHeartsLeft = new PictureBox();
            pictureBoxHeartsRight = new PictureBox();
            labelEnterPassword = new Label();
            panelBanner.SuspendLayout();
            panelDeleteAccount.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxBinIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHeartsLeft).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHeartsRight).BeginInit();
            SuspendLayout();
            // 
            // labelEnterPassword
            // 
            labelEnterPassword.Anchor = AnchorStyles.None;
            labelEnterPassword.AutoSize = true;
            labelEnterPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelEnterPassword.Location = new Point(74, 169);
            labelEnterPassword.Name = "labelEnterPassword";
            labelEnterPassword.Size = new Size(191, 25);
            labelEnterPassword.TabIndex = 17;
            labelEnterPassword.Text = "Enter your password:";
            // 
            // buttonAccountDelete
            // 
            buttonAccountDelete.Anchor = AnchorStyles.None;
            buttonAccountDelete.BackColor = Color.Beige;
            buttonAccountDelete.FlatStyle = FlatStyle.Flat;
            buttonAccountDelete.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAccountDelete.Location = new Point(105, 316);
            buttonAccountDelete.Name = "buttonAccountDelete";
            buttonAccountDelete.Size = new Size(160, 35);
            buttonAccountDelete.TabIndex = 17;
            buttonAccountDelete.Text = "Delete Account";
            buttonAccountDelete.UseVisualStyleBackColor = false;
            buttonAccountDelete.Click += buttonConfirmDelete_Click;
            // 
            // buttonCancelDelete
            // 
            buttonCancelDelete.Anchor = AnchorStyles.None;
            buttonCancelDelete.BackColor = Color.Beige;
            buttonCancelDelete.FlatStyle = FlatStyle.Flat;
            buttonCancelDelete.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCancelDelete.Location = new Point(357, 316);
            buttonCancelDelete.Name = "buttonCancelDelete";
            buttonCancelDelete.Size = new Size(123, 35);
            buttonCancelDelete.TabIndex = 17;
            buttonCancelDelete.Text = "Cancel";
            buttonCancelDelete.UseVisualStyleBackColor = false;
            buttonCancelDelete.Click += buttonCancelDelete_Click;
            // 
            // labelDeleteAccount
            // 
            labelDeleteAccount.Anchor = AnchorStyles.None;
            labelDeleteAccount.AutoSize = true;
            labelDeleteAccount.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDeleteAccount.ForeColor = Color.FromArgb(140, 16, 48);
            labelDeleteAccount.Location = new Point(196, 27);
            labelDeleteAccount.Name = "labelDeleteAccount";
            labelDeleteAccount.Size = new Size(263, 46);
            labelDeleteAccount.TabIndex = 2;
            labelDeleteAccount.Text = "Delete Account";
            labelDeleteAccount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelDeleteWarning
            // 
            labelDeleteWarning.Anchor = AnchorStyles.None;
            labelDeleteWarning.BackColor = Color.MistyRose;
            labelDeleteWarning.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDeleteWarning.ForeColor = Color.FromArgb(140, 16, 48);
            labelDeleteWarning.Location = new Point(74, 103);
            labelDeleteWarning.Name = "labelDeleteWarning";
            labelDeleteWarning.Size = new Size(443, 30);
            labelDeleteWarning.TabIndex = 17;
            labelDeleteWarning.Text = "This action is permanent and cannot be undone.";
            labelDeleteWarning.TextAlign = ContentAlignment.MiddleCenter;
            labelDeleteWarning.Click += labelDeleteWarning_Click;
            // 
            // textDeletePassword
            // 
            textDeletePassword.Anchor = AnchorStyles.None;
            textDeletePassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textDeletePassword.Location = new Point(74, 216);
            textDeletePassword.Name = "textDeletePassword";
            textDeletePassword.Size = new Size(300, 31);
            textDeletePassword.TabIndex = 17;
            textDeletePassword.UseSystemPasswordChar = true;
            // 
            // buttonGoBackDelete
            // 
            buttonGoBackDelete.BackColor = Color.Moccasin;
            buttonGoBackDelete.FlatAppearance.BorderColor = Color.Black;
            buttonGoBackDelete.FlatStyle = FlatStyle.Flat;
            buttonGoBackDelete.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBackDelete.Location = new Point(35, 23);
            buttonGoBackDelete.Name = "buttonGoBackDelete";
            buttonGoBackDelete.Size = new Size(130, 38);
            buttonGoBackDelete.TabIndex = 19;
            buttonGoBackDelete.Text = "← Go Back";
            buttonGoBackDelete.UseVisualStyleBackColor = false;
            buttonGoBackDelete.Click += buttonGoBackDelete_Click;
            // 
            // labelDeleteError
            // 
            labelDeleteError.AutoSize = true;
            labelDeleteError.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDeleteError.ForeColor = Color.Firebrick;
            labelDeleteError.Location = new Point(74, 270);
            labelDeleteError.Name = "labelDeleteError";
            labelDeleteError.Size = new Size(0, 20);
            labelDeleteError.TabIndex = 20;
            // 
            // checkBoxDeletePassword
            // 
            checkBoxDeletePassword.Anchor = AnchorStyles.None;
            checkBoxDeletePassword.AutoSize = true;
            checkBoxDeletePassword.Location = new Point(408, 223);
            checkBoxDeletePassword.Name = "checkBoxDeletePassword";
            checkBoxDeletePassword.Size = new Size(132, 24);
            checkBoxDeletePassword.TabIndex = 21;
            checkBoxDeletePassword.Text = "Show Password";
            checkBoxDeletePassword.UseVisualStyleBackColor = true;
            checkBoxDeletePassword.CheckedChanged += checkBoxDeletePassword_CheckedChanged;
            // 
            // panelBanner
            // 
            panelBanner.BackColor = Color.Transparent;
            panelBanner.BackgroundImage = Properties.Resources.waves2;
            panelBanner.BackgroundImageLayout = ImageLayout.Stretch;
            panelBanner.Controls.Add(buttonGoBackDelete);
            panelBanner.Dock = DockStyle.Top;
            panelBanner.Location = new Point(0, 0);
            panelBanner.Name = "panelBanner";
            panelBanner.Size = new Size(1117, 202);
            panelBanner.TabIndex = 24;
            // 
            // panelDeleteAccount
            // 
            panelDeleteAccount.Anchor = AnchorStyles.None;
            panelDeleteAccount.BackColor = Color.Wheat;
            panelDeleteAccount.Controls.Add(pictureBoxBinIcon);
            panelDeleteAccount.Controls.Add(labelDeleteAccount);
            panelDeleteAccount.Controls.Add(labelDeleteError);
            panelDeleteAccount.Controls.Add(labelDeleteWarning);
            panelDeleteAccount.Controls.Add(checkBoxDeletePassword);
            panelDeleteAccount.Controls.Add(buttonCancelDelete);
            panelDeleteAccount.Controls.Add(labelEnterPassword);
            panelDeleteAccount.Controls.Add(buttonAccountDelete);
            panelDeleteAccount.Controls.Add(textDeletePassword);
            panelDeleteAccount.Location = new Point(258, 229);
            panelDeleteAccount.Name = "panelDeleteAccount";
            panelDeleteAccount.Size = new Size(603, 379);
            panelDeleteAccount.TabIndex = 23;
            // 
            // pictureBoxBinIcon
            // 
            pictureBoxBinIcon.Anchor = AnchorStyles.None;
            pictureBoxBinIcon.BackgroundImage = Properties.Resources.delete_bin_icon;
            pictureBoxBinIcon.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBoxBinIcon.Location = new Point(135, 23);
            pictureBoxBinIcon.Name = "pictureBoxBinIcon";
            pictureBoxBinIcon.Size = new Size(58, 58);
            pictureBoxBinIcon.TabIndex = 22;
            pictureBoxBinIcon.TabStop = false;
            // 
            // panelBottomWaves
            // 
            panelBottomWaves.BackColor = Color.Transparent;
            panelBottomWaves.BackgroundImage = Properties.Resources.delete_bottom_waves;
            panelBottomWaves.BackgroundImageLayout = ImageLayout.Stretch;
            panelBottomWaves.Dock = DockStyle.Bottom;
            panelBottomWaves.Location = new Point(0, 641);
            panelBottomWaves.Name = "panelBottomWaves";
            panelBottomWaves.Size = new Size(1117, 70);
            panelBottomWaves.TabIndex = 25;
            // 
            // pictureBoxHeartsLeft
            // 
            pictureBoxHeartsLeft.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            pictureBoxHeartsLeft.BackColor = Color.Transparent;
            pictureBoxHeartsLeft.BackgroundImage = Properties.Resources.hearts_cluster_left;
            pictureBoxHeartsLeft.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBoxHeartsLeft.Location = new Point(0, 435);
            pictureBoxHeartsLeft.Name = "pictureBoxHeartsLeft";
            pictureBoxHeartsLeft.Size = new Size(180, 200);
            pictureBoxHeartsLeft.TabIndex = 26;
            pictureBoxHeartsLeft.TabStop = false;
            // 
            // pictureBoxHeartsRight
            // 
            pictureBoxHeartsRight.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            pictureBoxHeartsRight.BackColor = Color.Transparent;
            pictureBoxHeartsRight.BackgroundImage = Properties.Resources.hearts_cluster_right;
            pictureBoxHeartsRight.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBoxHeartsRight.Location = new Point(937, 435);
            pictureBoxHeartsRight.Name = "pictureBoxHeartsRight";
            pictureBoxHeartsRight.Size = new Size(180, 200);
            pictureBoxHeartsRight.TabIndex = 27;
            pictureBoxHeartsRight.TabStop = false;
            // 
            // DeleteAccountForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            ClientSize = new Size(1117, 711);
            Controls.Add(pictureBoxHeartsRight);
            Controls.Add(pictureBoxHeartsLeft);
            Controls.Add(panelBottomWaves);
            Controls.Add(panelDeleteAccount);
            Controls.Add(panelBanner);
            MinimumSize = new Size(1135, 758);
            Name = "DeleteAccountForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Delete Account - DateConnect";
            Load += DeleteAccountForm_Load;
            panelBanner.ResumeLayout(false);
            panelDeleteAccount.ResumeLayout(false);
            panelDeleteAccount.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxBinIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHeartsLeft).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHeartsRight).EndInit();
            ResumeLayout(false);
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
        private Panel panelBanner;
        private Panel panelDeleteAccount;
        private PictureBox pictureBoxBinIcon;
        private Panel panelBottomWaves;
        private PictureBox pictureBoxHeartsLeft;
        private PictureBox pictureBoxHeartsRight;
    }
}