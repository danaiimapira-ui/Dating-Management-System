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
            labelPreferredGender = new Label();
            checkedListBoxPreferredGender = new CheckedListBox();
            buttonEditProfile = new Button();
            buttonSaveChanges = new Button();
            buttonCancel = new Button();
            buttonEditProfile = new RoundedButton();
            buttonSaveChanges = new RoundedButton();
            buttonCancel = new RoundedButton();
            pictureBoxProfile = new PictureBox();
            buttonUploadProfilePicture = new RoundedButton();
            buttonRemoveProfilePicture = new RoundedButton();
            labelProfileError = new Label();
            comboGender = new ComboBox();
            roundedPanelPersonal = new RoundedPanel();
            roundedPanelPersonalIcon = new RoundedPanel();
            labelPersonalIcon = new Label();
            labelPersonalTitle = new Label();
            panelPersonalLine = new Panel();
            panelNameLine = new Panel();
            panelAgeLine = new Panel();
            textGender = new TextBox();
            panelGenderLine = new Panel();
            roundedPanelPreferencesIcon = new RoundedPanel();
            labelPreferencesIcon = new Label();
            labelPreferencesTitle = new Label();
            panelPreferencesLine = new Panel();
            roundedPanelAbout = new RoundedPanel();
            roundedPanelAboutIcon = new RoundedPanel();
            labelAboutIcon = new Label();
            labelAboutTitle = new Label();
            panelAboutLine = new Panel();
            roundedPanelBioBox = new RoundedPanel();
            flowLayoutPanelInterests = new FlowLayoutPanel();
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
            roundedPanelPhotos = new RoundedPanel();
            roundedPanelPhotosIcon = new RoundedPanel();
            labelPhotosIcon = new Label();
            panelPhotosLine = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBoxProfile).BeginInit();
            roundedPanelPersonal.SuspendLayout();
            roundedPanelPersonalIcon.SuspendLayout();
            roundedPanelPreferencesIcon.SuspendLayout();
            roundedPanelAbout.SuspendLayout();
            roundedPanelAboutIcon.SuspendLayout();
            roundedPanelBioBox.SuspendLayout();
            contextMenuStripPhoto.SuspendLayout();
            panelHeader.SuspendLayout();
            panelIdentity.SuspendLayout();
            roundedPanelPhotos.SuspendLayout();
            roundedPanelPhotosIcon.SuspendLayout();
            SuspendLayout();
            // 
            // label
            // 
            label.AutoSize = true;
            label.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label.ForeColor = Color.FromArgb(107, 107, 107);
            label.Location = new Point(38, 184);
            label.Margin = new Padding(6, 0, 6, 0);
            label.Name = "label";
            label.Size = new Size(112, 46);
            label.TabIndex = 3;
            label.Text = "Name";
            // 
            // textName
            // 
            textName.BackColor = Color.FromArgb(255, 255, 255);
            textName.BorderStyle = BorderStyle.None;
            textName.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textName.ForeColor = Color.FromArgb(51, 51, 51);
            textName.Location = new Point(404, 180);
            textName.Margin = new Padding(6, 6, 6, 6);
            textName.MaxLength = 100;
            textName.Name = "textName";
            textName.ReadOnly = true;
            textName.Size = new Size(680, 48);
            textName.TabIndex = 4;
            // 
            // labelAge
            // 
            labelAge.AutoSize = true;
            labelAge.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAge.ForeColor = Color.FromArgb(107, 107, 107);
            labelAge.Location = new Point(38, 299);
            labelAge.Margin = new Padding(6, 0, 6, 0);
            labelAge.Name = "labelAge";
            labelAge.Size = new Size(81, 46);
            labelAge.TabIndex = 6;
            labelAge.Text = "Age";
            // 
            // labelGender
            // 
            labelGender.AutoSize = true;
            labelGender.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelGender.ForeColor = Color.FromArgb(107, 107, 107);
            labelGender.Location = new Point(38, 414);
            labelGender.Margin = new Padding(6, 0, 6, 0);
            labelGender.Name = "labelGender";
            labelGender.Size = new Size(133, 46);
            labelGender.TabIndex = 9;
            labelGender.Text = "Gender";
            // 
            // labelLocation
            // 
            labelLocation.AutoSize = true;
            labelLocation.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLocation.ForeColor = Color.FromArgb(107, 107, 107);
            labelLocation.Location = new Point(38, 529);
            labelLocation.Margin = new Padding(6, 0, 6, 0);
            labelLocation.Name = "labelLocation";
            labelLocation.Size = new Size(152, 46);
            labelLocation.TabIndex = 13;
            labelLocation.Text = "Location";
            // 
            // textLocation
            // 
            textLocation.BackColor = Color.FromArgb(255, 255, 255);
            textLocation.BorderStyle = BorderStyle.None;
            textLocation.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textLocation.ForeColor = Color.FromArgb(51, 51, 51);
            textLocation.Location = new Point(404, 525);
            textLocation.Margin = new Padding(6, 6, 6, 6);
            textLocation.Name = "textLocation";
            textLocation.ReadOnly = true;
            textLocation.Size = new Size(680, 48);
            textLocation.TabIndex = 14;
            // 
            // textAge
            // 
            textAge.BackColor = Color.FromArgb(255, 255, 255);
            textAge.BorderStyle = BorderStyle.None;
            textAge.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textAge.ForeColor = Color.FromArgb(51, 51, 51);
            textAge.Location = new Point(404, 295);
            textAge.Margin = new Padding(6, 6, 6, 6);
            textAge.MaxLength = 3;
            textAge.Name = "textAge";
            textAge.ReadOnly = true;
            textAge.Size = new Size(680, 48);
            textAge.TabIndex = 7;
            // 
            // lablInterests
            // 
            lablInterests.AutoSize = true;
            lablInterests.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lablInterests.ForeColor = Color.FromArgb(107, 107, 107);
            lablInterests.Location = new Point(38, 578);
            lablInterests.Margin = new Padding(6, 0, 6, 0);
            lablInterests.Name = "lablInterests";
            lablInterests.Size = new Size(153, 46);
            lablInterests.TabIndex = 5;
            lablInterests.Text = "Interests";
            // 
            // labelBio
            // 
            labelBio.AutoSize = true;
            labelBio.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelBio.ForeColor = Color.FromArgb(107, 107, 107);
            labelBio.Location = new Point(38, 176);
            labelBio.Margin = new Padding(6, 0, 6, 0);
            labelBio.Name = "labelBio";
            labelBio.Size = new Size(178, 46);
            labelBio.TabIndex = 3;
            labelBio.Text = "Biography";
            // 
            // labelAgePreferences
            // 
            labelAgePreferences.AutoSize = true;
            labelAgePreferences.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAgePreferences.ForeColor = Color.FromArgb(107, 107, 107);
            labelAgePreferences.Location = new Point(38, 763);
            labelAgePreferences.Margin = new Padding(6, 0, 6, 0);
            labelAgePreferences.Name = "labelAgePreferences";
            labelAgePreferences.Size = new Size(278, 46);
            labelAgePreferences.TabIndex = 18;
            labelAgePreferences.Text = "Looking for ages";
            // 
            // textInterests
            // 
            textInterests.BackColor = Color.FromArgb(247, 247, 247);
            textInterests.BorderStyle = BorderStyle.None;
            textInterests.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textInterests.ForeColor = Color.FromArgb(51, 51, 51);
            textInterests.Location = new Point(64, 648);
            textInterests.Margin = new Padding(6, 6, 6, 6);
            textInterests.MaxLength = 500;
            textInterests.Name = "textInterests";
            textInterests.ReadOnly = true;
            textInterests.Size = new Size(1026, 48);
            textInterests.TabIndex = 6;
            // 
            // textBio
            // 
            textBio.BackColor = Color.FromArgb(247, 247, 247);
            textBio.BorderStyle = BorderStyle.None;
            textBio.Dock = DockStyle.Fill;
            textBio.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBio.ForeColor = Color.FromArgb(51, 51, 51);
            textBio.Location = new Point(26, 20);
            textBio.Margin = new Padding(6, 6, 6, 6);
            textBio.MaxLength = 1000;
            textBio.Multiline = true;
            textBio.Name = "textBio";
            textBio.ReadOnly = true;
            textBio.Size = new Size(1025, 268);
            textBio.TabIndex = 0;
            // 
            // textMinAge
            // 
            textMinAge.BackColor = Color.FromArgb(255, 255, 255);
            textMinAge.BorderStyle = BorderStyle.None;
            textMinAge.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textMinAge.ForeColor = Color.FromArgb(51, 51, 51);
            textMinAge.Location = new Point(404, 758);
            textMinAge.Margin = new Padding(6, 6, 6, 6);
            textMinAge.MaxLength = 3;
            textMinAge.Name = "textMinAge";
            textMinAge.ReadOnly = true;
            textMinAge.Size = new Size(85, 48);
            textMinAge.TabIndex = 19;
            textMinAge.TextAlign = HorizontalAlignment.Center;
            // 
            // textMaxAge
            // 
            textMaxAge.BackColor = Color.FromArgb(255, 255, 255);
            textMaxAge.BorderStyle = BorderStyle.None;
            textMaxAge.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textMaxAge.ForeColor = Color.FromArgb(51, 51, 51);
            textMaxAge.Location = new Point(606, 758);
            textMaxAge.Margin = new Padding(6, 6, 6, 6);
            textMaxAge.MaxLength = 3;
            textMaxAge.Name = "textMaxAge";
            textMaxAge.ReadOnly = true;
            textMaxAge.Size = new Size(85, 48);
            textMaxAge.TabIndex = 21;
            textMaxAge.TextAlign = HorizontalAlignment.Center;
            // 
            // labelMinAge
            // 
            labelMinAge.AutoSize = true;
            labelMinAge.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelMinAge.ForeColor = Color.FromArgb(107, 107, 107);
            labelMinAge.Location = new Point(525, 763);
            labelMinAge.Margin = new Padding(6, 0, 6, 0);
            labelMinAge.Name = "labelMinAge";
            labelMinAge.Size = new Size(52, 46);
            labelMinAge.TabIndex = 20;
            labelMinAge.Text = "to";
            // 
            // buttonEditProfile
            // 
            buttonEditProfile.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            buttonEditProfile.BackColor = Color.FromArgb(128, 0, 32);
            buttonEditProfile.BorderColor = Color.FromArgb(128, 0, 32);
            buttonEditProfile.CornerRadius = 10;
            buttonEditProfile.Cursor = Cursors.Hand;
            buttonEditProfile.FlatStyle = FlatStyle.Flat;
            buttonEditProfile.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonEditProfile.ForeColor = Color.FromArgb(255, 255, 255);
            buttonEditProfile.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonEditProfile.IconText = "";
            buttonEditProfile.Location = new Point(2027, 53);
            buttonEditProfile.Margin = new Padding(6, 6, 6, 6);
            buttonEditProfile.Name = "buttonEditProfile";
            buttonEditProfile.Size = new Size(382, 94);
            buttonEditProfile.TabIndex = 5;
            buttonEditProfile.Text = "Edit profile";
            buttonEditProfile.UseVisualStyleBackColor = false;
            buttonEditProfile.Click += buttonEditProfile_Click;
            // 
            // buttonSaveChanges
            // 
            buttonSaveChanges.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            buttonSaveChanges.BackColor = Color.FromArgb(128, 0, 32);
            buttonSaveChanges.BorderColor = Color.FromArgb(128, 0, 32);
            buttonSaveChanges.CornerRadius = 10;
            buttonSaveChanges.Cursor = Cursors.Hand;
            buttonSaveChanges.FlatStyle = FlatStyle.Flat;
            buttonSaveChanges.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSaveChanges.ForeColor = Color.FromArgb(255, 255, 255);
            buttonSaveChanges.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonSaveChanges.Location = new Point(2027, 53);
            buttonSaveChanges.Margin = new Padding(6, 6, 6, 6);
            buttonSaveChanges.Name = "buttonSaveChanges";
            buttonSaveChanges.Size = new Size(382, 94);
            buttonSaveChanges.TabIndex = 6;
            buttonSaveChanges.Text = "Save changes";
            buttonSaveChanges.UseVisualStyleBackColor = false;
            buttonSaveChanges.Visible = false;
            buttonSaveChanges.Click += buttonSaveChanges_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            buttonCancel.BackColor = Color.FromArgb(255, 255, 255);
            buttonCancel.BorderColor = Color.FromArgb(128, 0, 32);
            buttonCancel.CornerRadius = 10;
            buttonCancel.Cursor = Cursors.Hand;
            buttonCancel.FlatStyle = FlatStyle.Flat;
            buttonCancel.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCancel.ForeColor = Color.FromArgb(128, 0, 32);
            buttonCancel.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonCancel.Location = new Point(1619, 53);
            buttonCancel.Margin = new Padding(6, 6, 6, 6);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(382, 94);
            buttonCancel.TabIndex = 7;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = false;
            buttonCancel.Visible = false;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // pictureBoxProfile
            // 
            pictureBoxProfile.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pictureBoxProfile.BackColor = Color.White;
            pictureBoxProfile.Location = new Point(119, 238);
            pictureBoxProfile.Margin = new Padding(6, 6, 6, 6);
            pictureBoxProfile.Name = "pictureBoxProfile";
            pictureBoxProfile.Size = new Size(314, 314);
            pictureBoxProfile.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxProfile.TabIndex = 1;
            pictureBoxProfile.TabStop = false;
            pictureBoxProfile.Paint += PictureBoxProfile_Paint;
            // 
            // buttonUploadProfilePicture
            // 
            buttonUploadProfilePicture.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            buttonUploadProfilePicture.BackColor = Color.FromArgb(255, 255, 255);
            buttonUploadProfilePicture.BorderColor = Color.FromArgb(128, 0, 32);
            buttonUploadProfilePicture.CornerRadius = 10;
            buttonUploadProfilePicture.Cursor = Cursors.Hand;
            buttonUploadProfilePicture.FlatStyle = FlatStyle.Flat;
            buttonUploadProfilePicture.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonUploadProfilePicture.ForeColor = Color.FromArgb(128, 0, 32);
            buttonUploadProfilePicture.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonUploadProfilePicture.Location = new Point(472, 180);
            buttonUploadProfilePicture.Margin = new Padding(6, 6, 6, 6);
            buttonUploadProfilePicture.Name = "buttonUploadProfilePicture";
            buttonUploadProfilePicture.Size = new Size(361, 70);
            buttonUploadProfilePicture.TabIndex = 3;
            buttonUploadProfilePicture.Text = "Change picture";
            buttonUploadProfilePicture.UseVisualStyleBackColor = false;
            buttonUploadProfilePicture.Visible = false;
            buttonUploadProfilePicture.Click += buttonUploadProfilePicture_Click;
            // 
            // buttonRemoveProfilePicture
            // 
            buttonRemoveProfilePicture.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            buttonRemoveProfilePicture.BackColor = Color.FromArgb(255, 255, 255);
            buttonRemoveProfilePicture.BorderColor = Color.FromArgb(128, 0, 32);
            buttonRemoveProfilePicture.CornerRadius = 10;
            buttonRemoveProfilePicture.Cursor = Cursors.Hand;
            buttonRemoveProfilePicture.FlatStyle = FlatStyle.Flat;
            buttonRemoveProfilePicture.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRemoveProfilePicture.ForeColor = Color.FromArgb(128, 0, 32);
            buttonRemoveProfilePicture.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonRemoveProfilePicture.Location = new Point(854, 180);
            buttonRemoveProfilePicture.Margin = new Padding(6, 6, 6, 6);
            buttonRemoveProfilePicture.Name = "buttonRemoveProfilePicture";
            buttonRemoveProfilePicture.Size = new Size(361, 70);
            buttonRemoveProfilePicture.TabIndex = 4;
            buttonRemoveProfilePicture.Text = "Remove picture";
            buttonRemoveProfilePicture.UseVisualStyleBackColor = false;
            buttonRemoveProfilePicture.Visible = false;
            buttonRemoveProfilePicture.Click += buttonRemoveProfilePicture_Click;
            // 
            // labelProfileError
            // 
            labelProfileError.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelProfileError.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelProfileError.ForeColor = Color.Firebrick;
            labelProfileError.Location = new Point(72, 1587);
            labelProfileError.Margin = new Padding(6, 0, 6, 0);
            labelProfileError.Name = "labelProfileError";
            labelProfileError.Size = new Size(2338, 49);
            labelProfileError.TabIndex = 3;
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
            comboGender.Location = new Point(404, 404);
            comboGender.Margin = new Padding(6, 6, 6, 6);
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
            comboGender.Size = new Size(463, 54);
            comboGender.TabIndex = 11;
            comboGender.Visible = false;
            // 
            // roundedPanelPersonal
            // 
            roundedPanelPersonal.Anchor = AnchorStyles.Top | AnchorStyles.Left;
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
            roundedPanelPersonal.Location = new Point(72, 713);
            roundedPanelPersonal.Margin = new Padding(6, 6, 6, 6);
            roundedPanelPersonal.Name = "roundedPanelPersonal";
            roundedPanelPersonal.Size = new Size(1154, 861);
            roundedPanelPersonal.TabIndex = 5;
            // 
            // roundedPanelPersonalIcon
            // 
            roundedPanelPersonalIcon.BackColor = Color.FromArgb(248, 230, 234);
            roundedPanelPersonalIcon.Controls.Add(labelPersonalIcon);
            roundedPanelPersonalIcon.CornerRadius = 8;
            roundedPanelPersonalIcon.Location = new Point(38, 37);
            roundedPanelPersonalIcon.Margin = new Padding(6, 6, 6, 6);
            roundedPanelPersonalIcon.Name = "roundedPanelPersonalIcon";
            roundedPanelPersonalIcon.Size = new Size(76, 74);
            roundedPanelPersonalIcon.TabIndex = 0;
            // 
            // labelPersonalIcon
            // 
            labelPersonalIcon.BackColor = Color.Transparent;
            labelPersonalIcon.Dock = DockStyle.Fill;
            labelPersonalIcon.Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPersonalIcon.ForeColor = Color.FromArgb(128, 0, 32);
            labelPersonalIcon.Location = new Point(0, 0);
            labelPersonalIcon.Margin = new Padding(6, 0, 6, 0);
            labelPersonalIcon.Name = "labelPersonalIcon";
            labelPersonalIcon.Size = new Size(76, 74);
            labelPersonalIcon.TabIndex = 0;
            labelPersonalIcon.Text = "";
            labelPersonalIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelPersonalTitle
            // 
            labelPersonalTitle.AutoSize = true;
            labelPersonalTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPersonalTitle.ForeColor = Color.FromArgb(128, 0, 32);
            labelPersonalTitle.Location = new Point(136, 45);
            labelPersonalTitle.Margin = new Padding(6, 0, 6, 0);
            labelPersonalTitle.Name = "labelPersonalTitle";
            labelPersonalTitle.Size = new Size(400, 54);
            labelPersonalTitle.TabIndex = 1;
            labelPersonalTitle.Text = "Personal information";
            // 
            // panelPersonalLine
            // 
            panelPersonalLine.BackColor = Color.FromArgb(229, 231, 235);
            panelPersonalLine.Location = new Point(38, 139);
            panelPersonalLine.Margin = new Padding(6, 6, 6, 6);
            panelPersonalLine.Name = "panelPersonalLine";
            panelPersonalLine.Size = new Size(1077, 2);
            panelPersonalLine.TabIndex = 2;
            // 
            // panelNameLine
            // 
            panelNameLine.BackColor = Color.FromArgb(240, 241, 243);
            panelNameLine.Location = new Point(38, 258);
            panelNameLine.Margin = new Padding(6, 6, 6, 6);
            panelNameLine.Name = "panelNameLine";
            panelNameLine.Size = new Size(1077, 2);
            panelNameLine.TabIndex = 5;
            // 
            // panelAgeLine
            // 
            panelAgeLine.BackColor = Color.FromArgb(240, 241, 243);
            panelAgeLine.Location = new Point(38, 373);
            panelAgeLine.Margin = new Padding(6, 6, 6, 6);
            panelAgeLine.Name = "panelAgeLine";
            panelAgeLine.Size = new Size(1077, 2);
            panelAgeLine.TabIndex = 8;
            // 
            // textGender
            // 
            textGender.BackColor = Color.FromArgb(255, 255, 255);
            textGender.BorderStyle = BorderStyle.None;
            textGender.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textGender.ForeColor = Color.FromArgb(51, 51, 51);
            textGender.Location = new Point(404, 410);
            textGender.Margin = new Padding(6, 6, 6, 6);
            textGender.Name = "textGender";
            textGender.ReadOnly = true;
            textGender.Size = new Size(680, 48);
            textGender.TabIndex = 10;
            // 
            // panelGenderLine
            // 
            panelGenderLine.BackColor = Color.FromArgb(240, 241, 243);
            panelGenderLine.Location = new Point(38, 488);
            panelGenderLine.Margin = new Padding(6, 6, 6, 6);
            panelGenderLine.Name = "panelGenderLine";
            panelGenderLine.Size = new Size(1077, 2);
            panelGenderLine.TabIndex = 12;
            // 
            // roundedPanelPreferencesIcon
            // 
            roundedPanelPreferencesIcon.BackColor = Color.FromArgb(248, 230, 234);
            roundedPanelPreferencesIcon.Controls.Add(labelPreferencesIcon);
            roundedPanelPreferencesIcon.CornerRadius = 8;
            roundedPanelPreferencesIcon.Location = new Point(38, 615);
            roundedPanelPreferencesIcon.Margin = new Padding(6, 6, 6, 6);
            roundedPanelPreferencesIcon.Name = "roundedPanelPreferencesIcon";
            roundedPanelPreferencesIcon.Size = new Size(76, 74);
            roundedPanelPreferencesIcon.TabIndex = 15;
            // 
            // labelPreferencesIcon
            // 
            labelPreferencesIcon.BackColor = Color.Transparent;
            labelPreferencesIcon.Dock = DockStyle.Fill;
            labelPreferencesIcon.Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPreferencesIcon.ForeColor = Color.FromArgb(128, 0, 32);
            labelPreferencesIcon.Location = new Point(0, 0);
            labelPreferencesIcon.Margin = new Padding(6, 0, 6, 0);
            labelPreferencesIcon.Name = "labelPreferencesIcon";
            labelPreferencesIcon.Size = new Size(76, 74);
            labelPreferencesIcon.TabIndex = 0;
            labelPreferencesIcon.Text = "";
            labelPreferencesIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelPreferencesTitle
            // 
            labelPreferencesTitle.AutoSize = true;
            labelPreferencesTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPreferencesTitle.ForeColor = Color.FromArgb(128, 0, 32);
            labelPreferencesTitle.Location = new Point(136, 623);
            labelPreferencesTitle.Margin = new Padding(6, 0, 6, 0);
            labelPreferencesTitle.Name = "labelPreferencesTitle";
            labelPreferencesTitle.Size = new Size(366, 54);
            labelPreferencesTitle.TabIndex = 16;
            labelPreferencesTitle.Text = "Dating preferences";
            // 
            // panelPreferencesLine
            // 
            panelPreferencesLine.BackColor = Color.FromArgb(229, 231, 235);
            panelPreferencesLine.Location = new Point(38, 718);
            panelPreferencesLine.Margin = new Padding(6, 6, 6, 6);
            panelPreferencesLine.Name = "panelPreferencesLine";
            panelPreferencesLine.Size = new Size(1077, 2);
            panelPreferencesLine.TabIndex = 17;
            // 
            // roundedPanelAbout
            // 
            roundedPanelAbout.Anchor = AnchorStyles.Top | AnchorStyles.Left;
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
            roundedPanelAbout.Location = new Point(1256, 713);
            roundedPanelAbout.Margin = new Padding(6, 6, 6, 6);
            roundedPanelAbout.Name = "roundedPanelAbout";
            roundedPanelAbout.Size = new Size(1154, 861);
            roundedPanelAbout.TabIndex = 4;
            // 
            // roundedPanelAboutIcon
            // 
            roundedPanelAboutIcon.BackColor = Color.FromArgb(248, 230, 234);
            roundedPanelAboutIcon.Controls.Add(labelAboutIcon);
            roundedPanelAboutIcon.CornerRadius = 8;
            roundedPanelAboutIcon.Location = new Point(38, 37);
            roundedPanelAboutIcon.Margin = new Padding(6, 6, 6, 6);
            roundedPanelAboutIcon.Name = "roundedPanelAboutIcon";
            roundedPanelAboutIcon.Size = new Size(76, 74);
            roundedPanelAboutIcon.TabIndex = 0;
            // 
            // labelAboutIcon
            // 
            labelAboutIcon.BackColor = Color.Transparent;
            labelAboutIcon.Dock = DockStyle.Fill;
            labelAboutIcon.Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelAboutIcon.ForeColor = Color.FromArgb(128, 0, 32);
            labelAboutIcon.Location = new Point(0, 0);
            labelAboutIcon.Margin = new Padding(6, 0, 6, 0);
            labelAboutIcon.Name = "labelAboutIcon";
            labelAboutIcon.Size = new Size(76, 74);
            labelAboutIcon.TabIndex = 0;
            labelAboutIcon.Text = "";
            labelAboutIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelAboutTitle
            // 
            labelAboutTitle.AutoSize = true;
            labelAboutTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAboutTitle.ForeColor = Color.FromArgb(128, 0, 32);
            labelAboutTitle.Location = new Point(136, 45);
            labelAboutTitle.Margin = new Padding(6, 0, 6, 0);
            labelAboutTitle.Name = "labelAboutTitle";
            labelAboutTitle.Size = new Size(202, 54);
            labelAboutTitle.TabIndex = 1;
            labelAboutTitle.Text = "About me";
            // 
            // panelAboutLine
            // 
            panelAboutLine.BackColor = Color.FromArgb(229, 231, 235);
            panelAboutLine.Location = new Point(38, 139);
            panelAboutLine.Margin = new Padding(6, 6, 6, 6);
            panelAboutLine.Name = "panelAboutLine";
            panelAboutLine.Size = new Size(1077, 2);
            panelAboutLine.TabIndex = 2;
            // 
            // roundedPanelBioBox
            // 
            roundedPanelBioBox.BackColor = Color.FromArgb(247, 247, 247);
            roundedPanelBioBox.BorderColor = Color.FromArgb(229, 231, 235);
            roundedPanelBioBox.Controls.Add(textBio);
            roundedPanelBioBox.CornerRadius = 10;
            roundedPanelBioBox.Location = new Point(38, 234);
            roundedPanelBioBox.Margin = new Padding(6, 6, 6, 6);
            roundedPanelBioBox.Name = "roundedPanelBioBox";
            roundedPanelBioBox.Padding = new Padding(26, 20, 26, 20);
            roundedPanelBioBox.Size = new Size(1077, 308);
            roundedPanelBioBox.TabIndex = 4;
            // 
            // flowLayoutPanelInterests
            // 
            flowLayoutPanelInterests.BackColor = Color.White;
            flowLayoutPanelInterests.Location = new Point(38, 636);
            flowLayoutPanelInterests.Margin = new Padding(6, 6, 6, 6);
            flowLayoutPanelInterests.Name = "flowLayoutPanelInterests";
            flowLayoutPanelInterests.Size = new Size(1077, 197);
            flowLayoutPanelInterests.TabIndex = 7;
            // 
            // panelBanner
            // 
            panelBanner.BackColor = Color.FromArgb(128, 0, 32);
            panelBanner.Dock = DockStyle.Top;
            panelBanner.Location = new Point(0, 123);
            panelBanner.Margin = new Padding(6, 6, 6, 6);
            panelBanner.Name = "panelBanner";
            panelBanner.Size = new Size(2482, 266);
            panelBanner.TabIndex = 7;
            panelBanner.Paint += PanelBanner_Paint;
            panelBanner.Resize += PanelBanner_Resize;
            // 
            // labelTitle
            // 
            labelTitle.Anchor = AnchorStyles.Top;
            labelTitle.BackColor = Color.Transparent;
            labelTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(922, 16);
            labelTitle.Margin = new Padding(6, 0, 6, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(638, 90);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "My profile";
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonGoBack
            // 
            buttonGoBack.BackColor = Color.FromArgb(128, 0, 32);
            buttonGoBack.BorderColor = Color.FromArgb(196, 120, 140);
            buttonGoBack.CornerRadius = 10;
            buttonGoBack.Cursor = Cursors.Hand;
            buttonGoBack.FlatStyle = FlatStyle.Flat;
            buttonGoBack.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGoBack.ForeColor = Color.FromArgb(255, 255, 255);
            buttonGoBack.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonGoBack.IconText = "";
            buttonGoBack.Location = new Point(42, 20);
            buttonGoBack.Margin = new Padding(6, 6, 6, 6);
            buttonGoBack.Name = "buttonGoBack";
            buttonGoBack.Size = new Size(319, 82);
            buttonGoBack.TabIndex = 1;
            buttonGoBack.Text = "Go back";
            buttonGoBack.UseVisualStyleBackColor = false;
            buttonGoBack.Click += buttonGoBack_Click;
            // 
            // buttonSettings
            // 
            buttonSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSettings.BackColor = Color.FromArgb(128, 0, 32);
            buttonSettings.BorderColor = Color.FromArgb(196, 120, 140);
            buttonSettings.CornerRadius = 10;
            buttonSettings.Cursor = Cursors.Hand;
            buttonSettings.FlatStyle = FlatStyle.Flat;
            buttonSettings.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSettings.ForeColor = Color.FromArgb(255, 255, 255);
            buttonSettings.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonSettings.IconText = "";
            buttonSettings.Location = new Point(2121, 20);
            buttonSettings.Margin = new Padding(6, 6, 6, 6);
            buttonSettings.Name = "buttonSettings";
            buttonSettings.Size = new Size(319, 82);
            buttonSettings.TabIndex = 2;
            buttonSettings.Text = "Settings";
            buttonSettings.UseVisualStyleBackColor = false;
            buttonSettings.Click += buttonSettings_Click;
            // 
            // buttonAddPhoto
            // 
            buttonAddPhoto.BackColor = Color.FromArgb(128, 0, 32);
            buttonAddPhoto.BorderColor = Color.FromArgb(128, 0, 32);
            buttonAddPhoto.CornerRadius = 10;
            buttonAddPhoto.Cursor = Cursors.Hand;
            buttonAddPhoto.FlatStyle = FlatStyle.Flat;
            buttonAddPhoto.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAddPhoto.ForeColor = Color.FromArgb(255, 255, 255);
            buttonAddPhoto.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonAddPhoto.IconText = "";
            buttonAddPhoto.Location = new Point(2002, 33);
            buttonAddPhoto.Margin = new Padding(6, 6, 6, 6);
            buttonAddPhoto.Name = "buttonAddPhoto";
            buttonAddPhoto.Size = new Size(298, 82);
            buttonAddPhoto.TabIndex = 2;
            buttonAddPhoto.Text = "Add photo";
            buttonAddPhoto.UseVisualStyleBackColor = false;
            buttonAddPhoto.Click += buttonAddPhoto_Click;
            // 
            // labelMyPhotos
            // 
            labelMyPhotos.AutoSize = true;
            labelMyPhotos.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMyPhotos.ForeColor = Color.FromArgb(128, 0, 32);
            labelMyPhotos.Location = new Point(136, 45);
            labelMyPhotos.Margin = new Padding(6, 0, 6, 0);
            labelMyPhotos.Name = "labelMyPhotos";
            labelMyPhotos.Size = new Size(276, 54);
            labelMyPhotos.TabIndex = 1;
            labelMyPhotos.Text = "My photos (0)";
            // 
            // flowLayoutPanelPhotos
            // 
            flowLayoutPanelPhotos.AutoSize = true;
            flowLayoutPanelPhotos.BackColor = Color.White;
            flowLayoutPanelPhotos.Location = new Point(21, 164);
            flowLayoutPanelPhotos.Margin = new Padding(6, 6, 6, 6);
            flowLayoutPanelPhotos.MaximumSize = new Size(2295, 0);
            flowLayoutPanelPhotos.MinimumSize = new Size(2295, 82);
            flowLayoutPanelPhotos.Name = "flowLayoutPanelPhotos";
            flowLayoutPanelPhotos.Size = new Size(2295, 82);
            flowLayoutPanelPhotos.TabIndex = 4;
            // 
            // contextMenuStripPhoto
            // 
            contextMenuStripPhoto.BackColor = Color.White;
            contextMenuStripPhoto.ImageScalingSize = new Size(20, 20);
            contextMenuStripPhoto.Items.AddRange(new ToolStripItem[] { deletePhotoToolStripMenuItem });
            contextMenuStripPhoto.Name = "contextMenuStripPhoto";
            contextMenuStripPhoto.ShowImageMargin = false;
            contextMenuStripPhoto.Size = new Size(265, 68);
            // 
            // deletePhotoToolStripMenuItem
            // 
            deletePhotoToolStripMenuItem.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            deletePhotoToolStripMenuItem.ForeColor = Color.Firebrick;
            deletePhotoToolStripMenuItem.Name = "deletePhotoToolStripMenuItem";
            deletePhotoToolStripMenuItem.Padding = new Padding(0, 8, 0, 8);
            deletePhotoToolStripMenuItem.Size = new Size(264, 64);
            deletePhotoToolStripMenuItem.Text = "Delete photo";
            deletePhotoToolStripMenuItem.Click += deletePhotoToolStripMenuItem_Click;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(128, 0, 32);
            panelHeader.Controls.Add(labelTitle);
            panelHeader.Controls.Add(buttonGoBack);
            panelHeader.Controls.Add(buttonSettings);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Margin = new Padding(6, 6, 6, 6);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(2482, 123);
            panelHeader.TabIndex = 8;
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
            panelIdentity.Location = new Point(0, 389);
            panelIdentity.Margin = new Padding(6, 6, 6, 6);
            panelIdentity.Name = "panelIdentity";
            panelIdentity.Size = new Size(2482, 271);
            panelIdentity.TabIndex = 6;
            panelIdentity.Resize += PanelIdentity_Resize;
            // 
            // labelDisplayName
            // 
            labelDisplayName.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelDisplayName.AutoSize = true;
            labelDisplayName.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDisplayName.ForeColor = Color.FromArgb(51, 51, 51);
            labelDisplayName.Location = new Point(472, 20);
            labelDisplayName.Margin = new Padding(6, 0, 6, 0);
            labelDisplayName.Name = "labelDisplayName";
            labelDisplayName.Size = new Size(0, 81);
            labelDisplayName.TabIndex = 0;
            // 
            // labelDisplayLocationIcon
            // 
            labelDisplayLocationIcon.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelDisplayLocationIcon.AutoSize = true;
            labelDisplayLocationIcon.Font = new Font("Segoe MDL2 Assets", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDisplayLocationIcon.ForeColor = Color.FromArgb(107, 107, 107);
            labelDisplayLocationIcon.Location = new Point(476, 119);
            labelDisplayLocationIcon.Margin = new Padding(6, 0, 6, 0);
            labelDisplayLocationIcon.Name = "labelDisplayLocationIcon";
            labelDisplayLocationIcon.Size = new Size(49, 34);
            labelDisplayLocationIcon.TabIndex = 1;
            labelDisplayLocationIcon.Text = "";
            // 
            // labelDisplayLocation
            // 
            labelDisplayLocation.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelDisplayLocation.AutoSize = true;
            labelDisplayLocation.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDisplayLocation.ForeColor = Color.FromArgb(107, 107, 107);
            labelDisplayLocation.Location = new Point(523, 113);
            labelDisplayLocation.Margin = new Padding(6, 0, 6, 0);
            labelDisplayLocation.Name = "labelDisplayLocation";
            labelDisplayLocation.Size = new Size(0, 46);
            labelDisplayLocation.TabIndex = 2;
            // 
            // roundedPanelPhotos
            // 
            roundedPanelPhotos.Anchor = AnchorStyles.Top | AnchorStyles.Left;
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
            roundedPanelPhotos.Location = new Point(72, 1648);
            roundedPanelPhotos.Margin = new Padding(6, 6, 6, 6);
            roundedPanelPhotos.MinimumSize = new Size(2338, 369);
            roundedPanelPhotos.Name = "roundedPanelPhotos";
            roundedPanelPhotos.Padding = new Padding(0, 0, 0, 37);
            roundedPanelPhotos.Size = new Size(2338, 369);
            roundedPanelPhotos.TabIndex = 2;
            // 
            // roundedPanelPhotosIcon
            // 
            roundedPanelPhotosIcon.BackColor = Color.FromArgb(248, 230, 234);
            roundedPanelPhotosIcon.Controls.Add(labelPhotosIcon);
            roundedPanelPhotosIcon.CornerRadius = 8;
            roundedPanelPhotosIcon.Location = new Point(38, 37);
            roundedPanelPhotosIcon.Margin = new Padding(6, 6, 6, 6);
            roundedPanelPhotosIcon.Name = "roundedPanelPhotosIcon";
            roundedPanelPhotosIcon.Size = new Size(76, 74);
            roundedPanelPhotosIcon.TabIndex = 0;
            // 
            // labelPhotosIcon
            // 
            labelPhotosIcon.BackColor = Color.Transparent;
            labelPhotosIcon.Dock = DockStyle.Fill;
            labelPhotosIcon.Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPhotosIcon.ForeColor = Color.FromArgb(128, 0, 32);
            labelPhotosIcon.Location = new Point(0, 0);
            labelPhotosIcon.Margin = new Padding(6, 0, 6, 0);
            labelPhotosIcon.Name = "labelPhotosIcon";
            labelPhotosIcon.Size = new Size(76, 74);
            labelPhotosIcon.TabIndex = 0;
            labelPhotosIcon.TextAlign = ContentAlignment.MiddleCenter;
            labelPhotosIcon.Paint += LabelPhotosIcon_Paint;
            // 
            // panelPhotosLine
            // 
            panelPhotosLine.BackColor = Color.FromArgb(229, 231, 235);
            panelPhotosLine.Location = new Point(38, 139);
            panelPhotosLine.Margin = new Padding(6, 6, 6, 6);
            panelPhotosLine.Name = "panelPhotosLine";
            panelPhotosLine.Size = new Size(2261, 2);
            panelPhotosLine.TabIndex = 3;
            // 
            // ProfileForm
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMargin = new Size(0, 24);
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(2482, 2163);
            Controls.Add(pictureBoxProfile);
            Controls.Add(roundedPanelPhotos);
            Controls.Add(labelProfileError);
            Controls.Add(roundedPanelAbout);
            Controls.Add(roundedPanelPersonal);
            Controls.Add(panelIdentity);
            Controls.Add(panelBanner);
            Controls.Add(panelHeader);
            ForeColor = Color.FromArgb(51, 51, 51);
            Margin = new Padding(6, 6, 6, 6);
            MinimumSize = new Size(2089, 1343);
            Name = "ProfileForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "My Profile - DateConnect";
            ((System.ComponentModel.ISupportInitialize)pictureBoxProfile).EndInit();
            roundedPanelPersonal.ResumeLayout(false);
            roundedPanelPersonal.PerformLayout();
            roundedPanelPersonalIcon.ResumeLayout(false);
            roundedPanelPreferencesIcon.ResumeLayout(false);
            roundedPanelAbout.ResumeLayout(false);
            roundedPanelAbout.PerformLayout();
            roundedPanelAboutIcon.ResumeLayout(false);
            roundedPanelBioBox.ResumeLayout(false);
            roundedPanelBioBox.PerformLayout();
            contextMenuStripPhoto.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelIdentity.ResumeLayout(false);
            panelIdentity.PerformLayout();
            roundedPanelPhotos.ResumeLayout(false);
            roundedPanelPhotos.PerformLayout();
            roundedPanelPhotosIcon.ResumeLayout(false);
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
        private Label labelPreferredGender;
        private CheckedListBox checkedListBoxPreferredGender;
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