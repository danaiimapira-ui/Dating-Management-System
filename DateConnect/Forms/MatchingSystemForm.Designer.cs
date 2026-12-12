namespace DateConnect
{
    partial class MatchingSystemForm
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
            buttonGoBack = new RoundedButton();
            labelHeaderTitle = new Label();
            roundedPanelCard = new RoundedPanel();
            panelEmpty = new Panel();
            labelEmptyIcon = new Label();
            labelEmptyTitle = new Label();
            labelEmptyText = new Label();
            buttonEmptyBack = new RoundedButton();
            pictureBoxPhoto = new PictureBox();
            buttonPrevPhoto = new RoundedButton();
            buttonNextPhoto = new RoundedButton();
            labelPhotoCounter = new Label();
            labelName = new Label();
            labelGenderIcon = new Label();
            labelGender = new Label();
            labelLocationIcon = new Label();
            labelLocation = new Label();
            roundedPanelScore = new RoundedPanel();
            labelScore = new Label();
            labelScoreCaption = new Label();
            panelDividerAbout = new Panel();
            labelAboutIcon = new Label();
            labelAboutTitle = new Label();
            labelBio = new Label();
            panelDividerInterests = new Panel();
            labelInterestsIcon = new Label();
            labelInterestsTitle = new Label();
            flowLayoutPanelInterests = new FlowLayoutPanel();
            buttonPass = new RoundedButton();
            buttonLike = new RoundedButton();
  
            panelHeader.SuspendLayout();
            roundedPanelCard.SuspendLayout();
            panelEmpty.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPhoto).BeginInit();
            pictureBoxPhoto.SuspendLayout();
            roundedPanelScore.SuspendLayout();
            SuspendLayout();

            panelHeader.BackColor = Color.FromArgb(139, 30, 63);
            panelHeader.Controls.Add(buttonGoBack);
            panelHeader.Controls.Add(labelHeaderTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1000, 64);
            panelHeader.TabIndex = 0;

            buttonGoBack.BackColor = Color.FromArgb(139, 30, 63);
            buttonGoBack.BorderColor = Color.White;
            buttonGoBack.CornerRadius = 20;
            buttonGoBack.Cursor = Cursors.Hand;
            buttonGoBack.FlatStyle = FlatStyle.Flat;
            buttonGoBack.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonGoBack.ForeColor = Color.White;
            buttonGoBack.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonGoBack.IconText = "\uE72B";
            buttonGoBack.Location = new Point(16, 12);
            buttonGoBack.Name = "buttonGoBack";
            buttonGoBack.Size = new Size(40, 40);
            buttonGoBack.TabIndex = 0;
            buttonGoBack.UseVisualStyleBackColor = false;
            buttonGoBack.Click += buttonGoBack_Click;

            labelHeaderTitle.Dock = DockStyle.Fill;
            labelHeaderTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelHeaderTitle.ForeColor = Color.White;
            labelHeaderTitle.Location = new Point(0, 0);
            labelHeaderTitle.Name = "labelHeaderTitle";
            labelHeaderTitle.Size = new Size(1000, 64);
            labelHeaderTitle.TabIndex = 1;
            labelHeaderTitle.Text = "Start matching";
            labelHeaderTitle.TextAlign = ContentAlignment.MiddleCenter;

            roundedPanelCard.Anchor = AnchorStyles.None;
            roundedPanelCard.BackColor = Color.White;
            roundedPanelCard.BorderColor = Color.FromArgb(230, 201, 210);
            roundedPanelCard.BorderThickness = 1;
            roundedPanelCard.Controls.Add(panelEmpty);
            roundedPanelCard.Controls.Add(pictureBoxPhoto);
            roundedPanelCard.Controls.Add(labelName);
            roundedPanelCard.Controls.Add(labelGenderIcon);
            roundedPanelCard.Controls.Add(labelGender);
            roundedPanelCard.Controls.Add(labelLocationIcon);
            roundedPanelCard.Controls.Add(labelLocation);
            roundedPanelCard.Controls.Add(roundedPanelScore);
            roundedPanelCard.Controls.Add(panelDividerAbout);
            roundedPanelCard.Controls.Add(labelAboutIcon);
            roundedPanelCard.Controls.Add(labelAboutTitle);
            roundedPanelCard.Controls.Add(labelBio);
            roundedPanelCard.Controls.Add(panelDividerInterests);
            roundedPanelCard.Controls.Add(labelInterestsIcon);
            roundedPanelCard.Controls.Add(labelInterestsTitle);
            roundedPanelCard.Controls.Add(flowLayoutPanelInterests);
            roundedPanelCard.Controls.Add(buttonPass);
            roundedPanelCard.Controls.Add(buttonLike);
            roundedPanelCard.CornerRadius = 18;
            roundedPanelCard.Location = new Point(50, 92);
            roundedPanelCard.Name = "roundedPanelCard";
            roundedPanelCard.Size = new Size(900, 580);
            roundedPanelCard.TabIndex = 1;

            panelEmpty.BackColor = Color.White;
            panelEmpty.Controls.Add(labelEmptyIcon);
            panelEmpty.Controls.Add(labelEmptyTitle);
            panelEmpty.Controls.Add(labelEmptyText);
            panelEmpty.Controls.Add(buttonEmptyBack);
            panelEmpty.Location = new Point(18, 18);
            panelEmpty.Name = "panelEmpty";
            panelEmpty.Size = new Size(864, 544);
            panelEmpty.TabIndex = 0;
            panelEmpty.Visible = false;

            labelEmptyIcon.Font = new Font("Segoe MDL2 Assets", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelEmptyIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelEmptyIcon.Location = new Point(380, 140);
            labelEmptyIcon.Name = "labelEmptyIcon";
            labelEmptyIcon.Size = new Size(100, 100);
            labelEmptyIcon.TabIndex = 0;
            labelEmptyIcon.Text = "\uEB51";
            labelEmptyIcon.TextAlign = ContentAlignment.MiddleCenter;

            labelEmptyTitle.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelEmptyTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelEmptyTitle.Location = new Point(0, 256);
            labelEmptyTitle.Name = "labelEmptyTitle";
            labelEmptyTitle.Size = new Size(860, 44);
            labelEmptyTitle.TabIndex = 1;
            labelEmptyTitle.Text = "You've seen everyone for now";
            labelEmptyTitle.TextAlign = ContentAlignment.MiddleCenter;

            labelEmptyText.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelEmptyText.ForeColor = Color.FromArgb(90, 58, 68);
            labelEmptyText.Location = new Point(180, 304);
            labelEmptyText.Name = "labelEmptyText";
            labelEmptyText.Size = new Size(500, 56);
            labelEmptyText.TabIndex = 2;
            labelEmptyText.Text = "Check back later for new people, or see who you've already matched with.";
            labelEmptyText.TextAlign = ContentAlignment.TopCenter;

            buttonEmptyBack.BackColor = Color.FromArgb(139, 30, 63);
            buttonEmptyBack.CornerRadius = 23;
            buttonEmptyBack.Cursor = Cursors.Hand;
            buttonEmptyBack.FlatStyle = FlatStyle.Flat;
            buttonEmptyBack.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonEmptyBack.ForeColor = Color.White;
            buttonEmptyBack.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonEmptyBack.IconText = "\uE72B";
            buttonEmptyBack.Location = new Point(350, 376);
            buttonEmptyBack.Name = "buttonEmptyBack";
            buttonEmptyBack.Size = new Size(160, 46);
            buttonEmptyBack.TabIndex = 3;
            buttonEmptyBack.Text = "Go back";
            buttonEmptyBack.UseVisualStyleBackColor = false;
            buttonEmptyBack.Click += buttonGoBack_Click;

            pictureBoxPhoto.BackColor = Color.FromArgb(244, 230, 234);
            pictureBoxPhoto.Controls.Add(buttonPrevPhoto);
            pictureBoxPhoto.Controls.Add(buttonNextPhoto);
            pictureBoxPhoto.Controls.Add(labelPhotoCounter);
            pictureBoxPhoto.Location = new Point(18, 18);
            pictureBoxPhoto.Name = "pictureBoxPhoto";
            pictureBoxPhoto.Size = new Size(420, 544);
            pictureBoxPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxPhoto.TabIndex = 1;
            pictureBoxPhoto.TabStop = false;

            buttonPrevPhoto.BackColor = Color.FromArgb(139, 30, 63);
            buttonPrevPhoto.CornerRadius = 18;
            buttonPrevPhoto.Cursor = Cursors.Hand;
            buttonPrevPhoto.FlatStyle = FlatStyle.Flat;
            buttonPrevPhoto.FlatAppearance.BorderSize = 0;
            buttonPrevPhoto.FlatAppearance.MouseOverBackColor = Color.FromArgb(139, 30, 63);
            buttonPrevPhoto.FlatAppearance.MouseDownBackColor = Color.FromArgb(112, 22, 50);
            buttonPrevPhoto.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonPrevPhoto.ForeColor = Color.White;
            buttonPrevPhoto.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonPrevPhoto.IconText = "\uE76B";
            buttonPrevPhoto.Location = new Point(12, 254);
            buttonPrevPhoto.Name = "buttonPrevPhoto";
            buttonPrevPhoto.Size = new Size(36, 36);
            buttonPrevPhoto.TabIndex = 0;
            buttonPrevPhoto.UseVisualStyleBackColor = false;
            buttonPrevPhoto.Visible = false;
            buttonPrevPhoto.Click += buttonPrevPhoto_Click;

            buttonNextPhoto.BackColor = Color.FromArgb(139, 30, 63);
            buttonNextPhoto.CornerRadius = 18;
            buttonNextPhoto.Cursor = Cursors.Hand;
            buttonNextPhoto.FlatStyle = FlatStyle.Flat;
            buttonNextPhoto.FlatAppearance.BorderSize = 0;
            buttonNextPhoto.FlatAppearance.MouseOverBackColor = Color.FromArgb(139, 30, 63);
            buttonNextPhoto.FlatAppearance.MouseDownBackColor = Color.FromArgb(112, 22, 50);
            buttonNextPhoto.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonNextPhoto.ForeColor = Color.White;
            buttonNextPhoto.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonNextPhoto.IconText = "\uE76C";
            buttonNextPhoto.Location = new Point(372, 254);
            buttonNextPhoto.Name = "buttonNextPhoto";
            buttonNextPhoto.Size = new Size(36, 36);
            buttonNextPhoto.TabIndex = 1;
            buttonNextPhoto.UseVisualStyleBackColor = false;
            buttonNextPhoto.Visible = false;
            buttonNextPhoto.Click += buttonNextPhoto_Click;

            labelPhotoCounter.BackColor = Color.Transparent;
            labelPhotoCounter.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPhotoCounter.ForeColor = Color.FromArgb(139, 30, 63);
            labelPhotoCounter.Location = new Point(160, 510);
            labelPhotoCounter.Name = "labelPhotoCounter";
            labelPhotoCounter.Size = new Size(100, 24);
            labelPhotoCounter.TabIndex = 2;
            labelPhotoCounter.Text = "No photos";
            labelPhotoCounter.TextAlign = ContentAlignment.MiddleCenter;

            labelName.AutoEllipsis = true;
            labelName.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelName.ForeColor = Color.FromArgb(139, 30, 63);
            labelName.Location = new Point(456, 22);
            labelName.Name = "labelName";
            labelName.Size = new Size(296, 48);
            labelName.TabIndex = 2;
            labelName.Text = "Loading...";

            labelGenderIcon.Font = new Font("Segoe UI Symbol", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelGenderIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelGenderIcon.Location = new Point(458, 76);
            labelGenderIcon.Name = "labelGenderIcon";
            labelGenderIcon.Size = new Size(24, 26);
            labelGenderIcon.TabIndex = 3;
            labelGenderIcon.TextAlign = ContentAlignment.MiddleCenter;

            labelGender.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelGender.ForeColor = Color.FromArgb(90, 58, 68);
            labelGender.Location = new Point(486, 76);
            labelGender.Name = "labelGender";
            labelGender.Size = new Size(266, 26);
            labelGender.TabIndex = 4;
            labelGender.TextAlign = ContentAlignment.MiddleLeft;

            labelLocationIcon.Font = new Font("Segoe MDL2 Assets", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelLocationIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelLocationIcon.Location = new Point(458, 104);
            labelLocationIcon.Name = "labelLocationIcon";
            labelLocationIcon.Size = new Size(24, 26);
            labelLocationIcon.TabIndex = 5;
            labelLocationIcon.Text = "\uE707";
            labelLocationIcon.TextAlign = ContentAlignment.MiddleCenter;

            labelLocation.AutoEllipsis = true;
            labelLocation.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelLocation.ForeColor = Color.FromArgb(90, 58, 68);
            labelLocation.Location = new Point(486, 104);
            labelLocation.Name = "labelLocation";
            labelLocation.Size = new Size(266, 26);
            labelLocation.TabIndex = 6;
            labelLocation.TextAlign = ContentAlignment.MiddleLeft;

            roundedPanelScore.BackColor = Color.FromArgb(248, 222, 230);
            roundedPanelScore.BorderColor = Color.FromArgb(248, 222, 230);
            roundedPanelScore.BorderThickness = 1;
            roundedPanelScore.Controls.Add(labelScore);
            roundedPanelScore.Controls.Add(labelScoreCaption);
            roundedPanelScore.CornerRadius = 12;
            roundedPanelScore.Location = new Point(762, 22);
            roundedPanelScore.Name = "roundedPanelScore";
            roundedPanelScore.Size = new Size(120, 74);
            roundedPanelScore.TabIndex = 7;

            labelScore.BackColor = Color.FromArgb(248, 222, 230);
            labelScore.Font = new Font("Segoe UI Semibold", 17F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelScore.ForeColor = Color.FromArgb(139, 30, 63);
            labelScore.Location = new Point(0, 8);
            labelScore.Name = "labelScore";
            labelScore.Size = new Size(120, 38);
            labelScore.TabIndex = 0;
            labelScore.TextAlign = ContentAlignment.MiddleCenter;

            labelScoreCaption.BackColor = Color.FromArgb(248, 222, 230);
            labelScoreCaption.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelScoreCaption.ForeColor = Color.FromArgb(139, 30, 63);
            labelScoreCaption.Location = new Point(0, 46);
            labelScoreCaption.Name = "labelScoreCaption";
            labelScoreCaption.Size = new Size(120, 20);
            labelScoreCaption.TabIndex = 1;
            labelScoreCaption.Text = "Compatible";
            labelScoreCaption.TextAlign = ContentAlignment.MiddleCenter;

            panelDividerAbout.BackColor = Color.FromArgb(240, 220, 227);
            panelDividerAbout.Location = new Point(456, 148);
            panelDividerAbout.Name = "panelDividerAbout";
            panelDividerAbout.Size = new Size(426, 1);
            panelDividerAbout.TabIndex = 8;

            labelAboutIcon.Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelAboutIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelAboutIcon.Location = new Point(456, 164);
            labelAboutIcon.Name = "labelAboutIcon";
            labelAboutIcon.Size = new Size(26, 28);
            labelAboutIcon.TabIndex = 9;
            labelAboutIcon.Text = "\uE77B";
            labelAboutIcon.TextAlign = ContentAlignment.MiddleCenter;

            labelAboutTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAboutTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelAboutTitle.Location = new Point(486, 164);
            labelAboutTitle.Name = "labelAboutTitle";
            labelAboutTitle.Size = new Size(200, 28);
            labelAboutTitle.TabIndex = 10;
            labelAboutTitle.Text = "About me";
            labelAboutTitle.TextAlign = ContentAlignment.MiddleLeft;

            labelBio.AutoEllipsis = true;
            labelBio.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelBio.ForeColor = Color.FromArgb(90, 58, 68);
            labelBio.Location = new Point(456, 198);
            labelBio.Name = "labelBio";
            labelBio.Size = new Size(426, 104);
            labelBio.TabIndex = 11;

            panelDividerInterests.BackColor = Color.FromArgb(240, 220, 227);
            panelDividerInterests.Location = new Point(456, 314);
            panelDividerInterests.Name = "panelDividerInterests";
            panelDividerInterests.Size = new Size(426, 1);
            panelDividerInterests.TabIndex = 12;

            labelInterestsIcon.Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelInterestsIcon.ForeColor = Color.FromArgb(139, 30, 63);
            labelInterestsIcon.Location = new Point(456, 330);
            labelInterestsIcon.Name = "labelInterestsIcon";
            labelInterestsIcon.Size = new Size(26, 28);
            labelInterestsIcon.TabIndex = 13;
            labelInterestsIcon.Text = "\uE734";
            labelInterestsIcon.TextAlign = ContentAlignment.MiddleCenter;

            labelInterestsTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelInterestsTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelInterestsTitle.Location = new Point(486, 330);
            labelInterestsTitle.Name = "labelInterestsTitle";
            labelInterestsTitle.Size = new Size(200, 28);
            labelInterestsTitle.TabIndex = 14;
            labelInterestsTitle.Text = "Interests";
            labelInterestsTitle.TextAlign = ContentAlignment.MiddleLeft;

            flowLayoutPanelInterests.BackColor = Color.White;
            flowLayoutPanelInterests.Location = new Point(456, 366);
            flowLayoutPanelInterests.Name = "flowLayoutPanelInterests";
            flowLayoutPanelInterests.Size = new Size(426, 124);
            flowLayoutPanelInterests.TabIndex = 15;

            buttonPass.BackColor = Color.White;
            buttonPass.BorderColor = Color.FromArgb(139, 30, 63);
            buttonPass.CornerRadius = 26;
            buttonPass.Cursor = Cursors.Hand;
            buttonPass.FlatStyle = FlatStyle.Flat;
            buttonPass.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonPass.ForeColor = Color.FromArgb(139, 30, 63);
            buttonPass.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonPass.IconText = "\uE711";
            buttonPass.Location = new Point(456, 508);
            buttonPass.Name = "buttonPass";
            buttonPass.Size = new Size(205, 52);
            buttonPass.TabIndex = 16;
            buttonPass.Text = "Pass";
            buttonPass.UseVisualStyleBackColor = false;
            buttonPass.Click += buttonPass_Click;

            buttonLike.BackColor = Color.FromArgb(139, 30, 63);
            buttonLike.CornerRadius = 26;
            buttonLike.Cursor = Cursors.Hand;
            buttonLike.FlatStyle = FlatStyle.Flat;
            buttonLike.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonLike.ForeColor = Color.White;
            buttonLike.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonLike.IconText = "\uEB51";
            buttonLike.Location = new Point(677, 508);
            buttonLike.Name = "buttonLike";
            buttonLike.Size = new Size(205, 52);
            buttonLike.TabIndex = 17;
            buttonLike.Text = "Like";
            buttonLike.UseVisualStyleBackColor = false;
            buttonLike.Click += buttonLike_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1000, 700);
            Controls.Add(roundedPanelCard);
            Controls.Add(panelHeader);
            MinimumSize = new Size(1000, 720);
            Name = "MatchingSystemForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Matching (live data)";
            panelHeader.ResumeLayout(false);
            roundedPanelCard.ResumeLayout(false);
            panelEmpty.ResumeLayout(false);
            pictureBoxPhoto.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxPhoto).EndInit();
            roundedPanelScore.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private RoundedButton buttonGoBack;
        private Label labelHeaderTitle;
        private RoundedPanel roundedPanelCard;
        private Panel panelEmpty;
        private Label labelEmptyIcon;
        private Label labelEmptyTitle;
        private Label labelEmptyText;
        private RoundedButton buttonEmptyBack;
        private PictureBox pictureBoxPhoto;
        private RoundedButton buttonPrevPhoto;
        private RoundedButton buttonNextPhoto;
        private Label labelPhotoCounter;
        private Label labelName;
        private Label labelGenderIcon;
        private Label labelGender;
        private Label labelLocationIcon;
        private Label labelLocation;
        private RoundedPanel roundedPanelScore;
        private Label labelScore;
        private Label labelScoreCaption;
        private Panel panelDividerAbout;
        private Label labelAboutIcon;
        private Label labelAboutTitle;
        private Label labelBio;
        private Panel panelDividerInterests;
        private Label labelInterestsIcon;
        private Label labelInterestsTitle;
        private FlowLayoutPanel flowLayoutPanelInterests;
        private RoundedButton buttonPass;
        private RoundedButton buttonLike;
    }
}