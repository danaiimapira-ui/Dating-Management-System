namespace DateConnect
{
    partial class RegisterForm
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
            labelName = new Label();
            labelPassword = new Label();
            labelConfirmPassword = new Label();
            labelEmail = new Label();
            labelAge = new Label();
            labelGender = new Label();
            labelLocation = new Label();
            textBoxName = new TextBox();
            textBoxPassword = new TextBox();
            textBoxConfirmPassword = new TextBox();
            textBoxEmail = new TextBox();
            textBoxAge = new TextBox();
            textBoxLocation = new TextBox();
            buttonRegister = new Button();
            buttonBack = new Button();
            comboBoxGender = new ComboBox();
            labelMessage = new Label();
            labelUsername = new Label();
            textBoxUsername = new TextBox();
            checkBoxPassword = new CheckBox();
            checkBoxConfirmPassword = new CheckBox();
            panelPicture = new SmoothPanel();
            labelSlogan = new Label();
            labelLogo = new Label();
            RegisterTitle = new Label();
            panelRegisterCard = new Panel();
            pictureBox1 = new PictureBox();
            panelPicture.SuspendLayout();
            panelRegisterCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelName.ForeColor = Color.Black;
            labelName.Location = new Point(592, 147);
            labelName.Margin = new Padding(1, 0, 1, 0);
            labelName.Name = "labelName";
            labelName.Size = new Size(57, 23);
            labelName.TabIndex = 0;
            labelName.Text = "Name";
            labelName.Click += label1_Click_1;
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPassword.Location = new Point(588, 259);
            labelPassword.Margin = new Padding(1, 0, 1, 0);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(85, 23);
            labelPassword.TabIndex = 1;
            labelPassword.Text = "Password";
            // 
            // labelConfirmPassword
            // 
            labelConfirmPassword.AutoSize = true;
            labelConfirmPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelConfirmPassword.Location = new Point(588, 320);
            labelConfirmPassword.Margin = new Padding(1, 0, 1, 0);
            labelConfirmPassword.Name = "labelConfirmPassword";
            labelConfirmPassword.Size = new Size(157, 23);
            labelConfirmPassword.TabIndex = 2;
            labelConfirmPassword.Text = "Confirm password";
            labelConfirmPassword.Click += label3_Click;
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelEmail.Location = new Point(588, 376);
            labelEmail.Margin = new Padding(1, 0, 1, 0);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(54, 23);
            labelEmail.TabIndex = 3;
            labelEmail.Text = "Email";
            labelEmail.Click += label4_Click;
            // 
            // labelAge
            // 
            labelAge.AutoSize = true;
            labelAge.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAge.Location = new Point(588, 432);
            labelAge.Margin = new Padding(1, 0, 1, 0);
            labelAge.Name = "labelAge";
            labelAge.Size = new Size(42, 23);
            labelAge.TabIndex = 4;
            labelAge.Text = "Age";
            labelAge.Click += label5_Click;
            // 
            // labelGender
            // 
            labelGender.AutoSize = true;
            labelGender.BackColor = Color.Transparent;
            labelGender.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelGender.Location = new Point(588, 488);
            labelGender.Margin = new Padding(1, 0, 1, 0);
            labelGender.Name = "labelGender";
            labelGender.Size = new Size(68, 23);
            labelGender.TabIndex = 5;
            labelGender.Text = "Gender";
            // 
            // labelLocation
            // 
            labelLocation.AutoSize = true;
            labelLocation.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLocation.Location = new Point(592, 543);
            labelLocation.Margin = new Padding(1, 0, 1, 0);
            labelLocation.Name = "labelLocation";
            labelLocation.Size = new Size(85, 25);
            labelLocation.TabIndex = 6;
            labelLocation.Text = "Location";
            // 
            // textBoxName
            // 
            textBoxName.BackColor = Color.White;
            textBoxName.BorderStyle = BorderStyle.FixedSingle;
            textBoxName.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxName.Location = new Point(789, 145);
            textBoxName.Margin = new Padding(1);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(206, 30);
            textBoxName.TabIndex = 9;
            textBoxName.TextChanged += textBoxName_TextChanged;
            // 
            // textBoxPassword
            // 
            textBoxPassword.BorderStyle = BorderStyle.FixedSingle;
            textBoxPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxPassword.Location = new Point(789, 257);
            textBoxPassword.Margin = new Padding(1);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.Size = new Size(177, 30);
            textBoxPassword.TabIndex = 10;
            textBoxPassword.UseSystemPasswordChar = true;
            // 
            // textBoxConfirmPassword
            // 
            textBoxConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            textBoxConfirmPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxConfirmPassword.Location = new Point(789, 318);
            textBoxConfirmPassword.Margin = new Padding(1);
            textBoxConfirmPassword.Name = "textBoxConfirmPassword";
            textBoxConfirmPassword.Size = new Size(177, 30);
            textBoxConfirmPassword.TabIndex = 11;
            textBoxConfirmPassword.UseSystemPasswordChar = true;
            textBoxConfirmPassword.TextChanged += textBoxConfirmPassword_TextChanged;
            // 
            // textBoxEmail
            // 
            textBoxEmail.BorderStyle = BorderStyle.FixedSingle;
            textBoxEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxEmail.Location = new Point(789, 374);
            textBoxEmail.Margin = new Padding(1);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(206, 30);
            textBoxEmail.TabIndex = 12;
            // 
            // textBoxAge
            // 
            textBoxAge.BorderStyle = BorderStyle.FixedSingle;
            textBoxAge.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxAge.Location = new Point(789, 430);
            textBoxAge.Margin = new Padding(1);
            textBoxAge.Name = "textBoxAge";
            textBoxAge.Size = new Size(120, 30);
            textBoxAge.TabIndex = 13;
            // 
            // textBoxLocation
            // 
            textBoxLocation.BorderStyle = BorderStyle.FixedSingle;
            textBoxLocation.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxLocation.Location = new Point(789, 538);
            textBoxLocation.Margin = new Padding(1);
            textBoxLocation.Name = "textBoxLocation";
            textBoxLocation.Size = new Size(206, 30);
            textBoxLocation.TabIndex = 15;
            // 
            // buttonRegister
            // 
            buttonRegister.BackColor = Color.Coral;
            buttonRegister.FlatStyle = FlatStyle.Popup;
            buttonRegister.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRegister.ForeColor = Color.White;
            buttonRegister.Location = new Point(855, 677);
            buttonRegister.Margin = new Padding(1);
            buttonRegister.Name = "buttonRegister";
            buttonRegister.Size = new Size(140, 31);
            buttonRegister.TabIndex = 18;
            buttonRegister.Text = "Register";
            buttonRegister.UseVisualStyleBackColor = false;
            buttonRegister.Click += buttonRegister_Click;
            // 
            // buttonBack
            // 
            buttonBack.BackColor = Color.Coral;
            buttonBack.FlatStyle = FlatStyle.Popup;
            buttonBack.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonBack.ForeColor = Color.White;
            buttonBack.Location = new Point(662, 677);
            buttonBack.Margin = new Padding(1);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(140, 31);
            buttonBack.TabIndex = 19;
            buttonBack.Text = "Back to Login";
            buttonBack.UseVisualStyleBackColor = false;
            buttonBack.Click += buttonBackToLogin_Click;
            // 
            // comboBoxGender
            // 
            comboBoxGender.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxGender.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxGender.FormattingEnabled = true;
            comboBoxGender.Items.AddRange(new object[] { "Male", "Female", "Other", "Prefer not to say" });
            comboBoxGender.Location = new Point(789, 485);
            comboBoxGender.Margin = new Padding(1);
            comboBoxGender.Name = "comboBoxGender";
            comboBoxGender.Size = new Size(206, 31);
            comboBoxGender.TabIndex = 20;
            comboBoxGender.SelectedIndexChanged += comboBoxGender_SelectedIndexChanged;
            // 
            // labelMessage
            // 
            labelMessage.BackColor = Color.Transparent;
            labelMessage.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMessage.ForeColor = Color.Firebrick;
            labelMessage.Location = new Point(592, 602);
            labelMessage.Margin = new Padding(1, 0, 1, 0);
            labelMessage.Name = "labelMessage";
            labelMessage.Size = new Size(471, 46);
            labelMessage.TabIndex = 21;
            // 
            // labelUsername
            // 
            labelUsername.AutoSize = true;
            labelUsername.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelUsername.Location = new Point(588, 203);
            labelUsername.Margin = new Padding(1, 0, 1, 0);
            labelUsername.Name = "labelUsername";
            labelUsername.Size = new Size(89, 23);
            labelUsername.TabIndex = 22;
            labelUsername.Text = "Username";
            // 
            // textBoxUsername
            // 
            textBoxUsername.BorderStyle = BorderStyle.FixedSingle;
            textBoxUsername.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxUsername.Location = new Point(789, 201);
            textBoxUsername.Margin = new Padding(1);
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.Size = new Size(166, 30);
            textBoxUsername.TabIndex = 23;
            // 
            // checkBoxPassword
            // 
            checkBoxPassword.AutoSize = true;
            checkBoxPassword.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkBoxPassword.Location = new Point(986, 260);
            checkBoxPassword.Margin = new Padding(1);
            checkBoxPassword.Name = "checkBoxPassword";
            checkBoxPassword.Size = new Size(132, 24);
            checkBoxPassword.TabIndex = 24;
            checkBoxPassword.Text = "Show Password";
            checkBoxPassword.UseVisualStyleBackColor = true;
            checkBoxPassword.CheckedChanged += checkBoxPassword_CheckedChanged;
            // 
            // checkBoxConfirmPassword
            // 
            checkBoxConfirmPassword.AutoSize = true;
            checkBoxConfirmPassword.Location = new Point(986, 321);
            checkBoxConfirmPassword.Margin = new Padding(1);
            checkBoxConfirmPassword.Name = "checkBoxConfirmPassword";
            checkBoxConfirmPassword.Size = new Size(189, 24);
            checkBoxConfirmPassword.TabIndex = 25;
            checkBoxConfirmPassword.Text = "Show Confirm Password";
            checkBoxConfirmPassword.UseVisualStyleBackColor = true;
            checkBoxConfirmPassword.CheckedChanged += checkBoxConfirmPassword_CheckedChanged;
            // 
            // panelPicture
            // 
            panelPicture.BackgroundImage = Properties.Resources.Sunset_Stroll_by_the_Sea;
            panelPicture.BackgroundImageLayout = ImageLayout.Stretch;
            panelPicture.BorderStyle = BorderStyle.FixedSingle;
            panelPicture.Controls.Add(labelSlogan);
            panelPicture.Controls.Add(labelLogo);
            panelPicture.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panelPicture.Location = new Point(45, 44);
            panelPicture.Name = "panelPicture";
            panelPicture.Size = new Size(494, 753);
            panelPicture.TabIndex = 26;
            // 
            // labelSlogan
            // 
            labelSlogan.AutoSize = true;
            labelSlogan.BackColor = Color.Transparent;
            labelSlogan.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSlogan.ForeColor = Color.White;
            labelSlogan.Location = new Point(26, 647);
            labelSlogan.Name = "labelSlogan";
            labelSlogan.Size = new Size(447, 46);
            labelSlogan.TabIndex = 1;
            labelSlogan.Text = "Your love story starts here.";
            labelSlogan.Click += labelSlogan_Click;
            // 
            // labelLogo
            // 
            labelLogo.AutoSize = true;
            labelLogo.BackColor = Color.Transparent;
            labelLogo.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLogo.ForeColor = Color.White;
            labelLogo.Location = new Point(26, 589);
            labelLogo.Name = "labelLogo";
            labelLogo.Size = new Size(186, 38);
            labelLogo.TabIndex = 0;
            labelLogo.Text = "DateConnect";
            // 
            // RegisterTitle
            // 
            RegisterTitle.AutoSize = true;
            RegisterTitle.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            RegisterTitle.ForeColor = Color.Coral;
            RegisterTitle.Location = new Point(588, 44);
            RegisterTitle.Name = "RegisterTitle";
            RegisterTitle.Size = new Size(449, 60);
            RegisterTitle.TabIndex = 27;
            RegisterTitle.Text = "Create Your Account";
            RegisterTitle.Click += RegisterTitle_Click;
            // 
            // panelRegisterCard
            // 
            panelRegisterCard.Anchor = AnchorStyles.None;
            panelRegisterCard.BackColor = Color.Transparent;
            panelRegisterCard.BackgroundImage = Properties.Resources.login_card;
            panelRegisterCard.BackgroundImageLayout = ImageLayout.Stretch;
            panelRegisterCard.Controls.Add(pictureBox1);
            panelRegisterCard.Controls.Add(RegisterTitle);
            panelRegisterCard.Controls.Add(buttonBack);
            panelRegisterCard.Controls.Add(labelUsername);
            panelRegisterCard.Controls.Add(textBoxUsername);
            panelRegisterCard.Controls.Add(checkBoxConfirmPassword);
            panelRegisterCard.Controls.Add(panelPicture);
            panelRegisterCard.Controls.Add(comboBoxGender);
            panelRegisterCard.Controls.Add(textBoxLocation);
            panelRegisterCard.Controls.Add(labelMessage);
            panelRegisterCard.Controls.Add(labelLocation);
            panelRegisterCard.Controls.Add(checkBoxPassword);
            panelRegisterCard.Controls.Add(labelName);
            panelRegisterCard.Controls.Add(textBoxAge);
            panelRegisterCard.Controls.Add(labelGender);
            panelRegisterCard.Controls.Add(textBoxName);
            panelRegisterCard.Controls.Add(textBoxEmail);
            panelRegisterCard.Controls.Add(buttonRegister);
            panelRegisterCard.Controls.Add(labelAge);
            panelRegisterCard.Controls.Add(labelPassword);
            panelRegisterCard.Controls.Add(textBoxPassword);
            panelRegisterCard.Controls.Add(textBoxConfirmPassword);
            panelRegisterCard.Controls.Add(labelConfirmPassword);
            panelRegisterCard.Controls.Add(labelEmail);
            panelRegisterCard.Location = new Point(78, 85);
            panelRegisterCard.Name = "panelRegisterCard";
            panelRegisterCard.Size = new Size(1200, 839);
            panelRegisterCard.TabIndex = 28;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.heart_divider1;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(648, 735);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(360, 62);
            pictureBox1.TabIndex = 28;
            pictureBox1.TabStop = false;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            BackgroundImage = Properties.Resources.login_sky_background;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1366, 1003);
            Controls.Add(panelRegisterCard);
            DoubleBuffered = true;
            Location = new Point(549, 610);
            Margin = new Padding(1);
            MinimumSize = new Size(1200, 840);
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisterForm";
            Load += RegisterForm_Load;
            panelPicture.ResumeLayout(false);
            panelPicture.PerformLayout();
            panelRegisterCard.ResumeLayout(false);
            panelRegisterCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label labelName;
        private Label labelPassword;
        private Label labelConfirmPassword;
        private Label labelEmail;
        private Label labelAge;
        private Label labelGender;
        private Label labelLocation;
        private TextBox textBoxPassword;
        private TextBox textBoxConfirmPassword;
        private TextBox textBoxEmail;
        private TextBox textBoxAge;
        private TextBox textBoxLocation;
        private Button buttonRegister;
        private Button buttonBack;
        private ComboBox comboBoxGender;
        private Label labelMessage;
        private Label labelUsername;
        private TextBox textBoxUsername;
        private TextBox textBoxName;
        private CheckBox checkBoxPassword;
        private CheckBox checkBoxConfirmPassword;
        private SmoothPanel panelPicture;
        private Label labelSlogan;
        private Label labelLogo;
        private Label RegisterTitle;
        private Panel panelRegisterCard;
        private PictureBox pictureBox1;
    }
}