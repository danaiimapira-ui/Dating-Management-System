using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DateConnect.Data;
using DateConnect.Models;

namespace DateConnect
{
    public partial class FeedForm : Form
    {
        private const int PostsPerPage = 10;
        private const int MaximumPhotoWidth = 1080;

        private readonly int currentUserID;
        private int currentProfileID;
        private string currentName = "";
        private byte[]? currentPicture;

        private string currentTab = "Everyone";
        private int postsShown = 0;
        private byte[]? newPostPhoto;
        private bool composerOpen = false;
        private readonly System.Windows.Forms.Timer resizeTimer = new System.Windows.Forms.Timer();

        private readonly Color burgundy = Color.FromArgb(139, 30, 63);
        private readonly Color burgundyHover = Color.FromArgb(112, 22, 50);
        private readonly Color paleRose = Color.FromArgb(250, 228, 234);
        private readonly Color cardBorder = Color.FromArgb(232, 205, 213);
        private readonly Color inputBorder = Color.FromArgb(223, 197, 204);
        private readonly Color lineColour = Color.FromArgb(240, 225, 230);
        private readonly Color darkText = Color.FromArgb(40, 30, 35);
        private readonly Color mutedText = Color.FromArgb(130, 100, 112);

        private readonly Font nameFont = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
        private readonly Font metaFont = new Font("Segoe UI", 9F);
        private readonly Font postFont = new Font("Segoe UI", 10.8F);
        private readonly Font actionFont = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold);
        private readonly Font initialsFont = new Font("Segoe UI", 11F, FontStyle.Bold);
        private readonly Font emptyTitleFont = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        private readonly Font emptyTextFont = new Font("Segoe UI", 9.6F);

        public FeedForm(int userID)
        {
            InitializeComponent();
            currentUserID = userID;

            labelComposerAvatar.Paint += CircleLabel_Paint;
            resizeTimer.Interval = 200;
            resizeTimer.Tick += ResizeTimer_Tick;
            FormClosed += (sender, e) => resizeTimer.Dispose();
            Load += FeedForm_Load;

            LoadCurrentUser();
            HighlightTab();
        }

        private void FeedForm_Load(object? sender, EventArgs e)
        {
            SetColumnWidth(GetTargetColumnWidth());
            LayoutComposer();
            LoadPosts(true);
        }

        private int ScaleForScreen(int value)
        {
            return (int)Math.Round(value * DeviceDpi / 96f);
        }

        private int ColumnWidth()
        {
            return roundedPanelComposer.Width;
        }

        private void LoadCurrentUser()
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    DatingProfile? profile = databaseContext.Profiles
                        .FirstOrDefault(savedProfile => savedProfile.UserID == currentUserID);

