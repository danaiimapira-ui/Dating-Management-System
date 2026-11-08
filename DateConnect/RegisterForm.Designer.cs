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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            textBoxName = new TextBox();
            textBoxPassword = new TextBox();
            textBoxConfirmPassword = new TextBox();
            textBoxEmail = new TextBox();
            textBoxAge = new TextBox();
            textBoxLocation = new TextBox();
            textBoxInterests = new TextBox();
            textBoxBio = new TextBox();
            buttonRegister = new Button();
            buttonBack = new Button();
            comboBoxGender = new ComboBox();
            labelMessage = new Label();
            label10 = new Label();
            textBoxUsername = new TextBox();
            checkBoxPassword = new CheckBox();
            checkBoxConfirmPassword = new CheckBox();
            panelPicture = new SmoothPanel();
            labelSlogan = new Label();
            labelLogo = new Label();
            timerHearts = new System.Windows.Forms.Timer(components);
            RegisterTitle = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            panelPicture.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(549, 96);
            label1.Margin = new Padding(1, 0, 1, 0);
            label1.Name = "label1";
            label1.Size = new Size(57, 23);
            label1.TabIndex = 0;
            label1.Text = "Name";
            label1.Click += label1_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(549, 203);
            label2.Margin = new Padding(1, 0, 1, 0);
            label2.Name = "label2";
            label2.Size = new Size(85, 23);
            label2.TabIndex = 1;
            label2.Text = "Password";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(549, 253);
            label3.Margin = new Padding(1, 0, 1, 0);
            label3.Name = "label3";
            label3.Size = new Size(157, 23);
            label3.TabIndex = 2;
            label3.Text = "Confirm password";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(549, 304);
            label4.Margin = new Padding(1, 0, 1, 0);
            label4.Name = "label4";
            label4.Size = new Size(54, 23);
            label4.TabIndex = 3;
            label4.Text = "Email";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(549, 356);
            label5.Margin = new Padding(1, 0, 1, 0);
            label5.Name = "label5";
            label5.Size = new Size(42, 23);
            label5.TabIndex = 4;
            label5.Text = "Age";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(549, 409);
            label6.Margin = new Padding(1, 0, 1, 0);
            label6.Name = "label6";
            label6.Size = new Size(68, 23);
            label6.TabIndex = 5;
            label6.Text = "Gender";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(549, 459);
            label7.Margin = new Padding(1, 0, 1, 0);
            label7.Name = "label7";
            label7.Size = new Size(85, 25);
            label7.TabIndex = 6;
            label7.Text = "Location";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(549, 513);
            label8.Margin = new Padding(1, 0, 1, 0);
            label8.Name = "label8";
            label8.Size = new Size(78, 23);
            label8.TabIndex = 7;
            label8.Text = "Interests";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(549, 565);
            label9.Margin = new Padding(1, 0, 1, 0);
            label9.Name = "label9";
            label9.Size = new Size(40, 25);
            label9.TabIndex = 8;
            label9.Text = "Bio";
            // 
            // textBoxName
            // 
            textBoxName.BackColor = Color.White;
            textBoxName.BorderStyle = BorderStyle.FixedSingle;
            textBoxName.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxName.Location = new Point(757, 94);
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
            textBoxPassword.Location = new Point(757, 201);
            textBoxPassword.Margin = new Padding(1);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.Size = new Size(154, 30);
            textBoxPassword.TabIndex = 10;
            textBoxPassword.UseSystemPasswordChar = true;
            // 
            // textBoxConfirmPassword
            // 
            textBoxConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            textBoxConfirmPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxConfirmPassword.Location = new Point(757, 251);
            textBoxConfirmPassword.Margin = new Padding(1);
            textBoxConfirmPassword.Name = "textBoxConfirmPassword";
            textBoxConfirmPassword.Size = new Size(154, 30);
            textBoxConfirmPassword.TabIndex = 11;
            textBoxConfirmPassword.UseSystemPasswordChar = true;
            textBoxConfirmPassword.TextChanged += textBoxConfirmPassword_TextChanged;
            // 
            // textBoxEmail
            // 
            textBoxEmail.BorderStyle = BorderStyle.FixedSingle;
            textBoxEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxEmail.Location = new Point(757, 302);
            textBoxEmail.Margin = new Padding(1);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(206, 30);
            textBoxEmail.TabIndex = 12;
            // 
            // textBoxAge
            // 
            textBoxAge.BorderStyle = BorderStyle.FixedSingle;
            textBoxAge.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxAge.Location = new Point(757, 354);
            textBoxAge.Margin = new Padding(1);
            textBoxAge.Name = "textBoxAge";
            textBoxAge.Size = new Size(120, 30);
            textBoxAge.TabIndex = 13;
            // 
            // textBoxLocation
            // 
            textBoxLocation.BorderStyle = BorderStyle.FixedSingle;
            textBoxLocation.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxLocation.Location = new Point(757, 459);
            textBoxLocation.Margin = new Padding(1);
            textBoxLocation.Name = "textBoxLocation";
            textBoxLocation.Size = new Size(206, 30);
            textBoxLocation.TabIndex = 15;
            // 
            // textBoxInterests
            // 
            textBoxInterests.BorderStyle = BorderStyle.FixedSingle;
            textBoxInterests.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxInterests.Location = new Point(757, 511);
            textBoxInterests.Margin = new Padding(1);
            textBoxInterests.Name = "textBoxInterests";
            textBoxInterests.Size = new Size(286, 30);
            textBoxInterests.TabIndex = 16;
            // 
            // textBoxBio
            // 
            textBoxBio.BorderStyle = BorderStyle.FixedSingle;
            textBoxBio.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxBio.Location = new Point(757, 565);
            textBoxBio.Margin = new Padding(1);
            textBoxBio.Name = "textBoxBio";
            textBoxBio.Size = new Size(120, 30);
            textBoxBio.TabIndex = 17;
            // 
            // buttonRegister
            // 
            buttonRegister.BackColor = Color.Coral;
            buttonRegister.FlatStyle = FlatStyle.Popup;
            buttonRegister.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRegister.ForeColor = Color.White;
            buttonRegister.Location = new Point(880, 678);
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
            buttonBack.Location = new Point(656, 678);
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
            comboBoxGender.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxGender.FormattingEnabled = true;
            comboBoxGender.Items.AddRange(new object[] { "Male", "Female", "Other", "Prefer not to say" });
            comboBoxGender.Location = new Point(757, 406);
            comboBoxGender.Margin = new Padding(1);
            comboBoxGender.Name = "comboBoxGender";
            comboBoxGender.Size = new Size(206, 31);
            comboBoxGender.TabIndex = 20;
            comboBoxGender.SelectedIndexChanged += comboBoxGender_SelectedIndexChanged;
            // 
            // labelMessage
            // 
            labelMessage.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMessage.ForeColor = Color.Firebrick;
            labelMessage.Location = new Point(549, 620);
            labelMessage.Margin = new Padding(1, 0, 1, 0);
            labelMessage.Name = "labelMessage";
            labelMessage.Size = new Size(471, 46);
            labelMessage.TabIndex = 21;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(549, 150);
            label10.Margin = new Padding(1, 0, 1, 0);
            label10.Name = "label10";
            label10.Size = new Size(89, 23);
            label10.TabIndex = 22;
            label10.Text = "Username";
            // 
            // textBoxUsername
            // 
            textBoxUsername.BorderStyle = BorderStyle.FixedSingle;
            textBoxUsername.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxUsername.Location = new Point(757, 148);
            textBoxUsername.Margin = new Padding(1);
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.Size = new Size(166, 30);
            textBoxUsername.TabIndex = 23;
            // 
            // checkBoxPassword
            // 
            checkBoxPassword.AutoSize = true;
            checkBoxPassword.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkBoxPassword.Location = new Point(943, 207);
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
            checkBoxConfirmPassword.Location = new Point(943, 257);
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
            panelPicture.Dock = DockStyle.Left;
            panelPicture.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panelPicture.Location = new Point(0, 0);
            panelPicture.Name = "panelPicture";
            panelPicture.Size = new Size(509, 733);
            panelPicture.TabIndex = 26;
            panelPicture.Paint += panelPicture_Paint;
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
            // timerHearts
            // 
            timerHearts.Enabled = true;
            timerHearts.Interval = 30;
            timerHearts.Tick += timerHearts_Tick;
            // 
            // RegisterTitle
            // 
            RegisterTitle.AutoSize = true;
            RegisterTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            RegisterTitle.ForeColor = Color.Coral;
            RegisterTitle.Location = new Point(549, 9);
            RegisterTitle.Name = "RegisterTitle";
            RegisterTitle.Size = new Size(406, 54);
            RegisterTitle.TabIndex = 27;
            RegisterTitle.Text = "Create Your Account";
            RegisterTitle.Click += RegisterTitle_Click;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            ClientSize = new Size(1162, 733);
            Controls.Add(textBoxName);
            Controls.Add(RegisterTitle);
            Controls.Add(panelPicture);
            Controls.Add(checkBoxConfirmPassword);
            Controls.Add(checkBoxPassword);
            Controls.Add(textBoxUsername);
            Controls.Add(label10);
            Controls.Add(labelMessage);
            Controls.Add(comboBoxGender);
            Controls.Add(buttonBack);
            Controls.Add(buttonRegister);
            Controls.Add(textBoxBio);
            Controls.Add(textBoxInterests);
            Controls.Add(textBoxLocation);
            Controls.Add(textBoxAge);
            Controls.Add(textBoxEmail);
            Controls.Add(textBoxConfirmPassword);
            Controls.Add(textBoxPassword);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Location = new Point(549, 610);
            Margin = new Padding(1);
            MaximizeBox = false;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisterForm";
            Load += RegisterForm_Load;
            panelPicture.ResumeLayout(false);
            panelPicture.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox textBoxPassword;
        private TextBox textBoxConfirmPassword;
        private TextBox textBoxEmail;
        private TextBox textBoxAge;
        private TextBox textBoxLocation;
        private TextBox textBoxInterests;
        private TextBox textBoxBio;
        private Button buttonRegister;
        private Button buttonBack;
        private ComboBox comboBoxGender;
        private Label labelMessage;
        private Label label10;
        private TextBox textBoxUsername;
        private TextBox textBoxName;
        private CheckBox checkBoxPassword;
        private CheckBox checkBoxConfirmPassword;
        private SmoothPanel panelPicture;
        private Label labelSlogan;
        private Label labelLogo;
        private System.Windows.Forms.Timer timerHearts;
        private Label RegisterTitle;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}