namespace DateConnect
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutMain = new TableLayoutPanel();
            roundedPanelPhoto = new RoundedPanel();
            labelPhotoQuote = new Label();
            labelPhotoTitle = new Label();
            panelLoginArea = new Panel();
            panelLoginContent = new Panel();
            pictureBox1 = new PictureBox();
            buttonRegister = new RoundedButton();
            labelRegisterPrompt = new Label();
            panelDividerRight = new Panel();
            labelDividerHeart = new Label();
            panelDividerLeft = new Panel();
            buttonLogin = new RoundedButton();
            labelMessage = new Label();
            roundedPanelPassword = new RoundedPanel();
            labelShowPassword = new Label();
            textBoxPassword = new TextBox();
            labelLockIcon = new Label();
            labelPassword = new Label();
            roundedPanelUsername = new RoundedPanel();
            textBoxUsername = new TextBox();
            labelUserIcon = new Label();
            labelUsername = new Label();
            labelSubtitle = new Label();
            labelWelcome = new Label();
            labelForgotPassword = new Label();
            tableLayoutMain.SuspendLayout();
            roundedPanelPhoto.SuspendLayout();
            panelLoginArea.SuspendLayout();
            panelLoginContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            roundedPanelPassword.SuspendLayout();
            roundedPanelUsername.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutMain
            // 
            tableLayoutMain.ColumnCount = 2;
            tableLayoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutMain.Controls.Add(roundedPanelPhoto, 0, 0);
            tableLayoutMain.Controls.Add(panelLoginArea, 1, 0);
            tableLayoutMain.Dock = DockStyle.Fill;
            tableLayoutMain.Location = new Point(24, 16);
            tableLayoutMain.Name = "tableLayoutMain";
            tableLayoutMain.RowCount = 1;
            tableLayoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutMain.Size = new Size(1094, 813);
            tableLayoutMain.TabIndex = 1;
            // 
            // roundedPanelPhoto
            // 
            roundedPanelPhoto.BackgroundImage = Properties.Resources.Sunset_Stroll_by_the_Sea;
            roundedPanelPhoto.Controls.Add(labelPhotoQuote);
            roundedPanelPhoto.Controls.Add(labelPhotoTitle);
            roundedPanelPhoto.CornerRadius = 24;
            roundedPanelPhoto.Dock = DockStyle.Fill;
            roundedPanelPhoto.Location = new Point(0, 0);
            roundedPanelPhoto.Margin = new Padding(0, 0, 12, 0);
            roundedPanelPhoto.Name = "roundedPanelPhoto";
            roundedPanelPhoto.ShadeBottom = true;
            roundedPanelPhoto.Size = new Size(535, 813);
            roundedPanelPhoto.TabIndex = 0;
            // 
            // labelPhotoQuote
            // 
            labelPhotoQuote.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelPhotoQuote.BackColor = Color.Transparent;
            labelPhotoQuote.Font = new Font("Georgia", 20F, FontStyle.Italic, GraphicsUnit.Point, 0);
            labelPhotoQuote.ForeColor = Color.White;
            labelPhotoQuote.Location = new Point(10, 690);
            labelPhotoQuote.Name = "labelPhotoQuote";
            labelPhotoQuote.Size = new Size(515, 90);
            labelPhotoQuote.TabIndex = 1;
            labelPhotoQuote.Text = "Love begins with\r\na little hello.";
            labelPhotoQuote.TextAlign = ContentAlignment.TopCenter;
            // 
            // labelPhotoTitle
            // 
            labelPhotoTitle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelPhotoTitle.BackColor = Color.Transparent;
            labelPhotoTitle.Font = new Font("Georgia", 34F, FontStyle.Italic, GraphicsUnit.Point, 0);
            labelPhotoTitle.ForeColor = Color.White;
            labelPhotoTitle.Location = new Point(10, 615);
            labelPhotoTitle.Name = "labelPhotoTitle";
            labelPhotoTitle.Size = new Size(515, 70);
            labelPhotoTitle.TabIndex = 0;
            labelPhotoTitle.Text = "DateConnect";
            labelPhotoTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelLoginArea
            // 
            panelLoginArea.Controls.Add(panelLoginContent);
            panelLoginArea.Dock = DockStyle.Fill;
            panelLoginArea.Location = new Point(559, 0);
            panelLoginArea.Margin = new Padding(12, 0, 0, 0);
            panelLoginArea.Name = "panelLoginArea";
            panelLoginArea.Size = new Size(535, 813);
            panelLoginArea.TabIndex = 1;
            // 
            // panelLoginContent
            // 
            panelLoginContent.Anchor = AnchorStyles.None;
            panelLoginContent.Controls.Add(pictureBox1);
            panelLoginContent.Controls.Add(buttonRegister);
            panelLoginContent.Controls.Add(labelRegisterPrompt);
            panelLoginContent.Controls.Add(panelDividerRight);
            panelLoginContent.Controls.Add(labelDividerHeart);
            panelLoginContent.Controls.Add(panelDividerLeft);
            panelLoginContent.Controls.Add(labelForgotPassword);
            panelLoginContent.Controls.Add(buttonLogin);
            panelLoginContent.Controls.Add(labelMessage);
            panelLoginContent.Controls.Add(roundedPanelPassword);
            panelLoginContent.Controls.Add(labelPassword);
            panelLoginContent.Controls.Add(roundedPanelUsername);
            panelLoginContent.Controls.Add(labelUsername);
            panelLoginContent.Controls.Add(labelSubtitle);
            panelLoginContent.Controls.Add(labelWelcome);
            panelLoginContent.Location = new Point(57, 88);
            panelLoginContent.Name = "panelLoginContent";
            panelLoginContent.Size = new Size(420, 636);
            panelLoginContent.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.Orbiting_Burgundy_Hearts;
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(420, 100);
            pictureBox1.TabIndex = 14;
            pictureBox1.TabStop = false;
            // 
            // buttonRegister
            // 
            buttonRegister.BackColor = Color.FromArgb(242, 212, 221);
            buttonRegister.BorderColor = Color.FromArgb(139, 30, 63);
            buttonRegister.CornerRadius = 14;
            buttonRegister.FlatStyle = FlatStyle.Flat;
            buttonRegister.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRegister.ForeColor = Color.FromArgb(139, 30, 63);
            buttonRegister.HoverBackColor = Color.FromArgb(249, 233, 236);
            buttonRegister.Location = new Point(0, 576);
            buttonRegister.Name = "buttonRegister";
            buttonRegister.Size = new Size(420, 50);
            buttonRegister.TabIndex = 4;
            buttonRegister.Text = "Register";
            buttonRegister.UseVisualStyleBackColor = false;
            buttonRegister.Click += buttonRegister_Click;
            // 
            // labelRegisterPrompt
            // 
            labelRegisterPrompt.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelRegisterPrompt.ForeColor = Color.FromArgb(112, 64, 77);
            labelRegisterPrompt.Location = new Point(0, 542);
            labelRegisterPrompt.Name = "labelRegisterPrompt";
            labelRegisterPrompt.Size = new Size(420, 28);
            labelRegisterPrompt.TabIndex = 13;
            labelRegisterPrompt.Text = "Your story hasn't started yet?";
            labelRegisterPrompt.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelDividerRight
            // 
            panelDividerRight.BackColor = Color.FromArgb(223, 197, 204);
            panelDividerRight.Location = new Point(240, 523);
            panelDividerRight.Name = "panelDividerRight";
            panelDividerRight.Size = new Size(180, 1);
            panelDividerRight.TabIndex = 12;
            // 
            // labelDividerHeart
            // 
            labelDividerHeart.Font = new Font("Segoe MDL2 Assets", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDividerHeart.ForeColor = Color.FromArgb(139, 30, 63);
            labelDividerHeart.Location = new Point(190, 511);
            labelDividerHeart.Name = "labelDividerHeart";
            labelDividerHeart.Size = new Size(40, 26);
            labelDividerHeart.TabIndex = 11;
            labelDividerHeart.Text = "";
            labelDividerHeart.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelDividerLeft
            // 
            panelDividerLeft.BackColor = Color.FromArgb(223, 197, 204);
            panelDividerLeft.Location = new Point(0, 523);
            panelDividerLeft.Name = "panelDividerLeft";
            panelDividerLeft.Size = new Size(180, 1);
            panelDividerLeft.TabIndex = 10;
            // 
            // buttonLogin
            // 
            buttonLogin.BackColor = Color.FromArgb(139, 30, 63);
            buttonLogin.CornerRadius = 14;
            buttonLogin.FlatStyle = FlatStyle.Flat;
            buttonLogin.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonLogin.ForeColor = Color.White;
            buttonLogin.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonLogin.Location = new Point(0, 414);
            buttonLogin.Name = "buttonLogin";
            buttonLogin.Size = new Size(420, 54);
            buttonLogin.TabIndex = 3;
            buttonLogin.Text = "Log in";
            buttonLogin.UseVisualStyleBackColor = false;
            buttonLogin.Click += buttonLogin_Click;
            // 
            // labelForgotPassword

            // 
            labelForgotPassword.Cursor = Cursors.Hand;
            labelForgotPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelForgotPassword.ForeColor = Color.FromArgb(139, 30, 63);
            labelForgotPassword.Location = new Point(110, 474);
            labelForgotPassword.Name = "labelForgotPassword";
            labelForgotPassword.Size = new Size(200, 28);
            labelForgotPassword.TabIndex = 15;
            labelForgotPassword.Text = "Forgot password?";
            labelForgotPassword.TextAlign = ContentAlignment.MiddleCenter;
            labelForgotPassword.Click += labelForgotPassword_Click;
            labelForgotPassword.MouseEnter += labelForgotPassword_MouseEnter;
            labelForgotPassword.MouseLeave += labelForgotPassword_MouseLeave;
            // 
            // labelMessage
            // 
            labelMessage.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMessage.ForeColor = Color.Firebrick;
            labelMessage.Location = new Point(0, 380);
            labelMessage.Name = "labelMessage";
            labelMessage.Size = new Size(420, 28);
            labelMessage.TabIndex = 9;
            labelMessage.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // roundedPanelPassword
            // 
            roundedPanelPassword.BackColor = Color.White;
            roundedPanelPassword.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelPassword.Controls.Add(labelShowPassword);
            roundedPanelPassword.Controls.Add(textBoxPassword);
            roundedPanelPassword.Controls.Add(labelLockIcon);
            roundedPanelPassword.CornerRadius = 14;
            roundedPanelPassword.Cursor = Cursors.IBeam;
            roundedPanelPassword.Location = new Point(0, 326);
            roundedPanelPassword.Name = "roundedPanelPassword";
            roundedPanelPassword.Size = new Size(420, 48);
            roundedPanelPassword.TabIndex = 2;
            roundedPanelPassword.Click += roundedPanelPassword_Click;
            // 
            // labelShowPassword
            // 
            labelShowPassword.BackColor = Color.White;
            labelShowPassword.Cursor = Cursors.Hand;
            labelShowPassword.Font = new Font("Segoe MDL2 Assets", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelShowPassword.ForeColor = Color.FromArgb(139, 30, 63);
            labelShowPassword.Location = new Point(376, 9);
            labelShowPassword.Name = "labelShowPassword";
            labelShowPassword.Size = new Size(34, 30);
            labelShowPassword.TabIndex = 2;
            labelShowPassword.Text = "";
            labelShowPassword.TextAlign = ContentAlignment.MiddleCenter;
            labelShowPassword.Click += labelShowPassword_Click;
            labelShowPassword.Paint += labelShowPassword_Paint;
            // 
            // textBoxPassword
            // 
            textBoxPassword.BackColor = Color.White;
            textBoxPassword.BorderStyle = BorderStyle.None;
            textBoxPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxPassword.Location = new Point(46, 12);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.PlaceholderText = "Enter password";
            textBoxPassword.Size = new Size(326, 25);
            textBoxPassword.TabIndex = 0;
            textBoxPassword.UseSystemPasswordChar = true;
            textBoxPassword.TextChanged += textBoxPassword_TextChanged;
            textBoxPassword.Enter += textBoxPassword_Enter;
            textBoxPassword.Leave += textBoxPassword_Leave;
            // 
            // labelLockIcon
            // 
            labelLockIcon.BackColor = Color.White;
            labelLockIcon.Font = new Font("Segoe MDL2 Assets", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelLockIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelLockIcon.Location = new Point(12, 12);
            labelLockIcon.Name = "labelLockIcon";
            labelLockIcon.Size = new Size(28, 24);
            labelLockIcon.TabIndex = 1;
            labelLockIcon.Text = "";
            labelLockIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPassword.ForeColor = Color.FromArgb(112, 64, 77);
            labelPassword.Location = new Point(0, 298);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(85, 23);
            labelPassword.TabIndex = 8;
            labelPassword.Text = "Password";
            // 
            // roundedPanelUsername
            // 
            roundedPanelUsername.BackColor = Color.White;
            roundedPanelUsername.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelUsername.Controls.Add(textBoxUsername);
            roundedPanelUsername.Controls.Add(labelUserIcon);
            roundedPanelUsername.CornerRadius = 14;
            roundedPanelUsername.Cursor = Cursors.IBeam;
            roundedPanelUsername.Location = new Point(0, 234);
            roundedPanelUsername.Name = "roundedPanelUsername";
            roundedPanelUsername.Size = new Size(420, 48);
            roundedPanelUsername.TabIndex = 1;
            roundedPanelUsername.Click += roundedPanelUsername_Click;
            // 
            // textBoxUsername
            // 
            textBoxUsername.BackColor = Color.White;
            textBoxUsername.BorderStyle = BorderStyle.None;
            textBoxUsername.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxUsername.Location = new Point(46, 12);
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.PlaceholderText = "Enter username or email";
            textBoxUsername.Size = new Size(360, 25);
            textBoxUsername.TabIndex = 0;
            textBoxUsername.TextChanged += textBoxUsername_TextChanged;
            textBoxUsername.Enter += textBoxUsername_Enter;
            textBoxUsername.Leave += textBoxUsername_Leave;
            // 
            // labelUserIcon
            // 
            labelUserIcon.BackColor = Color.White;
            labelUserIcon.Font = new Font("Segoe MDL2 Assets", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelUserIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelUserIcon.Location = new Point(12, 12);
            labelUserIcon.Name = "labelUserIcon";
            labelUserIcon.Size = new Size(28, 24);
            labelUserIcon.TabIndex = 1;
            labelUserIcon.Text = "";
            labelUserIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelUsername
            // 
            labelUsername.AutoSize = true;
            labelUsername.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelUsername.ForeColor = Color.FromArgb(112, 64, 77);
            labelUsername.Location = new Point(0, 206);
            labelUsername.Name = "labelUsername";
            labelUsername.Size = new Size(160, 23);
            labelUsername.TabIndex = 7;
            labelUsername.Text = "Username or email";
            // 
            // labelSubtitle
            // 
            labelSubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSubtitle.ForeColor = Color.FromArgb(148, 102, 117);
            labelSubtitle.Location = new Point(0, 158);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Size = new Size(420, 30);
            labelSubtitle.TabIndex = 6;
            labelSubtitle.Text = "Log in to see your matches.";
            labelSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            labelSubtitle.Click += labelSubtitle_Click;
            // 
            // labelWelcome
            // 
            labelWelcome.Font = new Font("Segoe UI", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelWelcome.ForeColor = Color.FromArgb(139, 30, 63);
            labelWelcome.Location = new Point(0, 100);
            labelWelcome.Name = "labelWelcome";
            labelWelcome.Size = new Size(420, 58);
            labelWelcome.TabIndex = 5;
            labelWelcome.Text = "Welcome back.";
            labelWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1142, 853);
            Controls.Add(tableLayoutMain);
            DoubleBuffered = true;
            Margin = new Padding(1);
            MinimumSize = new Size(1000, 740);
            Name = "LoginForm";
            Padding = new Padding(24, 16, 24, 24);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DateConnect - Log in";
            tableLayoutMain.ResumeLayout(false);
            roundedPanelPhoto.ResumeLayout(false);
            panelLoginArea.ResumeLayout(false);
            panelLoginContent.ResumeLayout(false);
            panelLoginContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            roundedPanelPassword.ResumeLayout(false);
            roundedPanelPassword.PerformLayout();
            roundedPanelUsername.ResumeLayout(false);
            roundedPanelUsername.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TableLayoutPanel tableLayoutMain;
        private RoundedPanel roundedPanelPhoto;
        private Label labelPhotoTitle;
        private Label labelPhotoQuote;
        private Panel panelLoginArea;
        private Panel panelLoginContent;
        private Label labelWelcome;
        private Label labelSubtitle;
        private Label labelUsername;
        private RoundedPanel roundedPanelUsername;
        private Label labelUserIcon;
        private TextBox textBoxUsername;
        private Label labelPassword;
        private RoundedPanel roundedPanelPassword;
        private Label labelLockIcon;
        private TextBox textBoxPassword;
        private Label labelShowPassword;
        private Label labelMessage;
        private RoundedButton buttonLogin;
        private Panel panelDividerLeft;
        private Label labelDividerHeart;
        private Panel panelDividerRight;
        private Label labelRegisterPrompt;
        private RoundedButton buttonRegister;
        private PictureBox pictureBox1;
        private Label labelForgotPassword;
    }
}