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
            tableLayoutMain = new TableLayoutPanel();
            roundedPanelPhoto = new RoundedPanel();
            labelPhotoQuote = new Label();
            labelPhotoTitle = new Label();
            panelRegisterArea = new Panel();
            panelRegisterContent = new Panel();
            labelLoginLink = new Label();
            labelLoginPrompt = new Label();
            buttonRegister = new RoundedButton();
            labelMessage = new Label();
            roundedPanelLocation = new RoundedPanel();
            textBoxLocation = new TextBox();
            pictureBoxLocationIcon = new PictureBox();
            labelLocation = new Label();
            roundedPanelGender = new RoundedPanel();
            comboBoxGender = new ComboBox();
            labelGenderPlaceholder = new Label();
            labelGender = new Label();
            roundedPanelAge = new RoundedPanel();
            textBoxAge = new TextBox();
            labelAge = new Label();
            roundedPanelConfirmPassword = new RoundedPanel();
            labelShowConfirmPassword = new Label();
            textBoxConfirmPassword = new TextBox();
            labelConfirmPasswordIcon = new Label();
            labelConfirmPassword = new Label();
            roundedPanelPassword = new RoundedPanel();
            labelShowPassword = new Label();
            textBoxPassword = new TextBox();
            labelPasswordIcon = new Label();
            labelPassword = new Label();
            roundedPanelEmail = new RoundedPanel();
            textBoxEmail = new TextBox();
            labelEmailIcon = new Label();
            labelEmail = new Label();
            roundedPanelUsername = new RoundedPanel();
            textBoxUsername = new TextBox();
            labelUsernameIcon = new Label();
            labelUsername = new Label();
            roundedPanelName = new RoundedPanel();
            textBoxName = new TextBox();
            labelNameIcon = new Label();
            labelName = new Label();
            labelSubtitle = new Label();
            labelTitle = new Label();
            pictureBoxLogo = new PictureBox();
            tableLayoutMain.SuspendLayout();
            roundedPanelPhoto.SuspendLayout();
            panelRegisterArea.SuspendLayout();
            panelRegisterContent.SuspendLayout();
            roundedPanelLocation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLocationIcon).BeginInit();
            roundedPanelGender.SuspendLayout();
            roundedPanelAge.SuspendLayout();
            roundedPanelConfirmPassword.SuspendLayout();
            roundedPanelPassword.SuspendLayout();
            roundedPanelEmail.SuspendLayout();
            roundedPanelUsername.SuspendLayout();
            roundedPanelName.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutMain
            // 
            tableLayoutMain.ColumnCount = 2;
            tableLayoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutMain.Controls.Add(roundedPanelPhoto, 0, 0);
            tableLayoutMain.Controls.Add(panelRegisterArea, 1, 0);
            tableLayoutMain.Dock = DockStyle.Fill;
            tableLayoutMain.Location = new Point(24, 16);
            tableLayoutMain.Name = "tableLayoutMain";
            tableLayoutMain.RowCount = 1;
            tableLayoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutMain.Size = new Size(1318, 860);
            tableLayoutMain.TabIndex = 0;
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
            roundedPanelPhoto.Size = new Size(647, 860);
            roundedPanelPhoto.TabIndex = 0;
            // 
            // labelPhotoQuote
            // 
            labelPhotoQuote.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelPhotoQuote.BackColor = Color.Transparent;
            labelPhotoQuote.Font = new Font("Georgia", 20F, FontStyle.Italic, GraphicsUnit.Point, 0);
            labelPhotoQuote.ForeColor = Color.White;
            labelPhotoQuote.Location = new Point(10, 765);
            labelPhotoQuote.Name = "labelPhotoQuote";
            labelPhotoQuote.Size = new Size(627, 50);
            labelPhotoQuote.TabIndex = 1;
            labelPhotoQuote.Text = "Your love story starts here.";
            labelPhotoQuote.TextAlign = ContentAlignment.TopCenter;
            // 
            // labelPhotoTitle
            // 
            labelPhotoTitle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelPhotoTitle.BackColor = Color.Transparent;
            labelPhotoTitle.Font = new Font("Georgia", 34F, FontStyle.Italic, GraphicsUnit.Point, 0);
            labelPhotoTitle.ForeColor = Color.White;
            labelPhotoTitle.Location = new Point(10, 690);
            labelPhotoTitle.Name = "labelPhotoTitle";
            labelPhotoTitle.Size = new Size(627, 70);
            labelPhotoTitle.TabIndex = 0;
            labelPhotoTitle.Text = "DateConnect";
            labelPhotoTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelRegisterArea
            // 
            panelRegisterArea.Controls.Add(panelRegisterContent);
            panelRegisterArea.Dock = DockStyle.Fill;
            panelRegisterArea.Location = new Point(671, 0);
            panelRegisterArea.Margin = new Padding(12, 0, 0, 0);
            panelRegisterArea.Name = "panelRegisterArea";
            panelRegisterArea.Size = new Size(647, 860);
            panelRegisterArea.TabIndex = 1;
            // 
            // panelRegisterContent
            // 
            panelRegisterContent.Anchor = AnchorStyles.None;
            panelRegisterContent.Controls.Add(labelLoginLink);
            panelRegisterContent.Controls.Add(labelLoginPrompt);
            panelRegisterContent.Controls.Add(buttonRegister);
            panelRegisterContent.Controls.Add(labelMessage);
            panelRegisterContent.Controls.Add(roundedPanelLocation);
            panelRegisterContent.Controls.Add(labelLocation);
            panelRegisterContent.Controls.Add(roundedPanelGender);
            panelRegisterContent.Controls.Add(labelGender);
            panelRegisterContent.Controls.Add(roundedPanelAge);
            panelRegisterContent.Controls.Add(labelAge);
            panelRegisterContent.Controls.Add(roundedPanelConfirmPassword);
            panelRegisterContent.Controls.Add(labelConfirmPassword);
            panelRegisterContent.Controls.Add(roundedPanelPassword);
            panelRegisterContent.Controls.Add(labelPassword);
            panelRegisterContent.Controls.Add(roundedPanelEmail);
            panelRegisterContent.Controls.Add(labelEmail);
            panelRegisterContent.Controls.Add(roundedPanelUsername);
            panelRegisterContent.Controls.Add(labelUsername);
            panelRegisterContent.Controls.Add(roundedPanelName);
            panelRegisterContent.Controls.Add(labelName);
            panelRegisterContent.Controls.Add(labelSubtitle);
            panelRegisterContent.Controls.Add(labelTitle);
            panelRegisterContent.Controls.Add(pictureBoxLogo);
            panelRegisterContent.Location = new Point(113, 38);
            panelRegisterContent.Name = "panelRegisterContent";
            panelRegisterContent.Size = new Size(420, 784);
            panelRegisterContent.TabIndex = 0;
            // 
            // labelLoginLink
            // 
            labelLoginLink.Cursor = Cursors.Hand;
            labelLoginLink.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLoginLink.ForeColor = Color.FromArgb(139, 30, 63);
            labelLoginLink.Location = new Point(252, 760);
            labelLoginLink.Name = "labelLoginLink";
            labelLoginLink.Size = new Size(80, 24);
            labelLoginLink.TabIndex = 0;
            labelLoginLink.Text = "Log in";
            labelLoginLink.TextAlign = ContentAlignment.MiddleLeft;
            labelLoginLink.Click += buttonBackToLogin_Click;
            // 
            // labelLoginPrompt
            // 
            labelLoginPrompt.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelLoginPrompt.ForeColor = Color.FromArgb(112, 64, 77);
            labelLoginPrompt.Location = new Point(0, 760);
            labelLoginPrompt.Name = "labelLoginPrompt";
            labelLoginPrompt.Size = new Size(250, 24);
            labelLoginPrompt.TabIndex = 1;
            labelLoginPrompt.Text = "Already have an account?";
            labelLoginPrompt.TextAlign = ContentAlignment.MiddleRight;
            // 
            // buttonRegister
            // 
            buttonRegister.BackColor = Color.FromArgb(139, 30, 63);
            buttonRegister.FlatStyle = FlatStyle.Flat;
            buttonRegister.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRegister.ForeColor = Color.White;
            buttonRegister.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonRegister.Location = new Point(0, 708);
            buttonRegister.Name = "buttonRegister";
            buttonRegister.Size = new Size(420, 44);
            buttonRegister.TabIndex = 8;
            buttonRegister.Text = "Register";
            buttonRegister.UseVisualStyleBackColor = false;
            buttonRegister.Click += buttonRegister_Click;
            // 
            // labelMessage
            // 
            labelMessage.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMessage.ForeColor = Color.Firebrick;
            labelMessage.Location = new Point(0, 668);
            labelMessage.Name = "labelMessage";
            labelMessage.Size = new Size(420, 36);
            labelMessage.TabIndex = 9;
            labelMessage.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // roundedPanelLocation
            // 
            roundedPanelLocation.BackColor = Color.White;
            roundedPanelLocation.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelLocation.Controls.Add(textBoxLocation);
            roundedPanelLocation.Controls.Add(pictureBoxLocationIcon);
            roundedPanelLocation.CornerRadius = 12;
            roundedPanelLocation.Cursor = Cursors.IBeam;
            roundedPanelLocation.Location = new Point(0, 626);
            roundedPanelLocation.Name = "roundedPanelLocation";
            roundedPanelLocation.Size = new Size(420, 38);
            roundedPanelLocation.TabIndex = 7;
            roundedPanelLocation.Click += InputBox_Click;
            // 
            // textBoxLocation
            // 
            textBoxLocation.BackColor = Color.White;
            textBoxLocation.BorderStyle = BorderStyle.None;
            textBoxLocation.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxLocation.Location = new Point(42, 4);
            textBoxLocation.Name = "textBoxLocation";
            textBoxLocation.PlaceholderText = "Search for your town";
            textBoxLocation.Size = new Size(366, 23);
            textBoxLocation.TabIndex = 0;
            textBoxLocation.BackColorChanged += InputField_BackColorChanged;
            textBoxLocation.Enter += InputField_Enter;
            textBoxLocation.Leave += InputField_Leave;
            // 
            // pictureBoxLocationIcon
            // 
            pictureBoxLocationIcon.BackColor = Color.White;
            pictureBoxLocationIcon.BackgroundImage = Properties.Resources.location_pin;
            pictureBoxLocationIcon.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBoxLocationIcon.Location = new Point(6, 5);
            pictureBoxLocationIcon.Name = "pictureBoxLocationIcon";
            pictureBoxLocationIcon.Size = new Size(30, 30);
            pictureBoxLocationIcon.TabIndex = 1;
            pictureBoxLocationIcon.TabStop = false;
            // 
            // labelLocation
            // 
            labelLocation.AutoSize = true;
            labelLocation.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLocation.ForeColor = Color.FromArgb(112, 64, 77);
            labelLocation.Location = new Point(0, 604);
            labelLocation.Name = "labelLocation";
            labelLocation.Size = new Size(76, 21);
            labelLocation.TabIndex = 10;
            labelLocation.Text = "Location";
            // 
            // roundedPanelGender
            // 
            roundedPanelGender.BackColor = Color.White;
            roundedPanelGender.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelGender.Controls.Add(labelGenderPlaceholder);
            roundedPanelGender.Controls.Add(comboBoxGender);
            roundedPanelGender.CornerRadius = 12;
            roundedPanelGender.Cursor = Cursors.IBeam;
            roundedPanelGender.Location = new Point(0, 562);
            roundedPanelGender.Name = "roundedPanelGender";
            roundedPanelGender.Size = new Size(420, 38);
            roundedPanelGender.TabIndex = 6;
            roundedPanelGender.Click += InputBox_Click;
            // 
            // comboBoxGender
            // 
            comboBoxGender.BackColor = Color.White;
            comboBoxGender.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxGender.FlatStyle = FlatStyle.Flat;
            comboBoxGender.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxGender.FormattingEnabled = true;
            comboBoxGender.Items.AddRange(new object[] { "Male", "Female", "Other", "Prefer not to say" });
            comboBoxGender.Location = new Point(12, 3);
            comboBoxGender.Name = "comboBoxGender";
            comboBoxGender.Size = new Size(396, 31);
            comboBoxGender.TabIndex = 0;
            comboBoxGender.BackColorChanged += InputField_BackColorChanged;
            comboBoxGender.SelectedIndexChanged += comboBoxGender_SelectedIndexChanged;
            // 
            // labelGenderPlaceholder
            // 
            labelGenderPlaceholder.BackColor = Color.White;
            labelGenderPlaceholder.Cursor = Cursors.Hand;
            labelGenderPlaceholder.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelGenderPlaceholder.ForeColor = Color.FromArgb(136, 135, 128);
            labelGenderPlaceholder.Location = new Point(14, 7);
            labelGenderPlaceholder.Name = "labelGenderPlaceholder";
            labelGenderPlaceholder.Size = new Size(360, 24);
            labelGenderPlaceholder.Text = "Select your gender";
            labelGenderPlaceholder.TextAlign = ContentAlignment.MiddleLeft;
            labelGenderPlaceholder.Click += labelGenderPlaceholder_Click;
            comboBoxGender.Enter += InputField_Enter;
            comboBoxGender.Leave += InputField_Leave;
            // 
            // labelGender
            // 
            labelGender.AutoSize = true;
            labelGender.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelGender.ForeColor = Color.FromArgb(112, 64, 77);
            labelGender.Location = new Point(0, 540);
            labelGender.Name = "labelGender";
            labelGender.Size = new Size(65, 21);
            labelGender.TabIndex = 11;
            labelGender.Text = "Gender";
            // 
            // roundedPanelAge
            // 
            roundedPanelAge.BackColor = Color.White;
            roundedPanelAge.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelAge.Controls.Add(textBoxAge);
            roundedPanelAge.CornerRadius = 12;
            roundedPanelAge.Cursor = Cursors.IBeam;
            roundedPanelAge.Location = new Point(0, 498);
            roundedPanelAge.Name = "roundedPanelAge";
            roundedPanelAge.Size = new Size(420, 38);
            roundedPanelAge.TabIndex = 5;
            roundedPanelAge.Click += InputBox_Click;
            // 
            // textBoxAge
            // 
            textBoxAge.BackColor = Color.White;
            textBoxAge.BorderStyle = BorderStyle.None;
            textBoxAge.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxAge.Location = new Point(14, 8);
            textBoxAge.Name = "textBoxAge";
            textBoxAge.PlaceholderText = "Enter your age";
            textBoxAge.Size = new Size(394, 23);
            textBoxAge.TabIndex = 0;
            textBoxAge.BackColorChanged += InputField_BackColorChanged;
            textBoxAge.Enter += InputField_Enter;
            textBoxAge.Leave += InputField_Leave;
            // 
            // labelAge
            // 
            labelAge.AutoSize = true;
            labelAge.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAge.ForeColor = Color.FromArgb(112, 64, 77);
            labelAge.Location = new Point(0, 476);
            labelAge.Name = "labelAge";
            labelAge.Size = new Size(40, 21);
            labelAge.TabIndex = 12;
            labelAge.Text = "Age";
            // 
            // roundedPanelConfirmPassword
            // 
            roundedPanelConfirmPassword.BackColor = Color.White;
            roundedPanelConfirmPassword.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelConfirmPassword.Controls.Add(labelShowConfirmPassword);
            roundedPanelConfirmPassword.Controls.Add(textBoxConfirmPassword);
            roundedPanelConfirmPassword.Controls.Add(labelConfirmPasswordIcon);
            roundedPanelConfirmPassword.CornerRadius = 12;
            roundedPanelConfirmPassword.Cursor = Cursors.IBeam;
            roundedPanelConfirmPassword.Location = new Point(0, 434);
            roundedPanelConfirmPassword.Name = "roundedPanelConfirmPassword";
            roundedPanelConfirmPassword.Size = new Size(420, 38);
            roundedPanelConfirmPassword.TabIndex = 4;
            roundedPanelConfirmPassword.Click += InputBox_Click;
            // 
            // labelShowConfirmPassword
            // 
            labelShowConfirmPassword.BackColor = Color.White;
            labelShowConfirmPassword.Cursor = Cursors.Hand;
            labelShowConfirmPassword.Font = new Font("Segoe MDL2 Assets", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelShowConfirmPassword.ForeColor = Color.FromArgb(139, 30, 63);
            labelShowConfirmPassword.Location = new Point(380, 4);
            labelShowConfirmPassword.Name = "labelShowConfirmPassword";
            labelShowConfirmPassword.Size = new Size(32, 30);
            labelShowConfirmPassword.TabIndex = 0;
            labelShowConfirmPassword.Text = "";
            labelShowConfirmPassword.TextAlign = ContentAlignment.MiddleCenter;
            labelShowConfirmPassword.Click += labelShowConfirmPassword_Click;
            labelShowConfirmPassword.Paint += labelShowConfirmPassword_Paint;
            // 
            // textBoxConfirmPassword
            // 
            textBoxConfirmPassword.BackColor = Color.White;
            textBoxConfirmPassword.BorderStyle = BorderStyle.None;
            textBoxConfirmPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxConfirmPassword.Location = new Point(42, 8);
            textBoxConfirmPassword.Name = "textBoxConfirmPassword";
            textBoxConfirmPassword.PlaceholderText = "Enter password again";
            textBoxConfirmPassword.Size = new Size(330, 23);
            textBoxConfirmPassword.TabIndex = 0;
            textBoxConfirmPassword.UseSystemPasswordChar = true;
            textBoxConfirmPassword.BackColorChanged += InputField_BackColorChanged;
            textBoxConfirmPassword.Enter += InputField_Enter;
            textBoxConfirmPassword.Leave += InputField_Leave;
            // 
            // labelConfirmPasswordIcon
            // 
            labelConfirmPasswordIcon.BackColor = Color.White;
            labelConfirmPasswordIcon.Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelConfirmPasswordIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelConfirmPasswordIcon.Location = new Point(10, 7);
            labelConfirmPasswordIcon.Name = "labelConfirmPasswordIcon";
            labelConfirmPasswordIcon.Size = new Size(26, 24);
            labelConfirmPasswordIcon.TabIndex = 1;
            labelConfirmPasswordIcon.Text = "";
            labelConfirmPasswordIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelConfirmPassword
            // 
            labelConfirmPassword.AutoSize = true;
            labelConfirmPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelConfirmPassword.ForeColor = Color.FromArgb(112, 64, 77);
            labelConfirmPassword.Location = new Point(0, 412);
            labelConfirmPassword.Name = "labelConfirmPassword";
            labelConfirmPassword.Size = new Size(148, 21);
            labelConfirmPassword.TabIndex = 13;
            labelConfirmPassword.Text = "Confirm password";
            // 
            // roundedPanelPassword
            // 
            roundedPanelPassword.BackColor = Color.White;
            roundedPanelPassword.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelPassword.Controls.Add(labelShowPassword);
            roundedPanelPassword.Controls.Add(textBoxPassword);
            roundedPanelPassword.Controls.Add(labelPasswordIcon);
            roundedPanelPassword.CornerRadius = 12;
            roundedPanelPassword.Cursor = Cursors.IBeam;
            roundedPanelPassword.Location = new Point(0, 370);
            roundedPanelPassword.Name = "roundedPanelPassword";
            roundedPanelPassword.Size = new Size(420, 38);
            roundedPanelPassword.TabIndex = 3;
            roundedPanelPassword.Click += InputBox_Click;
            // 
            // labelShowPassword
            // 
            labelShowPassword.BackColor = Color.White;
            labelShowPassword.Cursor = Cursors.Hand;
            labelShowPassword.Font = new Font("Segoe MDL2 Assets", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelShowPassword.ForeColor = Color.FromArgb(139, 30, 63);
            labelShowPassword.Location = new Point(380, 4);
            labelShowPassword.Name = "labelShowPassword";
            labelShowPassword.Size = new Size(32, 30);
            labelShowPassword.TabIndex = 0;
            labelShowPassword.Text = "";
            labelShowPassword.TextAlign = ContentAlignment.MiddleCenter;
            labelShowPassword.Click += labelShowPassword_Click;
            labelShowPassword.Paint += labelShowPassword_Paint;
            // 
            // textBoxPassword
            // 
            textBoxPassword.BackColor = Color.White;
            textBoxPassword.BorderStyle = BorderStyle.None;
            textBoxPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxPassword.Location = new Point(42, 8);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.PlaceholderText = "Enter password";
            textBoxPassword.Size = new Size(330, 23);
            textBoxPassword.TabIndex = 0;
            textBoxPassword.UseSystemPasswordChar = true;
            textBoxPassword.BackColorChanged += InputField_BackColorChanged;
            textBoxPassword.Enter += InputField_Enter;
            textBoxPassword.Leave += InputField_Leave;
            // 
            // labelPasswordIcon
            // 
            labelPasswordIcon.BackColor = Color.White;
            labelPasswordIcon.Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPasswordIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelPasswordIcon.Location = new Point(10, 7);
            labelPasswordIcon.Name = "labelPasswordIcon";
            labelPasswordIcon.Size = new Size(26, 24);
            labelPasswordIcon.TabIndex = 1;
            labelPasswordIcon.Text = "";
            labelPasswordIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPassword.ForeColor = Color.FromArgb(112, 64, 77);
            labelPassword.Location = new Point(0, 348);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(82, 21);
            labelPassword.TabIndex = 14;
            labelPassword.Text = "Password";
            // 
            // roundedPanelEmail
            // 
            roundedPanelEmail.BackColor = Color.White;
            roundedPanelEmail.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelEmail.Controls.Add(textBoxEmail);
            roundedPanelEmail.Controls.Add(labelEmailIcon);
            roundedPanelEmail.CornerRadius = 12;
            roundedPanelEmail.Cursor = Cursors.IBeam;
            roundedPanelEmail.Location = new Point(0, 306);
            roundedPanelEmail.Name = "roundedPanelEmail";
            roundedPanelEmail.Size = new Size(420, 38);
            roundedPanelEmail.TabIndex = 2;
            roundedPanelEmail.Click += InputBox_Click;
            // 
            // textBoxEmail
            // 
            textBoxEmail.BackColor = Color.White;
            textBoxEmail.BorderStyle = BorderStyle.None;
            textBoxEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxEmail.Location = new Point(42, 8);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.PlaceholderText = "name@example.com";
            textBoxEmail.Size = new Size(366, 23);
            textBoxEmail.TabIndex = 0;
            textBoxEmail.BackColorChanged += InputField_BackColorChanged;
            textBoxEmail.Enter += InputField_Enter;
            textBoxEmail.Leave += InputField_Leave;
            // 
            // labelEmailIcon
            // 
            labelEmailIcon.BackColor = Color.White;
            labelEmailIcon.Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelEmailIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelEmailIcon.Location = new Point(10, 7);
            labelEmailIcon.Name = "labelEmailIcon";
            labelEmailIcon.Size = new Size(26, 24);
            labelEmailIcon.TabIndex = 1;
            labelEmailIcon.Text = "";
            labelEmailIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelEmail.ForeColor = Color.FromArgb(112, 64, 77);
            labelEmail.Location = new Point(0, 284);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(53, 21);
            labelEmail.TabIndex = 15;
            labelEmail.Text = "Email";
            // 
            // roundedPanelUsername
            // 
            roundedPanelUsername.BackColor = Color.White;
            roundedPanelUsername.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelUsername.Controls.Add(textBoxUsername);
            roundedPanelUsername.Controls.Add(labelUsernameIcon);
            roundedPanelUsername.CornerRadius = 12;
            roundedPanelUsername.Cursor = Cursors.IBeam;
            roundedPanelUsername.Location = new Point(0, 242);
            roundedPanelUsername.Name = "roundedPanelUsername";
            roundedPanelUsername.Size = new Size(420, 38);
            roundedPanelUsername.TabIndex = 1;
            roundedPanelUsername.Click += InputBox_Click;
            // 
            // textBoxUsername
            // 
            textBoxUsername.BackColor = Color.White;
            textBoxUsername.BorderStyle = BorderStyle.None;
            textBoxUsername.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxUsername.Location = new Point(42, 8);
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.PlaceholderText = "Choose a username";
            textBoxUsername.Size = new Size(366, 23);
            textBoxUsername.TabIndex = 0;
            textBoxUsername.BackColorChanged += InputField_BackColorChanged;
            textBoxUsername.Enter += InputField_Enter;
            textBoxUsername.Leave += InputField_Leave;
            // 
            // labelUsernameIcon
            // 
            labelUsernameIcon.BackColor = Color.White;
            labelUsernameIcon.Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelUsernameIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelUsernameIcon.Location = new Point(10, 7);
            labelUsernameIcon.Name = "labelUsernameIcon";
            labelUsernameIcon.Size = new Size(26, 24);
            labelUsernameIcon.TabIndex = 1;
            labelUsernameIcon.Text = "";
            labelUsernameIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelUsername
            // 
            labelUsername.AutoSize = true;
            labelUsername.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelUsername.ForeColor = Color.FromArgb(112, 64, 77);
            labelUsername.Location = new Point(0, 220);
            labelUsername.Name = "labelUsername";
            labelUsername.Size = new Size(87, 21);
            labelUsername.TabIndex = 16;
            labelUsername.Text = "Username";
            // 
            // roundedPanelName
            // 
            roundedPanelName.BackColor = Color.White;
            roundedPanelName.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelName.Controls.Add(textBoxName);
            roundedPanelName.Controls.Add(labelNameIcon);
            roundedPanelName.CornerRadius = 12;
            roundedPanelName.Cursor = Cursors.IBeam;
            roundedPanelName.Location = new Point(0, 178);
            roundedPanelName.Name = "roundedPanelName";
            roundedPanelName.Size = new Size(420, 38);
            roundedPanelName.TabIndex = 0;
            roundedPanelName.Click += InputBox_Click;
            // 
            // textBoxName
            // 
            textBoxName.BackColor = Color.White;
            textBoxName.BorderStyle = BorderStyle.None;
            textBoxName.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxName.Location = new Point(42, 8);
            textBoxName.Name = "textBoxName";
            textBoxName.PlaceholderText = "Enter your name";
            textBoxName.Size = new Size(366, 23);
            textBoxName.TabIndex = 0;
            textBoxName.BackColorChanged += InputField_BackColorChanged;
            textBoxName.Enter += InputField_Enter;
            textBoxName.Leave += InputField_Leave;
            // 
            // labelNameIcon
            // 
            labelNameIcon.BackColor = Color.White;
            labelNameIcon.Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelNameIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelNameIcon.Location = new Point(10, 7);
            labelNameIcon.Name = "labelNameIcon";
            labelNameIcon.Size = new Size(26, 24);
            labelNameIcon.TabIndex = 1;
            labelNameIcon.Text = "";
            labelNameIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelName.ForeColor = Color.FromArgb(112, 64, 77);
            labelName.Location = new Point(0, 156);
            labelName.Name = "labelName";
            labelName.Size = new Size(56, 21);
            labelName.TabIndex = 17;
            labelName.Text = "Name";
            // 
            // labelSubtitle
            // 
            labelSubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSubtitle.ForeColor = Color.FromArgb(148, 102, 117);
            labelSubtitle.Location = new Point(0, 124);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Size = new Size(420, 24);
            labelSubtitle.TabIndex = 18;
            labelSubtitle.Text = "Join DateConnect and begin your love story.";
            labelSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelTitle
            // 
            labelTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelTitle.Location = new Point(0, 80);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(420, 44);
            labelTitle.TabIndex = 19;
            labelTitle.Text = "Create your account";
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.BackgroundImage = Properties.Resources.Orbiting_Burgundy_Hearts;
            pictureBoxLogo.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBoxLogo.Location = new Point(0, 0);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(420, 80);
            pictureBoxLogo.TabIndex = 20;
            pictureBoxLogo.TabStop = false;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1366, 900);
            Controls.Add(tableLayoutMain);
            DoubleBuffered = true;
            Margin = new Padding(1);
            MinimumSize = new Size(1200, 870);
            Name = "RegisterForm";
            Padding = new Padding(24, 16, 24, 24);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DateConnect - Register";
            tableLayoutMain.ResumeLayout(false);
            roundedPanelPhoto.ResumeLayout(false);
            panelRegisterArea.ResumeLayout(false);
            panelRegisterContent.ResumeLayout(false);
            panelRegisterContent.PerformLayout();
            roundedPanelLocation.ResumeLayout(false);
            roundedPanelLocation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLocationIcon).EndInit();
            roundedPanelGender.ResumeLayout(false);
            roundedPanelAge.ResumeLayout(false);
            roundedPanelAge.PerformLayout();
            roundedPanelConfirmPassword.ResumeLayout(false);
            roundedPanelConfirmPassword.PerformLayout();
            roundedPanelPassword.ResumeLayout(false);
            roundedPanelPassword.PerformLayout();
            roundedPanelEmail.ResumeLayout(false);
            roundedPanelEmail.PerformLayout();
            roundedPanelUsername.ResumeLayout(false);
            roundedPanelUsername.PerformLayout();
            roundedPanelName.ResumeLayout(false);
            roundedPanelName.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutMain;
        private RoundedPanel roundedPanelPhoto;
        private Label labelPhotoQuote;
        private Label labelPhotoTitle;
        private Panel panelRegisterArea;
        private Panel panelRegisterContent;
        private PictureBox pictureBoxLogo;
        private Label labelTitle;
        private Label labelSubtitle;
        private Label labelName;
        private RoundedPanel roundedPanelName;
        private Label labelNameIcon;
        private TextBox textBoxName;
        private Label labelUsername;
        private RoundedPanel roundedPanelUsername;
        private Label labelUsernameIcon;
        private TextBox textBoxUsername;
        private Label labelEmail;
        private RoundedPanel roundedPanelEmail;
        private Label labelEmailIcon;
        private TextBox textBoxEmail;
        private Label labelPassword;
        private RoundedPanel roundedPanelPassword;
        private Label labelPasswordIcon;
        private TextBox textBoxPassword;
        private Label labelShowPassword;
        private Label labelConfirmPassword;
        private RoundedPanel roundedPanelConfirmPassword;
        private Label labelConfirmPasswordIcon;
        private TextBox textBoxConfirmPassword;
        private Label labelShowConfirmPassword;
        private Label labelAge;
        private RoundedPanel roundedPanelAge;
        private TextBox textBoxAge;
        private Label labelGender;
        private RoundedPanel roundedPanelGender;
        private ComboBox comboBoxGender;
        private Label labelGenderPlaceholder;
        private Label labelLocation;
        private RoundedPanel roundedPanelLocation;
        private PictureBox pictureBoxLocationIcon;
        private TextBox textBoxLocation;
        private Label labelMessage;
        private RoundedButton buttonRegister;
        private Label labelLoginPrompt;
        private Label labelLoginLink;
    }
}