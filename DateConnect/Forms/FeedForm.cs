using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DateConnect.Data;
using DateConnect.Helpers;
using DateConnect.Models;

namespace DateConnect
{
    public partial class FeedForm : Form
    {
        private const int PostsPerPage = 10;
        private const int MaximumPhotoWidth = 1080;
        private const int MaximumCommentLength = 300;
        private const int CommentCountWarning = 250;
        private const int RepliesShown = 2;
        private const int MaximumIndentLevel = 4;
        private readonly int currentUserID;
        private readonly int focusPostID;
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
        private readonly Color bubbleColour = Color.FromArgb(250, 242, 245);
        private readonly Color threadColour = Color.FromArgb(240, 205, 216);
        private readonly Font nameFont = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
        private readonly Font metaFont = new Font("Segoe UI", 9F);
        private readonly Font postFont = new Font("Segoe UI", 10.8F);
        private readonly Font actionFont = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold);
        private readonly Font initialsFont = new Font("Segoe UI", 11F, FontStyle.Bold);
        private readonly Font emptyTitleFont = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        private readonly Font emptyTextFont = new Font("Segoe UI", 9.6F);
        private readonly Font commentNameFont = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold);
        private readonly Font commentFont = new Font("Segoe UI", 10.2F);
        private readonly Font commentMentionFont = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
        private readonly Font commentMetaFont = new Font("Segoe UI", 8.6F);
        private readonly Font commentLinkFont = new Font("Segoe UI Semibold", 8.6F, FontStyle.Bold);
        private readonly Font commentLinkHoverFont = new Font("Segoe UI Semibold", 8.6F, FontStyle.Bold | FontStyle.Underline);
        private readonly Font commentInitialsFont = new Font("Segoe UI", 9.6F, FontStyle.Bold);
        private readonly Font smallInitialsFont = new Font("Segoe UI", 8.4F, FontStyle.Bold);

        // Initializes a new instance of the FeedForm class with the specified user ID.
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

        // Initializes a new instance of the FeedForm class with the specified user ID and post ID to focus on.
        public FeedForm(int userID, int postID) : this(userID)
        {
            focusPostID = postID;
        }

        // Handles the Load event of the FeedForm to set the column width, layout the composer, and load the posts.
        private void FeedForm_Load(object? sender, EventArgs e)
        {
            if (focusPostID != 0)
            {
                panelIntro.Visible = false;
                roundedPanelComposer.Visible = false;
            }

            SetColumnWidth(GetTargetColumnWidth());
            LayoutComposer();
            LoadPosts(true);
        }

        // Scales the specified value based on the device's DPI settings to ensure consistent sizing across different screen resolutions.
        private int ScaleForScreen(int value)
        {
            return (int)Math.Round(value * DeviceDpi / 96f);
        }

        // Returns the current width of the column used for displaying posts and other content in the feed.
        private int ColumnWidth()
        {
            return roundedPanelComposer.Width;
        }

        // Loads the current user's profile information from the database, including their profile ID, name, and profile picture data.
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

        // Handles the Resize event of the panelBody control to adjust the layout of the feed and composer based on the new size.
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

        // Calculates the target width for the column used to display posts and other content in the feed, ensuring it fits within the available space of the panelBody control while maintaining a minimum and maximum width.
        private int GetTargetColumnWidth()
        {
            int availableWidth = panelBody.Width - SystemInformation.VerticalScrollBarWidth - ScaleForScreen(80);
            return Math.Max(ScaleForScreen(620), Math.Min(ScaleForScreen(880), availableWidth));
        }

        // Sets the width of the column used for displaying posts and other content in the feed, as well as adjusting the layout of related controls such as the composer and prompt panels.
        private void SetColumnWidth(int width)
        {
            int gap = ScaleForScreen(16);

            panelIntro.Width = width;
            roundedPanelComposer.Width = width;
            roundedPanelPostText.Width = width - gap * 2;
            roundedPanelPrompt.Width = width - gap - buttonAddPhoto.Width - ScaleForScreen(10) - roundedPanelPrompt.Left;
            buttonShowMore.Margin = new Padding((width - buttonShowMore.Width) / 2, buttonShowMore.Margin.Top, 0, 0);
        }

        // Handles the Tick event of the resizeTimer to adjust the column width and layout of the feed and composer after a delay, preventing excessive resizing during rapid window size changes.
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

        // Handles the Click event of the buttonGoBack control to close the FeedForm and return to the previous screen.
        private void ButtonGoBack_Click(object? sender, EventArgs e)
        {
            Close();
        }

        // Handles the Click event of the buttonTabEveryone control to switch to the "Everyone" tab and display posts from all users.
        private void ButtonTabEveryone_Click(object? sender, EventArgs e)
        {
            ChangeTab("Everyone");
        }

        // Handles the Click event of the buttonTabMatches control to switch to the "Matches" tab and display posts from matched users.
        private void ButtonTabMatches_Click(object? sender, EventArgs e)
        {
            ChangeTab("Matches");
        }

        // Handles the Click event of the buttonTabMyPosts control to switch to the "MyPosts" tab and display posts created by the current user.
        private void ButtonTabMyPosts_Click(object? sender, EventArgs e)
        {
            ChangeTab("MyPosts");
        }

        // Changes the current tab to the specified tab name, updates the visual highlighting of the tabs, and reloads the posts in the feed based on the selected tab.
        private void ChangeTab(string tabName)
        {
            currentTab = tabName;
            HighlightTab();
            LoadPosts(true);
        }

        // Highlights the currently selected tab button by changing its background color, text color, and border color, while resetting the appearance of the other tab buttons to their default state.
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

        // Handles the Click event of the buttonAddPhoto control to open the composer for creating a new post, allowing the user to add text and/or a photo.
        private void Prompt_Click(object? sender, EventArgs e)
        {
            OpenComposer();
        }

        // Opens the composer for creating a new post, checking if the user has a profile and setting the focus to the post text box.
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

        // Closes the composer for creating a new post, clearing the post text box, resetting the error label, removing any attached photo, and updating the layout of the composer.
        private void CloseComposer()
        {
            composerOpen = false;
            textBoxPost.Clear();
            labelPostError.Text = "";
            RemoveNewPhoto();
            LayoutComposer();
        }

        // Composes the layout of the composer panel, adjusting the visibility and positioning of controls based on whether the composer is open and whether a photo has been added to the post.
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

        // Handles the TextChanged event of the textBoxPost control to update the character count label and clear any error message if the user has entered text.
        private void TextBoxPost_TextChanged(object? sender, EventArgs e)
        {
            labelCharacterCount.Text = textBoxPost.TextLength + " / 300";

            if (textBoxPost.TextLength > 0)
            {
                labelPostError.Text = "";
            }
        }

        // Handles the Click event of the buttonAddPhoto control to open a file dialog for selecting a photo, resize the selected photo, and display it in the composer.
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

        // Resizes the specified photo file to fit within the maximum width while maintaining the aspect ratio, and returns the resized photo as a byte array in JPEG format.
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

        // Handles the Click event of the buttonRemovePhoto control to remove the attached photo from the composer and update the layout accordingly.
        private void ButtonRemovePhoto_Click(object? sender, EventArgs e)
        {
            RemoveNewPhoto();
            LayoutComposer();
        }

        // Removes the attached photo from the composer, disposing of the image in the picture box and setting the newPostPhoto variable to null.
        private void RemoveNewPhoto()
        {
            newPostPhoto = null;
            pictureBoxPostPhoto.Image?.Dispose();
            pictureBoxPostPhoto.Image = null;
        }

        // Handles the Click event of the buttonCancelPost control to close the composer and discard any text or photo that has been entered.
        private void ButtonCancelPost_Click(object? sender, EventArgs e)
        {
            CloseComposer();
        }

        // Handles the Click event of the buttonPost control to create a new post with the entered text and attached photo.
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

        // Handles the Click event of the buttonShowMore control to load additional posts in the feed without resetting the current view.
        private void ButtonShowMore_Click(object? sender, EventArgs e)
        {
            LoadPosts(false);
        }

        // Loads posts into the feed, either starting from the beginning or continuing from the last loaded post, and updates the visibility of the "Show More" button based on whether there are additional posts to display.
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

        // Adds the specified feed control to the flowLayoutPanelFeed, ensuring that the "Show More" button remains at the bottom of the feed.
        private void AddToFeed(Control feedControl)
        {
            flowLayoutPanelFeed.Controls.Add(feedControl);
            flowLayoutPanelFeed.Controls.SetChildIndex(buttonShowMore, flowLayoutPanelFeed.Controls.Count - 1);
        }

        // Reads posts from the database based on the specified skip and take parameters, filtering out posts from blocked users and banned accounts, and returning a list of FeedPost objects containing the relevant post data, profile information, likes, and comments.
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

                if (focusPostID != 0)
                {
                    query = query.Where(post => post.PostID == focusPostID);
                }
                else if (currentTab == "MyPosts")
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

                HashSet<int> hiddenCommenterIDs = GetHiddenUserIDs(databaseContext);

                List<PostComment> visibleComments = KeepVisibleComments(databaseContext.PostComments
                    .Where(comment => postIDs.Contains(comment.PostID))
                    .ToList(), hiddenCommenterIDs);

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

                    feedPost.CommentCount = visibleComments.Count(comment => comment.PostID == post.PostID);

                    feedPosts.Add(feedPost);
                }

                return feedPosts;
            }
        }

        // Creates a visual representation of a post in the feed, including the user's avatar, name, post text, photo added, and action buttons for liking and commenting. 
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

            RoundedButton commentButton = CreateActionButton("", buttonHeight);
            commentButton.Location = new Point(heartButton.Right + ScaleForScreen(6), top);
            card.Controls.Add(commentButton);

            CommentArea commentArea = new CommentArea();
            commentArea.Card = card;
            commentArea.Post = post;
            commentArea.HeartButton = heartButton;
            commentArea.CommentButton = commentButton;

            if (isMine)
            {
                Label likedByLabel = new Label();
                likedByLabel.AutoSize = true;
                likedByLabel.Font = metaFont;
                likedByLabel.ForeColor = mutedText;
                likedByLabel.BackColor = Color.White;
                likedByLabel.Text = GetLikedByText(post);
                likedByLabel.Location = new Point(commentButton.Right + ScaleForScreen(8),
                    top + (buttonHeight - likedByLabel.PreferredHeight) / 2);
                card.Controls.Add(likedByLabel);

                commentArea.NextControl = likedByLabel;
                commentArea.NextGap = ScaleForScreen(8);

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
                profileButton.Location = new Point(commentButton.Right + ScaleForScreen(6), top);
                profileButton.Click += (sender, e) => OpenProfile(post);
                card.Controls.Add(profileButton);

                commentArea.NextControl = profileButton;
                commentArea.NextGap = ScaleForScreen(6);
            }

            heartButton.Click += (sender, e) => PlaceActionButtons(commentArea);
            commentButton.Click += (sender, e) => ToggleComments(commentArea);

            Panel commentsPanel = new Panel();
            commentsPanel.BackColor = Color.White;
            commentsPanel.Location = new Point(padding, top + buttonHeight + ScaleForScreen(6));
            commentsPanel.Width = innerWidth;
            commentsPanel.Visible = false;
            card.Controls.Add(commentsPanel);

            commentArea.Panel = commentsPanel;
            commentArea.ClosedHeight = top + buttonHeight + ScaleForScreen(10);
            UpdateCommentButton(commentArea);

            card.Height = commentArea.ClosedHeight;

            if (post.PostID == focusPostID && LoadComments(post))
            {
                post.CommentsOpen = true;
                RenderComments(commentArea);
            }

            return card;
        }

        // Creates a PictureBox control to display a post's photo, resizing it to fit within the specified width while maintaining the aspect ratio and applying rounded corners.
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

        // Creates a rounded button with the specified text and height, applying consistent styling for action buttons in the feed.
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

        // Updates the appearance of the heart button based on whether the post is liked by the current user and the total like count, adjusting the icon and text accordingly.
        private void UpdateHeartButton(RoundedButton heartButton, FeedPost post)
        {
            heartButton.IconText = post.LikedByMe ? "" : "";
            heartButton.Text = post.LikeCount.ToString();
            heartButton.Width = TextRenderer.MeasureText(heartButton.Text, actionFont).Width + ScaleForScreen(48);
        }

        // Toggles the like status of a post for the current user, updating the database and the UI to reflect the change in like count and heart button appearance.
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

        // Returns a string describing who liked the post, including the names of up to two likers and the count of additional likers, formatted appropriately based on the number of likes and whether the current user liked the post.
        private string GetLikedByText(FeedPost post)
        {
            if (post.LikeCount == 0)
            {
                return "No likes yet";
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

        // Opens the profile of the user who created the specified post, if the post has an associated profile ID.
        private void OpenProfile(FeedPost post)
        {
            if (post.ProfileID == 0)
            {
                return;
            }

            ViewProfileForm.ShowForUser(this, currentUserID, post.ProfileID);
        }

        // Displays a context menu for the specified post, allowing the user to delete their own post or report another user's post.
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

        // Deletes the specified post from the database after confirming with the user, and reloads the feed to reflect the change.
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

        // Displays a form to report the specified post, passing the current user's ID, the post author's ID, the author's name, and a summary of the post text to the ReportAccountForm.
        private void ReportPost(FeedPost post)
        {
            string postSummary = post.PostText != "" ? post.PostText : "(photo only)";

            using (ReportAccountForm reportAccountForm = new ReportAccountForm(currentUserID, post.UserID, post.Name, postSummary))
            {
                reportAccountForm.ShowDialog(this);
            }
        }

        // Retrieves a set of user IDs that should be hidden from the feed, including users who have blocked the current user, users blocked by the current user, and users with banned accounts.
        private HashSet<int> GetHiddenUserIDs(DateConnectDbContext databaseContext)
        {
            HashSet<int> hiddenUserIDs = databaseContext.BlockedUsers
                .Where(block => block.BlockerUserID == currentUserID || block.BlockedUserID == currentUserID)
                .Select(block => block.BlockerUserID == currentUserID ? block.BlockedUserID : block.BlockerUserID)
                .ToHashSet();

            hiddenUserIDs.UnionWith(databaseContext.UserAccounts
                .Where(account => account.AccountStatus == "Banned")
                .Select(account => account.UserID));

            return hiddenUserIDs;
        }

        // Filters the list of comments to keep only those that are visible, based on whether the comment's author is in the hiddenUserIDs set and whether the comment's parent comment is also kept.
        private static List<PostComment> KeepVisibleComments(List<PostComment> comments, HashSet<int> hiddenUserIDs)
        {
            HashSet<int> keptIDs = new HashSet<int>();
            List<PostComment> keptComments = new List<PostComment>();

            foreach (PostComment comment in comments.OrderBy(item => item.CommentID))
            {
                bool parentKept = comment.ParentCommentID == null || keptIDs.Contains(comment.ParentCommentID.Value);

                if (parentKept && !hiddenUserIDs.Contains(comment.UserID))
                {
                    keptIDs.Add(comment.CommentID);
                    keptComments.Add(comment);
                }
            }

            return keptComments;
        }

        // Loads comments for the specified post from the database, filtering out comments from hidden users and associating each comment with the author's profile information, then populates the post's Comments property with a list of FeedComment objects.
        private bool LoadComments(FeedPost post)
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    HashSet<int> hiddenUserIDs = GetHiddenUserIDs(databaseContext);

                    List<PostComment> comments = KeepVisibleComments(databaseContext.PostComments
                        .Where(comment => comment.PostID == post.PostID)
                        .ToList(), hiddenUserIDs);

                    List<int> authorIDs = comments.Select(comment => comment.UserID).Distinct().ToList();

                    var profiles = databaseContext.Profiles
                        .Where(profile => authorIDs.Contains(profile.UserID))
                        .Select(profile => new
                        {
                            profile.UserID,
                            profile.ProfileID,
                            profile.Name,
                            profile.ProfilePictureData
                        })
                        .ToList()
                        .ToDictionary(profile => profile.UserID);

                    List<FeedComment> feedComments = new List<FeedComment>();
                    Dictionary<int, string> namesByCommentID = new Dictionary<int, string>();

                    foreach (PostComment comment in comments)
                    {
                        FeedComment feedComment = new FeedComment();
                        feedComment.CommentID = comment.CommentID;
                        feedComment.ParentCommentID = comment.ParentCommentID;
                        feedComment.UserID = comment.UserID;
                        feedComment.Text = comment.CommentText;
                        feedComment.CreatedAt = comment.CreatedAt;

                        if (profiles.TryGetValue(comment.UserID, out var profile))
                        {
                            feedComment.ProfileID = profile.ProfileID;
                            feedComment.Name = profile.Name;
                            feedComment.Picture = profile.ProfilePictureData;
                        }

                        if (comment.ParentCommentID.HasValue)
                        {
                            feedComment.ReplyToName = CommentHelper.GetFirstName(
                                namesByCommentID.GetValueOrDefault(comment.ParentCommentID.Value, ""));
                        }

                        namesByCommentID[comment.CommentID] = feedComment.Name;
                        feedComments.Add(feedComment);
                    }

                    post.Comments = feedComments;
                    post.CommentCount = feedComments.Count;
                    post.ExpandedCommentIDs.RemoveWhere(commentID => !namesByCommentID.ContainsKey(commentID));

                    if (post.ReplyToCommentID.HasValue && !namesByCommentID.ContainsKey(post.ReplyToCommentID.Value))
                    {
                        post.ReplyToCommentID = null;
                        post.ReplyDraft = "";
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the comments: " + (ex.InnerException ?? ex).Message, "Moments",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Positions the comment button and any subsequent control in the comment area, ensuring proper spacing between them.       
        private void PlaceActionButtons(CommentArea area)
        {
            area.CommentButton.Left = area.HeartButton.Right + ScaleForScreen(6);

            if (area.NextControl != null)
            {
                area.NextControl.Left = area.CommentButton.Right + area.NextGap;
            }
        }

        // Updates the comment button's text, width, and background color based on the number of comments and whether comments are open for the post, then repositions the action buttons in the comment area.
        private void UpdateCommentButton(CommentArea area)
        {
            int count = area.Post.CommentCount;
            RoundedButton commentButton = area.CommentButton;

            commentButton.IconText = "";
            commentButton.Text = count == 0 ? "Comment" : count == 1 ? "1 comment" : count + " comments";
            commentButton.Width = TextRenderer.MeasureText(commentButton.Text, actionFont).Width + ScaleForScreen(48);
            commentButton.BackColor = area.Post.CommentsOpen ? paleRose : Color.White;
            commentButton.Invalidate();

            PlaceActionButtons(area);
        }

        // Toggles the visibility of the comments section for the specified comment area, loading comments from the database if necessary and updating the UI accordingly.
        private void ToggleComments(CommentArea area)
        {
            FeedPost post = area.Post;

            if (post.CommentsOpen)
            {
                post.CommentsOpen = false;
                post.ReplyToCommentID = null;
                post.ReplyDraft = "";
                RenderComments(area);
                return;
            }

            if (!LoadComments(post))
            {
                return;
            }

            post.CommentsOpen = true;
            RenderComments(area);
        }

        // Renders the comments section for the specified comment area, clearing any existing controls and adding new controls for each comment, reply, and comment box, while also managing focus for the main or reply comment box if specified.
        private void RenderComments(CommentArea area, string focusTarget = "")
        {
            FeedPost post = area.Post;
            Panel commentsPanel = area.Panel;

            area.Card.SuspendLayout();
            commentsPanel.SuspendLayout();

            foreach (Control oldControl in commentsPanel.Controls.Cast<Control>().ToList())
            {
                commentsPanel.Controls.Remove(oldControl);
                oldControl.Dispose();
            }

            area.MainBox = null;
            area.ReplyBox = null;
            UpdateCommentButton(area);

            if (post.CommentsOpen)
            {
                Panel linePanel = new Panel();
                linePanel.BackColor = lineColour;
                linePanel.Location = new Point(0, 0);
                linePanel.Size = new Size(commentsPanel.Width, 1);
                commentsPanel.Controls.Add(linePanel);

                int top = ScaleForScreen(14);

                List<FeedComment> topComments = post.Comments
                    .Where(comment => comment.ParentCommentID == null)
                    .ToList();

                if (topComments.Count == 0)
                {
                    Label emptyLabel = new Label();
                    emptyLabel.AutoSize = true;
                    emptyLabel.Font = metaFont;
                    emptyLabel.ForeColor = mutedText;
                    emptyLabel.BackColor = Color.White;
                    emptyLabel.Text = "No comments yet. Start the conversation.";
                    emptyLabel.Location = new Point(0, top);
                    commentsPanel.Controls.Add(emptyLabel);

                    top += emptyLabel.PreferredHeight + ScaleForScreen(12);
                }

                foreach (FeedComment comment in topComments)
                {
                    top = AddCommentThread(area, comment, 0, top);
                }

                top = AddCommentBox(area, null, 0, top + ScaleForScreen(2));

                commentsPanel.Height = top;
                area.Card.Height = commentsPanel.Bottom + ScaleForScreen(10);
            }
            else
            {
                area.Card.Height = area.ClosedHeight;
            }

            commentsPanel.Visible = post.CommentsOpen;
            commentsPanel.ResumeLayout();
            area.Card.ResumeLayout();

            TextBox? focusBox = null;

            if (focusTarget == "reply")
            {
                focusBox = area.ReplyBox;
            }
            else if (focusTarget == "main")
            {
                focusBox = area.MainBox;
            }

            if (focusBox != null)
            {
                focusBox.Focus();
                focusBox.SelectionStart = focusBox.TextLength;
            }
        }

        // Recursively adds a comment and its replies to the comment area, creating visual elements for each comment, managing indentation and avatar sizes based on depth, and drawing connecting lines between comments and their replies.
        private int AddCommentThread(CommentArea area, FeedComment comment, int depth, int top)
        {
            FeedPost post = area.Post;
            int step = ScaleForScreen(40);
            int indent = Math.Min(depth, MaximumIndentLevel) * step;
            int childIndent = Math.Min(depth + 1, MaximumIndentLevel) * step;
            int avatarSize = ScaleForScreen(depth == 0 ? 34 : 28);
            int childAvatarSize = ScaleForScreen(28);

            int rowTop = top;
            top = AddCommentRow(area, comment, indent, avatarSize, top);

            int lineX = indent + avatarSize / 2 - ScaleForScreen(1);
            int lineStart = rowTop + avatarSize + ScaleForScreen(4);
            int lineEnd = lineStart;
            List<int> elbowTops = new List<int>();

            if (post.ReplyToCommentID == comment.CommentID)
            {
                top = AddCommentBox(area, comment, childIndent, top);
            }

            List<FeedComment> replies = post.Comments
                .Where(reply => reply.ParentCommentID == comment.CommentID)
                .ToList();

            int shownCount = post.ExpandedCommentIDs.Contains(comment.CommentID)
                ? replies.Count
                : Math.Min(RepliesShown, replies.Count);

            foreach (FeedComment reply in replies.Take(shownCount))
            {
                int replyTop = top;
                top = AddCommentThread(area, reply, depth + 1, top);

                lineEnd = replyTop + childAvatarSize / 2;
                elbowTops.Add(lineEnd);
            }

            if (replies.Count > shownCount)
            {
                int hiddenCount = replies.Count - shownCount;

                Label moreLabel = CreateLinkLabel(
                    hiddenCount == 1 ? "View 1 more reply" : "View " + hiddenCount + " more replies", burgundy);
                moreLabel.Location = new Point(childIndent + ScaleForScreen(2), top);
                moreLabel.Click += (sender, e) => BeginInvoke(new Action(() =>
                {
                    post.ExpandedCommentIDs.Add(comment.CommentID);
                    RenderComments(area);
                }));
                area.Panel.Controls.Add(moreLabel);

                lineEnd = top + moreLabel.PreferredHeight / 2;
                elbowTops.Add(lineEnd);
                top += moreLabel.PreferredHeight + ScaleForScreen(10);
            }

            if (childIndent > indent && lineEnd > lineStart)
            {
                int thickness = Math.Max(2, ScaleForScreen(2));

                Panel threadLine = new Panel();
                threadLine.BackColor = threadColour;
                threadLine.Location = new Point(lineX, lineStart);
                threadLine.Size = new Size(thickness, lineEnd - lineStart + thickness);
                area.Panel.Controls.Add(threadLine);

                foreach (int elbowTop in elbowTops)
                {
                    Panel elbowLine = new Panel();
                    elbowLine.BackColor = threadColour;
                    elbowLine.Location = new Point(lineX, elbowTop);
                    elbowLine.Size = new Size(Math.Max(thickness, childIndent - ScaleForScreen(4) - lineX), thickness);
                    area.Panel.Controls.Add(elbowLine);
                }
            }

            return top;
        }

        // Adds a single comment row to the comment area, including the avatar, name, text bubble, timestamp, reply link, and options for the comment owner, while managing layout and event handlers for interactions. 
        private int AddCommentRow(CommentArea area, FeedComment comment, int left, int avatarSize, int top)
        {
            Panel commentsPanel = area.Panel;
            bool isMine = comment.UserID == currentUserID;

            Label avatarLabel = CreateCommentAvatar(comment.Name, comment.Picture, avatarSize);
            avatarLabel.Location = new Point(left, top);
            commentsPanel.Controls.Add(avatarLabel);

            int bubbleLeft = avatarLabel.Right + ScaleForScreen(8);
            int paddingX = ScaleForScreen(12);
            int paddingY = ScaleForScreen(7);
            int dotsSize = ScaleForScreen(28);
            int maximumTextWidth = Math.Max(ScaleForScreen(120),
                commentsPanel.Width - bubbleLeft - paddingX * 2 - dotsSize - ScaleForScreen(8));

            RoundedPanel bubble = new RoundedPanel();
            bubble.BackColor = bubbleColour;
            bubble.BorderColor = bubbleColour;
            bubble.CornerRadius = 12;
            bubble.Location = new Point(bubbleLeft, top);

            Label nameLabel = new Label();
            nameLabel.AutoSize = true;
            nameLabel.Font = commentNameFont;
            nameLabel.ForeColor = darkText;
            nameLabel.BackColor = bubbleColour;
            nameLabel.UseMnemonic = false;
            nameLabel.Text = comment.Name;
            nameLabel.Location = new Point(paddingX, paddingY);
            bubble.Controls.Add(nameLabel);

            int headerRight = nameLabel.Left + nameLabel.PreferredWidth;

            CommentTextLabel textLabel = new CommentTextLabel();
            textLabel.BackColor = bubbleColour;
            textLabel.BodyFont = commentFont;
            textLabel.MentionFont = commentMentionFont;
            textLabel.BodyColour = darkText;
            textLabel.MentionColour = burgundy;
            textLabel.Mention = comment.ReplyToName;
            textLabel.Body = comment.Text;
            textLabel.Size = textLabel.Arrange(maximumTextWidth);
            textLabel.Location = new Point(paddingX, nameLabel.Top + nameLabel.PreferredHeight + ScaleForScreen(1));
            bubble.Controls.Add(textLabel);

            bubble.Size = new Size(Math.Max(headerRight, textLabel.Right) + paddingX, textLabel.Bottom + paddingY);
            commentsPanel.Controls.Add(bubble);

            if (!isMine && comment.ProfileID != 0)
            {
                foreach (Control part in new Control[] { avatarLabel, nameLabel })
                {
                    part.Cursor = Cursors.Hand;
                    part.Click += (sender, e) => ViewProfileForm.ShowForUser(this, currentUserID, comment.ProfileID);
                }
            }

            int metaTop = bubble.Bottom + ScaleForScreen(3);

            Label timeLabel = new Label();
            timeLabel.AutoSize = true;
            timeLabel.Font = commentMetaFont;
            timeLabel.ForeColor = mutedText;
            timeLabel.BackColor = Color.White;
            timeLabel.Text = GetShortTime(comment.CreatedAt);
            timeLabel.Location = new Point(bubbleLeft + paddingX, metaTop);
            commentsPanel.Controls.Add(timeLabel);

            Label replyLabel = CreateLinkLabel("Reply", mutedText);
            replyLabel.Location = new Point(timeLabel.Left + timeLabel.PreferredWidth + ScaleForScreen(12), metaTop);
            replyLabel.Click += (sender, e) => BeginInvoke(new Action(() => StartReply(area, comment)));
            commentsPanel.Controls.Add(replyLabel);

            if (isMine)
            {
                Label dotsLabel = new Label();
                dotsLabel.Size = new Size(dotsSize, dotsSize);
                dotsLabel.BackColor = Color.White;
                dotsLabel.Cursor = Cursors.Hand;
                dotsLabel.Location = new Point(bubble.Right + ScaleForScreen(4),
                    bubble.Top + Math.Max(0, (Math.Min(bubble.Height, ScaleForScreen(44)) - dotsSize) / 2));
                dotsLabel.Paint += CommentDots_Paint;
                dotsLabel.MouseEnter += (sender, e) =>
                {
                    dotsLabel.Tag = true;
                    dotsLabel.Invalidate();
                };
                dotsLabel.MouseLeave += (sender, e) =>
                {
                    dotsLabel.Tag = null;
                    dotsLabel.Invalidate();
                };
                dotsLabel.Click += (sender, e) => ShowCommentMenu(dotsLabel, area, comment);
                commentsPanel.Controls.Add(dotsLabel);
            }

            int bottom = metaTop + Math.Max(timeLabel.PreferredHeight, replyLabel.PreferredHeight) + ScaleForScreen(10);
            return Math.Max(bottom, avatarLabel.Bottom + ScaleForScreen(10));
        }

        // Adds a comment box to the comment area, allowing the user to write a new comment or reply to an existing comment, with appropriate styling, event handling, and character count display.
        private int AddCommentBox(CommentArea area, FeedComment? parent, int left, int top)
        {
            FeedPost post = area.Post;
            Panel commentsPanel = area.Panel;
            bool isReply = parent != null;

            int avatarSize = ScaleForScreen(28);
            int boxHeight = ScaleForScreen(38);
            int boxLeft = left + avatarSize + ScaleForScreen(8);
            int boxWidth = Math.Max(ScaleForScreen(160), commentsPanel.Width - boxLeft - boxHeight - ScaleForScreen(8));

            if (parent != null)
            {
                Label replyingLabel = new Label();
                replyingLabel.AutoSize = true;
                replyingLabel.Font = commentMetaFont;
                replyingLabel.ForeColor = mutedText;
                replyingLabel.BackColor = Color.White;
                replyingLabel.UseMnemonic = false;
                replyingLabel.Text = "Replying to " + parent.Name;
                replyingLabel.Location = new Point(boxLeft + ScaleForScreen(14), top);
                commentsPanel.Controls.Add(replyingLabel);

                Label cancelLabel = CreateLinkLabel("Cancel", burgundy);
                cancelLabel.Location = new Point(replyingLabel.Left + replyingLabel.PreferredWidth + ScaleForScreen(8), top);
                cancelLabel.Click += (sender, e) => BeginInvoke(new Action(() => CancelReply(area)));
                commentsPanel.Controls.Add(cancelLabel);

                top += Math.Max(replyingLabel.PreferredHeight, cancelLabel.PreferredHeight) + ScaleForScreen(6);
            }

            Label avatarLabel = CreateCommentAvatar(currentName, currentPicture, avatarSize);
            avatarLabel.Location = new Point(left, top + (boxHeight - avatarSize) / 2);
            commentsPanel.Controls.Add(avatarLabel);

            RoundedPanel boxPanel = new RoundedPanel();
            boxPanel.BackColor = Color.White;
            boxPanel.BorderColor = inputBorder;
            boxPanel.CornerRadius = 18;
            boxPanel.Cursor = Cursors.IBeam;
            boxPanel.Location = new Point(boxLeft, top);
            boxPanel.Size = new Size(boxWidth, boxHeight);

            Label countLabel = new Label();
            countLabel.AutoSize = false;
            countLabel.Font = commentMetaFont;
            countLabel.ForeColor = mutedText;
            countLabel.BackColor = Color.White;
            countLabel.TextAlign = ContentAlignment.MiddleRight;
            countLabel.Size = new Size(ScaleForScreen(64), boxHeight - ScaleForScreen(8));
            countLabel.Location = new Point(boxWidth - ScaleForScreen(14) - countLabel.Width, ScaleForScreen(4));
            countLabel.Visible = false;

            TextBox commentBox = new TextBox();
            commentBox.BorderStyle = BorderStyle.None;
            commentBox.Font = commentFont;
            commentBox.ForeColor = darkText;
            commentBox.BackColor = Color.White;
            commentBox.MaxLength = MaximumCommentLength;
            commentBox.PlaceholderText = parent != null
                ? "Reply to " + CommentHelper.GetFirstName(parent.Name) + "..."
                : "Write a comment...";
            commentBox.Text = isReply ? post.ReplyDraft : post.CommentDraft;
            commentBox.Location = new Point(ScaleForScreen(14), (boxHeight - commentBox.Height) / 2);

            void UpdateCount()
            {
                bool showCount = commentBox.TextLength >= CommentCountWarning;
                countLabel.Text = commentBox.TextLength + " / " + MaximumCommentLength;
                countLabel.Visible = showCount;
                commentBox.Width = boxWidth - ScaleForScreen(28) - (showCount ? countLabel.Width + ScaleForScreen(6) : 0);
            }

            UpdateCount();

            commentBox.TextChanged += (sender, e) =>
            {
                if (isReply)
                {
                    post.ReplyDraft = commentBox.Text;
                }
                else
                {
                    post.CommentDraft = commentBox.Text;
                }

                UpdateCount();
            };

            commentBox.Enter += (sender, e) => boxPanel.BorderColor = burgundy;
            commentBox.Leave += (sender, e) => boxPanel.BorderColor = inputBorder;

            commentBox.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    BeginInvoke(new Action(() => AddComment(area, parent, commentBox.Text)));
                }
                else if (e.KeyCode == Keys.Escape && isReply)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    BeginInvoke(new Action(() => CancelReply(area)));
                }
            };

            boxPanel.Click += (sender, e) => commentBox.Focus();
            boxPanel.Controls.Add(commentBox);
            boxPanel.Controls.Add(countLabel);
            commentsPanel.Controls.Add(boxPanel);

            RoundedButton sendButton = new RoundedButton();
            sendButton.Size = new Size(boxHeight, boxHeight);
            sendButton.CornerRadius = boxHeight / 2;
            sendButton.BackColor = burgundy;
            sendButton.BorderColor = burgundy;
            sendButton.HoverBackColor = burgundyHover;
            sendButton.ForeColor = Color.White;
            sendButton.Font = actionFont;
            sendButton.Cursor = Cursors.Hand;
            sendButton.IconText = "";
            sendButton.Text = "";
            sendButton.Location = new Point(boxPanel.Right + ScaleForScreen(8), top);
            sendButton.Click += (sender, e) => BeginInvoke(new Action(() => AddComment(area, parent, commentBox.Text)));
            commentsPanel.Controls.Add(sendButton);

            if (isReply)
            {
                area.ReplyBox = commentBox;
                return top + boxHeight + ScaleForScreen(12);
            }

            area.MainBox = commentBox;
            return top + boxHeight + ScaleForScreen(4);
        }

        // Creates a circular avatar label for a comment, displaying the user's initials and optionally their profile picture, with appropriate styling based on the specified size.
        private Label CreateCommentAvatar(string name, byte[]? picture, int size)
        {
            Label avatarLabel = new Label();
            avatarLabel.Size = new Size(size, size);
            avatarLabel.BackColor = paleRose;
            avatarLabel.ForeColor = burgundy;
            avatarLabel.Font = size >= ScaleForScreen(32) ? commentInitialsFont : smallInitialsFont;
            avatarLabel.Text = GetInitials(name);
            avatarLabel.Paint += CircleLabel_Paint;
            SetCirclePicture(avatarLabel, picture);
            return avatarLabel;
        }

        // Creates a link-style label with the specified text and color, changing appearance on hover, and returning the configured label.
        private Label CreateLinkLabel(string text, Color colour)
        {
            Label linkLabel = new Label();
            linkLabel.AutoSize = true;
            linkLabel.Font = commentLinkFont;
            linkLabel.ForeColor = colour;
            linkLabel.BackColor = Color.White;
            linkLabel.Cursor = Cursors.Hand;
            linkLabel.UseMnemonic = false;
            linkLabel.Text = text;
            linkLabel.MouseEnter += (sender, e) =>
            {
                linkLabel.Font = commentLinkHoverFont;
                linkLabel.ForeColor = burgundy;
            };
            linkLabel.MouseLeave += (sender, e) =>
            {
                linkLabel.Font = commentLinkFont;
                linkLabel.ForeColor = colour;
            };
            return linkLabel;
        }

        // Paints the three-dot menu icon for a comment, drawing the dots with anti-aliasing and changing appearance on hover based on the label's Tag property.
        private void CommentDots_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Label dotsLabel)
            {
                return;
            }

            Graphics graphics = e.Graphics;
            graphics.Clear(dotsLabel.Parent?.BackColor ?? Color.White);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (dotsLabel.Tag is true)
            {
                using (SolidBrush hoverBrush = new SolidBrush(paleRose))
                {
                    graphics.FillEllipse(hoverBrush, 0, 0, dotsLabel.Width - 1, dotsLabel.Height - 1);
                }
            }

            float scale = dotsLabel.DeviceDpi / 96f;
            float dotSize = 3.6f * scale;
            float gap = 5.4f * scale;
            float centreX = dotsLabel.Width / 2f;
            float centreY = dotsLabel.Height / 2f;

            using (SolidBrush dotBrush = new SolidBrush(mutedText))
            {
                for (int dot = -1; dot <= 1; dot++)
                {
                    graphics.FillEllipse(dotBrush, centreX - dotSize / 2, centreY + dot * gap - dotSize / 2, dotSize, dotSize);
                }
            }
        }

        // Displays a context menu for a comment, allowing the user to delete the comment, with appropriate styling and event handling for opening and closing the menu.
        private void ShowCommentMenu(Label dotsLabel, CommentArea area, FeedComment comment)
        {
            ContextMenuStrip commentMenu = new ContextMenuStrip();
            commentMenu.ShowImageMargin = true;
            commentMenu.ImageScalingSize = new Size(24, 24);
            commentMenu.ShowCheckMargin = false;
            commentMenu.BackColor = Color.White;
            commentMenu.Padding = new Padding(8);
            commentMenu.DropShadowEnabled = false;
            commentMenu.Renderer = new FeedMenuRenderer();

            ToolStripMenuItem menuItem = new ToolStripMenuItem();
            menuItem.Text = "Delete comment";
            menuItem.Tag = "Delete";
            menuItem.AutoSize = true;
            menuItem.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            menuItem.Padding = new Padding(ScaleForScreen(8), ScaleForScreen(10), ScaleForScreen(40), ScaleForScreen(10));
            menuItem.ForeColor = burgundy;
            menuItem.Click += (sender, e) => BeginInvoke(new Action(() => DeleteComment(area, comment)));
            commentMenu.Items.Add(menuItem);

            commentMenu.SizeChanged += (sender, e) =>
            {
                using (GraphicsPath menuPath = RoundedPanel.CreateRoundedPath(
                    new Rectangle(0, 0, commentMenu.Width, commentMenu.Height), 12))
                {
                    commentMenu.Region = new Region(menuPath);
                }
            };

            commentMenu.Opened += (sender, e) =>
            {
                dotsLabel.Tag = true;
                dotsLabel.Invalidate();

                using (GraphicsPath menuPath = RoundedPanel.CreateRoundedPath(
                    new Rectangle(0, 0, commentMenu.Width, commentMenu.Height), 12))
                {
                    commentMenu.Region = new Region(menuPath);
                }
            };

            commentMenu.Closed += (sender, e) =>
            {
                if (!dotsLabel.IsDisposed)
                {
                    dotsLabel.Tag = null;
                    dotsLabel.Invalidate();
                }
            };

            commentMenu.Show(dotsLabel, new Point(dotsLabel.Width, dotsLabel.Height + ScaleForScreen(4)),
                ToolStripDropDownDirection.BelowLeft);
        }

        // Initiates a reply to a specific comment in the comment area, checking if the user has a profile and updating the post's reply state before rendering the comments with the reply box focused.
        private void StartReply(CommentArea area, FeedComment comment)
        {
            if (currentProfileID == 0)
            {
                MessageBox.Show("Please create your profile before replying.", "Moments",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (area.Post.ReplyToCommentID != comment.CommentID)
            {
                area.Post.ReplyToCommentID = comment.CommentID;
                area.Post.ReplyDraft = "";
            }

            RenderComments(area, "reply");
        }

        // Cancels the reply to a comment in the comment area, resetting the post's reply state and re-rendering the comments without the reply box.
        private void CancelReply(CommentArea area)
        {
            area.Post.ReplyToCommentID = null;
            area.Post.ReplyDraft = "";
            RenderComments(area);
        }

        // Adds a new comment or reply to the database for the specified comment area, handling validation, notifications, and UI updates accordingly.
        private void AddComment(CommentArea area, FeedComment? parent, string rawText)
        {
            FeedPost post = area.Post;
            string commentText = rawText.Replace("\r", " ").Replace("\n", " ").Trim();

            if (commentText == "")
            {
                return;
            }

            if (currentProfileID == 0)
            {
                MessageBox.Show("Please create your profile before commenting.", "Moments",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (commentText.Length > MaximumCommentLength)
            {
                commentText = commentText.Substring(0, MaximumCommentLength);
            }

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    if (!databaseContext.Posts.Any(savedPost => savedPost.PostID == post.PostID))
                    {
                        MessageBox.Show("This post has been deleted.", "Moments",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPosts(true, Math.Max(PostsPerPage, postsShown));
                        return;
                    }

                    if (parent != null && !databaseContext.PostComments.Any(savedComment => savedComment.CommentID == parent.CommentID))
                    {
                        MessageBox.Show("The comment you were replying to has been deleted.", "Moments",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        post.ReplyToCommentID = null;
                        post.ReplyDraft = "";
                        LoadComments(post);
                        RenderComments(area);
                        return;
                    }

                    databaseContext.PostComments.Add(new PostComment
                    {
                        PostID = post.PostID,
                        UserID = currentUserID,
                        ParentCommentID = parent?.CommentID,
                        CommentText = commentText,
                        CreatedAt = DateTime.Now
                    });

                    string firstName = CommentHelper.GetFirstName(currentName);
                    HashSet<int> notifiedUserIDs = new HashSet<int> { currentUserID };

                    if (parent != null && notifiedUserIDs.Add(parent.UserID))
                    {
                        databaseContext.Notifications.Add(CreateCommentNotification(post.PostID, parent.UserID, "New reply",
                            CommentHelper.BuildNotificationMessage(firstName, commentText, true), "REPLY"));
                    }

                    if (notifiedUserIDs.Add(post.UserID))
                    {
                        databaseContext.Notifications.Add(CreateCommentNotification(post.PostID, post.UserID, "New comment",
                            CommentHelper.BuildNotificationMessage(firstName, commentText, false), "COMMENT"));
                    }

                    databaseContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not post your comment: " + (ex.InnerException ?? ex).Message, "Moments",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (parent != null)
            {
                post.ReplyToCommentID = null;
                post.ReplyDraft = "";
                post.ExpandedCommentIDs.Add(parent.CommentID);
            }
            else
            {
                post.CommentDraft = "";
            }

            LoadComments(post);
            RenderComments(area, parent == null ? "main" : "");
        }

        // Creates a notification object for a comment or reply, specifying the related post and user information, title, message, and notification type.
        private Notification CreateCommentNotification(int postID, int userID, string title, string message, string notificationType)
        {
            return new Notification
            {
                UserID = userID,
                Title = title,
                Message = message,
                NotificationType = notificationType,
                RelatedUserID = currentUserID,
                RelatedPostID = postID,
                IsRead = false,
                CreatedAt = DateTime.Now
            };
        }

        // Deletes a comment and its replies from the database for the specified comment area, prompting the user for confirmation and handling any errors that may occur during the deletion process, then updating the UI accordingly.
        private void DeleteComment(CommentArea area, FeedComment comment)
        {
            FeedPost post = area.Post;
            List<int> threadIDs = GetThreadIDs(post.Comments, comment.CommentID);
            int replyCount = threadIDs.Count - 1;

            string question = "Delete this comment?";

            if (replyCount == 1)
            {
                question += "\n\nThe reply under it will also be deleted.";
            }
            else if (replyCount > 1)
            {
                question += "\n\nThe " + replyCount + " replies under it will also be deleted.";
            }

            question += "\n\nThis cannot be undone.";

            DialogResult answer = MessageBox.Show(question, "Delete comment",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    PostComment? savedComment = databaseContext.PostComments
                        .FirstOrDefault(existingComment => existingComment.CommentID == comment.CommentID &&
                                                           existingComment.UserID == currentUserID);

                    if (savedComment != null)
                    {
                        CommentHelper.RemoveCommentAndReplies(databaseContext, savedComment);
                        databaseContext.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete the comment: " + (ex.InnerException ?? ex).Message, "Moments",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (post.ReplyToCommentID.HasValue && threadIDs.Contains(post.ReplyToCommentID.Value))
            {
                post.ReplyToCommentID = null;
                post.ReplyDraft = "";
            }

            LoadComments(post);
            RenderComments(area);
        }

        // Retrieves the IDs of a comment and all its replies from the list of comments, returning a list of IDs that represent the entire thread for deletion purposes.
        private static List<int> GetThreadIDs(List<FeedComment> comments, int commentID)
        {
            HashSet<int> threadIDs = new HashSet<int> { commentID };

            foreach (FeedComment comment in comments.OrderBy(item => item.CommentID))
            {
                if (comment.ParentCommentID.HasValue && threadIDs.Contains(comment.ParentCommentID.Value))
                {
                    threadIDs.Add(comment.CommentID);
                }
            }

            return threadIDs.ToList();
        }

        // Converts a DateTime to a short time format for display in the comment area, showing relative time or the full date if older than 4 weeks.
        private string GetShortTime(DateTime createdAt)
        {
            TimeSpan age = DateTime.Now - createdAt;

            if (age.TotalMinutes < 1)
            {
                return "now";
            }

            if (age.TotalHours < 1)
            {
                return (int)age.TotalMinutes + "m";
            }

            if (age.TotalDays < 1)
            {
                return (int)age.TotalHours + "h";
            }

            if (age.TotalDays < 7)
            {
                return (int)age.TotalDays + "d";
            }

            if (age.TotalDays < 28)
            {
                return (int)(age.TotalDays / 7) + "w";
            }

            return createdAt.ToString("dd MMM yyyy");
        }

        // Creates an empty card to display when there are no posts or moments available, with appropriate messaging based on the current tab and focus state.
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

            if (focusPostID != 0)
            {
                title = "This post is no longer available";
                text = "It may have been deleted.";
            }
            else if (currentTab == "MyPosts")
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

        // Converts a DateTime to a human-readable "time ago" format for display in the feed, showing relative time or the full date if older than a week.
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

        // Retrieves the initials from a given name, returning a single letter for one-word names or the first letters of the first and last words for multi-word names, with a fallback for empty names.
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

        // Sets the profile picture for a circular label, cropping and resizing the image to fit within the label's dimensions, and handling any exceptions that may occur during image processing.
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

        // Paints a circular label, either filling it with a profile picture if available or using the label's background color, and drawing the label's text centered within the circle.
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

        // Defines a class representing a post in the feed, including properties for the post's ID, user information, content, likes, comments, and state for managing comment drafts and replies.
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

            public int CommentCount { get; set; }

            public bool CommentsOpen { get; set; }

            public List<FeedComment> Comments { get; set; } = new List<FeedComment>();

            public HashSet<int> ExpandedCommentIDs { get; set; } = new HashSet<int>();

            public int? ReplyToCommentID { get; set; }

            public string CommentDraft { get; set; } = "";

            public string ReplyDraft { get; set; } = "";
        }

        // Defines a class representing a comment in the feed, including properties for the comment's ID, parent comment ID, user information, content, and creation timestamp.
        private class FeedComment
        {
            public int CommentID { get; set; }

            public int? ParentCommentID { get; set; }

            public int UserID { get; set; }

            public int ProfileID { get; set; }

            public string Name { get; set; } = "DateConnect user";

            public byte[]? Picture { get; set; }

            public string Text { get; set; } = "";

            public string ReplyToName { get; set; } = "";

            public DateTime CreatedAt { get; set; }
        }

        // Defines a class representing the comment area for a post, including properties for the UI elements, the associated post, and state for managing comment input boxes and layout.
        private class CommentArea
        {
            public RoundedPanel Card { get; set; } = null!;

            public Panel Panel { get; set; } = null!;

            public RoundedButton HeartButton { get; set; } = null!;

            public RoundedButton CommentButton { get; set; } = null!;

            public Control? NextControl { get; set; }

            public int NextGap { get; set; }

            public FeedPost Post { get; set; } = null!;

            public int ClosedHeight { get; set; }

            public TextBox? MainBox { get; set; }

            public TextBox? ReplyBox { get; set; }
        }

        // Defines a custom control for displaying comment text with support for mentions, allowing for different fonts and colors for the body text and mentions, and handling text wrapping and layout within a specified maximum width.
        private class CommentTextLabel : Control
        {
            private const TextFormatFlags TextFlags =
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;

            private readonly List<TextPiece> pieces = new List<TextPiece>();

            public string Mention = "";

            public string Body = "";

            public Font BodyFont = SystemFonts.DefaultFont;

            public Font MentionFont = SystemFonts.DefaultFont;

            public Color BodyColour = Color.Black;

            public Color MentionColour = Color.Black;

            public CommentTextLabel()
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            }

            // Arranges the text pieces within the control based on the specified maximum width, splitting long words if necessary, and calculating the required size for the control to display all text properly.
            public Size Arrange(int maximumWidth)
            {
                pieces.Clear();

                int lineHeight = Math.Max(
                    TextRenderer.MeasureText("Ag", BodyFont, Size.Empty, TextFlags).Height,
                    TextRenderer.MeasureText("Ag", MentionFont, Size.Empty, TextFlags).Height);

                int spaceWidth = TextRenderer.MeasureText("a a", BodyFont, Size.Empty, TextFlags).Width -
                                 TextRenderer.MeasureText("aa", BodyFont, Size.Empty, TextFlags).Width;

                List<TextPiece> words = new List<TextPiece>();

                if (Mention != "")
                {
                    words.Add(new TextPiece("@" + Mention, true));
                }

                foreach (string word in Body.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                {
                    words.Add(new TextPiece(word, false));
                }

                int x = 0;
                int y = 0;
                int widest = 0;

                foreach (TextPiece word in words)
                {
                    Font font = word.IsMention ? MentionFont : BodyFont;

                    foreach (string part in SplitLongWord(word.Text, font, maximumWidth))
                    {
                        int partWidth = TextRenderer.MeasureText(part, font, Size.Empty, TextFlags).Width;

                        if (x > 0 && x + spaceWidth + partWidth > maximumWidth)
                        {
                            x = 0;
                            y += lineHeight;
                        }
                        else if (x > 0)
                        {
                            x += spaceWidth;
                        }

                        TextPiece piece = new TextPiece(part, word.IsMention);
                        piece.Location = new Point(x, y);
                        pieces.Add(piece);

                        x += partWidth;
                        widest = Math.Max(widest, x);
                    }
                }

                Invalidate();
                return new Size(Math.Max(1, widest), y + lineHeight);
            }

            // Splits a long word into smaller parts that fit within the specified maximum width, returning a list of parts that can be rendered without exceeding the width.
            private static List<string> SplitLongWord(string word, Font font, int maximumWidth)
            {
                List<string> parts = new List<string>();

                if (TextRenderer.MeasureText(word, font, Size.Empty, TextFlags).Width <= maximumWidth)
                {
                    parts.Add(word);
                    return parts;
                }

                string current = "";

                foreach (char letter in word)
                {
                    if (current != "" &&
                        TextRenderer.MeasureText(current + letter, font, Size.Empty, TextFlags).Width > maximumWidth)
                    {
                        parts.Add(current);
                        current = "";
                    }

                    current += letter;
                }

                if (current != "")
                {
                    parts.Add(current);
                }

                return parts;
            }

            // Overrides the OnPaint method to draw the text pieces onto the control, using the appropriate font and color for mentions and body text, and clearing the background before rendering.
            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.Clear(BackColor);

                foreach (TextPiece piece in pieces)
                {
                    TextRenderer.DrawText(e.Graphics, piece.Text, piece.IsMention ? MentionFont : BodyFont,
                        piece.Location, piece.IsMention ? MentionColour : BodyColour, TextFlags);
                }
            }

            // Defines a class representing a piece of text, either a mention or body text, with properties for the text content, whether it is a mention, and its location within the control.
            private class TextPiece
            {
                public TextPiece(string text, bool isMention)
                {
                    Text = text;
                    IsMention = isMention;
                }

                public string Text { get; }

                public bool IsMention { get; }

                public Point Location { get; set; }
            }
        }

        // Defines a custom renderer for the context menu in the feed, customizing the appearance of the menu background, border, and menu items, including drawing icons for specific menu items such as flagging or deleting comments.
        private class FeedMenuRenderer : ToolStripProfessionalRenderer
        {
            private readonly Color burgundy = Color.FromArgb(139, 30, 63);

            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                e.Graphics.Clear(Color.White);
            }

            // Overrides the method to render the border of the tool strip with anti-aliasing and a rounded rectangle, using a specific color for the border.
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

            // Overrides the method to render the background of a menu item when it is selected, filling it with a specific color and using anti-aliasing for smoother edges.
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

            // Overrides the method to render the image margin of the tool strip, but does not implement any custom rendering for the image margin in this case.
            protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
            {
            }

            // Overrides the method to render the text of a menu item, drawing an icon for specific items such as flagging or deleting comments, and rendering the text with appropriate positioning and formatting.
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

            // Draws a flag icon on the graphics surface, using the specified pen and dimensions, by drawing a pole and a polygon representing the flag shape.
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

            // Draws a bin icon on the graphics surface, using the specified pen and dimensions, by drawing the lid, body, and lines representing the bin's structure.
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