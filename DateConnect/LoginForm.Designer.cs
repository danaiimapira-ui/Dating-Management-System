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
            SuspendLayout();
            // 
            // labelUsername
            // 
            labelUsername.AutoSize = true;
            labelUsername.Location = new Point(177, 140);
            labelUsername.Name = "labelUsername";
            labelUsername.Size = new Size(266, 41);
            labelUsername.TabIndex = 0;
            labelUsername.Text = "Username or Email";
            // 
            // textBoxUsername
            // 
            textBoxUsername.Location = new Point(175, 200);
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.Size = new Size(467, 47);
            textBoxUsername.TabIndex = 1;
            textBoxUsername.TextChanged += textBoxUsername_TextChanged;
            // 
            // buttonLogin
            // 
            buttonLogin.Location = new Point(311, 519);
            buttonLogin.Name = "buttonLogin";
            buttonLogin.Size = new Size(212, 57);
            buttonLogin.TabIndex = 2;
            buttonLogin.Text = "Login";
            buttonLogin.UseVisualStyleBackColor = true;
            buttonLogin.Click += buttonLogin_Click;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Location = new Point(301, 23);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(191, 41);
            labelTitle.TabIndex = 3;
            labelTitle.Text = "DateConnect";
            labelTitle.Click += label2_Click;
            // 
            // labelSubtitle
            // 
            labelSubtitle.AutoSize = true;
            labelSubtitle.Location = new Point(270, 64);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Size = new Size(299, 41);
            labelSubtitle.TabIndex = 4;
            labelSubtitle.Text = "Find your connection";
            labelSubtitle.Click += label3_Click;
            // 
            // labelRegisterPrompt
            // 
            labelRegisterPrompt.AutoSize = true;
            labelRegisterPrompt.Location = new Point(116, 615);
            labelRegisterPrompt.Name = "labelRegisterPrompt";
            labelRegisterPrompt.Size = new Size(327, 41);
            labelRegisterPrompt.TabIndex = 6;
            labelRegisterPrompt.Text = "Don't have an account?";
            labelRegisterPrompt.Click += labelRegisterPrompt_Click;
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Location = new Point(175, 280);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(143, 41);
            labelPassword.TabIndex = 8;
            labelPassword.Text = "Password";
            // 
            // textBoxPassword
            // 
            textBoxPassword.Location = new Point(177, 347);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.Size = new Size(465, 47);
            textBoxPassword.TabIndex = 9;
            textBoxPassword.UseSystemPasswordChar = true;
            textBoxPassword.TextChanged += textBoxPassword_TextChanged;
            // 
            // labelMessage
            // 
            labelMessage.AutoSize = true;
            labelMessage.Location = new Point(177, 445);
            labelMessage.Name = "labelMessage";
            labelMessage.Size = new Size(0, 41);
            labelMessage.TabIndex = 22;
            labelMessage.Click += labelMessage_Click;
            // 
            // linkRegister
            // 
            linkRegister.AutoSize = true;
            linkRegister.Location = new Point(483, 615);
            linkRegister.Name = "linkRegister";
            linkRegister.Size = new Size(125, 41);
            linkRegister.TabIndex = 23;
            linkRegister.TabStop = true;
            linkRegister.Text = "Register";
            linkRegister.LinkClicked += linkRegister_LinkClicked;
            // 
            // checkBoxLoginPassword
            // 
            checkBoxLoginPassword.AutoSize = true;
            checkBoxLoginPassword.Location = new Point(691, 349);
            checkBoxLoginPassword.Name = "checkBoxLoginPassword";
            checkBoxLoginPassword.Size = new Size(262, 45);
            checkBoxLoginPassword.TabIndex = 24;
            checkBoxLoginPassword.Text = "Show Password";
            checkBoxLoginPassword.UseVisualStyleBackColor = true;
            checkBoxLoginPassword.CheckedChanged += checkBoxLoginPassword_CheckedChanged;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1015, 774);
            Controls.Add(checkBoxLoginPassword);
            Controls.Add(linkRegister);
            Controls.Add(labelMessage);
            Controls.Add(textBoxPassword);
            Controls.Add(labelPassword);
            Controls.Add(labelRegisterPrompt);
            Controls.Add(labelSubtitle);
            Controls.Add(labelTitle);
            Controls.Add(buttonLogin);
            Controls.Add(textBoxUsername);
            Controls.Add(labelUsername);
            Name = "LoginForm";
            Text = "LoginForm";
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
    }
}
