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
            components = new System.ComponentModel.Container();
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
            labelPreferredGender = new Label();
            checkedListBoxPreferredGender = new CheckedListBox();
            buttonEditProfile = new Button();
            buttonSaveChanges = new Button();
            buttonCancel = new Button();
            pictureBoxProfile = new PictureBox();
            buttonUploadProfilePicture = new Button();
            buttonRemoveProfilePicture = new Button();
            labelProfileError = new Label();
            comboGender = new ComboBox();
            panel1 = new Panel();
            panel2 = new Panel();
            panelBanner = new SmoothPanel();
            labelTitle = new Label();
            buttonGoBack = new Button();
            buttonSettings = new Button();
            buttonAddPhoto = new Button();
            labelMyPhotos = new Label();
            flowLayoutPanelPhotos = new FlowLayoutPanel();
            contextMenuStripPhoto = new ContextMenuStrip(components);
            deletePhotoToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)pictureBoxProfile).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panelBanner.SuspendLayout();
            contextMenuStripPhoto.SuspendLayout();
            SuspendLayout();
            // 
            // label
            // 
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label.ForeColor = Color.Black;
            label.Location = new Point(19, 22);
            label.Name = "label";
            label.Size = new Size(67, 25);
            label.TabIndex = 1;
            label.Text = "Name:";
            // 
            // textName
            // 
            textName.BackColor = Color.White;
            textName.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textName.Location = new Point(128, 19);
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
            labelAge.Location = new Point(19, 78);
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
            labelGender.Location = new Point(19, 130);
            labelGender.Name = "labelGender";
            labelGender.Size = new Size(80, 25);
            labelGender.TabIndex = 4;
            labelGender.Text = "Gender:";
            // 
            // labelLocation
            // 
            labelLocation.AutoSize = true;
            labelLocation.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLocation.Location = new Point(19, 185);
            labelLocation.Name = "labelLocation";
            labelLocation.Size = new Size(95, 25);
            labelLocation.TabIndex = 5;
            labelLocation.Text = "Location: ";
            labelLocation.Click += label3_Click;
            // 
            // textLocation
            // 
            textLocation.BackColor = Color.White;
            textLocation.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textLocation.Location = new Point(128, 182);
            textLocation.Name = "textLocation";
            textLocation.ReadOnly = true;
            textLocation.Size = new Size(288, 31);
            textLocation.TabIndex = 8;
            textLocation.TextChanged += textBox3_TextChanged;
            // 
            // textAge
            // 
            textAge.BackColor = Color.White;
            textAge.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textAge.Location = new Point(128, 75);
            textAge.MaxLength = 3;
            textAge.Name = "textAge";
            textAge.ReadOnly = true;
            textAge.Size = new Size(132, 31);
            textAge.TabIndex = 6;
            // 
            // lablInterests
            // 
            lablInterests.AutoSize = true;
            lablInterests.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lablInterests.Location = new Point(14, 241);
            lablInterests.Name = "lablInterests";
            lablInterests.Size = new Size(91, 25);
            lablInterests.TabIndex = 9;
            lablInterests.Text = "Interests:";
            // 
            // labelBio
            // 
            labelBio.AutoSize = true;
            labelBio.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelBio.Location = new Point(19, 299);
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
            labelAgePreferences.Location = new Point(24, 19);
            labelAgePreferences.Name = "labelAgePreferences";
            labelAgePreferences.Size = new Size(156, 25);
            labelAgePreferences.TabIndex = 11;
            labelAgePreferences.Text = "Age Preferences:";
            // 
            // labelMaxAge
            // 
            labelMaxAge.AutoSize = true;
            labelMaxAge.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMaxAge.Location = new Point(24, 146);
            labelMaxAge.Name = "labelMaxAge";
            labelMaxAge.Size = new Size(123, 23);
            labelMaxAge.TabIndex = 13;
            labelMaxAge.Text = "Maximum Age";
            labelMaxAge.Click += labelMaxAge_Click;
            // 
            // textInterests
            // 
            textInterests.BackColor = Color.White;
            textInterests.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textInterests.Location = new Point(128, 238);
            textInterests.MaxLength = 500;
            textInterests.Name = "textInterests";
            textInterests.ReadOnly = true;
            textInterests.Size = new Size(413, 31);
            textInterests.TabIndex = 14;
            textInterests.TextChanged += textInterests_TextChanged;
            // 
            // textBio
            // 
            textBio.BackColor = Color.White;
            textBio.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBio.Location = new Point(128, 296);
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
            textMinAge.BackColor = Color.White;
            textMinAge.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textMinAge.Location = new Point(24, 95);
            textMinAge.MaxLength = 3;
            textMinAge.Name = "textMinAge";
            textMinAge.ReadOnly = true;
            textMinAge.Size = new Size(136, 31);
            textMinAge.TabIndex = 16;
            // 
            // textMaxAge
            // 
            textMaxAge.BackColor = Color.White;
            textMaxAge.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textMaxAge.Location = new Point(24, 182);
            textMaxAge.MaxLength = 3;
            textMaxAge.Name = "textMaxAge";
            textMaxAge.ReadOnly = true;
            textMaxAge.Size = new Size(136, 31);
            textMaxAge.TabIndex = 16;
            textMaxAge.TextChanged += textMaxAge_TextChanged;
            // 
            // labelMinAge
            // 
            labelMinAge.AutoSize = true;
            labelMinAge.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            labelMinAge.Location = new Point(24, 58);
            labelMinAge.Name = "labelMinAge";
            labelMinAge.Size = new Size(119, 23);
            labelMinAge.TabIndex = 18;
            labelMinAge.Text = "Minimum Age";
            // 
            // buttonEditProfile
            // 
            buttonEditProfile.Anchor = AnchorStyles.Top;
            buttonEditProfile.BackColor = Color.Pink;
            buttonEditProfile.FlatStyle = FlatStyle.Flat;
            buttonEditProfile.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonEditProfile.Location = new Point(318, 814);
            buttonEditProfile.Name = "buttonEditProfile";
            buttonEditProfile.Size = new Size(177, 34);
            buttonEditProfile.TabIndex = 19;
            buttonEditProfile.Text = "Edit Profile";
            buttonEditProfile.UseVisualStyleBackColor = false;
            buttonEditProfile.Click += buttonEditProfile_Click;
            // 
            // buttonSaveChanges
            // 
            buttonSaveChanges.Anchor = AnchorStyles.Top;
            buttonSaveChanges.BackColor = Color.Pink;
            buttonSaveChanges.FlatStyle = FlatStyle.Flat;
            buttonSaveChanges.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSaveChanges.Location = new Point(710, 814);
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
            buttonCancel.Anchor = AnchorStyles.Top;
            buttonCancel.BackColor = Color.Pink;
            buttonCancel.FlatStyle = FlatStyle.Flat;
            buttonCancel.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCancel.Location = new Point(941, 814);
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
            pictureBoxProfile.Anchor = AnchorStyles.Top;
            pictureBoxProfile.BackColor = Color.White;
            pictureBoxProfile.BackgroundImage = Properties.Resources.profile_placeholder;
            pictureBoxProfile.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBoxProfile.Location = new Point(35, 125);
            pictureBoxProfile.Name = "pictureBoxProfile";
            pictureBoxProfile.Padding = new Padding(5);
            pictureBoxProfile.Size = new Size(212, 212);
            pictureBoxProfile.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxProfile.TabIndex = 20;
            pictureBoxProfile.TabStop = false;
            pictureBoxProfile.Click += pictureBoxProfile_Click;
            // 
            // buttonUploadProfilePicture
            // 
            buttonUploadProfilePicture.Anchor = AnchorStyles.Top;
            buttonUploadProfilePicture.BackColor = Color.Pink;
            buttonUploadProfilePicture.Enabled = false;
            buttonUploadProfilePicture.FlatStyle = FlatStyle.Flat;
            buttonUploadProfilePicture.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonUploadProfilePicture.Location = new Point(361, 261);
            buttonUploadProfilePicture.Name = "buttonUploadProfilePicture";
            buttonUploadProfilePicture.Size = new Size(177, 34);
            buttonUploadProfilePicture.TabIndex = 19;
            buttonUploadProfilePicture.Text = "Upload Picture ";
            buttonUploadProfilePicture.UseVisualStyleBackColor = false;
            buttonUploadProfilePicture.Click += buttonUploadProfilePicture_Click;
            // 
            // buttonRemoveProfilePicture
            // 
            buttonRemoveProfilePicture.Anchor = AnchorStyles.Top;
            buttonRemoveProfilePicture.BackColor = Color.Pink;
            buttonRemoveProfilePicture.FlatStyle = FlatStyle.Flat;
            buttonRemoveProfilePicture.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRemoveProfilePicture.ForeColor = Color.Black;
            buttonRemoveProfilePicture.Location = new Point(614, 261);
            buttonRemoveProfilePicture.Name = "buttonRemoveProfilePicture";
            buttonRemoveProfilePicture.Size = new Size(177, 34);
            buttonRemoveProfilePicture.TabIndex = 19;
            buttonRemoveProfilePicture.Text = "Remove Picture";
            buttonRemoveProfilePicture.UseVisualStyleBackColor = false;
            buttonRemoveProfilePicture.Visible = false;
            buttonRemoveProfilePicture.Click += buttonRemoveProfilePicture_Click;
            // 
            // labelProfileError
            // 
            labelProfileError.Anchor = AnchorStyles.Top;
            labelProfileError.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelProfileError.ForeColor = Color.Firebrick;
            labelProfileError.Location = new Point(35, 780);
            labelProfileError.Name = "labelProfileError";
            labelProfileError.Size = new Size(575, 22);
            labelProfileError.TabIndex = 26;
            // 
            // comboGender
            // 
            comboGender.BackColor = Color.White;
            comboGender.DropDownStyle = ComboBoxStyle.DropDownList;
            comboGender.Enabled = false;
            comboGender.FormattingEnabled = true;
            comboGender.Items.AddRange(new object[] { "Male", "Female", "Other", "Prefer not to say" });
            comboGender.Location = new Point(128, 131);
            comboGender.Name = "comboGender";
            comboGender.Size = new Size(180, 28);
            comboGender.TabIndex = 22;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top;
            panel1.BackColor = Color.Wheat;
            panel1.Controls.Add(textBio);
            panel1.Controls.Add(labelBio);
            panel1.Controls.Add(textInterests);
            panel1.Controls.Add(comboGender);
            panel1.Controls.Add(lablInterests);
            panel1.Controls.Add(textLocation);
            panel1.Controls.Add(labelLocation);
            panel1.Controls.Add(labelGender);
            panel1.Controls.Add(textAge);
            panel1.Controls.Add(labelAge);
            panel1.Controls.Add(label);
            panel1.Controls.Add(textName);
            panel1.Location = new Point(35, 368);
            panel1.Name = "panel1";
            panel1.Size = new Size(575, 405);
            panel1.TabIndex = 24;
            // 
            // labelPreferredGender
            // 
            labelPreferredGender.AutoSize = true;
            labelPreferredGender.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            labelPreferredGender.Location = new Point(24, 230);
            labelPreferredGender.Name = "labelPreferredGender";
            labelPreferredGender.Size = new Size(160, 25);
            labelPreferredGender.TabIndex = 19;
            labelPreferredGender.Text = "Gender Preference:";
            // 
            // checkedListBoxPreferredGender
            // 
            checkedListBoxPreferredGender.BackColor = Color.White;
            checkedListBoxPreferredGender.CheckOnClick = true;
            checkedListBoxPreferredGender.Enabled = false;
            checkedListBoxPreferredGender.Font = new Font("Segoe UI", 10F);
            checkedListBoxPreferredGender.FormattingEnabled = true;
            checkedListBoxPreferredGender.Items.AddRange(new object[] {"Male", "Female", "Other", "Prefer not to say" });
            checkedListBoxPreferredGender.Location = new Point(24, 265);
            checkedListBoxPreferredGender.Name = "checkedListBoxPreferredGender";
            checkedListBoxPreferredGender.Size = new Size(250, 112);
            checkedListBoxPreferredGender.TabIndex = 20;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top;
            panel2.BackColor = Color.Wheat;
            panel2.Controls.Add(labelAgePreferences);
            panel2.Controls.Add(labelMinAge);
            panel2.Controls.Add(labelMaxAge);
            panel2.Controls.Add(textMinAge);
            panel2.Controls.Add(textMaxAge);
            panel2.Controls.Add(labelPreferredGender);
            panel2.Controls.Add(checkedListBoxPreferredGender);
            panel2.Location = new Point(669, 368);
            panel2.Name = "panel2";
            panel2.Size = new Size(300, 400);
            panel2.TabIndex = 25;
            // 
            // panelBanner
            // 
            panelBanner.BackgroundImage = Properties.Resources.waves;
            panelBanner.BackgroundImageLayout = ImageLayout.Stretch;
            panelBanner.Controls.Add(labelTitle);
            panelBanner.Controls.Add(buttonGoBack);
            panelBanner.Controls.Add(buttonSettings);
            panelBanner.Dock = DockStyle.Top;
            panelBanner.Location = new Point(0, 0);
            panelBanner.Name = "panelBanner";
            panelBanner.Size = new Size(1168, 220);
            panelBanner.TabIndex = 26;
            // 
            // labelTitle
            // 
            labelTitle.Anchor = AnchorStyles.Top;
            labelTitle.AutoSize = true;
            labelTitle.BackColor = Color.Transparent;
            labelTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(494, 38);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(203, 50);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "My Profile";
            // 
            // buttonGoBack
            // 
            buttonGoBack.BackColor = Color.Moccasin;
            buttonGoBack.FlatAppearance.BorderColor = Color.Black;
            buttonGoBack.FlatStyle = FlatStyle.Flat;
            buttonGoBack.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBack.ForeColor = Color.Black;
            buttonGoBack.Location = new Point(20, 14);
            buttonGoBack.Name = "buttonGoBack";
            buttonGoBack.Size = new Size(130, 35);
            buttonGoBack.TabIndex = 1;
            buttonGoBack.Text = "← Go Back";
            buttonGoBack.UseVisualStyleBackColor = false;
            buttonGoBack.Click += buttonGoBack_Click;
            // 
            // buttonSettings
            // 
            buttonSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSettings.BackColor = Color.Moccasin;
            buttonSettings.FlatAppearance.BorderColor = Color.Black;
            buttonSettings.FlatStyle = FlatStyle.Flat;
            buttonSettings.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSettings.ForeColor = Color.Black;
            buttonSettings.Location = new Point(1018, 14);
            buttonSettings.Name = "buttonSettings";
            buttonSettings.Size = new Size(130, 35);
            buttonSettings.TabIndex = 2;
            buttonSettings.Text = "⚙ Settings";
            buttonSettings.UseVisualStyleBackColor = false;
            buttonSettings.Click += buttonSettings_Click;
            // 
            // buttonAddPhoto
            // 
            buttonAddPhoto.Anchor = AnchorStyles.Top;
            buttonAddPhoto.BackColor = Color.Pink;
            buttonAddPhoto.FlatStyle = FlatStyle.Flat;
            buttonAddPhoto.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAddPhoto.Location = new Point(80, 814);
            buttonAddPhoto.Name = "buttonAddPhoto";
            buttonAddPhoto.Size = new Size(177, 34);
            buttonAddPhoto.TabIndex = 27;
            buttonAddPhoto.Text = "+ Add Photo";
            buttonAddPhoto.UseVisualStyleBackColor = false;
            buttonAddPhoto.Click += buttonAddPhoto_Click;
            // 
            // labelMyPhotos
            // 
            labelMyPhotos.Anchor = AnchorStyles.Top;
            labelMyPhotos.AutoSize = true;
            labelMyPhotos.BackColor = Color.Transparent;
            labelMyPhotos.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMyPhotos.ForeColor = Color.FromArgb(113, 43, 19);
            labelMyPhotos.Location = new Point(514, 885);
            labelMyPhotos.Name = "labelMyPhotos";
            labelMyPhotos.Size = new Size(145, 28);
            labelMyPhotos.TabIndex = 28;
            labelMyPhotos.Text = "My Photos (0)";
            // 
            // flowLayoutPanelPhotos
            // 
            flowLayoutPanelPhotos.Anchor = AnchorStyles.Top;
            flowLayoutPanelPhotos.AutoSize = true;
            flowLayoutPanelPhotos.BackColor = Color.Wheat;
            flowLayoutPanelPhotos.Location = new Point(35, 935);
            flowLayoutPanelPhotos.MaximumSize = new Size(1098, 0);
            flowLayoutPanelPhotos.Name = "flowLayoutPanelPhotos";
            flowLayoutPanelPhotos.Size = new Size(1098, 100);
            flowLayoutPanelPhotos.TabIndex = 29;
            // 
            // contextMenuStripPhoto
            // 
            contextMenuStripPhoto.BackColor = Color.White;
            contextMenuStripPhoto.ImageScalingSize = new Size(20, 20);
            contextMenuStripPhoto.Items.AddRange(new ToolStripItem[] { deletePhotoToolStripMenuItem });
            contextMenuStripPhoto.Name = "contextMenuStripPhoto";
            contextMenuStripPhoto.ShowImageMargin = false;
            contextMenuStripPhoto.Size = new Size(186, 66);
            // 
            // deletePhotoToolStripMenuItem
            // 
            deletePhotoToolStripMenuItem.BackColor = Color.FromArgb(253, 232, 232);
            deletePhotoToolStripMenuItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            deletePhotoToolStripMenuItem.ForeColor = Color.Firebrick;
            deletePhotoToolStripMenuItem.Name = "deletePhotoToolStripMenuItem";
            deletePhotoToolStripMenuItem.Padding = new Padding(0, 6, 0, 6);
            deletePhotoToolStripMenuItem.Size = new Size(185, 34);
            deletePhotoToolStripMenuItem.Text = " Delete photo";
            deletePhotoToolStripMenuItem.Click += deletePhotoToolStripMenuItem_Click;
            // 
            // ProfileForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.LightGoldenrodYellow;
            ClientSize = new Size(1168, 1055);
            Controls.Add(flowLayoutPanelPhotos);
            Controls.Add(labelMyPhotos);
            Controls.Add(buttonAddPhoto);
            Controls.Add(panel2);
            Controls.Add(pictureBoxProfile);
            Controls.Add(labelProfileError);
            Controls.Add(buttonRemoveProfilePicture);
            Controls.Add(buttonUploadProfilePicture);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSaveChanges);
            Controls.Add(buttonEditProfile);
            Controls.Add(panel1);
            Controls.Add(panelBanner);
            ForeColor = Color.Black;
            MinimumSize = new Size(1000, 700);
            Name = "ProfileForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "My Profile - DateConnect";
            ((System.ComponentModel.ISupportInitialize)pictureBoxProfile).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panelBanner.ResumeLayout(false);
            panelBanner.PerformLayout();
            contextMenuStripPhoto.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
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
        private Label labelPreferredGender;
        private CheckedListBox checkedListBoxPreferredGender;
        private Label labelMinAge;
        private Button buttonEditProfile;
        private Button buttonSaveChanges;
        private Button buttonCancel;
        private PictureBox pictureBoxProfile;
        private Button buttonUploadProfilePicture;
        private Button buttonRemoveProfilePicture;
        private Label labelProfileError;
        private ComboBox comboGender;
        private Panel panel1;
        private Panel panel2;
        private SmoothPanel panelBanner;
        private Label labelTitle;
        private Button buttonGoBack;
        private Button buttonSettings;
        private Button buttonAddPhoto;
        private Label labelMyPhotos;
        private FlowLayoutPanel flowLayoutPanelPhotos;
        private ContextMenuStrip contextMenuStripPhoto;
        private ToolStripMenuItem deletePhotoToolStripMenuItem;
    }
}