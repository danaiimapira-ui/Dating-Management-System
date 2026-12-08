namespace DateConnect
{
    partial class ViewProfileForm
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
            panelHeader = new Panel();
            labelTitle = new Label();
            buttonGoBack = new RoundedButton();
            buttonMore = new RoundedButton();
            panelBanner = new SmoothPanel();
            pictureBoxProfile = new PictureBox();
            panelIdentity = new Panel();
            labelDisplayName = new Label();
            labelDisplayLocationIcon = new Label();
            labelDisplayLocation = new Label();
            labelMatchBadge = new Label();
            buttonMatch = new RoundedButton();
            buttonUnmatch = new RoundedButton();
            buttonSendMessage = new RoundedButton();
            buttonDecline = new RoundedButton();
            roundedPanelPersonal = new RoundedPanel();
            roundedPanelPersonalIcon = new RoundedPanel();
            labelPersonalIcon = new Label();
            panelPersonalLine = new Panel();
            labelPersonalTitle = new Label();
            labelName = new Label();
            roundedPanelNameBox = new RoundedPanel();
            labelNameValue = new Label();
            labelAge = new Label();
            roundedPanelAgeBox = new RoundedPanel();
            labelAgeValue = new Label();
            labelGender = new Label();
            roundedPanelGenderBox = new RoundedPanel();
            labelGenderValue = new Label();
            labelLocation = new Label();
            roundedPanelLocationBox = new RoundedPanel();
            labelLocationValue = new Label();
            roundedPanelAbout = new RoundedPanel();
            flowLayoutPanelInterests = new FlowLayoutPanel();
            roundedPanelAboutIcon = new RoundedPanel();
            labelAboutIcon = new Label();
            panelAboutLine = new Panel();
            labelAboutTitle = new Label();
            labelBiography = new Label();
            roundedPanelBiographyBox = new RoundedPanel();
            labelBiographyValue = new Label();
            labelInterests = new Label();
            roundedPanelPhotos = new RoundedPanel();
            flowLayoutPanelPhotos = new FlowLayoutPanel();
            roundedPanelPhotosIcon = new RoundedPanel();
            labelPhotosIcon = new Label();
            panelPhotosLine = new Panel();
            labelPhotosTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxProfile).BeginInit();
            panelHeader.SuspendLayout();
            panelBanner.SuspendLayout();
            panelIdentity.SuspendLayout();
            roundedPanelPersonal.SuspendLayout();
            roundedPanelPersonalIcon.SuspendLayout();
            panelPersonalLine.SuspendLayout();
            roundedPanelNameBox.SuspendLayout();
            roundedPanelAgeBox.SuspendLayout();
            roundedPanelGenderBox.SuspendLayout();
            roundedPanelLocationBox.SuspendLayout();
            roundedPanelAbout.SuspendLayout();
            flowLayoutPanelInterests.SuspendLayout();
            roundedPanelAboutIcon.SuspendLayout();
            panelAboutLine.SuspendLayout();
            roundedPanelBiographyBox.SuspendLayout();
            roundedPanelPhotos.SuspendLayout();
            flowLayoutPanelPhotos.SuspendLayout();
            roundedPanelPhotosIcon.SuspendLayout();
            panelPhotosLine.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(128, 0, 32);
            panelHeader.Controls.Add(labelTitle);
            panelHeader.Controls.Add(buttonGoBack);
            panelHeader.Controls.Add(buttonMore);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1060, 52);
            // 
            // labelTitle
            // 
            labelTitle.Anchor = AnchorStyles.Top;
            labelTitle.BackColor = Color.Transparent;
            labelTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(380, 6);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(300, 40);
            labelTitle.Text = "View profile";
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
            buttonGoBack.ForeColor = Color.White;
            buttonGoBack.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonGoBack.IconText = "";
            buttonGoBack.Location = new Point(16, 8);
            buttonGoBack.Name = "buttonGoBack";
            buttonGoBack.Size = new Size(140, 36);
            buttonGoBack.Text = "Go back";
            buttonGoBack.UseVisualStyleBackColor = false;
            buttonGoBack.Click += buttonGoBack_Click;
            // 
            // buttonMore
            // 
            buttonMore.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonMore.BackColor = Color.FromArgb(128, 0, 32);
            buttonMore.BorderColor = Color.Transparent;
            buttonMore.BorderThickness = 0;
            buttonMore.CornerRadius = 19;
            buttonMore.Cursor = Cursors.Hand;
            buttonMore.DrawDotsIcon = true;
            buttonMore.FlatStyle = FlatStyle.Flat;
            buttonMore.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonMore.ForeColor = Color.White;
            buttonMore.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonMore.IconText = "";
            buttonMore.Location = new Point(1006, 7);
            buttonMore.Name = "buttonMore";
            buttonMore.Size = new Size(38, 38);
            buttonMore.Text = "";
            buttonMore.UseVisualStyleBackColor = false;
            buttonMore.Click += buttonMore_Click;
            // 
            // panelBanner
            // 
            panelBanner.BackColor = Color.FromArgb(128, 0, 32);
            panelBanner.Dock = DockStyle.Top;
            panelBanner.Name = "panelBanner";
            panelBanner.Size = new Size(1060, 110);
            panelBanner.Paint += PanelBanner_Paint;
            panelBanner.Resize += PanelBanner_Resize;
            // 
            // pictureBoxProfile
            // 
            pictureBoxProfile.BackColor = Color.White;
            pictureBoxProfile.Location = new Point(465, 97);
            pictureBoxProfile.Name = "pictureBoxProfile";
            pictureBoxProfile.Size = new Size(130, 130);
            pictureBoxProfile.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxProfile.TabStop = false;
            pictureBoxProfile.Paint += PictureBoxProfile_Paint;
            // 
            // panelIdentity
            // 
            panelIdentity.BackColor = Color.FromArgb(255, 248, 245);
            panelIdentity.Controls.Add(labelDisplayName);
            panelIdentity.Controls.Add(labelDisplayLocationIcon);
            panelIdentity.Controls.Add(labelDisplayLocation);
            panelIdentity.Controls.Add(labelMatchBadge);
            panelIdentity.Controls.Add(buttonMatch);
            panelIdentity.Controls.Add(buttonUnmatch);
            panelIdentity.Controls.Add(buttonSendMessage);
            panelIdentity.Controls.Add(buttonDecline);
            panelIdentity.Dock = DockStyle.Top;
            panelIdentity.Name = "panelIdentity";
            panelIdentity.Size = new Size(1060, 170);
            panelIdentity.Resize += PanelIdentity_Resize;
            // 
            // labelDisplayName
            // 
            labelDisplayName.AutoSize = true;
            labelDisplayName.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDisplayName.ForeColor = Color.FromArgb(51, 51, 51);
            labelDisplayName.Location = new Point(0, 0);
            labelDisplayName.Name = "labelDisplayName";
            labelDisplayName.Text = "";
            // 
            // labelDisplayLocationIcon
            // 
            labelDisplayLocationIcon.Location = new Point(0, 0);
            labelDisplayLocationIcon.Name = "labelDisplayLocationIcon";
            labelDisplayLocationIcon.Size = new Size(16, 20);
            // 
            // labelDisplayLocation
            // 
            labelDisplayLocation.AutoSize = true;
            labelDisplayLocation.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDisplayLocation.ForeColor = Color.FromArgb(107, 107, 107);
            labelDisplayLocation.Location = new Point(0, 0);
            labelDisplayLocation.Name = "labelDisplayLocation";
            labelDisplayLocation.Text = "";
            // 
            // labelMatchBadge
            // 
            labelMatchBadge.AutoSize = true;
            labelMatchBadge.BackColor = Color.FromArgb(248, 214, 224);
            labelMatchBadge.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMatchBadge.ForeColor = Color.FromArgb(128, 0, 32);
            labelMatchBadge.Location = new Point(0, 0);
            labelMatchBadge.Name = "labelMatchBadge";
            labelMatchBadge.Padding = new Padding(10, 3, 10, 3);
            labelMatchBadge.Text = "♥  Mutual match";
            labelMatchBadge.Visible = false;
            // 
            // buttonMatch
            // 
            buttonMatch.BackColor = Color.FromArgb(128, 0, 32);
            buttonMatch.BorderColor = Color.FromArgb(128, 0, 32);
            buttonMatch.CornerRadius = 10;
            buttonMatch.Cursor = Cursors.Hand;
            buttonMatch.FlatStyle = FlatStyle.Flat;
            buttonMatch.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonMatch.ForeColor = Color.FromArgb(255, 255, 255);
            buttonMatch.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonMatch.IconText = "";
            buttonMatch.Location = new Point(0, 0);
            buttonMatch.Name = "buttonMatch";
            buttonMatch.Size = new Size(170, 40);
            buttonMatch.Text = "Like";
            buttonMatch.UseVisualStyleBackColor = false;
            buttonMatch.Click += buttonMatch_Click;
            // 
            // buttonUnmatch
            // 
            buttonUnmatch.BackColor = Color.FromArgb(255, 255, 255);
            buttonUnmatch.BorderColor = Color.FromArgb(128, 0, 32);
            buttonUnmatch.CornerRadius = 10;
            buttonUnmatch.Cursor = Cursors.Hand;
            buttonUnmatch.FlatStyle = FlatStyle.Flat;
            buttonUnmatch.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonUnmatch.ForeColor = Color.FromArgb(128, 0, 32);
            buttonUnmatch.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonUnmatch.IconText = "";
            buttonUnmatch.Location = new Point(0, 0);
            buttonUnmatch.Name = "buttonUnmatch";
            buttonUnmatch.Size = new Size(160, 40);
            buttonUnmatch.Text = "Unmatch";
            buttonUnmatch.UseVisualStyleBackColor = false;
            buttonUnmatch.Click += buttonUnmatch_Click;
            // 
            // buttonSendMessage
            // 
            buttonSendMessage.BackColor = Color.FromArgb(128, 0, 32);
            buttonSendMessage.BorderColor = Color.FromArgb(128, 0, 32);
            buttonSendMessage.CornerRadius = 10;
            buttonSendMessage.Cursor = Cursors.Hand;
            buttonSendMessage.FlatStyle = FlatStyle.Flat;
            buttonSendMessage.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSendMessage.ForeColor = Color.FromArgb(255, 255, 255);
            buttonSendMessage.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonSendMessage.IconText = "";
            buttonSendMessage.Location = new Point(0, 0);
            buttonSendMessage.Name = "buttonSendMessage";
            buttonSendMessage.Size = new Size(190, 40);
            buttonSendMessage.Text = "Send message";
            buttonSendMessage.UseVisualStyleBackColor = false;
            buttonSendMessage.Click += buttonSendMessage_Click;
            // 
            // buttonDecline
            // 
            buttonDecline.BackColor = Color.FromArgb(255, 255, 255);
            buttonDecline.BorderColor = Color.FromArgb(128, 0, 32);
            buttonDecline.CornerRadius = 10;
            buttonDecline.Cursor = Cursors.Hand;
            buttonDecline.FlatStyle = FlatStyle.Flat;
            buttonDecline.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDecline.ForeColor = Color.FromArgb(128, 0, 32);
            buttonDecline.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonDecline.IconText = "";
            buttonDecline.Location = new Point(0, 0);
            buttonDecline.Name = "buttonDecline";
            buttonDecline.Size = new Size(160, 40);
            buttonDecline.Text = "Decline";
            buttonDecline.UseVisualStyleBackColor = false;
            buttonDecline.Visible = false;
            buttonDecline.Click += buttonDecline_Click;
            // 
            // roundedPanelPersonal
            // 
            roundedPanelPersonal.BackColor = Color.White;
            roundedPanelPersonal.BorderColor = Color.FromArgb(229, 231, 235);
            roundedPanelPersonal.Controls.Add(roundedPanelPersonalIcon);
            roundedPanelPersonal.Controls.Add(labelPersonalTitle);
            roundedPanelPersonal.Controls.Add(panelPersonalLine);
            roundedPanelPersonal.Controls.Add(labelName);
            roundedPanelPersonal.Controls.Add(roundedPanelNameBox);
            roundedPanelPersonal.Controls.Add(labelAge);
            roundedPanelPersonal.Controls.Add(roundedPanelAgeBox);
            roundedPanelPersonal.Controls.Add(labelGender);
            roundedPanelPersonal.Controls.Add(roundedPanelGenderBox);
            roundedPanelPersonal.Controls.Add(labelLocation);
            roundedPanelPersonal.Controls.Add(roundedPanelLocationBox);
            roundedPanelPersonal.CornerRadius = 14;
            roundedPanelPersonal.Location = new Point(40, 340);
            roundedPanelPersonal.Name = "roundedPanelPersonal";
            roundedPanelPersonal.Size = new Size(479, 270);
            // 
            // roundedPanelPersonalIcon
            // 
            roundedPanelPersonalIcon.BackColor = Color.FromArgb(248, 230, 234);
            roundedPanelPersonalIcon.Controls.Add(labelPersonalIcon);
            roundedPanelPersonalIcon.CornerRadius = 8;
            roundedPanelPersonalIcon.Location = new Point(16, 15);
            roundedPanelPersonalIcon.Name = "roundedPanelPersonalIcon";
            roundedPanelPersonalIcon.Size = new Size(32, 31);
            // 
            // labelPersonalIcon
            // 
            labelPersonalIcon.BackColor = Color.Transparent;
            labelPersonalIcon.Dock = DockStyle.Fill;
            labelPersonalIcon.Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPersonalIcon.ForeColor = Color.FromArgb(128, 0, 32);
            labelPersonalIcon.Name = "labelPersonalIcon";
            labelPersonalIcon.Text = "";
            labelPersonalIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelPersonalTitle
            // 
            labelPersonalTitle.AutoSize = true;
            labelPersonalTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPersonalTitle.ForeColor = Color.FromArgb(128, 0, 32);
            labelPersonalTitle.Location = new Point(56, 18);
            labelPersonalTitle.Name = "labelPersonalTitle";
            labelPersonalTitle.Text = "Personal information";
            // 
            // panelPersonalLine
            // 
            panelPersonalLine.BackColor = Color.FromArgb(229, 231, 235);
            panelPersonalLine.Location = new Point(16, 58);
            panelPersonalLine.Name = "panelPersonalLine";
            panelPersonalLine.Size = new Size(447, 1);
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelName.ForeColor = Color.FromArgb(107, 107, 107);
            labelName.Location = new Point(16, 81);
            labelName.Name = "labelName";
            labelName.Text = "Name";
            // 
            // roundedPanelNameBox
            // 
            roundedPanelNameBox.BackColor = Color.FromArgb(247, 247, 247);
            roundedPanelNameBox.BorderColor = Color.FromArgb(229, 231, 235);
            roundedPanelNameBox.Controls.Add(labelNameValue);
            roundedPanelNameBox.CornerRadius = 8;
            roundedPanelNameBox.Location = new Point(168, 74);
            roundedPanelNameBox.Name = "roundedPanelNameBox";
            roundedPanelNameBox.Padding = new Padding(10, 2, 10, 2);
            roundedPanelNameBox.Size = new Size(295, 34);
            // 
            // labelNameValue
            // 
            labelNameValue.AutoEllipsis = true;
            labelNameValue.BackColor = Color.FromArgb(247, 247, 247);
            labelNameValue.Dock = DockStyle.Fill;
            labelNameValue.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelNameValue.ForeColor = Color.FromArgb(51, 51, 51);
            labelNameValue.Name = "labelNameValue";
            labelNameValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // labelAge
            // 
            labelAge.AutoSize = true;
            labelAge.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAge.ForeColor = Color.FromArgb(107, 107, 107);
            labelAge.Location = new Point(16, 127);
            labelAge.Name = "labelAge";
            labelAge.Text = "Age";
            // 
            // roundedPanelAgeBox
            // 
            roundedPanelAgeBox.BackColor = Color.FromArgb(247, 247, 247);
            roundedPanelAgeBox.BorderColor = Color.FromArgb(229, 231, 235);
            roundedPanelAgeBox.Controls.Add(labelAgeValue);
            roundedPanelAgeBox.CornerRadius = 8;
            roundedPanelAgeBox.Location = new Point(168, 120);
            roundedPanelAgeBox.Name = "roundedPanelAgeBox";
            roundedPanelAgeBox.Padding = new Padding(10, 2, 10, 2);
            roundedPanelAgeBox.Size = new Size(295, 34);
            // 
            // labelAgeValue
            // 
            labelAgeValue.AutoEllipsis = true;
            labelAgeValue.BackColor = Color.FromArgb(247, 247, 247);
            labelAgeValue.Dock = DockStyle.Fill;
            labelAgeValue.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelAgeValue.ForeColor = Color.FromArgb(51, 51, 51);
            labelAgeValue.Name = "labelAgeValue";
            labelAgeValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // labelGender
            // 
            labelGender.AutoSize = true;
            labelGender.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelGender.ForeColor = Color.FromArgb(107, 107, 107);
            labelGender.Location = new Point(16, 173);
            labelGender.Name = "labelGender";
            labelGender.Text = "Gender";
            // 
            // roundedPanelGenderBox
            // 
            roundedPanelGenderBox.BackColor = Color.FromArgb(247, 247, 247);
            roundedPanelGenderBox.BorderColor = Color.FromArgb(229, 231, 235);
            roundedPanelGenderBox.Controls.Add(labelGenderValue);
            roundedPanelGenderBox.CornerRadius = 8;
            roundedPanelGenderBox.Location = new Point(168, 166);
            roundedPanelGenderBox.Name = "roundedPanelGenderBox";
            roundedPanelGenderBox.Padding = new Padding(10, 2, 10, 2);
            roundedPanelGenderBox.Size = new Size(295, 34);
            // 
            // labelGenderValue
            // 
            labelGenderValue.AutoEllipsis = true;
            labelGenderValue.BackColor = Color.FromArgb(247, 247, 247);
            labelGenderValue.Dock = DockStyle.Fill;
            labelGenderValue.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelGenderValue.ForeColor = Color.FromArgb(51, 51, 51);
            labelGenderValue.Name = "labelGenderValue";
            labelGenderValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // labelLocation
            // 
            labelLocation.AutoSize = true;
            labelLocation.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLocation.ForeColor = Color.FromArgb(107, 107, 107);
            labelLocation.Location = new Point(16, 219);
            labelLocation.Name = "labelLocation";
            labelLocation.Text = "Location";
            // 
            // roundedPanelLocationBox
            // 
            roundedPanelLocationBox.BackColor = Color.FromArgb(247, 247, 247);
            roundedPanelLocationBox.BorderColor = Color.FromArgb(229, 231, 235);
            roundedPanelLocationBox.Controls.Add(labelLocationValue);
            roundedPanelLocationBox.CornerRadius = 8;
            roundedPanelLocationBox.Location = new Point(168, 212);
            roundedPanelLocationBox.Name = "roundedPanelLocationBox";
            roundedPanelLocationBox.Padding = new Padding(10, 2, 10, 2);
            roundedPanelLocationBox.Size = new Size(295, 34);
            // 
            // labelLocationValue
            // 
            labelLocationValue.AutoEllipsis = true;
            labelLocationValue.BackColor = Color.FromArgb(247, 247, 247);
            labelLocationValue.Dock = DockStyle.Fill;
            labelLocationValue.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelLocationValue.ForeColor = Color.FromArgb(51, 51, 51);
            labelLocationValue.Name = "labelLocationValue";
            labelLocationValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // roundedPanelAbout
            // 
            roundedPanelAbout.BackColor = Color.White;
            roundedPanelAbout.BorderColor = Color.FromArgb(229, 231, 235);
            roundedPanelAbout.Controls.Add(roundedPanelAboutIcon);
            roundedPanelAbout.Controls.Add(labelAboutTitle);
            roundedPanelAbout.Controls.Add(panelAboutLine);
            roundedPanelAbout.Controls.Add(labelBiography);
            roundedPanelAbout.Controls.Add(roundedPanelBiographyBox);
            roundedPanelAbout.Controls.Add(labelInterests);
            roundedPanelAbout.Controls.Add(flowLayoutPanelInterests);
            roundedPanelAbout.CornerRadius = 14;
            roundedPanelAbout.Location = new Point(541, 340);
            roundedPanelAbout.Name = "roundedPanelAbout";
            roundedPanelAbout.Size = new Size(479, 270);
            // 
            // roundedPanelAboutIcon
            // 
            roundedPanelAboutIcon.BackColor = Color.FromArgb(248, 230, 234);
            roundedPanelAboutIcon.Controls.Add(labelAboutIcon);
            roundedPanelAboutIcon.CornerRadius = 8;
            roundedPanelAboutIcon.Location = new Point(16, 15);
            roundedPanelAboutIcon.Name = "roundedPanelAboutIcon";
            roundedPanelAboutIcon.Size = new Size(32, 31);
            // 
            // labelAboutIcon
            // 
            labelAboutIcon.BackColor = Color.Transparent;
            labelAboutIcon.Dock = DockStyle.Fill;
            labelAboutIcon.Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelAboutIcon.ForeColor = Color.FromArgb(128, 0, 32);
            labelAboutIcon.Name = "labelAboutIcon";
            labelAboutIcon.Text = "";
            labelAboutIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelAboutTitle
            // 
            labelAboutTitle.AutoSize = true;
            labelAboutTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAboutTitle.ForeColor = Color.FromArgb(128, 0, 32);
            labelAboutTitle.Location = new Point(56, 18);
            labelAboutTitle.Name = "labelAboutTitle";
            labelAboutTitle.Text = "About me";
            // 
            // panelAboutLine
            // 
            panelAboutLine.BackColor = Color.FromArgb(229, 231, 235);
            panelAboutLine.Location = new Point(16, 58);
            panelAboutLine.Name = "panelAboutLine";
            panelAboutLine.Size = new Size(447, 1);
            // 
            // labelBiography
            // 
            labelBiography.AutoSize = true;
            labelBiography.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelBiography.ForeColor = Color.FromArgb(107, 107, 107);
            labelBiography.Location = new Point(16, 70);
            labelBiography.Name = "labelBiography";
            labelBiography.Text = "Biography";
            // 
            // roundedPanelBiographyBox
            // 
            roundedPanelBiographyBox.BackColor = Color.FromArgb(247, 247, 247);
            roundedPanelBiographyBox.BorderColor = Color.FromArgb(229, 231, 235);
            roundedPanelBiographyBox.Controls.Add(labelBiographyValue);
            roundedPanelBiographyBox.CornerRadius = 8;
            roundedPanelBiographyBox.Location = new Point(16, 96);
            roundedPanelBiographyBox.Name = "roundedPanelBiographyBox";
            roundedPanelBiographyBox.Padding = new Padding(10, 8, 10, 8);
            roundedPanelBiographyBox.Size = new Size(447, 92);
            // 
            // labelBiographyValue
            // 
            labelBiographyValue.AutoEllipsis = true;
            labelBiographyValue.BackColor = Color.FromArgb(247, 247, 247);
            labelBiographyValue.Dock = DockStyle.Fill;
            labelBiographyValue.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelBiographyValue.ForeColor = Color.FromArgb(51, 51, 51);
            labelBiographyValue.Name = "labelBiographyValue";
            labelBiographyValue.TextAlign = ContentAlignment.TopLeft;
            // 
            // labelInterests
            // 
            labelInterests.AutoSize = true;
            labelInterests.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelInterests.ForeColor = Color.FromArgb(107, 107, 107);
            labelInterests.Location = new Point(16, 198);
            labelInterests.Name = "labelInterests";
            labelInterests.Text = "Interests";
            // 
            // flowLayoutPanelInterests
            // 
            flowLayoutPanelInterests.BackColor = Color.White;
            flowLayoutPanelInterests.Location = new Point(16, 224);
            flowLayoutPanelInterests.Name = "flowLayoutPanelInterests";
            flowLayoutPanelInterests.Size = new Size(447, 40);
            // 
            // roundedPanelPhotos
            // 
            roundedPanelPhotos.AutoSize = true;
            roundedPanelPhotos.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            roundedPanelPhotos.BackColor = Color.White;
            roundedPanelPhotos.BorderColor = Color.FromArgb(229, 231, 235);
            roundedPanelPhotos.Controls.Add(roundedPanelPhotosIcon);
            roundedPanelPhotos.Controls.Add(labelPhotosTitle);
            roundedPanelPhotos.Controls.Add(panelPhotosLine);
            roundedPanelPhotos.Controls.Add(flowLayoutPanelPhotos);
            roundedPanelPhotos.CornerRadius = 14;
            roundedPanelPhotos.Location = new Point(40, 632);
            roundedPanelPhotos.MinimumSize = new Size(980, 150);
            roundedPanelPhotos.Name = "roundedPanelPhotos";
            roundedPanelPhotos.Padding = new Padding(0, 0, 0, 16);
            roundedPanelPhotos.Size = new Size(980, 150);
            // 
            // roundedPanelPhotosIcon
            // 
            roundedPanelPhotosIcon.BackColor = Color.FromArgb(248, 230, 234);
            roundedPanelPhotosIcon.Controls.Add(labelPhotosIcon);
            roundedPanelPhotosIcon.CornerRadius = 8;
            roundedPanelPhotosIcon.Location = new Point(16, 15);
            roundedPanelPhotosIcon.Name = "roundedPanelPhotosIcon";
            roundedPanelPhotosIcon.Size = new Size(32, 31);
            // 
            // labelPhotosIcon
            // 
            labelPhotosIcon.BackColor = Color.Transparent;
            labelPhotosIcon.Dock = DockStyle.Fill;
            labelPhotosIcon.Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPhotosIcon.ForeColor = Color.FromArgb(128, 0, 32);
            labelPhotosIcon.Name = "labelPhotosIcon";
            labelPhotosIcon.Text = "";
            labelPhotosIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelPhotosTitle
            // 
            labelPhotosTitle.AutoSize = true;
            labelPhotosTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPhotosTitle.ForeColor = Color.FromArgb(128, 0, 32);
            labelPhotosTitle.Location = new Point(56, 18);
            labelPhotosTitle.Name = "labelPhotosTitle";
            labelPhotosTitle.Text = "Photos (0)";
            // 
            // panelPhotosLine
            // 
            panelPhotosLine.BackColor = Color.FromArgb(229, 231, 235);
            panelPhotosLine.Location = new Point(16, 58);
            panelPhotosLine.Name = "panelPhotosLine";
            panelPhotosLine.Size = new Size(948, 1);
            labelPhotosIcon.Paint += LabelPhotosIcon_Paint;
            // 
            // flowLayoutPanelPhotos
            // 
            flowLayoutPanelPhotos.AutoSize = true;
            flowLayoutPanelPhotos.BackColor = Color.White;
            flowLayoutPanelPhotos.Location = new Point(9, 68);
            flowLayoutPanelPhotos.MaximumSize = new Size(962, 0);
            flowLayoutPanelPhotos.MinimumSize = new Size(962, 34);
            flowLayoutPanelPhotos.Name = "flowLayoutPanelPhotos";
            flowLayoutPanelPhotos.Size = new Size(962, 34);
            // 
            // ViewProfileForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMargin = new Size(0, 24);
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1060, 900);
            Controls.Add(pictureBoxProfile);
            Controls.Add(roundedPanelPhotos);
            Controls.Add(roundedPanelAbout);
            Controls.Add(roundedPanelPersonal);
            Controls.Add(panelIdentity);
            Controls.Add(panelBanner);
            Controls.Add(panelHeader);
            ForeColor = Color.FromArgb(51, 51, 51);
            MinimumSize = new Size(860, 560);
            Name = "ViewProfileForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "View Profile - DateConnect";
            ((System.ComponentModel.ISupportInitialize)pictureBoxProfile).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelBanner.ResumeLayout(false);
            panelBanner.PerformLayout();
            panelIdentity.ResumeLayout(false);
            panelIdentity.PerformLayout();
            roundedPanelPersonal.ResumeLayout(false);
            roundedPanelPersonal.PerformLayout();
            roundedPanelPersonalIcon.ResumeLayout(false);
            roundedPanelPersonalIcon.PerformLayout();
            panelPersonalLine.ResumeLayout(false);
            panelPersonalLine.PerformLayout();
            roundedPanelNameBox.ResumeLayout(false);
            roundedPanelNameBox.PerformLayout();
            roundedPanelAgeBox.ResumeLayout(false);
            roundedPanelAgeBox.PerformLayout();
            roundedPanelGenderBox.ResumeLayout(false);
            roundedPanelGenderBox.PerformLayout();
            roundedPanelLocationBox.ResumeLayout(false);
            roundedPanelLocationBox.PerformLayout();
            roundedPanelAbout.ResumeLayout(false);
            roundedPanelAbout.PerformLayout();
            flowLayoutPanelInterests.ResumeLayout(false);
            flowLayoutPanelInterests.PerformLayout();
            roundedPanelAboutIcon.ResumeLayout(false);
            roundedPanelAboutIcon.PerformLayout();
            panelAboutLine.ResumeLayout(false);
            panelAboutLine.PerformLayout();
            roundedPanelBiographyBox.ResumeLayout(false);
            roundedPanelBiographyBox.PerformLayout();
            roundedPanelPhotos.ResumeLayout(false);
            roundedPanelPhotos.PerformLayout();
            flowLayoutPanelPhotos.ResumeLayout(false);
            flowLayoutPanelPhotos.PerformLayout();
            roundedPanelPhotosIcon.ResumeLayout(false);
            roundedPanelPhotosIcon.PerformLayout();
            panelPhotosLine.ResumeLayout(false);
            panelPhotosLine.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelHeader;
        private Label labelTitle;
        private RoundedButton buttonGoBack;
        private RoundedButton buttonMore;
        private SmoothPanel panelBanner;
        private PictureBox pictureBoxProfile;
        private Panel panelIdentity;
        private Label labelDisplayName;
        private Label labelDisplayLocationIcon;
        private Label labelDisplayLocation;
        private Label labelMatchBadge;
        private RoundedButton buttonMatch;
        private RoundedButton buttonUnmatch;
        private RoundedButton buttonSendMessage;
        private RoundedButton buttonDecline;
        private RoundedPanel roundedPanelPersonal;
        private RoundedPanel roundedPanelPersonalIcon;
        private Label labelPersonalIcon;
        private Panel panelPersonalLine;
        private Label labelPersonalTitle;
        private Label labelName;
        private RoundedPanel roundedPanelNameBox;
        private Label labelNameValue;
        private Label labelAge;
        private RoundedPanel roundedPanelAgeBox;
        private Label labelAgeValue;
        private Label labelGender;
        private RoundedPanel roundedPanelGenderBox;
        private Label labelGenderValue;
        private Label labelLocation;
        private RoundedPanel roundedPanelLocationBox;
        private Label labelLocationValue;
        private RoundedPanel roundedPanelAbout;
        private FlowLayoutPanel flowLayoutPanelInterests;
        private RoundedPanel roundedPanelAboutIcon;
        private Label labelAboutIcon;
        private Panel panelAboutLine;
        private Label labelAboutTitle;
        private Label labelBiography;
        private RoundedPanel roundedPanelBiographyBox;
        private Label labelBiographyValue;
        private Label labelInterests;
        private RoundedPanel roundedPanelPhotos;
        private FlowLayoutPanel flowLayoutPanelPhotos;
        private RoundedPanel roundedPanelPhotosIcon;
        private Label labelPhotosIcon;
        private Panel panelPhotosLine;
        private Label labelPhotosTitle;
    }
}