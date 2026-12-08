namespace DateConnect
{
    partial class FeedForm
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
            labelHeaderTitle = new Label();
            buttonGoBack = new RoundedButton();
            panelBody = new Panel();
            flowLayoutPanelFeed = new FlowLayoutPanel();
            panelIntro = new Panel();
            labelPageTitle = new Label();
            labelPageSubtitle = new Label();
            buttonTabEveryone = new RoundedButton();
            buttonTabMatches = new RoundedButton();
            buttonTabMyPosts = new RoundedButton();
            roundedPanelComposer = new RoundedPanel();
            labelComposerAvatar = new Label();
            roundedPanelPrompt = new RoundedPanel();
            labelPrompt = new Label();
            labelComposerTitle = new Label();
            roundedPanelPostText = new RoundedPanel();
            textBoxPost = new TextBox();
            labelCharacterCount = new Label();
            pictureBoxPostPhoto = new PictureBox();
            buttonRemovePhoto = new RoundedButton();
            labelPostError = new Label();
            buttonAddPhoto = new RoundedButton();
            buttonCancelPost = new RoundedButton();
            buttonPost = new RoundedButton();
            buttonShowMore = new RoundedButton();
            panelHeader.SuspendLayout();
            panelBody.SuspendLayout();
            flowLayoutPanelFeed.SuspendLayout();
            panelIntro.SuspendLayout();
            roundedPanelComposer.SuspendLayout();
            roundedPanelPrompt.SuspendLayout();
            roundedPanelPostText.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPostPhoto).BeginInit();
            SuspendLayout();
            //
            // panelHeader
            //
            panelHeader.BackColor = Color.FromArgb(128, 0, 32);
            panelHeader.Controls.Add(labelHeaderTitle);
            panelHeader.Controls.Add(buttonGoBack);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1060, 52);
            panelHeader.TabIndex = 0;
            //
            // labelHeaderTitle
            //
            labelHeaderTitle.Anchor = AnchorStyles.Top;
            labelHeaderTitle.BackColor = Color.Transparent;
            labelHeaderTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelHeaderTitle.ForeColor = Color.White;
            labelHeaderTitle.Location = new Point(380, 6);
            labelHeaderTitle.Name = "labelHeaderTitle";
            labelHeaderTitle.Size = new Size(300, 40);
            labelHeaderTitle.TabIndex = 1;
            labelHeaderTitle.Text = "Moments";
            labelHeaderTitle.TextAlign = ContentAlignment.MiddleCenter;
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
            buttonGoBack.TabIndex = 0;
            buttonGoBack.Text = "Go back";
            buttonGoBack.UseVisualStyleBackColor = false;
            buttonGoBack.Click += ButtonGoBack_Click;
            //
            // panelBody
            //
            panelBody.AutoScroll = true;
            panelBody.BackColor = Color.FromArgb(255, 248, 245);
            panelBody.Controls.Add(flowLayoutPanelFeed);
            panelBody.Dock = DockStyle.Fill;
            panelBody.Location = new Point(0, 52);
            panelBody.Name = "panelBody";
            panelBody.Size = new Size(1060, 848);
            panelBody.TabIndex = 1;
            panelBody.Resize += PanelBody_Resize;
            //
            // flowLayoutPanelFeed
            //
            flowLayoutPanelFeed.AutoSize = true;
            flowLayoutPanelFeed.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanelFeed.BackColor = Color.FromArgb(255, 248, 245);
            flowLayoutPanelFeed.Controls.Add(panelIntro);
            flowLayoutPanelFeed.Controls.Add(roundedPanelComposer);
            flowLayoutPanelFeed.Controls.Add(buttonShowMore);
            flowLayoutPanelFeed.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelFeed.Location = new Point(220, 0);
            flowLayoutPanelFeed.Name = "flowLayoutPanelFeed";
            flowLayoutPanelFeed.Padding = new Padding(0, 20, 0, 30);
            flowLayoutPanelFeed.Size = new Size(620, 300);
            flowLayoutPanelFeed.TabIndex = 0;
            flowLayoutPanelFeed.WrapContents = false;
            //
            // panelIntro
            //
            panelIntro.BackColor = Color.FromArgb(255, 248, 245);
            panelIntro.Controls.Add(labelPageTitle);
            panelIntro.Controls.Add(labelPageSubtitle);
            panelIntro.Controls.Add(buttonTabEveryone);
            panelIntro.Controls.Add(buttonTabMatches);
            panelIntro.Controls.Add(buttonTabMyPosts);
            panelIntro.Margin = new Padding(0, 0, 0, 14);
            panelIntro.Name = "panelIntro";
            panelIntro.Size = new Size(620, 120);
            panelIntro.TabIndex = 0;
            //
            // labelPageTitle
            //
            labelPageTitle.AutoSize = true;
            labelPageTitle.Font = new Font("Segoe UI", 21F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPageTitle.ForeColor = Color.FromArgb(128, 0, 32);
            labelPageTitle.Location = new Point(0, 0);
            labelPageTitle.Name = "labelPageTitle";
            labelPageTitle.TabIndex = 0;
            labelPageTitle.Text = "Moments";
            //
            // labelPageSubtitle
            //
            labelPageSubtitle.AutoSize = true;
            labelPageSubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPageSubtitle.ForeColor = Color.FromArgb(130, 100, 112);
            labelPageSubtitle.Location = new Point(3, 48);
            labelPageSubtitle.Name = "labelPageSubtitle";
            labelPageSubtitle.TabIndex = 1;
            labelPageSubtitle.Text = "See what people on DateConnect are sharing.";
            //
            // buttonTabEveryone
            //
            buttonTabEveryone.BackColor = Color.FromArgb(139, 30, 63);
            buttonTabEveryone.BorderColor = Color.FromArgb(139, 30, 63);
            buttonTabEveryone.CornerRadius = 16;
            buttonTabEveryone.Cursor = Cursors.Hand;
            buttonTabEveryone.FlatStyle = FlatStyle.Flat;
            buttonTabEveryone.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonTabEveryone.ForeColor = Color.White;
            buttonTabEveryone.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonTabEveryone.IconText = "";
            buttonTabEveryone.Location = new Point(0, 84);
            buttonTabEveryone.Name = "buttonTabEveryone";
            buttonTabEveryone.Size = new Size(110, 32);
            buttonTabEveryone.TabIndex = 2;
            buttonTabEveryone.Text = "Everyone";
            buttonTabEveryone.UseVisualStyleBackColor = false;
            buttonTabEveryone.Click += ButtonTabEveryone_Click;
            //
            // buttonTabMatches
            //
            buttonTabMatches.BackColor = Color.White;
            buttonTabMatches.BorderColor = Color.FromArgb(223, 197, 204);
            buttonTabMatches.CornerRadius = 16;
            buttonTabMatches.Cursor = Cursors.Hand;
            buttonTabMatches.FlatStyle = FlatStyle.Flat;
            buttonTabMatches.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonTabMatches.ForeColor = Color.FromArgb(139, 30, 63);
            buttonTabMatches.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonTabMatches.IconText = "";
            buttonTabMatches.Location = new Point(118, 84);
            buttonTabMatches.Name = "buttonTabMatches";
            buttonTabMatches.Size = new Size(128, 32);
            buttonTabMatches.TabIndex = 3;
            buttonTabMatches.Text = "My matches";
            buttonTabMatches.UseVisualStyleBackColor = false;
            buttonTabMatches.Click += ButtonTabMatches_Click;
            //
            // buttonTabMyPosts
            //
            buttonTabMyPosts.BackColor = Color.White;
            buttonTabMyPosts.BorderColor = Color.FromArgb(223, 197, 204);
            buttonTabMyPosts.CornerRadius = 16;
            buttonTabMyPosts.Cursor = Cursors.Hand;
            buttonTabMyPosts.FlatStyle = FlatStyle.Flat;
            buttonTabMyPosts.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonTabMyPosts.ForeColor = Color.FromArgb(139, 30, 63);
            buttonTabMyPosts.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonTabMyPosts.IconText = "";
            buttonTabMyPosts.Location = new Point(254, 84);
            buttonTabMyPosts.Name = "buttonTabMyPosts";
            buttonTabMyPosts.Size = new Size(110, 32);
            buttonTabMyPosts.TabIndex = 4;
            buttonTabMyPosts.Text = "My posts";
            buttonTabMyPosts.UseVisualStyleBackColor = false;
            buttonTabMyPosts.Click += ButtonTabMyPosts_Click;
            //
            // roundedPanelComposer
            //
            roundedPanelComposer.BackColor = Color.White;
            roundedPanelComposer.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelComposer.Controls.Add(labelComposerAvatar);
            roundedPanelComposer.Controls.Add(roundedPanelPrompt);
            roundedPanelComposer.Controls.Add(labelComposerTitle);
            roundedPanelComposer.Controls.Add(roundedPanelPostText);
            roundedPanelComposer.Controls.Add(labelCharacterCount);
            roundedPanelComposer.Controls.Add(pictureBoxPostPhoto);
            roundedPanelComposer.Controls.Add(buttonRemovePhoto);
            roundedPanelComposer.Controls.Add(labelPostError);
            roundedPanelComposer.Controls.Add(buttonAddPhoto);
            roundedPanelComposer.Controls.Add(buttonCancelPost);
            roundedPanelComposer.Controls.Add(buttonPost);
            roundedPanelComposer.CornerRadius = 14;
            roundedPanelComposer.Margin = new Padding(0, 0, 0, 14);
            roundedPanelComposer.Name = "roundedPanelComposer";
            roundedPanelComposer.Size = new Size(620, 72);
            roundedPanelComposer.TabIndex = 1;
            //
            // labelComposerAvatar
            //
            labelComposerAvatar.BackColor = Color.FromArgb(250, 228, 234);
            labelComposerAvatar.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelComposerAvatar.ForeColor = Color.FromArgb(139, 30, 63);
            labelComposerAvatar.Location = new Point(16, 16);
            labelComposerAvatar.Name = "labelComposerAvatar";
            labelComposerAvatar.Size = new Size(40, 40);
            labelComposerAvatar.TabIndex = 0;
            labelComposerAvatar.TextAlign = ContentAlignment.MiddleCenter;
            //
            // roundedPanelPrompt
            //
            roundedPanelPrompt.BackColor = Color.White;
            roundedPanelPrompt.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelPrompt.Controls.Add(labelPrompt);
            roundedPanelPrompt.CornerRadius = 20;
            roundedPanelPrompt.Cursor = Cursors.IBeam;
            roundedPanelPrompt.Location = new Point(66, 16);
            roundedPanelPrompt.Name = "roundedPanelPrompt";
            roundedPanelPrompt.Padding = new Padding(16, 2, 16, 2);
            roundedPanelPrompt.Size = new Size(424, 40);
            roundedPanelPrompt.TabIndex = 1;
            roundedPanelPrompt.Click += Prompt_Click;
            //
            // labelPrompt
            //
            labelPrompt.BackColor = Color.White;
            labelPrompt.Cursor = Cursors.IBeam;
            labelPrompt.Dock = DockStyle.Fill;
            labelPrompt.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPrompt.ForeColor = Color.FromArgb(154, 136, 144);
            labelPrompt.Name = "labelPrompt";
            labelPrompt.TabIndex = 0;
            labelPrompt.Text = "Share a moment...";
            labelPrompt.TextAlign = ContentAlignment.MiddleLeft;
            labelPrompt.Click += Prompt_Click;
            //
            // labelComposerTitle
            //
            labelComposerTitle.AutoSize = true;
            labelComposerTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelComposerTitle.ForeColor = Color.FromArgb(40, 30, 35);
            labelComposerTitle.Location = new Point(66, 24);
            labelComposerTitle.Name = "labelComposerTitle";
            labelComposerTitle.TabIndex = 2;
            labelComposerTitle.Text = "Share a moment";
            labelComposerTitle.Visible = false;
            //
            // roundedPanelPostText
            //
            roundedPanelPostText.BackColor = Color.White;
            roundedPanelPostText.BorderColor = Color.FromArgb(139, 30, 63);
            roundedPanelPostText.Controls.Add(textBoxPost);
            roundedPanelPostText.CornerRadius = 10;
            roundedPanelPostText.Location = new Point(16, 68);
            roundedPanelPostText.Name = "roundedPanelPostText";
            roundedPanelPostText.Padding = new Padding(12, 10, 12, 10);
            roundedPanelPostText.Size = new Size(588, 96);
            roundedPanelPostText.TabIndex = 3;
            roundedPanelPostText.Visible = false;
            //
            // textBoxPost
            //
            textBoxPost.AcceptsReturn = true;
            textBoxPost.BackColor = Color.White;
            textBoxPost.BorderStyle = BorderStyle.None;
            textBoxPost.Dock = DockStyle.Fill;
            textBoxPost.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxPost.ForeColor = Color.FromArgb(40, 30, 35);
            textBoxPost.MaxLength = 300;
            textBoxPost.Multiline = true;
            textBoxPost.Name = "textBoxPost";
            textBoxPost.PlaceholderText = "What's on your mind?";
            textBoxPost.ScrollBars = ScrollBars.Vertical;
            textBoxPost.TabIndex = 0;
            textBoxPost.TextChanged += TextBoxPost_TextChanged;
            //
            // labelCharacterCount
            //
            labelCharacterCount.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelCharacterCount.ForeColor = Color.FromArgb(130, 100, 112);
            labelCharacterCount.Location = new Point(484, 168);
            labelCharacterCount.Name = "labelCharacterCount";
            labelCharacterCount.Size = new Size(120, 20);
            labelCharacterCount.TabIndex = 4;
            labelCharacterCount.Text = "0 / 300";
            labelCharacterCount.TextAlign = ContentAlignment.MiddleRight;
            labelCharacterCount.Visible = false;
            //
            // pictureBoxPostPhoto
            //
            pictureBoxPostPhoto.BackColor = Color.FromArgb(242, 211, 220);
            pictureBoxPostPhoto.Location = new Point(16, 192);
            pictureBoxPostPhoto.Name = "pictureBoxPostPhoto";
            pictureBoxPostPhoto.Size = new Size(140, 105);
            pictureBoxPostPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxPostPhoto.TabIndex = 5;
            pictureBoxPostPhoto.TabStop = false;
            pictureBoxPostPhoto.Visible = false;
            //
            // buttonRemovePhoto
            //
            buttonRemovePhoto.BackColor = Color.White;
            buttonRemovePhoto.BorderColor = Color.FromArgb(223, 197, 204);
            buttonRemovePhoto.CornerRadius = 8;
            buttonRemovePhoto.Cursor = Cursors.Hand;
            buttonRemovePhoto.FlatStyle = FlatStyle.Flat;
            buttonRemovePhoto.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRemovePhoto.ForeColor = Color.FromArgb(139, 30, 63);
            buttonRemovePhoto.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonRemovePhoto.IconText = "";
            buttonRemovePhoto.Location = new Point(166, 265);
            buttonRemovePhoto.Name = "buttonRemovePhoto";
            buttonRemovePhoto.Size = new Size(140, 32);
            buttonRemovePhoto.TabIndex = 6;
            buttonRemovePhoto.Text = "Remove photo";
            buttonRemovePhoto.UseVisualStyleBackColor = false;
            buttonRemovePhoto.Visible = false;
            buttonRemovePhoto.Click += ButtonRemovePhoto_Click;
            //
            // labelPostError
            //
            labelPostError.AutoSize = true;
            labelPostError.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPostError.ForeColor = Color.Firebrick;
            labelPostError.Location = new Point(16, 168);
            labelPostError.Name = "labelPostError";
            labelPostError.TabIndex = 7;
            //
            // buttonAddPhoto
            //
            buttonAddPhoto.BackColor = Color.White;
            buttonAddPhoto.BorderColor = Color.FromArgb(223, 197, 204);
            buttonAddPhoto.CornerRadius = 10;
            buttonAddPhoto.Cursor = Cursors.Hand;
            buttonAddPhoto.FlatStyle = FlatStyle.Flat;
            buttonAddPhoto.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAddPhoto.ForeColor = Color.FromArgb(139, 30, 63);
            buttonAddPhoto.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonAddPhoto.IconText = "";
            buttonAddPhoto.Location = new Point(500, 16);
            buttonAddPhoto.Name = "buttonAddPhoto";
            buttonAddPhoto.Size = new Size(104, 40);
            buttonAddPhoto.TabIndex = 8;
            buttonAddPhoto.Text = "Photo";
            buttonAddPhoto.UseVisualStyleBackColor = false;
            buttonAddPhoto.Click += ButtonAddPhoto_Click;
            //
            // buttonCancelPost
            //
            buttonCancelPost.BackColor = Color.White;
            buttonCancelPost.BorderColor = Color.White;
            buttonCancelPost.CornerRadius = 10;
            buttonCancelPost.Cursor = Cursors.Hand;
            buttonCancelPost.FlatStyle = FlatStyle.Flat;
            buttonCancelPost.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCancelPost.ForeColor = Color.FromArgb(139, 30, 63);
            buttonCancelPost.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonCancelPost.IconText = "";
            buttonCancelPost.Location = new Point(394, 200);
            buttonCancelPost.Name = "buttonCancelPost";
            buttonCancelPost.Size = new Size(96, 40);
            buttonCancelPost.TabIndex = 9;
            buttonCancelPost.Text = "Cancel";
            buttonCancelPost.UseVisualStyleBackColor = false;
            buttonCancelPost.Visible = false;
            buttonCancelPost.Click += ButtonCancelPost_Click;
            //
            // buttonPost
            //
            buttonPost.BackColor = Color.FromArgb(139, 30, 63);
            buttonPost.BorderColor = Color.FromArgb(139, 30, 63);
            buttonPost.CornerRadius = 10;
            buttonPost.Cursor = Cursors.Hand;
            buttonPost.FlatStyle = FlatStyle.Flat;
            buttonPost.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonPost.ForeColor = Color.White;
            buttonPost.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonPost.IconText = "";
            buttonPost.Location = new Point(500, 200);
            buttonPost.Name = "buttonPost";
            buttonPost.Size = new Size(104, 40);
            buttonPost.TabIndex = 10;
            buttonPost.Text = "Post";
            buttonPost.UseVisualStyleBackColor = false;
            buttonPost.Visible = false;
            buttonPost.Click += ButtonPost_Click;
            //
            // buttonShowMore
            //
            buttonShowMore.Anchor = AnchorStyles.None;
            buttonShowMore.BackColor = Color.White;
            buttonShowMore.BorderColor = Color.FromArgb(223, 197, 204);
            buttonShowMore.CornerRadius = 10;
            buttonShowMore.Cursor = Cursors.Hand;
            buttonShowMore.FlatStyle = FlatStyle.Flat;
            buttonShowMore.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonShowMore.ForeColor = Color.FromArgb(139, 30, 63);
            buttonShowMore.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonShowMore.IconText = "";
            buttonShowMore.Margin = new Padding(245, 4, 0, 0);
            buttonShowMore.Name = "buttonShowMore";
            buttonShowMore.Size = new Size(130, 40);
            buttonShowMore.TabIndex = 2;
            buttonShowMore.Text = "Show more";
            buttonShowMore.UseVisualStyleBackColor = false;
            buttonShowMore.Visible = false;
            buttonShowMore.Click += ButtonShowMore_Click;
            //
            // FeedForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1060, 900);
            Controls.Add(panelBody);
            Controls.Add(panelHeader);
            MinimumSize = new Size(760, 560);
            Name = "FeedForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Moments - DateConnect";
            panelHeader.ResumeLayout(false);
            panelBody.ResumeLayout(false);
            panelBody.PerformLayout();
            flowLayoutPanelFeed.ResumeLayout(false);
            panelIntro.ResumeLayout(false);
            panelIntro.PerformLayout();
            roundedPanelComposer.ResumeLayout(false);
            roundedPanelComposer.PerformLayout();
            roundedPanelPrompt.ResumeLayout(false);
            roundedPanelPostText.ResumeLayout(false);
            roundedPanelPostText.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPostPhoto).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelHeaderTitle;
        private RoundedButton buttonGoBack;
        private Panel panelBody;
        private FlowLayoutPanel flowLayoutPanelFeed;
        private Panel panelIntro;
        private Label labelPageTitle;
        private Label labelPageSubtitle;
        private RoundedButton buttonTabEveryone;
        private RoundedButton buttonTabMatches;
        private RoundedButton buttonTabMyPosts;
        private RoundedPanel roundedPanelComposer;
        private Label labelComposerAvatar;
        private RoundedPanel roundedPanelPrompt;
        private Label labelPrompt;
        private Label labelComposerTitle;
        private RoundedPanel roundedPanelPostText;
        private TextBox textBoxPost;
        private Label labelCharacterCount;
        private PictureBox pictureBoxPostPhoto;
        private RoundedButton buttonRemovePhoto;
        private Label labelPostError;
        private RoundedButton buttonAddPhoto;
        private RoundedButton buttonCancelPost;
        private RoundedButton buttonPost;
        private RoundedButton buttonShowMore;
    }
}
