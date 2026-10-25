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
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(69, 65);
            label1.Name = "label1";
            label1.Size = new Size(97, 41);
            label1.TabIndex = 0;
            label1.Text = "Name";
            label1.Click += label1_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(60, 253);
            label2.Name = "label2";
            label2.Size = new Size(143, 41);
            label2.TabIndex = 1;
            label2.Text = "Password";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(69, 338);
            label3.Name = "label3";
            label3.Size = new Size(259, 41);
            label3.TabIndex = 2;
            label3.Text = "Confirm password";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(69, 431);
            label4.Name = "label4";
            label4.Size = new Size(88, 41);
            label4.TabIndex = 3;
            label4.Text = "Email";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(69, 509);
            label5.Name = "label5";
            label5.Size = new Size(71, 41);
            label5.TabIndex = 4;
            label5.Text = "Age";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(58, 606);
            label6.Name = "label6";
            label6.Size = new Size(116, 41);
            label6.TabIndex = 5;
            label6.Text = "Gender";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(58, 708);
            label7.Name = "label7";
            label7.Size = new Size(131, 41);
            label7.TabIndex = 6;
            label7.Text = "Location";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(58, 793);
            label8.Name = "label8";
            label8.Size = new Size(131, 41);
            label8.TabIndex = 7;
            label8.Text = "Interests";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(69, 876);
            label9.Name = "label9";
            label9.Size = new Size(60, 41);
            label9.TabIndex = 8;
            label9.Text = "Bio";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(337, 65);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(250, 47);
            textBoxName.TabIndex = 9;
            // 
            // textBoxPassword
            // 
            textBoxPassword.Location = new Point(337, 250);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.Size = new Size(250, 47);
            textBoxPassword.TabIndex = 10;
            textBoxPassword.UseSystemPasswordChar = true;
            // 
            // textBoxConfirmPassword
            // 
            textBoxConfirmPassword.Location = new Point(337, 335);
            textBoxConfirmPassword.Name = "textBoxConfirmPassword";
            textBoxConfirmPassword.Size = new Size(250, 47);
            textBoxConfirmPassword.TabIndex = 11;
            textBoxConfirmPassword.UseSystemPasswordChar = true;
            textBoxConfirmPassword.TextChanged += textBoxConfirmPassword_TextChanged;
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(337, 425);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(250, 47);
            textBoxEmail.TabIndex = 12;
            // 
            // textBoxAge
            // 
            textBoxAge.Location = new Point(337, 509);
            textBoxAge.Name = "textBoxAge";
            textBoxAge.Size = new Size(250, 47);
            textBoxAge.TabIndex = 13;
            // 
            // textBoxLocation
            // 
            textBoxLocation.Location = new Point(337, 702);
            textBoxLocation.Name = "textBoxLocation";
            textBoxLocation.Size = new Size(250, 47);
            textBoxLocation.TabIndex = 15;
            // 
            // textBoxInterests
            // 
            textBoxInterests.Location = new Point(337, 787);
            textBoxInterests.Name = "textBoxInterests";
            textBoxInterests.Size = new Size(250, 47);
            textBoxInterests.TabIndex = 16;
            // 
            // textBoxBio
            // 
            textBoxBio.Location = new Point(337, 876);
            textBoxBio.Name = "textBoxBio";
            textBoxBio.Size = new Size(250, 47);
            textBoxBio.TabIndex = 17;
            // 
            // buttonRegister
            // 
            buttonRegister.Location = new Point(353, 1041);
            buttonRegister.Name = "buttonRegister";
            buttonRegister.Size = new Size(188, 58);
            buttonRegister.TabIndex = 18;
            buttonRegister.Text = "Register";
            buttonRegister.UseVisualStyleBackColor = true;
            buttonRegister.Click += buttonRegister_Click;
            // 
            // buttonBack
            // 
            buttonBack.Location = new Point(43, 1041);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(225, 58);
            buttonBack.TabIndex = 19;
            buttonBack.Text = "Back to Login";
            buttonBack.UseVisualStyleBackColor = true;
            buttonBack.Click += buttonBackToLogin_Click;
            // 
            // comboBoxGender
            // 
            comboBoxGender.FormattingEnabled = true;
            comboBoxGender.Items.AddRange(new object[] { "Male", "Female", "Other", "Prefer not to say" });
            comboBoxGender.Location = new Point(337, 606);
            comboBoxGender.Name = "comboBoxGender";
            comboBoxGender.Size = new Size(250, 49);
            comboBoxGender.TabIndex = 20;
            // 
            // labelMessage
            // 
            labelMessage.AutoSize = true;
            labelMessage.Location = new Point(58, 962);
            labelMessage.Name = "labelMessage";
            labelMessage.Size = new Size(0, 41);
            labelMessage.TabIndex = 21;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(60, 162);
            label10.Name = "label10";
            label10.Size = new Size(152, 41);
            label10.TabIndex = 22;
            label10.Text = "Username";
            // 
            // textBoxUsername
            // 
            textBoxUsername.Location = new Point(337, 162);
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.Size = new Size(250, 47);
            textBoxUsername.TabIndex = 23;
            // 
            // checkBoxPassword
            // 
            checkBoxPassword.AutoSize = true;
            checkBoxPassword.Location = new Point(651, 250);
            checkBoxPassword.Name = "checkBoxPassword";
            checkBoxPassword.Size = new Size(262, 45);
            checkBoxPassword.TabIndex = 24;
            checkBoxPassword.Text = "Show Password";
            checkBoxPassword.UseVisualStyleBackColor = true;
            checkBoxPassword.CheckedChanged += checkBoxPassword_CheckedChanged;
            // 
            // checkBoxConfirmPassword
            // 
            checkBoxConfirmPassword.AutoSize = true;
            checkBoxConfirmPassword.Location = new Point(651, 338);
            checkBoxConfirmPassword.Name = "checkBoxConfirmPassword";
            checkBoxConfirmPassword.Size = new Size(376, 45);
            checkBoxConfirmPassword.TabIndex = 25;
            checkBoxConfirmPassword.Text = "Show Confirm Password";
            checkBoxConfirmPassword.UseVisualStyleBackColor = true;
            checkBoxConfirmPassword.CheckedChanged += checkBoxConfirmPassword_CheckedChanged;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1353, 1126);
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
            Controls.Add(textBoxName);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "RegisterForm";
            Text = "RegisterForm";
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
    }
}