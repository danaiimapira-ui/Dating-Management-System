namespace DateConnect
{
    partial class ProfileForm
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
            labelTitle = new Label();
            label = new Label();
            textName = new TextBox();
            labelAge = new Label();
            labelGender = new Label();
            labelLocation = new Label();
            textLocation = new TextBox();
            textAge = new TextBox();
            lablInterests = new Label();
            labelBio = new Label();
            labelAgePreferences = new Label();
            labelMaxAge = new Label();
            textInterests = new TextBox();
            textBio = new TextBox();
            textMinAge = new TextBox();
            textMaxAge = new TextBox();
            labelMinAge = new Label();
            buttonEditProfile = new Button();
            buttonSaveChanges = new Button();
            buttonCancel = new Button();
            pictureBoxProfile = new PictureBox();
            buttonUploadProfilePicture = new Button();
            buttonRemoveProfilePicture = new Button();
            buttonGoBack = new Button();
            buttonSettings = new Button();
            labelProfileError = new Label();
            comboGender = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxProfile).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.Location = new Point(487, 44);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(177, 46);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "MyProfile";
            labelTitle.Click += label1_Click;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label.ForeColor = Color.Black;
            label.Location = new Point(54, 188);
            label.Name = "label";
            label.Size = new Size(67, 25);
            label.TabIndex = 1;
            label.Text = "Name:";
            // 
            // textName
            // 
            textName.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textName.Location = new Point(191, 188);
            textName.Name = "textName";
            textName.ReadOnly = true;
            textName.Size = new Size(413, 31);
            textName.TabIndex = 2;
            textName.TextChanged += textName_TextChanged;
            // 
            // labelAge
            // 
            labelAge.AutoSize = true;
            labelAge.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAge.Location = new Point(55, 234);
            labelAge.Name = "labelAge";
            labelAge.Size = new Size(51, 25);
            labelAge.TabIndex = 3;
            labelAge.Text = "Age:";
            labelAge.Click += labelAge_Click;
            // 
            // labelGender
            // 
            labelGender.AutoSize = true;
            labelGender.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelGender.Location = new Point(55, 278);
            labelGender.Name = "labelGender";
            labelGender.Size = new Size(80, 25);
            labelGender.TabIndex = 4;
            labelGender.Text = "Gender:";
            // 
            // labelLocation
            // 
            labelLocation.AutoSize = true;
            labelLocation.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLocation.Location = new Point(54, 320);
            labelLocation.Name = "labelLocation";
            labelLocation.Size = new Size(95, 25);
            labelLocation.TabIndex = 5;
            labelLocation.Text = "Location: ";
            labelLocation.Click += label3_Click;
            // 
            // textLocation
            // 
            textLocation.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textLocation.Location = new Point(191, 321);
            textLocation.Name = "textLocation";
            textLocation.ReadOnly = true;
            textLocation.Size = new Size(288, 31);
            textLocation.TabIndex = 8;
            textLocation.TextChanged += textBox3_TextChanged;
            // 
            // textAge
            // 
            textAge.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textAge.Location = new Point(191, 231);
            textAge.MaxLength = 3;
            textAge.Name = "textAge";
            textAge.ReadOnly = true;
            textAge.Size = new Size(100, 31);
            textAge.TabIndex = 6;
            // 
            // lablInterests
            // 
            lablInterests.AutoSize = true;
            lablInterests.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lablInterests.Location = new Point(54, 366);
            lablInterests.Name = "lablInterests";
            lablInterests.Size = new Size(91, 25);
            lablInterests.TabIndex = 9;
            lablInterests.Text = "Interests:";
            // 
            // labelBio
            // 
            labelBio.AutoSize = true;
            labelBio.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelBio.Location = new Point(55, 413);
            labelBio.Name = "labelBio";
            labelBio.Size = new Size(101, 25);
            labelBio.TabIndex = 10;
            labelBio.Text = "About me:";
            labelBio.Click += label2_Click;
            // 
            // labelAgePreferences
            // 
            labelAgePreferences.AutoSize = true;
            labelAgePreferences.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAgePreferences.Location = new Point(54, 516);
            labelAgePreferences.Name = "labelAgePreferences";
            labelAgePreferences.Size = new Size(156, 25);
            labelAgePreferences.TabIndex = 11;
            labelAgePreferences.Text = "Age Preferences:";
            // 
            // labelMaxAge
            // 
            labelMaxAge.AutoSize = true;
            labelMaxAge.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMaxAge.Location = new Point(290, 552);
            labelMaxAge.Name = "labelMaxAge";
            labelMaxAge.Size = new Size(123, 23);
            labelMaxAge.TabIndex = 13;
            labelMaxAge.Text = "Maximum Age";
            labelMaxAge.Click += labelMaxAge_Click;
            // 
            // textInterests
            // 
            textInterests.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textInterests.Location = new Point(191, 367);
            textInterests.MaxLength = 500;
            textInterests.Name = "textInterests";
            textInterests.ReadOnly = true;
            textInterests.Size = new Size(413, 31);
            textInterests.TabIndex = 14;
            // 
            // textBio
            // 
            textBio.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBio.Location = new Point(191, 413);
            textBio.MaxLength = 1000;
            textBio.Multiline = true;
            textBio.Name = "textBio";
            textBio.ReadOnly = true;
            textBio.ScrollBars = ScrollBars.Vertical;
            textBio.Size = new Size(413, 90);
            textBio.TabIndex = 15;
            // 
            // textMinAge
            // 
            textMinAge.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textMinAge.Location = new Point(54, 578);
            textMinAge.MaxLength = 3;
            textMinAge.Name = "textMinAge";
            textMinAge.ReadOnly = true;
            textMinAge.Size = new Size(100, 31);
            textMinAge.TabIndex = 16;
            // 
            // textMaxAge
            // 
            textMaxAge.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textMaxAge.Location = new Point(292, 578);
            textMaxAge.MaxLength = 3;
            textMaxAge.Name = "textMaxAge";
            textMaxAge.ReadOnly = true;
            textMaxAge.Size = new Size(100, 31);
            textMaxAge.TabIndex = 16;
            textMaxAge.TextChanged += textMaxAge_TextChanged;
            // 
            // labelMinAge
            // 
            labelMinAge.AutoSize = true;
            labelMinAge.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            labelMinAge.Location = new Point(55, 551);
            labelMinAge.Name = "labelMinAge";
            labelMinAge.Size = new Size(119, 23);
            labelMinAge.TabIndex = 18;
            labelMinAge.Text = "Minimum Age";
            // 
            // buttonEditProfile
            // 
            buttonEditProfile.BackColor = Color.LightBlue;
            buttonEditProfile.FlatStyle = FlatStyle.Flat;
            buttonEditProfile.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonEditProfile.Location = new Point(54, 666);
            buttonEditProfile.Name = "buttonEditProfile";
            buttonEditProfile.Size = new Size(177, 34);
            buttonEditProfile.TabIndex = 19;
            buttonEditProfile.Text = "Edit Profile";
            buttonEditProfile.UseVisualStyleBackColor = false;
            buttonEditProfile.Click += buttonEditProfile_Click;
            // 
            // buttonSaveChanges
            // 
            buttonSaveChanges.BackColor = Color.LightBlue;
            buttonSaveChanges.FlatStyle = FlatStyle.Flat;
            buttonSaveChanges.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSaveChanges.Location = new Point(290, 666);
            buttonSaveChanges.Name = "buttonSaveChanges";
            buttonSaveChanges.Size = new Size(177, 34);
            buttonSaveChanges.TabIndex = 19;
            buttonSaveChanges.Text = "Save Changes";
            buttonSaveChanges.UseVisualStyleBackColor = false;
            buttonSaveChanges.Visible = false;
            buttonSaveChanges.Click += buttonSaveChanges_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.BackColor = Color.LightBlue;
            buttonCancel.FlatStyle = FlatStyle.Flat;
            buttonCancel.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCancel.Location = new Point(529, 666);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(177, 34);
            buttonCancel.TabIndex = 19;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = false;
            buttonCancel.Visible = false;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // pictureBoxProfile
            // 
            pictureBoxProfile.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxProfile.Location = new Point(837, 107);
            pictureBoxProfile.Name = "pictureBoxProfile";
            pictureBoxProfile.Size = new Size(275, 275);
            pictureBoxProfile.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxProfile.TabIndex = 20;
            pictureBoxProfile.TabStop = false;
            // 
            // buttonUploadProfilePicture
            // 
            buttonUploadProfilePicture.BackColor = Color.LightCyan;
            buttonUploadProfilePicture.Enabled = false;
            buttonUploadProfilePicture.FlatStyle = FlatStyle.Flat;
            buttonUploadProfilePicture.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonUploadProfilePicture.Location = new Point(885, 399);
            buttonUploadProfilePicture.Name = "buttonUploadProfilePicture";
            buttonUploadProfilePicture.Size = new Size(177, 34);
            buttonUploadProfilePicture.TabIndex = 19;
            buttonUploadProfilePicture.Text = "Upload Picture ";
            buttonUploadProfilePicture.UseVisualStyleBackColor = false;
            buttonUploadProfilePicture.Click += buttonUploadProfilePicture_Click;
            // 
            // buttonRemoveProfilePicture
            // 
            buttonRemoveProfilePicture.FlatStyle = FlatStyle.Flat;
            buttonRemoveProfilePicture.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRemoveProfilePicture.Location = new Point(885, 439);
            buttonRemoveProfilePicture.Name = "buttonRemoveProfilePicture";
            buttonRemoveProfilePicture.Size = new Size(177, 34);
            buttonRemoveProfilePicture.TabIndex = 19;
            buttonRemoveProfilePicture.Text = "Remove Picture";
            buttonRemoveProfilePicture.UseVisualStyleBackColor = true;
            buttonRemoveProfilePicture.Visible = false;
            buttonRemoveProfilePicture.Click += buttonRemoveProfilePicture_Click;
            // 
            // buttonGoBack
            // 
            buttonGoBack.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBack.Location = new Point(55, 12);
            buttonGoBack.Name = "buttonGoBack";
            buttonGoBack.Size = new Size(177, 34);
            buttonGoBack.TabIndex = 19;
            buttonGoBack.Text = "Go Back";
            buttonGoBack.UseVisualStyleBackColor = true;
            buttonGoBack.Click += buttonGoBack_Click;
            // 
            // buttonSettings
            // 
            buttonSettings.BackColor = Color.RosyBrown;
            buttonSettings.FlatStyle = FlatStyle.Flat;
            buttonSettings.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSettings.Location = new Point(979, 12);
            buttonSettings.Name = "buttonSettings";
            buttonSettings.Size = new Size(177, 34);
            buttonSettings.TabIndex = 19;
            buttonSettings.Text = "⚙ Settings";
            buttonSettings.UseVisualStyleBackColor = false;
            buttonSettings.Click += buttonSettings_Click;
            // 
            // labelProfileError
            // 
            labelProfileError.AutoSize = true;
            labelProfileError.Location = new Point(54, 627);
            labelProfileError.Name = "labelProfileError";
            labelProfileError.Size = new Size(0, 20);
            labelProfileError.TabIndex = 21;
            labelProfileError.Visible = false;
            // 
            // comboGender
            // 
            comboGender.DropDownStyle = ComboBoxStyle.DropDownList;
            comboGender.Enabled = false;
            comboGender.FormattingEnabled = true;
            comboGender.Items.AddRange(new object[] { "Male", "Female", "Other", "Prefer not to say" });
            comboGender.Location = new Point(191, 278);
            comboGender.Name = "comboGender";
            comboGender.Size = new Size(180, 28);
            comboGender.TabIndex = 22;
            // 
            // ProfileForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1168, 732);
            Controls.Add(comboGender);
            Controls.Add(labelProfileError);
            Controls.Add(buttonSettings);
            Controls.Add(buttonGoBack);
            Controls.Add(buttonRemoveProfilePicture);
            Controls.Add(buttonUploadProfilePicture);
            Controls.Add(pictureBoxProfile);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSaveChanges);
            Controls.Add(buttonEditProfile);
            Controls.Add(labelMinAge);
            Controls.Add(textMaxAge);
            Controls.Add(textMinAge);
            Controls.Add(textBio);
            Controls.Add(textInterests);
            Controls.Add(labelMaxAge);
            Controls.Add(labelAgePreferences);
            Controls.Add(labelBio);
            Controls.Add(lablInterests);
            Controls.Add(textLocation);
            Controls.Add(textAge);
            Controls.Add(labelLocation);
            Controls.Add(labelGender);
            Controls.Add(labelAge);
            Controls.Add(textName);
            Controls.Add(label);
            Controls.Add(labelTitle);
            Name = "ProfileForm";
            Text = "My Profile - DateConnect";
            ((System.ComponentModel.ISupportInitialize)pictureBoxProfile).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label label;
        private TextBox textName;
        private Label labelAge;
        private Label labelGender;
        private Label labelLocation;
        private TextBox textLocation;
        private TextBox textAge;
        private Label lablInterests;
        private Label labelBio;
        private Label labelAgePreferences;
        private Label labelMaxAge;
        private TextBox textInterests;
        private TextBox textBio;
        private TextBox textMinAge;
        private TextBox textMaxAge;
        private Label labelMinAge;
        private Button buttonEditProfile;
        private Button buttonSaveChanges;
        private Button buttonCancel;
        private PictureBox pictureBoxProfile;
        private Button buttonUploadProfilePicture;
        private Button buttonRemoveProfilePicture;
        private Button buttonGoBack;
        private Button buttonSettings;
        private Label labelProfileError;
        private ComboBox comboGender;
    }
}