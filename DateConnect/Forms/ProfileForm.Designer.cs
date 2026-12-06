namespace DateConnect
{
    partial class ProfileForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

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
            textInterests = new TextBox();
            textBio = new TextBox();
            textMinAge = new TextBox();
            textMaxAge = new TextBox();
            labelMinAge = new Label();
            buttonEditProfile = new RoundedButton();
            buttonSaveChanges = new RoundedButton();
            buttonCancel = new RoundedButton();
            pictureBoxProfile = new PictureBox();
            buttonUploadProfilePicture = new RoundedButton();
            buttonRemoveProfilePicture = new RoundedButton();
            labelProfileError = new Label();
            comboGender = new ComboBox();
            roundedPanelPersonal = new RoundedPanel();
            roundedPanelAbout = new RoundedPanel();
            panelBanner = new SmoothPanel();
            labelTitle = new Label();
            buttonGoBack = new RoundedButton();
            buttonSettings = new RoundedButton();
            buttonAddPhoto = new RoundedButton();
            labelMyPhotos = new Label();
            flowLayoutPanelPhotos = new FlowLayoutPanel();
            contextMenuStripPhoto = new ContextMenuStrip(components);
            deletePhotoToolStripMenuItem = new ToolStripMenuItem();
            panelHeader = new Panel();
            panelIdentity = new Panel();
            labelDisplayName = new Label();
            labelDisplayLocationIcon = new Label();
            labelDisplayLocation = new Label();
            textGender = new TextBox();
            roundedPanelPersonalIcon = new RoundedPanel();
            labelPersonalIcon = new Label();
            labelPersonalTitle = new Label();
            panelPersonalLine = new Panel();
            panelNameLine = new Panel();
            panelAgeLine = new Panel();
            panelGenderLine = new Panel();
            roundedPanelPreferencesIcon = new RoundedPanel();
            labelPreferencesIcon = new Label();
            labelPreferencesTitle = new Label();
            panelPreferencesLine = new Panel();
            roundedPanelAboutIcon = new RoundedPanel();
            labelAboutIcon = new Label();
            labelAboutTitle = new Label();
            panelAboutLine = new Panel();
            roundedPanelBioBox = new RoundedPanel();
            flowLayoutPanelInterests = new FlowLayoutPanel();
            roundedPanelPhotos = new RoundedPanel();
            roundedPanelPhotosIcon = new RoundedPanel();
            labelPhotosIcon = new Label();
            panelPhotosLine = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBoxProfile).BeginInit();
            panelHeader.SuspendLayout();
            panelIdentity.SuspendLayout();
            roundedPanelPersonal.SuspendLayout();
            roundedPanelAbout.SuspendLayout();
            roundedPanelBioBox.SuspendLayout();
            roundedPanelPhotos.SuspendLayout();
            roundedPanelPersonalIcon.SuspendLayout();
            roundedPanelPreferencesIcon.SuspendLayout();
            roundedPanelAboutIcon.SuspendLayout();
            roundedPanelPhotosIcon.SuspendLayout();
            contextMenuStripPhoto.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(128, 0, 32);
            panelHeader.Controls.Add(labelTitle);
            panelHeader.Controls.Add(buttonGoBack);
            panelHeader.Controls.Add(buttonSettings);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1168, 60);
            // 
            // labelTitle
            // 
            labelTitle.Anchor = AnchorStyles.Top;
            labelTitle.BackColor = Color.Transparent;
            labelTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(434, 8);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(300, 44);
            labelTitle.Text = "My profile";
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonGoBack
            // 
            buttonGoBack.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            buttonGoBack.BackColor = Color.FromArgb(128, 0, 32);
            buttonGoBack.BorderColor = Color.FromArgb(196, 120, 140);
            buttonGoBack.BorderThickness = 1;
            buttonGoBack.CornerRadius = 10;
            buttonGoBack.Cursor = Cursors.Hand;
            buttonGoBack.FlatStyle = FlatStyle.Flat;
            buttonGoBack.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBack.ForeColor = Color.FromArgb(255, 255, 255);
            buttonGoBack.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonGoBack.IconText = "\uE72B";
            buttonGoBack.Location = new Point(20, 10);
            buttonGoBack.Name = "buttonGoBack";
            buttonGoBack.Size = new Size(150, 40);
            buttonGoBack.Text = "Go back";
            buttonGoBack.UseVisualStyleBackColor = false;
            buttonGoBack.Click += buttonGoBack_Click;
            // 
            // buttonSettings
            // 
            buttonSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSettings.BackColor = Color.FromArgb(128, 0, 32);
            buttonSettings.BorderColor = Color.FromArgb(196, 120, 140);
            buttonSettings.BorderThickness = 1;
            buttonSettings.CornerRadius = 10;
            buttonSettings.Cursor = Cursors.Hand;
            buttonSettings.FlatStyle = FlatStyle.Flat;
            buttonSettings.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSettings.ForeColor = Color.FromArgb(255, 255, 255);
            buttonSettings.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonSettings.IconText = "\uE713";
            buttonSettings.Location = new Point(998, 10);
            buttonSettings.Name = "buttonSettings";
            buttonSettings.Size = new Size(150, 40);
            buttonSettings.Text = "Settings";
            buttonSettings.UseVisualStyleBackColor = false;
            buttonSettings.Click += buttonSettings_Click;
            // 
            // panelBanner
            // 
            panelBanner.BackColor = Color.FromArgb(128, 0, 32);
            panelBanner.Dock = DockStyle.Top;
            panelBanner.Name = "panelBanner";
            panelBanner.Size = new Size(1168, 130);
            panelBanner.Paint += PanelBanner_Paint;
            panelBanner.Resize += PanelBanner_Resize;
            // 
            // pictureBoxProfile
            // 
            pictureBoxProfile.Anchor = AnchorStyles.Top;
            pictureBoxProfile.BackColor = Color.White;
            pictureBoxProfile.Location = new Point(56, 116);
            pictureBoxProfile.Name = "pictureBoxProfile";
            pictureBoxProfile.Padding = new Padding(6);
            pictureBoxProfile.Size = new Size(148, 148);
            pictureBoxProfile.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxProfile.TabStop = false;
            pictureBoxProfile.Paint += PictureBoxProfile_Paint;
            // 
            // panelIdentity
            // 
            panelIdentity.BackColor = Color.FromArgb(255, 248, 245);
            panelIdentity.Controls.Add(labelDisplayName);
            panelIdentity.Controls.Add(labelDisplayLocationIcon);
            panelIdentity.Controls.Add(labelDisplayLocation);
            panelIdentity.Controls.Add(buttonUploadProfilePicture);
            panelIdentity.Controls.Add(buttonRemoveProfilePicture);
            panelIdentity.Controls.Add(buttonEditProfile);
            panelIdentity.Controls.Add(buttonSaveChanges);
            panelIdentity.Controls.Add(buttonCancel);
            panelIdentity.Dock = DockStyle.Top;
            panelIdentity.Name = "panelIdentity";
            panelIdentity.Size = new Size(1168, 132);
            // 
            // labelDisplayName
            // 
            labelDisplayName.Anchor = AnchorStyles.Top;
            labelDisplayName.AutoSize = true;
            labelDisplayName.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDisplayName.ForeColor = Color.FromArgb(51, 51, 51);
            labelDisplayName.Location = new Point(222, 10);
            labelDisplayName.Name = "labelDisplayName";
            labelDisplayName.Text = "";
            // 
            // labelDisplayLocationIcon
            // 
            labelDisplayLocationIcon.Anchor = AnchorStyles.Top;
            labelDisplayLocationIcon.AutoSize = true;
            labelDisplayLocationIcon.Font = new Font("Segoe MDL2 Assets", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDisplayLocationIcon.ForeColor = Color.FromArgb(107, 107, 107);
            labelDisplayLocationIcon.Location = new Point(224, 58);
            labelDisplayLocationIcon.Name = "labelDisplayLocationIcon";
            labelDisplayLocationIcon.Text = "\uE81D";
            // 
            // labelDisplayLocation
            // 
            labelDisplayLocation.Anchor = AnchorStyles.Top;
            labelDisplayLocation.AutoSize = true;
            labelDisplayLocation.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDisplayLocation.ForeColor = Color.FromArgb(107, 107, 107);
            labelDisplayLocation.Location = new Point(246, 55);
            labelDisplayLocation.Name = "labelDisplayLocation";
            labelDisplayLocation.Text = "";
            // 
            // buttonUploadProfilePicture
            // 
            buttonUploadProfilePicture.Anchor = AnchorStyles.Top;
            buttonUploadProfilePicture.BackColor = Color.FromArgb(255, 255, 255);
            buttonUploadProfilePicture.BorderColor = Color.FromArgb(128, 0, 32);
            buttonUploadProfilePicture.BorderThickness = 1;
            buttonUploadProfilePicture.CornerRadius = 10;
            buttonUploadProfilePicture.Cursor = Cursors.Hand;
            buttonUploadProfilePicture.FlatStyle = FlatStyle.Flat;
            buttonUploadProfilePicture.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonUploadProfilePicture.ForeColor = Color.FromArgb(128, 0, 32);
            buttonUploadProfilePicture.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonUploadProfilePicture.IconText = "";
            buttonUploadProfilePicture.Location = new Point(222, 88);
            buttonUploadProfilePicture.Name = "buttonUploadProfilePicture";
            buttonUploadProfilePicture.Size = new Size(170, 34);
            buttonUploadProfilePicture.Text = "Change picture";
            buttonUploadProfilePicture.UseVisualStyleBackColor = false;
            buttonUploadProfilePicture.Visible = false;
            buttonUploadProfilePicture.Click += buttonUploadProfilePicture_Click;
            // 
            // buttonRemoveProfilePicture
            // 
            buttonRemoveProfilePicture.Anchor = AnchorStyles.Top;
            buttonRemoveProfilePicture.BackColor = Color.FromArgb(255, 255, 255);
            buttonRemoveProfilePicture.BorderColor = Color.FromArgb(128, 0, 32);
            buttonRemoveProfilePicture.BorderThickness = 1;
            buttonRemoveProfilePicture.CornerRadius = 10;
            buttonRemoveProfilePicture.Cursor = Cursors.Hand;
            buttonRemoveProfilePicture.FlatStyle = FlatStyle.Flat;
            buttonRemoveProfilePicture.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRemoveProfilePicture.ForeColor = Color.FromArgb(128, 0, 32);
            buttonRemoveProfilePicture.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonRemoveProfilePicture.IconText = "";
            buttonRemoveProfilePicture.Location = new Point(402, 88);
            buttonRemoveProfilePicture.Name = "buttonRemoveProfilePicture";
            buttonRemoveProfilePicture.Size = new Size(170, 34);
            buttonRemoveProfilePicture.Text = "Remove picture";
            buttonRemoveProfilePicture.UseVisualStyleBackColor = false;
            buttonRemoveProfilePicture.Visible = false;
            buttonRemoveProfilePicture.Click += buttonRemoveProfilePicture_Click;
            // 
            // buttonEditProfile
            // 
            buttonEditProfile.Anchor = AnchorStyles.Top;
            buttonEditProfile.BackColor = Color.FromArgb(128, 0, 32);
            buttonEditProfile.BorderColor = Color.FromArgb(128, 0, 32);
            buttonEditProfile.BorderThickness = 1;
            buttonEditProfile.CornerRadius = 10;
            buttonEditProfile.Cursor = Cursors.Hand;
            buttonEditProfile.FlatStyle = FlatStyle.Flat;
            buttonEditProfile.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonEditProfile.ForeColor = Color.FromArgb(255, 255, 255);
            buttonEditProfile.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonEditProfile.IconText = "\uE70F";
            buttonEditProfile.Location = new Point(954, 26);
            buttonEditProfile.Name = "buttonEditProfile";
            buttonEditProfile.Size = new Size(180, 46);
            buttonEditProfile.Text = "Edit profile";
            buttonEditProfile.UseVisualStyleBackColor = false;
            buttonEditProfile.Click += buttonEditProfile_Click;
            // 
            // buttonSaveChanges
            // 
            buttonSaveChanges.Anchor = AnchorStyles.Top;
            buttonSaveChanges.BackColor = Color.FromArgb(128, 0, 32);
            buttonSaveChanges.BorderColor = Color.FromArgb(128, 0, 32);
            buttonSaveChanges.BorderThickness = 1;
            buttonSaveChanges.CornerRadius = 10;
            buttonSaveChanges.Cursor = Cursors.Hand;
            buttonSaveChanges.FlatStyle = FlatStyle.Flat;
            buttonSaveChanges.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSaveChanges.ForeColor = Color.FromArgb(255, 255, 255);
            buttonSaveChanges.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonSaveChanges.IconText = "";
            buttonSaveChanges.Location = new Point(954, 26);
            buttonSaveChanges.Name = "buttonSaveChanges";
            buttonSaveChanges.Size = new Size(180, 46);
            buttonSaveChanges.Text = "Save changes";
            buttonSaveChanges.UseVisualStyleBackColor = false;
            buttonSaveChanges.Visible = false;
            buttonSaveChanges.Click += buttonSaveChanges_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Anchor = AnchorStyles.Top;
            buttonCancel.BackColor = Color.FromArgb(255, 255, 255);
            buttonCancel.BorderColor = Color.FromArgb(128, 0, 32);
            buttonCancel.BorderThickness = 1;
            buttonCancel.CornerRadius = 10;
            buttonCancel.Cursor = Cursors.Hand;
            buttonCancel.FlatStyle = FlatStyle.Flat;
            buttonCancel.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCancel.ForeColor = Color.FromArgb(128, 0, 32);
            buttonCancel.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonCancel.IconText = "";
            buttonCancel.Location = new Point(762, 26);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(180, 46);
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = false;
            buttonCancel.Visible = false;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // roundedPanelPersonal
            // 
            roundedPanelPersonal.Anchor = AnchorStyles.Top;
            roundedPanelPersonal.BackColor = Color.White;
            roundedPanelPersonal.BorderColor = Color.FromArgb(229, 231, 235);
            roundedPanelPersonal.Controls.Add(roundedPanelPersonalIcon);
            roundedPanelPersonal.Controls.Add(labelPersonalTitle);
            roundedPanelPersonal.Controls.Add(panelPersonalLine);
            roundedPanelPersonal.Controls.Add(label);
            roundedPanelPersonal.Controls.Add(textName);
            roundedPanelPersonal.Controls.Add(panelNameLine);
            roundedPanelPersonal.Controls.Add(labelAge);
            roundedPanelPersonal.Controls.Add(textAge);
            roundedPanelPersonal.Controls.Add(panelAgeLine);
            roundedPanelPersonal.Controls.Add(labelGender);
            roundedPanelPersonal.Controls.Add(textGender);
            roundedPanelPersonal.Controls.Add(comboGender);
            roundedPanelPersonal.Controls.Add(panelGenderLine);
            roundedPanelPersonal.Controls.Add(labelLocation);
            roundedPanelPersonal.Controls.Add(textLocation);
            roundedPanelPersonal.Controls.Add(roundedPanelPreferencesIcon);
            roundedPanelPersonal.Controls.Add(labelPreferencesTitle);
            roundedPanelPersonal.Controls.Add(panelPreferencesLine);
            roundedPanelPersonal.Controls.Add(labelAgePreferences);
            roundedPanelPersonal.Controls.Add(textMinAge);
            roundedPanelPersonal.Controls.Add(labelMinAge);
            roundedPanelPersonal.Controls.Add(textMaxAge);
            roundedPanelPersonal.CornerRadius = 14;
            roundedPanelPersonal.Location = new Point(34, 348);
            roundedPanelPersonal.Name = "roundedPanelPersonal";
            roundedPanelPersonal.Size = new Size(543, 420);
            // 
            // roundedPanelPersonalIcon
            // 
            roundedPanelPersonalIcon.BackColor = Color.FromArgb(248, 230, 234);
            roundedPanelPersonalIcon.Controls.Add(labelPersonalIcon);
            roundedPanelPersonalIcon.CornerRadius = 8;
            roundedPanelPersonalIcon.Location = new Point(18, 18);
            roundedPanelPersonalIcon.Name = "roundedPanelPersonalIcon";
            roundedPanelPersonalIcon.Size = new Size(36, 36);
            // 
            // labelPersonalIcon
            // 
            labelPersonalIcon.BackColor = Color.Transparent;
            labelPersonalIcon.Dock = DockStyle.Fill;
            labelPersonalIcon.Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPersonalIcon.ForeColor = Color.FromArgb(128, 0, 32);
            labelPersonalIcon.Name = "labelPersonalIcon";
            labelPersonalIcon.Text = "\uE77B";
            labelPersonalIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelPersonalTitle
            // 
            labelPersonalTitle.AutoSize = true;
            labelPersonalTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPersonalTitle.ForeColor = Color.FromArgb(128, 0, 32);
            labelPersonalTitle.Location = new Point(64, 22);
            labelPersonalTitle.Name = "labelPersonalTitle";
            labelPersonalTitle.Text = "Personal information";
            // 
            // panelPersonalLine
            // 
            panelPersonalLine.BackColor = Color.FromArgb(229, 231, 235);
            panelPersonalLine.Location = new Point(18, 68);
            panelPersonalLine.Name = "panelPersonalLine";
            panelPersonalLine.Size = new Size(507, 1);
            // 
            // label
            // 
            label.AutoSize = true;
            label.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label.ForeColor = Color.FromArgb(107, 107, 107);
            label.Location = new Point(18, 90);
            label.Name = "label";
            label.Text = "Name";
            // 
            // textName
            // 
            textName.BackColor = Color.FromArgb(255, 255, 255);
            textName.BorderStyle = BorderStyle.None;
            textName.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textName.ForeColor = Color.FromArgb(51, 51, 51);
            textName.Location = new Point(190, 88);
            textName.MaxLength = 100;
            textName.Name = "textName";
            textName.ReadOnly = true;
            textName.Size = new Size(320, 25);
            // 
            // labelAge
            // 
            labelAge.AutoSize = true;
            labelAge.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAge.ForeColor = Color.FromArgb(107, 107, 107);
            labelAge.Location = new Point(18, 146);
            labelAge.Name = "labelAge";
            labelAge.Text = "Age";
            // 
            // textAge
            // 
            textAge.BackColor = Color.FromArgb(255, 255, 255);
            textAge.BorderStyle = BorderStyle.None;
            textAge.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textAge.ForeColor = Color.FromArgb(51, 51, 51);
            textAge.Location = new Point(190, 144);
            textAge.MaxLength = 3;
            textAge.Name = "textAge";
            textAge.ReadOnly = true;
            textAge.Size = new Size(320, 25);
            // 
            // labelGender
            // 
            labelGender.AutoSize = true;
            labelGender.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelGender.ForeColor = Color.FromArgb(107, 107, 107);
            labelGender.Location = new Point(18, 202);
            labelGender.Name = "labelGender";
            labelGender.Text = "Gender";
            // 
            // textGender
            // 
            textGender.BackColor = Color.FromArgb(255, 255, 255);
            textGender.BorderStyle = BorderStyle.None;
            textGender.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textGender.ForeColor = Color.FromArgb(51, 51, 51);
            textGender.Location = new Point(190, 200);
            textGender.Name = "textGender";
            textGender.ReadOnly = true;
            textGender.Size = new Size(320, 25);
            // 
            // labelLocation
            // 
            labelLocation.AutoSize = true;
            labelLocation.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLocation.ForeColor = Color.FromArgb(107, 107, 107);
            labelLocation.Location = new Point(18, 258);
            labelLocation.Name = "labelLocation";
            labelLocation.Text = "Location";
            // 
            // textLocation
            // 
            textLocation.BackColor = Color.FromArgb(255, 255, 255);
            textLocation.BorderStyle = BorderStyle.None;
            textLocation.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textLocation.ForeColor = Color.FromArgb(51, 51, 51);
            textLocation.Location = new Point(190, 256);
            textLocation.Name = "textLocation";
            textLocation.ReadOnly = true;
            textLocation.Size = new Size(320, 25);
            // 
            // panelNameLine
            // 
            panelNameLine.BackColor = Color.FromArgb(240, 241, 243);
            panelNameLine.Location = new Point(18, 126);
            panelNameLine.Name = "panelNameLine";
            panelNameLine.Size = new Size(507, 1);
            // 
            // panelAgeLine
            // 
            panelAgeLine.BackColor = Color.FromArgb(240, 241, 243);
            panelAgeLine.Location = new Point(18, 182);
            panelAgeLine.Name = "panelAgeLine";
            panelAgeLine.Size = new Size(507, 1);
            // 
            // panelGenderLine
            // 
            panelGenderLine.BackColor = Color.FromArgb(240, 241, 243);
            panelGenderLine.Location = new Point(18, 238);
            panelGenderLine.Name = "panelGenderLine";
            panelGenderLine.Size = new Size(507, 1);
            // 
            // comboGender
            // 
            comboGender.BackColor = Color.FromArgb(247, 247, 247);
            comboGender.DropDownStyle = ComboBoxStyle.DropDownList;
            comboGender.Enabled = false;
            comboGender.FlatStyle = FlatStyle.Flat;
            comboGender.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboGender.ForeColor = Color.FromArgb(51, 51, 51);
            comboGender.FormattingEnabled = true;
            comboGender.Items.AddRange(new object[] { "Male", "Female", "Other", "Prefer not to say" });
            comboGender.Location = new Point(190, 197);
            comboGender.Name = "comboGender";
            comboGender.Size = new Size(220, 31);
            comboGender.Visible = false;
            // 
            // roundedPanelPreferencesIcon
            // 
            roundedPanelPreferencesIcon.BackColor = Color.FromArgb(248, 230, 234);
            roundedPanelPreferencesIcon.Controls.Add(labelPreferencesIcon);
            roundedPanelPreferencesIcon.CornerRadius = 8;
            roundedPanelPreferencesIcon.Location = new Point(18, 300);
            roundedPanelPreferencesIcon.Name = "roundedPanelPreferencesIcon";
            roundedPanelPreferencesIcon.Size = new Size(36, 36);
            // 
            // labelPreferencesIcon
            // 
            labelPreferencesIcon.BackColor = Color.Transparent;
            labelPreferencesIcon.Dock = DockStyle.Fill;
            labelPreferencesIcon.Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPreferencesIcon.ForeColor = Color.FromArgb(128, 0, 32);
            labelPreferencesIcon.Name = "labelPreferencesIcon";
            labelPreferencesIcon.Text = "\uE9E9";
            labelPreferencesIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelPreferencesTitle
            // 
            labelPreferencesTitle.AutoSize = true;
            labelPreferencesTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPreferencesTitle.ForeColor = Color.FromArgb(128, 0, 32);
            labelPreferencesTitle.Location = new Point(64, 304);
            labelPreferencesTitle.Name = "labelPreferencesTitle";
            labelPreferencesTitle.Text = "Dating preferences";
            // 
            // panelPreferencesLine
            // 
            panelPreferencesLine.BackColor = Color.FromArgb(229, 231, 235);
            panelPreferencesLine.Location = new Point(18, 350);
            panelPreferencesLine.Name = "panelPreferencesLine";
            panelPreferencesLine.Size = new Size(507, 1);
            // 
            // labelAgePreferences
            // 
            labelAgePreferences.AutoSize = true;
            labelAgePreferences.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAgePreferences.ForeColor = Color.FromArgb(107, 107, 107);
            labelAgePreferences.Location = new Point(18, 372);
            labelAgePreferences.Name = "labelAgePreferences";
            labelAgePreferences.Text = "Looking for ages";
            // 
            // textMinAge
            // 
            textMinAge.BackColor = Color.FromArgb(255, 255, 255);
            textMinAge.BorderStyle = BorderStyle.None;
            textMinAge.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textMinAge.ForeColor = Color.FromArgb(51, 51, 51);
            textMinAge.Location = new Point(190, 370);
            textMinAge.TextAlign = HorizontalAlignment.Center;
            textMinAge.MaxLength = 3;
            textMinAge.Name = "textMinAge";
            textMinAge.ReadOnly = true;
            textMinAge.Size = new Size(40, 25);
            // 
            // labelMinAge
            // 
            labelMinAge.AutoSize = true;
            labelMinAge.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelMinAge.ForeColor = Color.FromArgb(107, 107, 107);
            labelMinAge.Location = new Point(247, 372);
            labelMinAge.Name = "labelMinAge";
            labelMinAge.Text = "to";
            // 
            // textMaxAge
            // 
            textMaxAge.BackColor = Color.FromArgb(255, 255, 255);
            textMaxAge.BorderStyle = BorderStyle.None;
            textMaxAge.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textMaxAge.ForeColor = Color.FromArgb(51, 51, 51);
            textMaxAge.Location = new Point(285, 370);
            textMaxAge.TextAlign = HorizontalAlignment.Center;
            textMaxAge.MaxLength = 3;
            textMaxAge.Name = "textMaxAge";
            textMaxAge.ReadOnly = true;
            textMaxAge.Size = new Size(40, 25);
            // 
            // roundedPanelAbout
            // 
            roundedPanelAbout.Anchor = AnchorStyles.Top;
            roundedPanelAbout.BackColor = Color.White;
            roundedPanelAbout.BorderColor = Color.FromArgb(229, 231, 235);
            roundedPanelAbout.Controls.Add(roundedPanelAboutIcon);
            roundedPanelAbout.Controls.Add(labelAboutTitle);
            roundedPanelAbout.Controls.Add(panelAboutLine);
            roundedPanelAbout.Controls.Add(labelBio);
            roundedPanelAbout.Controls.Add(roundedPanelBioBox);
            roundedPanelAbout.Controls.Add(lablInterests);
            roundedPanelAbout.Controls.Add(textInterests);
            roundedPanelAbout.Controls.Add(flowLayoutPanelInterests);
            roundedPanelAbout.CornerRadius = 14;
            roundedPanelAbout.Location = new Point(591, 348);
            roundedPanelAbout.Name = "roundedPanelAbout";
            roundedPanelAbout.Size = new Size(543, 420);
            // 
            // roundedPanelAboutIcon
            // 
            roundedPanelAboutIcon.BackColor = Color.FromArgb(248, 230, 234);
            roundedPanelAboutIcon.Controls.Add(labelAboutIcon);
            roundedPanelAboutIcon.CornerRadius = 8;
            roundedPanelAboutIcon.Location = new Point(18, 18);
            roundedPanelAboutIcon.Name = "roundedPanelAboutIcon";
            roundedPanelAboutIcon.Size = new Size(36, 36);
            // 
            // labelAboutIcon
            // 
            labelAboutIcon.BackColor = Color.Transparent;
            labelAboutIcon.Dock = DockStyle.Fill;
            labelAboutIcon.Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelAboutIcon.ForeColor = Color.FromArgb(128, 0, 32);
            labelAboutIcon.Name = "labelAboutIcon";
            labelAboutIcon.Text = "\uEB51";
            labelAboutIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelAboutTitle
            // 
            labelAboutTitle.AutoSize = true;
            labelAboutTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAboutTitle.ForeColor = Color.FromArgb(128, 0, 32);
            labelAboutTitle.Location = new Point(64, 22);
            labelAboutTitle.Name = "labelAboutTitle";
            labelAboutTitle.Text = "About me";
            // 
            // panelAboutLine
            // 
            panelAboutLine.BackColor = Color.FromArgb(229, 231, 235);
            panelAboutLine.Location = new Point(18, 68);
            panelAboutLine.Name = "panelAboutLine";
            panelAboutLine.Size = new Size(507, 1);
            // 
            // labelBio
            // 
            labelBio.AutoSize = true;
            labelBio.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelBio.ForeColor = Color.FromArgb(107, 107, 107);
            labelBio.Location = new Point(18, 86);
            labelBio.Name = "labelBio";
            labelBio.Text = "Biography";
            // 
            // roundedPanelBioBox
            // 
            roundedPanelBioBox.BackColor = Color.FromArgb(247, 247, 247);
            roundedPanelBioBox.BorderColor = Color.FromArgb(229, 231, 235);
            roundedPanelBioBox.Controls.Add(textBio);
            roundedPanelBioBox.CornerRadius = 10;
            roundedPanelBioBox.Location = new Point(18, 114);
            roundedPanelBioBox.Name = "roundedPanelBioBox";
            roundedPanelBioBox.Padding = new Padding(12, 10, 12, 10);
            roundedPanelBioBox.Size = new Size(507, 150);
            // 
            // textBio
            // 
            textBio.BackColor = Color.FromArgb(247, 247, 247);
            textBio.BorderStyle = BorderStyle.None;
            textBio.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBio.ForeColor = Color.FromArgb(51, 51, 51);
            textBio.Dock = DockStyle.Fill;
            textBio.MaxLength = 1000;
            textBio.Multiline = true;
            textBio.Name = "textBio";
            textBio.ReadOnly = true;
            // 
            // lablInterests
            // 
            lablInterests.AutoSize = true;
            lablInterests.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lablInterests.ForeColor = Color.FromArgb(107, 107, 107);
            lablInterests.Location = new Point(18, 282);
            lablInterests.Name = "lablInterests";
            lablInterests.Text = "Interests";
            // 
            // textInterests
            // 
            textInterests.BackColor = Color.FromArgb(247, 247, 247);
            textInterests.BorderStyle = BorderStyle.None;
            textInterests.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textInterests.ForeColor = Color.FromArgb(51, 51, 51);
            textInterests.Location = new Point(30, 316);
            textInterests.MaxLength = 500;
            textInterests.Name = "textInterests";
            textInterests.ReadOnly = true;
            textInterests.Size = new Size(483, 25);
            // 
            // flowLayoutPanelInterests
            // 
            flowLayoutPanelInterests.BackColor = Color.White;
            flowLayoutPanelInterests.Location = new Point(18, 310);
            flowLayoutPanelInterests.Name = "flowLayoutPanelInterests";
            flowLayoutPanelInterests.Size = new Size(507, 96);
            // 
            // labelProfileError
            // 
            labelProfileError.Anchor = AnchorStyles.Top;
            labelProfileError.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelProfileError.ForeColor = Color.Firebrick;
            labelProfileError.Location = new Point(34, 774);
            labelProfileError.Name = "labelProfileError";
            labelProfileError.Size = new Size(1100, 24);
            // 
            // roundedPanelPhotos
            // 
            roundedPanelPhotos.Anchor = AnchorStyles.Top;
            roundedPanelPhotos.AutoSize = true;
            roundedPanelPhotos.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            roundedPanelPhotos.BackColor = Color.White;
            roundedPanelPhotos.BorderColor = Color.FromArgb(229, 231, 235);
            roundedPanelPhotos.Controls.Add(roundedPanelPhotosIcon);
            roundedPanelPhotos.Controls.Add(labelMyPhotos);
            roundedPanelPhotos.Controls.Add(buttonAddPhoto);
            roundedPanelPhotos.Controls.Add(panelPhotosLine);
            roundedPanelPhotos.Controls.Add(flowLayoutPanelPhotos);
            roundedPanelPhotos.CornerRadius = 14;
            roundedPanelPhotos.Location = new Point(34, 804);
            roundedPanelPhotos.MinimumSize = new Size(1100, 180);
            roundedPanelPhotos.Padding = new Padding(0, 0, 0, 18);
            roundedPanelPhotos.Name = "roundedPanelPhotos";
            roundedPanelPhotos.Size = new Size(1100, 180);
            // 
            // roundedPanelPhotosIcon
            // 
            roundedPanelPhotosIcon.BackColor = Color.FromArgb(248, 230, 234);
            roundedPanelPhotosIcon.Controls.Add(labelPhotosIcon);
            roundedPanelPhotosIcon.CornerRadius = 8;
            roundedPanelPhotosIcon.Location = new Point(18, 18);
            roundedPanelPhotosIcon.Name = "roundedPanelPhotosIcon";
            roundedPanelPhotosIcon.Size = new Size(36, 36);
            // 
            // labelPhotosIcon
            // 
            labelPhotosIcon.BackColor = Color.Transparent;
            labelPhotosIcon.Dock = DockStyle.Fill;
            labelPhotosIcon.Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPhotosIcon.ForeColor = Color.FromArgb(128, 0, 32);
            labelPhotosIcon.Name = "labelPhotosIcon";
            labelPhotosIcon.Text = "";
            labelPhotosIcon.Paint += LabelPhotosIcon_Paint;
            labelPhotosIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelMyPhotos
            // 
            labelMyPhotos.AutoSize = true;
            labelMyPhotos.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMyPhotos.ForeColor = Color.FromArgb(128, 0, 32);
            labelMyPhotos.Location = new Point(64, 22);
            labelMyPhotos.Name = "labelMyPhotos";
            labelMyPhotos.Text = "My photos (0)";
            // 
            // buttonAddPhoto
            // 
            buttonAddPhoto.BackColor = Color.FromArgb(128, 0, 32);
            buttonAddPhoto.BorderColor = Color.FromArgb(128, 0, 32);
            buttonAddPhoto.BorderThickness = 1;
            buttonAddPhoto.CornerRadius = 10;
            buttonAddPhoto.Cursor = Cursors.Hand;
            buttonAddPhoto.FlatStyle = FlatStyle.Flat;
            buttonAddPhoto.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAddPhoto.ForeColor = Color.FromArgb(255, 255, 255);
            buttonAddPhoto.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonAddPhoto.IconText = "\uE710";
            buttonAddPhoto.Location = new Point(942, 16);
            buttonAddPhoto.Name = "buttonAddPhoto";
            buttonAddPhoto.Size = new Size(140, 40);
            buttonAddPhoto.Text = "Add photo";
            buttonAddPhoto.UseVisualStyleBackColor = false;
            buttonAddPhoto.Click += buttonAddPhoto_Click;
            // 
            // panelPhotosLine
            // 
            panelPhotosLine.BackColor = Color.FromArgb(229, 231, 235);
            panelPhotosLine.Location = new Point(18, 68);
            panelPhotosLine.Name = "panelPhotosLine";
            panelPhotosLine.Size = new Size(1064, 1);
            // 
            // flowLayoutPanelPhotos
            // 
            flowLayoutPanelPhotos.AutoSize = true;
            flowLayoutPanelPhotos.BackColor = Color.White;
            flowLayoutPanelPhotos.Location = new Point(10, 80);
            flowLayoutPanelPhotos.MaximumSize = new Size(1080, 0);
            flowLayoutPanelPhotos.MinimumSize = new Size(1080, 40);
            flowLayoutPanelPhotos.Name = "flowLayoutPanelPhotos";
            flowLayoutPanelPhotos.Size = new Size(1080, 40);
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
            deletePhotoToolStripMenuItem.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            deletePhotoToolStripMenuItem.ForeColor = Color.Firebrick;
            deletePhotoToolStripMenuItem.Name = "deletePhotoToolStripMenuItem";
            deletePhotoToolStripMenuItem.Padding = new Padding(0, 8, 0, 8);
            deletePhotoToolStripMenuItem.Size = new Size(185, 34);
            deletePhotoToolStripMenuItem.Text = "Delete photo";
            deletePhotoToolStripMenuItem.Click += deletePhotoToolStripMenuItem_Click;
            // 
            // ProfileForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMargin = new Size(0, 24);
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1168, 1055);
            Controls.Add(pictureBoxProfile);
            Controls.Add(roundedPanelPhotos);
            Controls.Add(labelProfileError);
            Controls.Add(roundedPanelAbout);
            Controls.Add(roundedPanelPersonal);
            Controls.Add(panelIdentity);
            Controls.Add(panelBanner);
            Controls.Add(panelHeader);
            ForeColor = Color.FromArgb(51, 51, 51);
            MinimumSize = new Size(1000, 700);
            Name = "ProfileForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "My Profile - DateConnect";
            ((System.ComponentModel.ISupportInitialize)pictureBoxProfile).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelIdentity.ResumeLayout(false);
            panelIdentity.PerformLayout();
            roundedPanelPersonal.ResumeLayout(false);
            roundedPanelPersonal.PerformLayout();
            roundedPanelAbout.ResumeLayout(false);
            roundedPanelAbout.PerformLayout();
            roundedPanelBioBox.ResumeLayout(false);
            roundedPanelBioBox.PerformLayout();
            roundedPanelPhotos.ResumeLayout(false);
            roundedPanelPhotos.PerformLayout();
            roundedPanelPersonalIcon.ResumeLayout(false);
            roundedPanelPersonalIcon.PerformLayout();
            roundedPanelPreferencesIcon.ResumeLayout(false);
            roundedPanelPreferencesIcon.PerformLayout();
            roundedPanelAboutIcon.ResumeLayout(false);
            roundedPanelAboutIcon.PerformLayout();
            roundedPanelPhotosIcon.ResumeLayout(false);
            roundedPanelPhotosIcon.PerformLayout();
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
        private TextBox textInterests;
        private TextBox textBio;
        private TextBox textMinAge;
        private TextBox textMaxAge;
        private Label labelMinAge;
        private RoundedButton buttonEditProfile;
        private RoundedButton buttonSaveChanges;
        private RoundedButton buttonCancel;
        private PictureBox pictureBoxProfile;
        private RoundedButton buttonUploadProfilePicture;
        private RoundedButton buttonRemoveProfilePicture;
        private Label labelProfileError;
        private ComboBox comboGender;
        private RoundedPanel roundedPanelPersonal;
        private RoundedPanel roundedPanelAbout;
        private SmoothPanel panelBanner;
        private Label labelTitle;
        private RoundedButton buttonGoBack;
        private RoundedButton buttonSettings;
        private RoundedButton buttonAddPhoto;
        private Label labelMyPhotos;
        private FlowLayoutPanel flowLayoutPanelPhotos;
        private ContextMenuStrip contextMenuStripPhoto;
        private ToolStripMenuItem deletePhotoToolStripMenuItem;
        private Panel panelHeader;
        private Panel panelIdentity;
        private Label labelDisplayName;
        private Label labelDisplayLocationIcon;
        private Label labelDisplayLocation;
        private TextBox textGender;
        private RoundedPanel roundedPanelPersonalIcon;
        private Label labelPersonalIcon;
        private Label labelPersonalTitle;
        private Panel panelPersonalLine;
        private Panel panelNameLine;
        private Panel panelAgeLine;
        private Panel panelGenderLine;
        private RoundedPanel roundedPanelPreferencesIcon;
        private Label labelPreferencesIcon;
        private Label labelPreferencesTitle;
        private Panel panelPreferencesLine;
        private RoundedPanel roundedPanelAboutIcon;
        private Label labelAboutIcon;
        private Label labelAboutTitle;
        private Panel panelAboutLine;
        private RoundedPanel roundedPanelBioBox;
        private FlowLayoutPanel flowLayoutPanelInterests;
        private RoundedPanel roundedPanelPhotos;
        private RoundedPanel roundedPanelPhotosIcon;
        private Label labelPhotosIcon;
        private Panel panelPhotosLine;
    }
}