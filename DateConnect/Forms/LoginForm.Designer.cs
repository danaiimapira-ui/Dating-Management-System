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
            components = new System.ComponentModel.Container();
            labelUsername = new Label();
            textBoxUsername = new TextBox();
            buttonLogin = new Button();
            labelTitle = new Label();
            labelSubtitle = new Label();
            labelRegisterPrompt = new Label();
            labelPassword = new Label();
            textBoxPassword = new TextBox();
            labelMessage = new Label();
            linkRegister = new LinkLabel();
            checkBoxLoginPassword = new CheckBox();
            panelPicture2 = new SmoothPanel();
            WelcomeLabel = new Label();
            Subtitlelabel = new Label();
            timerHearts = new System.Windows.Forms.Timer(components);
            panelPicture2.SuspendLayout();
            SuspendLayout();
            // 
            // labelUsername
            // 
            labelUsername.AutoSize = true;
            labelUsername.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelUsername.Location = new Point(916, 326);
            labelUsername.Margin = new Padding(2, 0, 2, 0);
            labelUsername.Name = "labelUsername";
            labelUsername.Size = new Size(320, 46);
            labelUsername.TabIndex = 0;
            labelUsername.Text = "Username or Email";
            // 
            // textBoxUsername
            // 
            textBoxUsername.BorderStyle = BorderStyle.FixedSingle;
            textBoxUsername.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxUsername.Location = new Point(916, 414);
            textBoxUsername.Margin = new Padding(2);
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.Size = new Size(470, 53);
            textBoxUsername.TabIndex = 1;
            textBoxUsername.TextChanged += textBoxUsername_TextChanged;
            // 
            // buttonLogin
            // 
            buttonLogin.BackColor = Color.Coral;
            buttonLogin.FlatStyle = FlatStyle.Popup;
            buttonLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonLogin.ForeColor = Color.White;
            buttonLogin.Location = new Point(916, 849);
            buttonLogin.Margin = new Padding(2);
            buttonLogin.Name = "buttonLogin";
            buttonLogin.Size = new Size(782, 92);
            buttonLogin.TabIndex = 2;
            buttonLogin.Text = "Login";
            buttonLogin.UseVisualStyleBackColor = false;
            buttonLogin.Click += buttonLogin_Click;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.BackColor = Color.Transparent;
            labelTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(21, 904);
            labelTitle.Margin = new Padding(2, 0, 2, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(307, 62);
            labelTitle.TabIndex = 3;
            labelTitle.Text = "DateConnect";
            labelTitle.Click += label2_Click;
            // 
            // labelSubtitle
            // 
            labelSubtitle.AutoSize = true;
            labelSubtitle.BackColor = Color.Transparent;
            labelSubtitle.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSubtitle.ForeColor = Color.White;
            labelSubtitle.Location = new Point(21, 1000);
            labelSubtitle.Margin = new Padding(2, 0, 2, 0);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Size = new Size(697, 74);
            labelSubtitle.TabIndex = 4;
            labelSubtitle.Text = "Your love story starts here.";
            labelSubtitle.Click += label3_Click;
            // 
            // labelRegisterPrompt
            // 
            labelRegisterPrompt.AutoSize = true;
            labelRegisterPrompt.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelRegisterPrompt.Location = new Point(1012, 978);
            labelRegisterPrompt.Margin = new Padding(2, 0, 2, 0);
            labelRegisterPrompt.Name = "labelRegisterPrompt";
            labelRegisterPrompt.Size = new Size(401, 48);
            labelRegisterPrompt.TabIndex = 6;
            labelRegisterPrompt.Text = "Don't have an account?";
            labelRegisterPrompt.Click += label2_Click;
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPassword.Location = new Point(918, 527);
            labelPassword.Margin = new Padding(2, 0, 2, 0);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(171, 46);
            labelPassword.TabIndex = 8;
            labelPassword.Text = "Password";
            // 
            // textBoxPassword
            // 
            textBoxPassword.BorderStyle = BorderStyle.FixedSingle;
            textBoxPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxPassword.Location = new Point(916, 613);
            textBoxPassword.Margin = new Padding(2);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.Size = new Size(467, 53);
            textBoxPassword.TabIndex = 9;
            textBoxPassword.UseSystemPasswordChar = true;
            textBoxPassword.TextChanged += textBoxPassword_TextChanged;
            // 
            // labelMessage
            // 
            labelMessage.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMessage.ForeColor = Color.Firebrick;
            labelMessage.Location = new Point(916, 773);
            labelMessage.Margin = new Padding(2, 0, 2, 0);
            labelMessage.Name = "labelMessage";
            labelMessage.Size = new Size(782, 53);
            labelMessage.TabIndex = 22;
            labelMessage.Click += labelMessage_Click;
            // 
            // linkRegister
            // 
            linkRegister.ActiveLinkColor = Color.SaddleBrown;
            linkRegister.AutoSize = true;
            linkRegister.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            linkRegister.LinkColor = Color.Tomato;
            linkRegister.Location = new Point(1447, 982);
            linkRegister.Margin = new Padding(2, 0, 2, 0);
            linkRegister.Name = "linkRegister";
            linkRegister.Size = new Size(150, 46);
            linkRegister.TabIndex = 23;
            linkRegister.TabStop = true;
            linkRegister.Text = "Register";
            linkRegister.LinkClicked += linkRegister_LinkClicked;
            // 
            // checkBoxLoginPassword
            // 
            checkBoxLoginPassword.AutoSize = true;
            checkBoxLoginPassword.Location = new Point(916, 709);
            checkBoxLoginPassword.Margin = new Padding(2);
            checkBoxLoginPassword.Name = "checkBoxLoginPassword";
            checkBoxLoginPassword.Size = new Size(262, 45);
            checkBoxLoginPassword.TabIndex = 24;
            checkBoxLoginPassword.Text = "Show Password";
            checkBoxLoginPassword.UseVisualStyleBackColor = true;
            checkBoxLoginPassword.CheckedChanged += checkBoxLoginPassword_CheckedChanged;
            // 
            // panelPicture2
            // 
            panelPicture2.BackgroundImage = Properties.Resources.Sunset_Stroll_by_the_Sea;
            panelPicture2.BackgroundImageLayout = ImageLayout.Stretch;
            panelPicture2.Controls.Add(labelTitle);
            panelPicture2.Controls.Add(labelSubtitle);
            panelPicture2.Dock = DockStyle.Left;
            panelPicture2.Location = new Point(0, 0);
            panelPicture2.Margin = new Padding(6);
            panelPicture2.Name = "panelPicture2";
            panelPicture2.Size = new Size(829, 1134);
            panelPicture2.TabIndex = 25;
            panelPicture2.Paint += panelPicture2_Paint;
            // 
            // WelcomeLabel
            // 
            WelcomeLabel.AutoSize = true;
            WelcomeLabel.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            WelcomeLabel.ForeColor = Color.Coral;
            WelcomeLabel.Location = new Point(918, 33);
            WelcomeLabel.Margin = new Padding(6, 0, 6, 0);
            WelcomeLabel.Name = "WelcomeLabel";
            WelcomeLabel.Size = new Size(548, 99);
            WelcomeLabel.TabIndex = 26;
            WelcomeLabel.Text = "Welcome Back";
            // 
            // Subtitlelabel
            // 
            Subtitlelabel.AutoSize = true;
            Subtitlelabel.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Subtitlelabel.ForeColor = Color.Tomato;
            Subtitlelabel.Location = new Point(918, 164);
            Subtitlelabel.Margin = new Padding(6, 0, 6, 0);
            Subtitlelabel.Name = "Subtitlelabel";
            Subtitlelabel.Size = new Size(441, 46);
            Subtitlelabel.TabIndex = 27;
            Subtitlelabel.Text = "Log in to see your matches.";
            Subtitlelabel.Click += Subtitlelabel_Click;
            // 
            // timerHearts
            // 
            timerHearts.Enabled = true;
            timerHearts.Interval = 30;
            timerHearts.Tick += timerHearts_Tick;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            ClientSize = new Size(1789, 1134);
            Controls.Add(Subtitlelabel);
            Controls.Add(WelcomeLabel);
            Controls.Add(panelPicture2);
            Controls.Add(checkBoxLoginPassword);
            Controls.Add(linkRegister);
            Controls.Add(labelMessage);
            Controls.Add(textBoxPassword);
            Controls.Add(labelPassword);
            Controls.Add(labelRegisterPrompt);
            Controls.Add(buttonLogin);
            Controls.Add(textBoxUsername);
            Controls.Add(labelUsername);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(2);
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Welcome Back";
            Load += LoginForm_Load;
            panelPicture2.ResumeLayout(false);
            panelPicture2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelUsername;
        private TextBox textBoxUsername;
        private Button buttonLogin;
        private Label labelTitle;
        private Label labelSubtitle;
        private Label labelRegisterPrompt;
        private LinkLabel linkRegister;
        private Label labelPassword;
        private TextBox textBoxPassword;
        private Label labelMessage;
        private CheckBox checkBoxLoginPassword;
        private SmoothPanel panelPicture2;
        private Label WelcomeLabel;
        private Label Subtitlelabel;
        private System.Windows.Forms.Timer timerHearts;
    }
}