                    if (profile != null)
                    {
                        currentProfileID = profile.ProfileID;
                        currentName = profile.Name;
                        currentPicture = profile.ProfilePictureData;
                    }
                }
            }
            catch (Exception)
            {
                currentProfileID = 0;
            }

            labelComposerAvatar.Text = GetInitials(currentName);
            SetCirclePicture(labelComposerAvatar, currentPicture);
        }

        private void PanelBody_Resize(object? sender, EventArgs e)
        {
            int left = Math.Max(ScaleForScreen(12), (panelBody.ClientSize.Width - flowLayoutPanelFeed.Width) / 2);
            flowLayoutPanelFeed.Left = left;

            if (IsHandleCreated && GetTargetColumnWidth() != ColumnWidth())
            {
                resizeTimer.Stop();
                resizeTimer.Start();
            }
        }

        private int GetTargetColumnWidth()
        {
            int availableWidth = panelBody.Width - SystemInformation.VerticalScrollBarWidth - ScaleForScreen(80);
            return Math.Max(ScaleForScreen(620), Math.Min(ScaleForScreen(880), availableWidth));
        }

        private void SetColumnWidth(int width)
        {
            int gap = ScaleForScreen(16);

            panelIntro.Width = width;
            roundedPanelComposer.Width = width;
            roundedPanelPostText.Width = width - gap * 2;
            roundedPanelPrompt.Width = width - gap - buttonAddPhoto.Width - ScaleForScreen(10) - roundedPanelPrompt.Left;
            buttonShowMore.Margin = new Padding((width - buttonShowMore.Width) / 2, buttonShowMore.Margin.Top, 0, 0);
        }

        private void ResizeTimer_Tick(object? sender, EventArgs e)
        {
            resizeTimer.Stop();

            int width = GetTargetColumnWidth();

            if (width == ColumnWidth())
            {
                return;
            }

            SetColumnWidth(width);
            LayoutComposer();
            LoadPosts(true, Math.Max(PostsPerPage, postsShown));
        }

        private void ButtonGoBack_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void ButtonTabEveryone_Click(object? sender, EventArgs e)
        {
            ChangeTab("Everyone");
        }

        private void ButtonTabMatches_Click(object? sender, EventArgs e)
        {
            ChangeTab("Matches");
        }

        private void ButtonTabMyPosts_Click(object? sender, EventArgs e)
        {
            ChangeTab("MyPosts");
        }

        private void ChangeTab(string tabName)
        {
            currentTab = tabName;
            HighlightTab();
            LoadPosts(true);
        }

        private void HighlightTab()
        {
            RoundedButton[] tabButtons = { buttonTabEveryone, buttonTabMatches, buttonTabMyPosts };

            foreach (RoundedButton tabButton in tabButtons)
            {
                tabButton.BackColor = Color.White;
                tabButton.ForeColor = burgundy;
                tabButton.BorderColor = inputBorder;
                tabButton.HoverBackColor = paleRose;
            }

            RoundedButton selectedButton = buttonTabEveryone;

            if (currentTab == "Matches")
            {
                selectedButton = buttonTabMatches;
            }
            else if (currentTab == "MyPosts")
            {
                selectedButton = buttonTabMyPosts;
            }

            selectedButton.BackColor = burgundy;
            selectedButton.ForeColor = Color.White;
            selectedButton.BorderColor = burgundy;
            selectedButton.HoverBackColor = burgundyHover;
        }

        private void Prompt_Click(object? sender, EventArgs e)
        {
            OpenComposer();
        }

        private void OpenComposer()
        {
            if (currentProfileID == 0)
            {
                MessageBox.Show("Please create your profile before sharing a moment.", "Moments",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            composerOpen = true;
            LayoutComposer();
            textBoxPost.Focus();
        }

        private void CloseComposer()
        {
            composerOpen = false;
            textBoxPost.Clear();
            labelPostError.Text = "";
            RemoveNewPhoto();
            LayoutComposer();
        }

        private void LayoutComposer()
        {
            roundedPanelComposer.SuspendLayout();

            roundedPanelPrompt.Visible = !composerOpen;
            labelComposerTitle.Visible = composerOpen;
            roundedPanelPostText.Visible = composerOpen;
            labelCharacterCount.Visible = composerOpen;
            labelPostError.Visible = composerOpen;
            buttonCancelPost.Visible = composerOpen;
            buttonPost.Visible = composerOpen;

            bool hasPhoto = composerOpen && newPostPhoto != null;
            pictureBoxPostPhoto.Visible = hasPhoto;
            buttonRemovePhoto.Visible = hasPhoto;

            int right = roundedPanelComposer.Width - ScaleForScreen(16);

            if (!composerOpen)
            {
                buttonAddPhoto.Location = new Point(right - buttonAddPhoto.Width, ScaleForScreen(16));
                roundedPanelComposer.Height = ScaleForScreen(72);
                roundedPanelComposer.ResumeLayout();
                return;
            }

            int top = ScaleForScreen(168);
            labelCharacterCount.Location = new Point(right - labelCharacterCount.Width, top);
            labelPostError.Location = new Point(ScaleForScreen(16), top);
            top += ScaleForScreen(28);

            if (hasPhoto)
            {
                pictureBoxPostPhoto.Location = new Point(ScaleForScreen(16), top);
                buttonRemovePhoto.Location = new Point(pictureBoxPostPhoto.Right + ScaleForScreen(12),
                    pictureBoxPostPhoto.Bottom - buttonRemovePhoto.Height);
                top = pictureBoxPostPhoto.Bottom + ScaleForScreen(14);
            }

            buttonAddPhoto.Location = new Point(ScaleForScreen(16), top);
            buttonPost.Location = new Point(right - buttonPost.Width, top);
            buttonCancelPost.Location = new Point(buttonPost.Left - ScaleForScreen(8) - buttonCancelPost.Width, top);

            roundedPanelComposer.Height = top + buttonPost.Height + ScaleForScreen(16);
            roundedPanelComposer.ResumeLayout();
        }

        private void TextBoxPost_TextChanged(object? sender, EventArgs e)
        {
            labelCharacterCount.Text = textBoxPost.TextLength + " / 300";

            if (textBoxPost.TextLength > 0)
            {
                labelPostError.Text = "";
            }
        }

        private void ButtonAddPhoto_Click(object? sender, EventArgs e)
        {
            if (!composerOpen)
            {
                OpenComposer();

                if (!composerOpen)
                {
                    return;
                }
            }

            using (OpenFileDialog photoDialog = new OpenFileDialog())
            {
                photoDialog.Title = "Choose a photo";
                photoDialog.Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp";

                if (photoDialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    newPostPhoto = ResizePhoto(photoDialog.FileName);

                    pictureBoxPostPhoto.Image?.Dispose();

                    using (MemoryStream photoStream = new MemoryStream(newPostPhoto))
                    using (Image savedImage = Image.FromStream(photoStream))
                    {
                        pictureBoxPostPhoto.Image = new Bitmap(savedImage);
                    }

                    labelPostError.Text = "";
                    LayoutComposer();
                }
                catch (Exception)
                {
                    newPostPhoto = null;
                    labelPostError.Text = "That file could not be opened as a photo.";
                }
            }
        }

        private byte[] ResizePhoto(string fileName)
        {
            using (Image originalImage = Image.FromFile(fileName))
            {
                int width = originalImage.Width;
                int height = originalImage.Height;

                if (width > MaximumPhotoWidth)
                {
                    height = height * MaximumPhotoWidth / width;
                    width = MaximumPhotoWidth;
                }

                using (Bitmap resizedImage = new Bitmap(width, height))
                using (Graphics graphics = Graphics.FromImage(resizedImage))
                using (MemoryStream photoStream = new MemoryStream())
                {
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.Clear(Color.White);
                    graphics.DrawImage(originalImage, 0, 0, width, height);
                    resizedImage.Save(photoStream, ImageFormat.Jpeg);
                    return photoStream.ToArray();
                }
            }
        }

        private void ButtonRemovePhoto_Click(object? sender, EventArgs e)
        {
            RemoveNewPhoto();
            LayoutComposer();
        }

        private void RemoveNewPhoto()
        {
            newPostPhoto = null;
            pictureBoxPostPhoto.Image?.Dispose();
            pictureBoxPostPhoto.Image = null;
        }

        private void ButtonCancelPost_Click(object? sender, EventArgs e)
        {
            CloseComposer();
        }

        private void ButtonPost_Click(object? sender, EventArgs e)
        {
            string postText = textBoxPost.Text.Trim();

            if (postText == "" && newPostPhoto == null)
            {
                labelPostError.Text = "Write something or add a photo.";
                return;
            }

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    databaseContext.Posts.Add(new Post
                    {
                        UserID = currentUserID,
                        PostText = postText == "" ? null : postText,
                        Photo = newPostPhoto,
                        CreatedAt = DateTime.Now
                    });

                    databaseContext.SaveChanges();
                }

                CloseComposer();

                if (currentTab == "Matches")
                {
                    currentTab = "Everyone";
                    HighlightTab();
                }

                LoadPosts(true);
            }
            catch (Exception ex)
            {
                labelPostError.Text = "Your post could not be shared. Please try again.";
                MessageBox.Show("Unable to share your post: " + (ex.InnerException ?? ex).Message, "Moments",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonShowMore_Click(object? sender, EventArgs e)
        {
            LoadPosts(false);
        }

        private void LoadPosts(bool startAgain, int count = PostsPerPage)
        {
            flowLayoutPanelFeed.SuspendLayout();

            if (startAgain)
            {
                postsShown = 0;

                foreach (Control oldControl in flowLayoutPanelFeed.Controls.Cast<Control>().ToList())
                {
                    if (oldControl != panelIntro && oldControl != roundedPanelComposer && oldControl != buttonShowMore)
                    {
                        flowLayoutPanelFeed.Controls.Remove(oldControl);
                        oldControl.Dispose();
                    }
                }
            }

            try
            {
                List<FeedPost> posts = ReadPosts(postsShown, count + 1);
                bool hasMore = posts.Count > count;

                foreach (FeedPost post in posts.Take(count))
                {
                    AddToFeed(CreatePostCard(post));
                }

                postsShown += Math.Min(posts.Count, count);
                buttonShowMore.Visible = hasMore;

                if (postsShown == 0)
                {
                    AddToFeed(CreateEmptyCard());
                }
            }
            catch (Exception ex)
            {
                buttonShowMore.Visible = false;
                MessageBox.Show("Could not load the feed: " + (ex.InnerException ?? ex).Message, "Moments",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                flowLayoutPanelFeed.ResumeLayout();
                PanelBody_Resize(null, EventArgs.Empty);
            }
        }

        private void AddToFeed(Control feedControl)
        {
            flowLayoutPanelFeed.Controls.Add(feedControl);
            flowLayoutPanelFeed.Controls.SetChildIndex(buttonShowMore, flowLayoutPanelFeed.Controls.Count - 1);
        }

        private List<FeedPost> ReadPosts(int skip, int take)
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                List<int> hiddenUserIDs = databaseContext.BlockedUsers
                    .Where(block => block.BlockerUserID == currentUserID || block.BlockedUserID == currentUserID)
                    .Select(block => block.BlockerUserID == currentUserID ? block.BlockedUserID : block.BlockerUserID)
                    .ToList();

                IQueryable<Post> query = databaseContext.Posts
                    .Where(post => !hiddenUserIDs.Contains(post.UserID))
                    .Where(post => !databaseContext.UserAccounts.Any(account =>
                        account.UserID == post.UserID && account.AccountStatus == "Banned"));

                if (currentTab == "MyPosts")
                {
                    query = query.Where(post => post.UserID == currentUserID);
                }
                else if (currentTab == "Matches")
                {
                    List<int> matchedProfileIDs = databaseContext.Matches
                        .Where(match => match.Profile1ID == currentProfileID || match.Profile2ID == currentProfileID)
                        .Select(match => match.Profile1ID == currentProfileID ? match.Profile2ID : match.Profile1ID)
                        .ToList();

                    List<int> matchedUserIDs = databaseContext.Profiles
                        .Where(profile => matchedProfileIDs.Contains(profile.ProfileID))
                        .Select(profile => profile.UserID)
                        .ToList();

                    query = query.Where(post => matchedUserIDs.Contains(post.UserID));
                }

                List<Post> posts = query
                    .OrderByDescending(post => post.CreatedAt)
                    .ThenByDescending(post => post.PostID)
                    .Skip(skip)
                    .Take(take)
                    .ToList();

                List<int> postIDs = posts.Select(post => post.PostID).ToList();
                List<int> posterIDs = posts.Select(post => post.UserID).Distinct().ToList();

                var profiles = databaseContext.Profiles
                    .Where(profile => posterIDs.Contains(profile.UserID))
                    .Select(profile => new
                    {
                        profile.UserID,
                        profile.ProfileID,
                        profile.Name,
                        profile.Age,
                        profile.Location,
                        profile.ProfilePictureData
                    })
                    .ToList()
                    .ToDictionary(profile => profile.UserID);

                var likes = databaseContext.PostLikes
                    .Where(postLike => postIDs.Contains(postLike.PostID))
                    .Select(postLike => new { postLike.PostID, postLike.UserID, postLike.LikedAt })
                    .ToList();

                List<int> likerIDs = likes.Select(postLike => postLike.UserID).Distinct().ToList();

                Dictionary<int, string> likerNames = databaseContext.Profiles
                    .Where(profile => likerIDs.Contains(profile.UserID))
                    .Select(profile => new { profile.UserID, profile.Name })
                    .ToList()
                    .ToDictionary(profile => profile.UserID, profile => profile.Name);

                List<FeedPost> feedPosts = new List<FeedPost>();

                foreach (Post post in posts)
                {
                    FeedPost feedPost = new FeedPost();
                    feedPost.PostID = post.PostID;
                    feedPost.UserID = post.UserID;
                    feedPost.PostText = post.PostText ?? "";
                    feedPost.Photo = post.Photo;
                    feedPost.CreatedAt = post.CreatedAt;

                    if (profiles.TryGetValue(post.UserID, out var profile))
                    {
                        feedPost.ProfileID = profile.ProfileID;
                        feedPost.Name = profile.Name;
                        feedPost.Age = profile.Age;
                        feedPost.Location = profile.Location ?? "";
                        feedPost.Picture = profile.ProfilePictureData;
                    }

                    var postLikes = likes
                        .Where(postLike => postLike.PostID == post.PostID)
                        .OrderByDescending(postLike => postLike.LikedAt)
                        .ToList();

                    feedPost.LikeCount = postLikes.Count;
                    feedPost.LikedByMe = postLikes.Any(postLike => postLike.UserID == currentUserID);
                    feedPost.LikerNames = postLikes
                        .Where(postLike => postLike.UserID != currentUserID)
                        .Select(postLike => likerNames.GetValueOrDefault(postLike.UserID, ""))
                        .Where(name => name != "")
                        .Select(name => name.Split(' ')[0])
                        .ToList();

                    feedPosts.Add(feedPost);
                }

                return feedPosts;
            }
        }

        private RoundedPanel CreatePostCard(FeedPost post)
        {
            int width = ColumnWidth();
            int padding = ScaleForScreen(16);
            int innerWidth = width - padding * 2;
            bool isMine = post.UserID == currentUserID;

            RoundedPanel card = new RoundedPanel();
            card.BackColor = Color.White;
            card.BorderColor = cardBorder;
            card.CornerRadius = 14;
            card.Width = width;
            card.Margin = new Padding(0, 0, 0, ScaleForScreen(14));

            int avatarSize = ScaleForScreen(42);

            Label avatarLabel = new Label();
            avatarLabel.Size = new Size(avatarSize, avatarSize);
            avatarLabel.Location = new Point(padding, padding);
            avatarLabel.BackColor = paleRose;
            avatarLabel.ForeColor = burgundy;
            avatarLabel.Font = initialsFont;
            avatarLabel.Text = GetInitials(post.Name);
            avatarLabel.Paint += CircleLabel_Paint;
            SetCirclePicture(avatarLabel, post.Picture);
            card.Controls.Add(avatarLabel);

            int textLeft = avatarLabel.Right + ScaleForScreen(12);

            Label nameLabel = new Label();
            nameLabel.AutoSize = true;
            nameLabel.Font = nameFont;
            nameLabel.ForeColor = darkText;
            nameLabel.BackColor = Color.White;
            nameLabel.Text = isMine ? "You" : post.Name + (post.Age > 0 ? ", " + post.Age : "");
            nameLabel.Location = new Point(textLeft, padding + ScaleForScreen(1));
            card.Controls.Add(nameLabel);

            Label metaLabel = new Label();
            metaLabel.AutoSize = true;
            metaLabel.Font = metaFont;
            metaLabel.ForeColor = mutedText;
            metaLabel.BackColor = Color.White;
            metaLabel.Text = (post.Location == "" || isMine ? "" : post.Location + "  ·  ") + GetTimeAgo(post.CreatedAt);
            metaLabel.Location = new Point(textLeft + ScaleForScreen(1), nameLabel.Top + nameLabel.PreferredHeight + ScaleForScreen(1));
            card.Controls.Add(metaLabel);

            int dotsSize = ScaleForScreen(32);

            RoundedButton dotsButton = new RoundedButton();
            dotsButton.DrawDotsIcon = true;
            dotsButton.Size = new Size(dotsSize, dotsSize);
            dotsButton.CornerRadius = dotsSize / 2;
            dotsButton.BackColor = Color.White;
            dotsButton.ForeColor = mutedText;
            dotsButton.HoverBackColor = paleRose;
            dotsButton.BorderColor = Color.Transparent;
            dotsButton.BorderThickness = 0;
            dotsButton.Location = new Point(width - padding - dotsSize + ScaleForScreen(6), padding - ScaleForScreen(2));
            dotsButton.Click += (sender, e) => ShowPostMenu(dotsButton, post);
            card.Controls.Add(dotsButton);

            int top = avatarLabel.Bottom + ScaleForScreen(12);

            if (post.PostText != "")
            {
                Label textLabel = new Label();
                textLabel.AutoSize = true;
                textLabel.MaximumSize = new Size(innerWidth, 0);
                textLabel.Font = postFont;
                textLabel.ForeColor = darkText;
                textLabel.BackColor = Color.White;
                textLabel.Text = post.PostText;
                textLabel.UseMnemonic = false;
                textLabel.Location = new Point(padding - ScaleForScreen(2), top);
                card.Controls.Add(textLabel);

                top += textLabel.PreferredHeight + ScaleForScreen(10);
            }

            if (post.Photo != null)
            {
                PictureBox photoBox = CreatePostPhoto(post.Photo, innerWidth);

                if (photoBox != null)
                {
                    photoBox.Location = new Point(padding, top);
                    card.Controls.Add(photoBox);
                    top = photoBox.Bottom + ScaleForScreen(10);
                }
            }

            Panel linePanel = new Panel();
            linePanel.BackColor = lineColour;
            linePanel.Location = new Point(padding, top);
            linePanel.Size = new Size(innerWidth, 1);
            card.Controls.Add(linePanel);
            top += ScaleForScreen(8);

            int buttonHeight = ScaleForScreen(34);

            RoundedButton heartButton = CreateActionButton("", buttonHeight);
            heartButton.Location = new Point(padding - ScaleForScreen(8), top);
            UpdateHeartButton(heartButton, post);
            card.Controls.Add(heartButton);

            if (isMine)
            {
                Label likedByLabel = new Label();
                likedByLabel.AutoSize = true;
                likedByLabel.Font = metaFont;
                likedByLabel.ForeColor = mutedText;
                likedByLabel.BackColor = Color.White;
                likedByLabel.Text = GetLikedByText(post);
                likedByLabel.Location = new Point(heartButton.Right + ScaleForScreen(8),
                    top + (buttonHeight - likedByLabel.PreferredHeight) / 2);
                card.Controls.Add(likedByLabel);

                heartButton.Click += (sender, e) =>
                {
                    ToggleHeart(post, heartButton);
                    likedByLabel.Text = GetLikedByText(post);
                };
            }
            else
            {
                heartButton.Click += (sender, e) => ToggleHeart(post, heartButton);

                RoundedButton profileButton = CreateActionButton("View profile", buttonHeight);
                profileButton.IconText = "";
                profileButton.Width = TextRenderer.MeasureText("View profile", actionFont).Width + ScaleForScreen(48);
                profileButton.Location = new Point(heartButton.Right + ScaleForScreen(6), top);
                profileButton.Click += (sender, e) => OpenProfile(post);
                card.Controls.Add(profileButton);
            }

            card.Height = top + buttonHeight + ScaleForScreen(10);

            return card;
        }

        private PictureBox CreatePostPhoto(byte[] photo, int width)
        {
            PictureBox photoBox = new PictureBox();
            photoBox.BackColor = Color.FromArgb(242, 211, 220);
            photoBox.SizeMode = PictureBoxSizeMode.Zoom;

            try
            {
                using (MemoryStream photoStream = new MemoryStream(photo))
                using (Image savedImage = Image.FromStream(photoStream))
                {
                    int height = savedImage.Height * width / Math.Max(1, savedImage.Width);
                    height = Math.Max(ScaleForScreen(140), Math.Min(ScaleForScreen(360), height));

                    photoBox.Size = new Size(width, height);
                    photoBox.Image = new Bitmap(savedImage);
                }
            }
            catch (Exception)
            {
                photoBox.Size = new Size(width, ScaleForScreen(140));
            }

            using (GraphicsPath photoPath = RoundedPanel.CreateRoundedPath(
                new Rectangle(0, 0, photoBox.Width, photoBox.Height), 10))
            {
                photoBox.Region = new Region(photoPath);
            }

            photoBox.Disposed += (sender, e) => photoBox.Image?.Dispose();

            return photoBox;
        }

        private RoundedButton CreateActionButton(string text, int height)
        {
            RoundedButton actionButton = new RoundedButton();
            actionButton.Text = text;
            actionButton.Font = actionFont;
            actionButton.ForeColor = burgundy;
            actionButton.BackColor = Color.White;
            actionButton.HoverBackColor = paleRose;
            actionButton.BorderColor = Color.Transparent;
            actionButton.BorderThickness = 0;
            actionButton.CornerRadius = 8;
            actionButton.Height = height;
            actionButton.Width = ScaleForScreen(72);
            return actionButton;
        }

        private void UpdateHeartButton(RoundedButton heartButton, FeedPost post)
        {
            heartButton.IconText = post.LikedByMe ? "" : "";
            heartButton.Text = post.LikeCount.ToString();
            heartButton.Width = TextRenderer.MeasureText(heartButton.Text, actionFont).Width + ScaleForScreen(48);
        }

        private void ToggleHeart(FeedPost post, RoundedButton heartButton)
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    PostLike? existingLike = databaseContext.PostLikes
                        .FirstOrDefault(postLike => postLike.PostID == post.PostID && postLike.UserID == currentUserID);

                    if (existingLike != null)
                    {
                        databaseContext.PostLikes.Remove(existingLike);
                        post.LikedByMe = false;
                        post.LikeCount = Math.Max(0, post.LikeCount - 1);
                    }
                    else
                    {
                        databaseContext.PostLikes.Add(new PostLike
                        {
                            PostID = post.PostID,
                            UserID = currentUserID,
                            LikedAt = DateTime.Now
                        });
                        post.LikedByMe = true;
                        post.LikeCount++;
                    }

                    databaseContext.SaveChanges();
                }

                UpdateHeartButton(heartButton, post);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save your heart: " + (ex.InnerException ?? ex).Message, "Moments",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetLikedByText(FeedPost post)
        {
            if (post.LikeCount == 0)
            {
                return "No hearts yet";
            }

            List<string> names = post.LikerNames.Take(2).ToList();

            if (post.LikedByMe)
            {
                names.Insert(0, "you");
            }

            names = names.Take(2).ToList();
            int othersCount = post.LikeCount - names.Count;

            if (names.Count == 0)
            {
                return post.LikeCount == 1 ? "Liked by 1 person" : "Liked by " + post.LikeCount + " people";
            }

            if (othersCount <= 0)
            {
                return "Liked by " + string.Join(" and ", names);
            }

            return "Liked by " + string.Join(", ", names) + " and " + othersCount + (othersCount == 1 ? " other" : " others");
        }

        private void OpenProfile(FeedPost post)
        {
            if (post.ProfileID == 0)
            {
                return;
            }

            ViewProfileForm.ShowForUser(this, currentUserID, post.ProfileID);
        }

        private void ShowPostMenu(RoundedButton dotsButton, FeedPost post)
        {
            bool isMine = post.UserID == currentUserID;

            ContextMenuStrip postMenu = new ContextMenuStrip();
            postMenu.ShowImageMargin = true;
            postMenu.ImageScalingSize = new Size(24, 24);
            postMenu.ShowCheckMargin = false;
            postMenu.BackColor = Color.White;
            postMenu.Padding = new Padding(8);
            postMenu.DropShadowEnabled = false;
            postMenu.Renderer = new FeedMenuRenderer();

            ToolStripMenuItem menuItem = new ToolStripMenuItem();
            menuItem.Text = isMine ? "Delete post" : "Report post";
            menuItem.Tag = isMine ? "Delete" : "Flag";
            menuItem.AutoSize = true;
            menuItem.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            menuItem.Padding = new Padding(ScaleForScreen(8), ScaleForScreen(10), ScaleForScreen(24), ScaleForScreen(10));
            menuItem.ForeColor = burgundy;
            menuItem.Click += (sender, e) =>
            {
                if (isMine)
                {
                    DeletePost(post);
                }
                else
                {
                    ReportPost(post);
                }
            };

            postMenu.Items.Add(menuItem);

            postMenu.SizeChanged += (sender, e) =>
            {
                using (GraphicsPath menuPath = RoundedPanel.CreateRoundedPath(
                    new Rectangle(0, 0, postMenu.Width, postMenu.Height), 12))
                {
                    postMenu.Region = new Region(menuPath);
                }
            };

            postMenu.Opened += (sender, e) =>
            {
                dotsButton.BackColor = paleRose;

                using (GraphicsPath menuPath = RoundedPanel.CreateRoundedPath(
                    new Rectangle(0, 0, postMenu.Width, postMenu.Height), 12))
                {
                    postMenu.Region = new Region(menuPath);
                }
            };
            postMenu.Closed += (sender, e) => dotsButton.BackColor = Color.White;

            postMenu.Show(dotsButton, new Point(dotsButton.Width, dotsButton.Height + ScaleForScreen(4)),
                ToolStripDropDownDirection.BelowLeft);
        }

        private void DeletePost(FeedPost post)
        {
            DialogResult answer = MessageBox.Show("Delete this post?\n\nThis cannot be undone.", "Delete post",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    Post? savedPost = databaseContext.Posts
                        .FirstOrDefault(existingPost => existingPost.PostID == post.PostID && existingPost.UserID == currentUserID);

                    if (savedPost != null)
                    {
                        databaseContext.Posts.Remove(savedPost);
                        databaseContext.SaveChanges();
                    }
                }

                LoadPosts(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete the post: " + (ex.InnerException ?? ex).Message, "Moments",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReportPost(FeedPost post)
        {
            string postSummary = post.PostText != "" ? post.PostText : "(photo only)";

            using (ReportAccountForm reportAccountForm = new ReportAccountForm(currentUserID, post.UserID, post.Name, postSummary))
            {
                reportAccountForm.ShowDialog(this);
            }
        }

        private Control CreateEmptyCard()
        {
            RoundedPanel card = new RoundedPanel();
            card.BackColor = Color.White;
            card.BorderColor = cardBorder;
            card.CornerRadius = 14;
            card.Size = new Size(ColumnWidth(), ScaleForScreen(170));
            card.Margin = new Padding(0, 0, 0, ScaleForScreen(14));

            string title = "No moments yet";
            string text = "Be the first to share something.";

            if (currentTab == "MyPosts")
            {
                title = "You haven't shared anything yet";
                text = "Share a moment so your matches get to know you better.";
            }
            else if (currentTab == "Matches")
            {
                title = "Your matches haven't posted yet";
                text = "When someone you matched with shares a moment, it shows here.";
            }

            int circleSize = ScaleForScreen(48);

            Label iconLabel = new Label();
            iconLabel.Size = new Size(circleSize, circleSize);
            iconLabel.Location = new Point((card.Width - circleSize) / 2, ScaleForScreen(24));
            iconLabel.BackColor = paleRose;
            iconLabel.ForeColor = burgundy;
            iconLabel.Font = new Font("Segoe MDL2 Assets", 16F);
            iconLabel.Text = "";
            iconLabel.Paint += CircleLabel_Paint;
            card.Controls.Add(iconLabel);

            Label titleLabel = new Label();
            titleLabel.AutoSize = false;
            titleLabel.Size = new Size(card.Width - ScaleForScreen(32), ScaleForScreen(26));
            titleLabel.Location = new Point(ScaleForScreen(16), iconLabel.Bottom + ScaleForScreen(12));
            titleLabel.Font = emptyTitleFont;
            titleLabel.ForeColor = darkText;
            titleLabel.BackColor = Color.White;
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            titleLabel.Text = title;
            card.Controls.Add(titleLabel);

            Label textLabel = new Label();
            textLabel.AutoSize = false;
            textLabel.Size = new Size(card.Width - ScaleForScreen(32), ScaleForScreen(24));
            textLabel.Location = new Point(ScaleForScreen(16), titleLabel.Bottom + ScaleForScreen(2));
            textLabel.Font = emptyTextFont;
            textLabel.ForeColor = mutedText;
            textLabel.BackColor = Color.White;
            textLabel.TextAlign = ContentAlignment.MiddleCenter;
            textLabel.Text = text;
            card.Controls.Add(textLabel);

            return card;
        }

        private string GetTimeAgo(DateTime postedAt)
        {
            TimeSpan age = DateTime.Now - postedAt;

            if (age.TotalMinutes < 1)
            {
                return "Just now";
            }

            if (age.TotalHours < 1)
            {
                return (int)age.TotalMinutes + "m ago";
            }

            if (age.TotalDays < 1)
            {
                return (int)age.TotalHours + "h ago";
            }

            if (postedAt.Date == DateTime.Today.AddDays(-1))
            {
                return "Yesterday";
            }

            if (age.TotalDays < 7)
            {
                return (int)age.TotalDays + "d ago";
            }

            return postedAt.ToString("dd MMM yyyy");
        }

        private string GetInitials(string name)
        {
            string[] parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
            {
                return "?";
            }

            if (parts.Length == 1)
            {
                return parts[0].Substring(0, 1).ToUpper();
            }

            return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpper();
        }

        private void SetCirclePicture(Label circleLabel, byte[]? picture)
        {
            if (picture == null || picture.Length == 0)
            {
                return;
            }

            try
            {
                using (MemoryStream pictureStream = new MemoryStream(picture))
                using (Image savedImage = Image.FromStream(pictureStream))
                {
                    int size = Math.Min(savedImage.Width, savedImage.Height);
                    Rectangle cropArea = new Rectangle((savedImage.Width - size) / 2, (savedImage.Height - size) / 2, size, size);

                    Bitmap circleImage = new Bitmap(circleLabel.Width, circleLabel.Height);

                    using (Graphics graphics = Graphics.FromImage(circleImage))
                    {
                        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        graphics.DrawImage(savedImage, new Rectangle(0, 0, circleLabel.Width, circleLabel.Height), cropArea, GraphicsUnit.Pixel);
                    }

                    circleLabel.Tag = circleImage;
                    circleLabel.Text = "";
                    circleLabel.Disposed += (sender, e) => circleImage.Dispose();
                }
            }
            catch (Exception)
            {
                circleLabel.Tag = null;
            }
        }

        private void CircleLabel_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Label circleLabel)
            {
                return;
            }

            Graphics graphics = e.Graphics;
            graphics.Clear(circleLabel.Parent?.BackColor ?? Color.White);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle circleArea = new Rectangle(0, 0, circleLabel.Width - 1, circleLabel.Height - 1);

            if (circleLabel.Tag is Image circleImage)
            {
                using (TextureBrush pictureBrush = new TextureBrush(circleImage))
                {
                    graphics.FillEllipse(pictureBrush, circleArea);
                }

                return;
            }

            using (SolidBrush circleBrush = new SolidBrush(circleLabel.BackColor))
            {
                graphics.FillEllipse(circleBrush, circleArea);
            }

            TextRenderer.DrawText(graphics, circleLabel.Text, circleLabel.Font, circleLabel.ClientRectangle,
                circleLabel.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }

        private class FeedPost
        {
            public int PostID { get; set; }

            public int UserID { get; set; }

            public int ProfileID { get; set; }

            public string Name { get; set; } = "";

            public int Age { get; set; }

            public string Location { get; set; } = "";

            public byte[]? Picture { get; set; }

            public string PostText { get; set; } = "";

            public byte[]? Photo { get; set; }

            public DateTime CreatedAt { get; set; }

            public int LikeCount { get; set; }

            public bool LikedByMe { get; set; }

            public List<string> LikerNames { get; set; } = new List<string>();
        }

        private class FeedMenuRenderer : ToolStripProfessionalRenderer
        {
            private readonly Color burgundy = Color.FromArgb(139, 30, 63);

            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                e.Graphics.Clear(Color.White);
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (GraphicsPath borderPath = RoundedPanel.CreateRoundedPath(
                    new Rectangle(1, 1, e.ToolStrip.Width - 3, e.ToolStrip.Height - 3), 11))
                using (Pen borderPen = new Pen(Color.FromArgb(232, 205, 213)))
                {
                    e.Graphics.DrawPath(borderPen, borderPath);
                }
            }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                if (!e.Item.Selected)
                {
                    return;
                }

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (GraphicsPath itemPath = RoundedPanel.CreateRoundedPath(
                    new Rectangle(0, 0, e.Item.Width - 1, e.Item.Height - 1), 8))
                using (SolidBrush itemBrush = new SolidBrush(Color.FromArgb(250, 228, 234)))
                {
                    e.Graphics.FillPath(itemBrush, itemPath);
                }
            }

            protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
            {
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                float scale = e.ToolStrip != null ? e.ToolStrip.DeviceDpi / 96f : 1f;
                float iconSize = (float)Math.Round(16 * scale);
                float iconLeft = (float)Math.Round(Math.Max(6 * scale, e.TextRectangle.Left - iconSize - 10 * scale));
                float iconTop = (float)Math.Round((e.Item.Height - iconSize) / 2f);
                float penWidth = (float)Math.Max(1.5, Math.Round(1.6 * scale));

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (Pen iconPen = new Pen(burgundy, penWidth))
                {
                    iconPen.LineJoin = LineJoin.Round;
                    iconPen.StartCap = LineCap.Round;
                    iconPen.EndCap = LineCap.Round;

                    if (e.Item.Tag as string == "Flag")
                    {
                        DrawFlag(e.Graphics, iconPen, iconLeft, iconTop, iconSize);
                    }
                    else
                    {
                        DrawBin(e.Graphics, iconPen, iconLeft, iconTop, iconSize);
                    }
                }

                int textLeft = Math.Max(e.TextRectangle.Left,
                    (int)Math.Ceiling(iconLeft + iconSize + 10 * scale));
                Rectangle textArea = new Rectangle(textLeft, 0, e.Item.Width - textLeft, e.Item.Height);

                TextRenderer.DrawText(e.Graphics, e.Text, e.TextFont, textArea, burgundy,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            }

            private static void DrawFlag(Graphics graphics, Pen iconPen, float left, float top, float size)
            {
                float poleX = left + size * 0.15f;
                graphics.DrawLine(iconPen, poleX, top, poleX, top + size);

                PointF[] flag =
                {
                    new PointF(poleX, top + size * 0.05f),
                    new PointF(left + size * 0.95f, top + size * 0.05f),
                    new PointF(left + size * 0.72f, top + size * 0.3f),
                    new PointF(left + size * 0.95f, top + size * 0.55f),
                    new PointF(poleX, top + size * 0.55f)
                };

                graphics.DrawPolygon(iconPen, flag);
            }

            private static void DrawBin(Graphics graphics, Pen iconPen, float left, float top, float size)
            {
                graphics.DrawLine(iconPen, left, top + size * 0.2f, left + size, top + size * 0.2f);
                graphics.DrawLine(iconPen, left + size * 0.35f, top + size * 0.2f, left + size * 0.35f, top + size * 0.05f);
                graphics.DrawLine(iconPen, left + size * 0.35f, top + size * 0.05f, left + size * 0.65f, top + size * 0.05f);
                graphics.DrawLine(iconPen, left + size * 0.65f, top + size * 0.05f, left + size * 0.65f, top + size * 0.2f);

                PointF[] body =
                {
                    new PointF(left + size * 0.12f, top + size * 0.32f),
                    new PointF(left + size * 0.2f, top + size),
                    new PointF(left + size * 0.8f, top + size),
                    new PointF(left + size * 0.88f, top + size * 0.32f)
                };

                graphics.DrawLines(iconPen, body);
                graphics.DrawLine(iconPen, left + size * 0.42f, top + size * 0.45f, left + size * 0.42f, top + size * 0.85f);
                graphics.DrawLine(iconPen, left + size * 0.58f, top + size * 0.45f, left + size * 0.58f, top + size * 0.85f);
            }
        }
    }
}