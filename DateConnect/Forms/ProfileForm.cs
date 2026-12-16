using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using System.Linq;
using DateConnect.Matching;
using System.Drawing.Imaging;
using DateConnect.Data;
using DateConnect.Models;
using DateConnect.Helpers;

namespace DateConnect
{
    public partial class ProfileForm : Form
    {
        private string originalName = "";
        private string originalAge = "";
        private string originalGender = "";
        private string originalInterests = "";
        private string originalBio = "";
        private string originalMinAge = "";
        private string originalMaxAge = "";
        private List<string> originalPreferredGenders = new List<string>();
        private ComboBox comboLocation = new ComboBox();
        private DateConnect.Matching.PlaceResult? originalPlace = null;
        private string originalLocationText = "";
        private Image? originalProfilePicture = null;
        private ToolStripMenuItem toggleFavouriteMenuItem = new ToolStripMenuItem();
        private const int MaxFavouritePhotos = 4;
        private int userID;
        private int selectedPhotoID;
        private string joinedText = "";
        private readonly List<RoundedPanel> fieldBoxes = new List<RoundedPanel>();
        private readonly List<Control[]> fieldRows = new List<Control[]>();
        private bool isEditingProfile = false;
        private bool identityReady = false;
        private int personalOffset;
        private int aboutOffset;
        private int errorOffset;
        private int photosOffset;

        public bool AccountDeleted { get; private set; } = false;

        // Initializes the ProfileForm with the specified user ID, sets up the UI components, and loads the user's profile and photos from the database.
        public ProfileForm(int userID)
        {
            InitializeComponent();
            this.userID = userID;

            personalOffset = roundedPanelPersonal.Top - panelIdentity.Bottom;
            aboutOffset = roundedPanelAbout.Top - panelIdentity.Bottom;
            errorOffset = labelProfileError.Top - panelIdentity.Bottom;
            photosOffset = roundedPanelPhotos.Top - panelIdentity.Bottom;
            identityReady = true;

            Rectangle workArea = Screen.FromPoint(Cursor.Position).WorkingArea;
            int sideSpace = (int)Math.Round(40 * DeviceDpi / 96f);
            int windowWidth = Math.Min(workArea.Width, roundedPanelPhotos.Width + sideSpace * 2
                + SystemInformation.VerticalScrollBarWidth + (Width - ClientSize.Width));
            int windowHeight = workArea.Height * 85 / 100;
            MinimumSize = new Size(Math.Min(MinimumSize.Width, windowWidth), Math.Min(MinimumSize.Height, windowHeight));
            Size = new Size(windowWidth, windowHeight);
            Shown += ProfileForm_Shown;

            ShowLocationIcon();
            Control locationParent = textLocation.Parent ?? this;
            comboLocation.Location = textLocation.Location;
            comboLocation.Width = textLocation.Width;
            comboLocation.Font = textLocation.Font;
            comboLocation.Anchor = textLocation.Anchor;
            comboLocation.TabIndex = textLocation.TabIndex;
            comboLocation.FlatStyle = FlatStyle.Flat;
            comboLocation.BackColor = Color.FromArgb(247, 247, 247);
            locationParent.Controls.Add(comboLocation);
            LocationHelpers.Attach(comboLocation, LocationHelpers.CreateService());
            comboLocation.Enabled = false;

            toggleFavouriteMenuItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            toggleFavouriteMenuItem.Padding = new Padding(0, 6, 0, 6);
            toggleFavouriteMenuItem.Click += toggleFavouriteMenuItem_Click;
            contextMenuStripPhoto.Items.Insert(0, toggleFavouriteMenuItem);

            using (GraphicsPath circle = new GraphicsPath())
            {
                circle.AddEllipse(0, 0, pictureBoxProfile.Width, pictureBoxProfile.Height);
                pictureBoxProfile.Region = new Region(circle);
            }
            contextMenuStripPhoto.Renderer = new PhotoMenuRenderer();
            contextMenuStripPhoto.DropShadowEnabled = false;
            contextMenuStripPhoto.Padding = new Padding(0);
            contextMenuStripPhoto.Opened += ContextMenuStripPhoto_Opened;

            CreateFieldBoxes();
            LoadProfile();
            LoadPhotos();
            SetEditing(false);
        }

        // Loads the user's profile information from the database and populates the form fields with the retrieved data, including name, age, gender, interests, bio, preferred age range, gender preferences, location, and profile picture.
        private void LoadProfile()
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    DatingProfile? profile = databaseContext.Profiles
                        .FirstOrDefault(existingProfile => existingProfile.UserID == userID);

                    if (profile == null)
                    {
                        MessageBox.Show("Profile not found.");
                        return;
                    }

                    textName.Text = profile.Name;
                    textAge.Text = profile.Age.ToString();
                    comboGender.Text = profile.Gender;
                    textInterests.Text = profile.Interests ?? "";
                    textBio.Text = profile.Bio ?? "";
                    textMinAge.Text = profile.MinPreferredAge.ToString();
                    textMaxAge.Text = profile.MaxPreferredAge.ToString();

                    // Load saved gender preferences
                    checkedListBoxPreferredGender.ClearSelected();

                    for (int i = 0; i < checkedListBoxPreferredGender.Items.Count; i++)
                    {
                        checkedListBoxPreferredGender.SetItemChecked(i, false);
                    }

                    List<string> savedPreferences = databaseContext.ProfileGenderPreferences
                        .Where(preference => preference.UserID == profile.UserID)
                        .Select(preference => preference.PreferredGender)
                        .ToList();

                    // Check the items in the CheckedListBox based on saved preferences
                    for (int i = 0; i < checkedListBoxPreferredGender.Items.Count; i++)
                    {
                        string gender = checkedListBoxPreferredGender.Items[i].ToString() ?? "";

                        if (savedPreferences.Contains(gender))
                        {
                            checkedListBoxPreferredGender.SetItemChecked(i, true);
                        }
                    }
                    UserAccount? account = databaseContext.UserAccounts
                        .FirstOrDefault(existingAccount => existingAccount.UserID == userID);

                    joinedText = account == null ? "" : "  ·  Joined " + account.RegisteredAt.ToString("MMM yyyy");

                    comboLocation.Items.Clear();
                    comboLocation.Text = "";

                    Location? savedLocation = databaseContext.Locations
                        .FirstOrDefault(existingLocation =>
                            existingLocation.LocationID == profile.LocationID);

                    // If a saved location exists, create a PlaceResult object and set it in the comboLocation control
                    if (savedLocation != null)
                    {
                        DateConnect.Matching.PlaceResult savedPlace =
                            new DateConnect.Matching.PlaceResult
                            {
                                Name = savedLocation.Name,
                                Region = savedLocation.District,
                                Latitude = Convert.ToDouble(savedLocation.Latitude),
                                Longitude = Convert.ToDouble(savedLocation.Longitude)
                            };

                        LocationHelpers.SetSaved(comboLocation, savedPlace);
                    }

                    // Load the profile picture if it exists
                    if (profile.ProfilePictureData != null)
                    {
                        using (MemoryStream memoryStream =
                            new MemoryStream(profile.ProfilePictureData))
                        using (Image savedImage = Image.FromStream(memoryStream))
                        {
                            pictureBoxProfile.Image = new Bitmap(savedImage);
                        }
                    }
                    else
                    {
                        pictureBoxProfile.Image = null;
                        UpdateProfilePlaceholder();
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Unable to load your profile: " + exception.Message);
            }
        }

        // Loads the user's profile photos from the database, creates PictureBox controls for each photo, and adds them to the flowLayoutPanelPhotos. It also handles the display of favourite photos and sets up event handlers for photo menu interactions.
        private void LoadPhotos()
        {
            flowLayoutPanelPhotos.SuspendLayout();

            // Clear the existing photos from the flowLayoutPanelPhotos
            try
            {
                flowLayoutPanelPhotos.Controls.Clear();

                int photoCount = 0;

                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    List<ProfilePhoto> savedPhotos = databaseContext.ProfilePhotos
                        .Where(photo => photo.UserID == userID)
                        .OrderByDescending(photo => photo.UploadedAt)
                        .ToList();

                    int tileSize = Math.Max(120, (flowLayoutPanelPhotos.MaximumSize.Width - 4 * 16) / 4);

                    // Create PictureBox controls for each saved photo and add them to the flowLayoutPanelPhotos
                    foreach (ProfilePhoto savedPhoto in savedPhotos)
                    {
                        PictureBox photoBox = new PictureBox();
                        photoBox.Size = new Size(tileSize, tileSize);
                        photoBox.Margin = new Padding(8);
                        photoBox.SizeMode = PictureBoxSizeMode.Zoom;
                        photoBox.BackColor = Color.FromArgb(240, 241, 243);
                        photoBox.Tag = savedPhoto.PhotoID;

                        using (GraphicsPath tilePath = RoundedPanel.CreateRoundedPath(new Rectangle(0, 0, tileSize, tileSize), 12))
                        {
                            photoBox.Region = new Region(tilePath);
                        }

                        int menuSize = (int)Math.Round(26 * DeviceDpi / 96f);

                        Panel menuButton = new Panel();
                        menuButton.Size = new Size(menuSize, menuSize);
                        menuButton.Location = new Point(photoBox.Width - menuSize - 10, 10);
                        menuButton.BackColor = Color.FromArgb(250, 228, 234);
                        menuButton.Cursor = Cursors.Hand;
                        menuButton.Tag = savedPhoto.PhotoID;
                        menuButton.Click += buttonPhotoMenu_Click;
                        menuButton.Paint += PhotoMenuButton_Paint;
                        menuButton.MouseEnter += PhotoMenuButton_MouseEnter;
                        menuButton.MouseLeave += PhotoMenuButton_MouseLeave;

                        using (GraphicsPath circle = new GraphicsPath())
                        {
                            circle.AddEllipse(0, 0, menuButton.Width, menuButton.Height);
                            menuButton.Region = new Region(circle);
                        }

                        photoBox.Controls.Add(menuButton);

                        // If the photo is marked as a favourite, add a star label to indicate it
                        if (savedPhoto.IsFavourite)
                        {
                            Label star = new Label
                            {
                                Text = "★ Favourite",
                                AutoSize = true,
                                BackColor = Color.Gold,
                                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                                Location = new Point(8, 8)
                            };
                            photoBox.Controls.Add(star);
                        }

                        using (MemoryStream stream = new MemoryStream(savedPhoto.Photo))
                        using (Image savedImage = Image.FromStream(stream))
                        {
                            photoBox.Image = new Bitmap(savedImage);
                        }

                        flowLayoutPanelPhotos.Controls.Add(photoBox);
                        photoCount++;
                    }
                }

                labelMyPhotos.Text = "My photos (" + photoCount + ")";
            }
            // Handle any exceptions that occur during the loading of photos and display an error message to the user.
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Unable to load your photos: " + exception.Message,
                    "Photos Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                flowLayoutPanelPhotos.ResumeLayout();
            }
        }

        // Handles the click event for the "Add Photo" button, allowing the user to select a photo from their file system, checking its size, resizing and compressing it, and saving it to the database as a new profile photo.
        private void buttonAddPhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Choose a Photo to Post";
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png";
                openFileDialog.Multiselect = false;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Check the size of the selected photo
                        FileInfo selectedFile = new FileInfo(openFileDialog.FileName);

                        if (selectedFile.Length > 20 * 1024 * 1024)
                        {
                            MessageBox.Show(
                                "This photo is too big. Please choose a photo of 20 MB or less.",
                                "Photo Too Big",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                            return;
                        }

                        // Resize and compress the selected gallery photo
                        byte[] photoBytes;

                        using (Image selectedImage = Image.FromFile(openFileDialog.FileName))
                        {
                            photoBytes = CompressPicture(selectedImage, 1920);
                        }

                        using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                        {
                            ProfilePhoto newPhoto = new ProfilePhoto
                            {
                                Photo = photoBytes,
                                UserID = userID
                            };

                            databaseContext.ProfilePhotos.Add(newPhoto);
                            databaseContext.SaveChanges();
                        }

                        LoadPhotos();
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(
                            "Unable to add your photo: " + exception.Message,
                            "Photo Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        // Handles the click event for the photo menu button, displaying a context menu with options to toggle favourite status or delete the selected photo.
        private void buttonPhotoMenu_Click(object? sender, EventArgs e)
        {
            Control? menuButton = sender as Control;

            if (menuButton == null)
            {
                return;
            }

            selectedPhotoID = Convert.ToInt32(menuButton.Tag);

            using (DateConnectDbContext db = new DateConnectDbContext())
            {
                bool isFav = db.ProfilePhotos.Any(p =>
                    p.PhotoID == selectedPhotoID && p.UserID == userID && p.IsFavourite);
                toggleFavouriteMenuItem.Text = isFav ? " ★ Remove from favourites" : " ☆ Add to favourites";
            }

            int menuWidth = (int)Math.Round(170 * DeviceDpi / 96f);
            contextMenuStripPhoto.MinimumSize = new Size(menuWidth, 0);
            contextMenuStripPhoto.Show(menuButton, new Point(menuButton.Width - menuWidth, menuButton.Height + 6));
        }

        // Paints the photo menu button with a circular border and three vertical dots, indicating that it is a menu button for photo options.
        private void PhotoMenuButton_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Control menuButton)
            {
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen borderPen = new Pen(Color.FromArgb(232, 205, 213)))
            using (SolidBrush dotBrush = new SolidBrush(Color.FromArgb(128, 0, 32)))
            {
                e.Graphics.DrawEllipse(borderPen, 0, 0, menuButton.Width - 1, menuButton.Height - 1);

                float dotSize = Math.Max(3f, menuButton.Width / 8f);
                float gap = dotSize * 0.7f;
                float dotX = (menuButton.Width - dotSize) / 2f;
                float firstDotY = (menuButton.Height - (dotSize * 3 + gap * 2)) / 2f;

                for (int index = 0; index < 3; index++)
                {
                    e.Graphics.FillEllipse(dotBrush, dotX, firstDotY + index * (dotSize + gap), dotSize, dotSize);
                }
            }
        }

        // Changes the background color of the photo menu button when the mouse enters its area, providing visual feedback to the user that the button is interactive.
        private void PhotoMenuButton_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is Control menuButton)
            {
                menuButton.BackColor = Color.FromArgb(244, 200, 214);
            }
        }

        // Changes the background color of the photo menu button back to its original color when the mouse leaves its area, restoring the visual state of the button.
        private void PhotoMenuButton_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is Control menuButton)
            {
                menuButton.BackColor = Color.FromArgb(250, 228, 234);
            }
        }

        // Handles the opening event of the context menu strip for photos, creating a rounded region for the menu to give it a visually appealing appearance.
        private void ContextMenuStripPhoto_Opened(object? sender, EventArgs e)
        {
            Rectangle menuArea = new Rectangle(0, 0, contextMenuStripPhoto.Width, contextMenuStripPhoto.Height);

            using (GraphicsPath menuPath = RoundedPanel.CreateRoundedPath(menuArea, 10))
            {
                contextMenuStripPhoto.Region = new Region(menuPath);
            }
        }

        // Handles the click event for the toggle favourite menu item, allowing the user to mark or unmark a photo as a favourite. It checks if the maximum number of favourite photos has been reached and updates the database accordingly.
        private void toggleFavouriteMenuItem_Click(object? sender, EventArgs e)
        {
            try
            {
                using (DateConnectDbContext db = new DateConnectDbContext())
                {
                    ProfilePhoto? photo = db.ProfilePhotos.FirstOrDefault(p =>
                        p.PhotoID == selectedPhotoID && p.UserID == userID);
                    if (photo == null) return;

                    if (!photo.IsFavourite &&
                        db.ProfilePhotos.Count(p => p.UserID == userID && p.IsFavourite) >= MaxFavouritePhotos)
                    {
                        MessageBox.Show("You can favourite up to " + MaxFavouritePhotos + " photos.");
                        return;
                    }

                    photo.IsFavourite = !photo.IsFavourite;
                    db.SaveChanges();
                }
                LoadPhotos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to update favourite: " + ex.Message);
            }
        }

        // Handles the click event for the delete photo menu item, prompting the user for confirmation and deleting the selected photo from the database if confirmed. It also reloads the photos to reflect the changes.
        private void deletePhotoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this photo?",
                "Delete Photo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // If the user does not confirm the deletion, exit the method without making any changes.
            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    ProfilePhoto? photo = databaseContext.ProfilePhotos
                        .FirstOrDefault(savedPhoto =>
                            savedPhoto.PhotoID == selectedPhotoID &&
                            savedPhoto.UserID == userID);

                    // If the photo is not found in the database, display an error message and exit the method.
                    if (photo == null)
                    {
                        MessageBox.Show("Photo not found.");
                        return;
                    }

                    databaseContext.ProfilePhotos.Remove(photo);
                    databaseContext.SaveChanges();
                }

                LoadPhotos();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Unable to delete the photo: " + exception.Message,
                    "Delete Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void labelAge_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textName_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textMaxAge_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelMaxAge_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        // Handles the click event for the "Edit Profile" button, enabling the form fields for editing, storing the original values for potential cancellation, and updating the UI to reflect the editing state.
        private void buttonEditProfile_Click(object sender, EventArgs e)
        {
            originalName = textName.Text;
            originalAge = textAge.Text;
            originalGender = comboGender.Text;
            originalPlace = LocationHelpers.GetSelected(comboLocation);
            originalLocationText = comboLocation.Text;
            originalInterests = textInterests.Text;
            originalBio = textBio.Text;
            originalMinAge = textMinAge.Text;
            originalMaxAge = textMaxAge.Text;
            originalPreferredGenders = checkedListBoxPreferredGender.CheckedItems.Cast<string>().ToList();
            originalProfilePicture?.Dispose();

            originalProfilePicture = pictureBoxProfile.Image == null
                ? null
                : new Bitmap(pictureBoxProfile.Image);
            textName.ReadOnly = false;
            textAge.ReadOnly = false;
            comboGender.Enabled = true;
            comboLocation.Enabled = true;
            textInterests.ReadOnly = false;
            textBio.ReadOnly = false;
            textMinAge.ReadOnly = false;
            textMaxAge.ReadOnly = false;
            checkedListBoxPreferredGender.Enabled = true;

            buttonUploadProfilePicture.Enabled = true;
            buttonUploadProfilePicture.Visible = true;
            buttonRemoveProfilePicture.Visible = true;
            buttonEditProfile.Visible = false;
            buttonSaveChanges.Visible = true;
            buttonCancel.Visible = true;

            SetEditing(true);
        }

        // Handles the click event for the "Cancel" button, restoring the original values of the form fields, resetting the profile picture, and updating the UI to reflect the non-editing state.
        private void buttonCancel_Click(object sender, EventArgs e)
        {
            textName.Text = originalName;
            textAge.Text = originalAge;
            comboGender.Text = originalGender;
            if (originalPlace != null)
            {
                LocationHelpers.SetSaved(comboLocation, originalPlace);
            }
            else
            {
                comboLocation.Items.Clear();
                comboLocation.Text = originalLocationText;
            }
            textInterests.Text = originalInterests;
            textBio.Text = originalBio;
            textMinAge.Text = originalMinAge;
            textMaxAge.Text = originalMaxAge;

            // Restore original gender preferences
            for (int i = 0; i < checkedListBoxPreferredGender.Items.Count; i++)
            {
                string gender = checkedListBoxPreferredGender.Items[i].ToString() ?? "";

                checkedListBoxPreferredGender.SetItemChecked(
                    i,
                    originalPreferredGenders.Contains(gender)
                );
            }

            Image? currentPicture = pictureBoxProfile.Image;
            pictureBoxProfile.Image = null;
            currentPicture?.Dispose();

            pictureBoxProfile.Image = originalProfilePicture;
            originalProfilePicture = null;

            buttonUploadProfilePicture.Text = pictureBoxProfile.Image == null ? "Upload picture" : "Change picture";
            UpdateProfilePlaceholder();

            textName.ReadOnly = true;
            textAge.ReadOnly = true;
            comboGender.Enabled = false;
            comboLocation.Enabled = false;
            textInterests.ReadOnly = true;
            textBio.ReadOnly = true;
            textMinAge.ReadOnly = true;
            textMaxAge.ReadOnly = true;
            checkedListBoxPreferredGender.Enabled = false;
            SetEditing(false);
        }

        // Resizes the picture while maintaining its aspect ratio
        private Bitmap ResizePicture(Image originalImage, int maximumSize)
        {
            double resizeRatio = Math.Min(
                1.0,
                Math.Min(
                    (double)maximumSize / originalImage.Width,
                    (double)maximumSize / originalImage.Height
                )
            );

            int newWidth = Math.Max(1,
                (int)(originalImage.Width * resizeRatio));

            int newHeight = Math.Max(1,
                (int)(originalImage.Height * resizeRatio));

            Bitmap resizedImage = new Bitmap(newWidth, newHeight);

            using (Graphics graphics = Graphics.FromImage(resizedImage))
            {
                graphics.Clear(Color.White);

                graphics.InterpolationMode =
                    InterpolationMode.HighQualityBicubic;

                graphics.SmoothingMode =
                    SmoothingMode.HighQuality;

                graphics.PixelOffsetMode =
                    PixelOffsetMode.HighQuality;

                graphics.DrawImage(
                    originalImage,
                    0,
                    0,
                    newWidth,
                    newHeight
                );
            }

            return resizedImage;
        }


        // Crops the profile picture into a square
        private Bitmap CropProfilePicture(Image originalImage)
        {
            int cropSize = Math.Min(
                originalImage.Width,
                originalImage.Height
            );

            int cropX = (originalImage.Width - cropSize) / 2;
            int cropY = (originalImage.Height - cropSize) / 2;

            Bitmap croppedImage = new Bitmap(512, 512);

            using (Graphics graphics = Graphics.FromImage(croppedImage))
            {
                graphics.InterpolationMode =
                    InterpolationMode.HighQualityBicubic;

                graphics.DrawImage(
                    originalImage,
                    new Rectangle(0, 0, 512, 512),
                    new Rectangle(cropX, cropY, cropSize, cropSize),
                    GraphicsUnit.Pixel
                );
            }

            return croppedImage;
        }

        // Compresses the picture to reduce its file size while maintaining quality
        private byte[] CompressPicture(Image originalImage, int maximumSize)
        {
            using (Bitmap resizedImage = ResizePicture(originalImage, maximumSize))
            using (MemoryStream stream = new MemoryStream())
            {
                ImageCodecInfo jpegEncoder = ImageCodecInfo
                    .GetImageEncoders()
                    .First(encoder => encoder.MimeType == "image/jpeg");

                using (EncoderParameters encoderParameters =
                    new EncoderParameters(1))
                {
                    encoderParameters.Param[0] = new EncoderParameter(
                        System.Drawing.Imaging.Encoder.Quality,
                        85L
                    );

                    resizedImage.Save(
                        stream,
                        jpegEncoder,
                        encoderParameters
                    );
                }

                return stream.ToArray();
            }
        }

        // Handles the click event for the "Upload Profile Picture" button, allowing the user to select and upload a new profile picture.
        private void buttonUploadProfilePicture_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Choose Your Profile Picture";
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png";
                openFileDialog.Multiselect = false;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Check the size of the selected picture
                        FileInfo selectedFile = new FileInfo(openFileDialog.FileName);

                        if (selectedFile.Length > 20 * 1024 * 1024)
                        {
                            MessageBox.Show(
                                "This picture is too big. Please choose a picture of 20 MB or less.",
                                "Picture Too Big",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );

                            return;
                        }

                        // Load and crop the selected profile picture
                        using (Image selectedImage = Image.FromFile(openFileDialog.FileName))
                        {
                            Image? oldImage = pictureBoxProfile.Image;

                            pictureBoxProfile.Image = CropProfilePicture(selectedImage);

                            oldImage?.Dispose();
                        }

                        // Change the button text
                        buttonUploadProfilePicture.Text = "Change picture";
                        UpdateProfilePlaceholder();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Unable to open the selected picture: " + ex.Message,
                            "Picture Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        // Handles the click event for the "Remove Profile Picture" button, allowing the user to remove their current profile picture and revert to a placeholder image.
        private void buttonSaveChanges_Click(object sender, EventArgs e)
        {
            labelProfileError.Text = "";
            labelProfileError.Visible = false;

            DateConnect.Matching.PlaceResult? place = LocationHelpers.GetSelected(comboLocation);

            if (place == null)
            {
                labelProfileError.Text = "Please search for your location and choose a place from the list.";
                labelProfileError.Visible = true;
                ScrollControlIntoView(labelProfileError);
                comboLocation.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textInterests.Text))
            {
                labelProfileError.Text = "Please enter your interests.";
                labelProfileError.Visible = true;
                ScrollControlIntoView(labelProfileError);

                textInterests.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBio.Text))
            {
                labelProfileError.Text = "Please enter your bio.";
                labelProfileError.Visible = true;
                ScrollControlIntoView(labelProfileError);
                textBio.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textName.Text))
            {
                labelProfileError.Text = "Please enter your name.";
                labelProfileError.Visible = true;
                ScrollControlIntoView(labelProfileError);
                textName.Focus();
                return;
            }

            if (!int.TryParse(textAge.Text, out int age) || age < 18 || age > 100)
            {
                labelProfileError.Text = "Please enter a valid age between 18 and 100.";
                labelProfileError.Visible = true;
                ScrollControlIntoView(labelProfileError);
                textAge.Focus();
                return;
            }

            if (!int.TryParse(textMinAge.Text, out int minAge) || minAge < 18 || minAge > 100)
            {
                labelProfileError.Text = "Please enter a minimum preferred age between 18 and 100.";
                labelProfileError.Visible = true;
                ScrollControlIntoView(labelProfileError);
                textMinAge.Focus();
                return;
            }

            if (!int.TryParse(textMaxAge.Text, out int maxAge) || maxAge < 18 || maxAge > 100)
            {
                labelProfileError.Text = "Please enter a maximum preferred age between 18 and 100.";
                labelProfileError.Visible = true;
                ScrollControlIntoView(labelProfileError);
                textMaxAge.Focus();
                return;
            }

            if (minAge > maxAge)
            {
                labelProfileError.Text =
                    "Your minimum preferred age cannot be higher than your maximum preferred age.";

                labelProfileError.Visible = true;
                ScrollControlIntoView(labelProfileError);
                textMinAge.Focus();
                return;
            }

            // Check that profile information is not too long
            if (textName.Text.Length > 100 ||
                comboGender.Text.Length > 20 ||
                textInterests.Text.Length > 500 ||
                textBio.Text.Length > 500)
            {
                labelProfileError.Text =
                    "Some of your profile information is too long. Please shorten it before saving.";

                labelProfileError.Visible = true;
                ScrollControlIntoView(labelProfileError);
                return;
            }

            // Check that at least one preferred gender is selected
            if (checkedListBoxPreferredGender.CheckedItems.Count == 0)
            {
                labelProfileError.Text =
                    "Please select at least one preferred gender.";

                labelProfileError.Visible = true;
                ScrollControlIntoView(labelProfileError);
                checkedListBoxPreferredGender.Focus();
                return;
            }

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    int locationID = LocationHelpers.GetOrCreateLocationId(
                        databaseContext, place);

                    DatingProfile? profile = databaseContext.Profiles
                        .FirstOrDefault(existingProfile => existingProfile.UserID == userID);

                    if (profile == null)
                    {
                        MessageBox.Show(
                            "Your profile could not be found.",
                            "Profile Not Found",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                        return;
                    }

                    profile.Name = textName.Text.Trim();
                    profile.Age = age;
                    profile.Gender = comboGender.Text.Trim();
                    profile.Location = place.Display;
                    profile.LocationID = locationID;
                    profile.Interests = textInterests.Text.Trim();
                    profile.Bio = textBio.Text.Trim();
                    profile.MinPreferredAge = minAge;
                    profile.MaxPreferredAge = maxAge;

                    List<string> selectedPreferences = checkedListBoxPreferredGender
                        .CheckedItems
                        .Cast<string>()
                        .ToList();

                    List<ProfileGenderPreference> oldPreferences =
                        databaseContext.ProfileGenderPreferences
                            .Where(preference => preference.UserID == profile.UserID)
                            .ToList();

                    databaseContext.ProfileGenderPreferences.RemoveRange(oldPreferences);

                    // Add the new gender preferences to the database
                    foreach (string preferredGender in selectedPreferences)
                    {
                        ProfileGenderPreference newPreference = new ProfileGenderPreference
                        {
                            UserID = profile.UserID,
                            PreferredGender = preferredGender
                        };

                        databaseContext.ProfileGenderPreferences.Add(newPreference);
                    }

                    byte[]? pictureBytes = null;

                    if (pictureBoxProfile.Image != null)
                    {
                        pictureBytes = CompressPicture(
                            pictureBoxProfile.Image, 512
                        );
                    }

                    profile.ProfilePictureData = pictureBytes;

                    databaseContext.Notifications.Add(new Notification
                    {
                        UserID = userID,
                        Title = "Profile updated",
                        Message = "Your profile information was saved.",
                        NotificationType = "ACCOUNT",
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    });

                    databaseContext.SaveChanges();
                }

                MessageBox.Show(
                    "Your profile has been updated successfully!",
                    "Profile Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                textName.ReadOnly = true;
                textAge.ReadOnly = true;
                comboGender.Enabled = false;
                comboLocation.Enabled = false;
                textInterests.ReadOnly = true;
                textBio.ReadOnly = true;
                textMinAge.ReadOnly = true;
                textMaxAge.ReadOnly = true;
                checkedListBoxPreferredGender.Enabled = false;

                buttonUploadProfilePicture.Visible = false;
                buttonRemoveProfilePicture.Visible = false;
                buttonEditProfile.Visible = true;
                buttonSaveChanges.Visible = false;
                buttonCancel.Visible = false;
                SetEditing(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save your profile: " + (ex.InnerException ?? ex).Message,
                    "Save Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Handles the click event for the "Remove Profile Picture" button, allowing the user to remove their current profile picture and revert to a placeholder image.
        private void buttonRemoveProfilePicture_Click(object sender, EventArgs e)
        {
            Image? oldImage = pictureBoxProfile.Image;
            pictureBoxProfile.Image = null;
            oldImage?.Dispose();
            buttonUploadProfilePicture.Text = "Upload picture";
            UpdateProfilePlaceholder();
        }

        // Sets the editing state of the profile form, enabling or disabling form fields and buttons based on whether the user is currently editing their profile.
        private void SetEditing(bool isEditing)
        {
            isEditingProfile = isEditing;
            textName.ReadOnly = !isEditing;
            textAge.ReadOnly = !isEditing;
            textInterests.ReadOnly = !isEditing;
            textBio.ReadOnly = !isEditing;
            textMinAge.ReadOnly = !isEditing;
            textMaxAge.ReadOnly = !isEditing;
            comboGender.Enabled = isEditing;
            comboLocation.Enabled = isEditing;

            comboGender.Visible = isEditing;
            comboLocation.Visible = isEditing;
            textGender.Visible = !isEditing;
            textLocation.Visible = !isEditing;
            textInterests.Visible = isEditing;
            flowLayoutPanelInterests.Visible = !isEditing;

            UpdateFieldBoxes(isEditing);

            buttonUploadProfilePicture.Visible = isEditing;
            buttonRemoveProfilePicture.Visible = isEditing;
            buttonEditProfile.Visible = !isEditing;
            buttonSaveChanges.Visible = isEditing;
            buttonCancel.Visible = isEditing;

            if (isEditing)
            {
                buttonUploadProfilePicture.Text = pictureBoxProfile.Image == null ? "Upload picture" : "Change picture";
            }
            else
            {
                textGender.Text = comboGender.Text;
                textLocation.Text = comboLocation.Text;
                labelDisplayName.Text = textName.Text + ", " + textAge.Text;
                labelDisplayLocation.Text = comboLocation.Text + joinedText;
                ShowInterestTags();
            }

            LayoutIdentity();
        }

        // Lays out the identity section of the profile form, positioning the profile picture, display name, location, and buttons based on the current state.        
        private void LayoutIdentity()
        {
            if (!identityReady)
            {
                return;
            }

            int gap = (int)Math.Round(10 * DeviceDpi / 96f);
            int centre = panelIdentity.Width / 2;

            pictureBoxProfile.Location = new Point(panelIdentity.Left + centre - pictureBoxProfile.Width / 2,
                panelBanner.Bottom - pictureBoxProfile.Height / 2);

            int top = pictureBoxProfile.Height / 2 + gap;
            labelDisplayName.Location = new Point(centre - labelDisplayName.Width / 2, top);
            top = labelDisplayName.Bottom;

            int textHeight = TextRenderer.MeasureText("Ag", labelDisplayLocation.Font).Height;
            int locationWidth = labelDisplayLocationIcon.Width + 2 + labelDisplayLocation.Width;
            int locationLeft = centre - locationWidth / 2;
            labelDisplayLocationIcon.Location = new Point(locationLeft, top + (textHeight - labelDisplayLocationIcon.Height) / 2);
            labelDisplayLocation.Location = new Point(labelDisplayLocationIcon.Right + 2, top);
            top = labelDisplayLocation.Bottom + gap * 2;

            if (isEditingProfile)
            {
                top = PlaceButtonRow(buttonUploadProfilePicture, buttonRemoveProfilePicture, centre, top, gap) + gap;
                top = PlaceButtonRow(buttonCancel, buttonSaveChanges, centre, top, gap);
            }
            else
            {
                buttonEditProfile.Location = new Point(centre - buttonEditProfile.Width / 2, top);
                top = buttonEditProfile.Bottom;
            }

            panelIdentity.Height = top + gap * 2;

            int cardsLeft = Math.Max(gap, (panelIdentity.Width - roundedPanelPhotos.Width) / 2);
            int aboutLeft = cardsLeft + roundedPanelPhotos.Width - roundedPanelAbout.Width;

            roundedPanelPersonal.Location = new Point(cardsLeft, panelIdentity.Bottom + personalOffset);
            roundedPanelAbout.Location = new Point(aboutLeft, panelIdentity.Bottom + aboutOffset);
            labelProfileError.Location = new Point(cardsLeft, panelIdentity.Bottom + errorOffset);
            roundedPanelPhotos.Location = new Point(cardsLeft, panelIdentity.Bottom + photosOffset);
        }

        // Places two buttons in a row, centered around a specified point, with a specified gap between them. Returns the bottom position of the row for further layout calculations.           
        private int PlaceButtonRow(Control leftButton, Control rightButton, int centre, int top, int gap)
        {
            int rowWidth = leftButton.Width + gap + rightButton.Width;
            leftButton.Location = new Point(centre - rowWidth / 2, top);
            rightButton.Location = new Point(leftButton.Right + gap, top);
            return Math.Max(leftButton.Bottom, rightButton.Bottom);
        }

        // Handles the Shown event of the ProfileForm, resetting the AutoScrollPosition to the top-left corner of the form when it is first displayed. This ensures that the user sees the top of the profile form when it is opened.
        private void ProfileForm_Shown(object? sender, EventArgs e)
        {
            AutoScrollPosition = new Point(0, 0);
        }

        // Handles the Resize event of the panelIdentity, triggering a layout update to reposition elements within the identity section when the panel is resized.      
        private void PanelIdentity_Resize(object? sender, EventArgs e)
        {
            LayoutIdentity();
        }

        // Creates rounded boxes around the profile form fields for visual grouping and styling. Each field box is associated with a pair of controls: one for viewing and one for editing. The boxes are added to the form and styled based on the current editing state.
        private void CreateFieldBoxes()
        {
            AddFieldBox(textName, textName);
            AddFieldBox(textAge, textAge);
            AddFieldBox(textGender, comboGender);
            AddFieldBox(textLocation, comboLocation);
            AddFieldBox(textMinAge, textMinAge);
            AddFieldBox(textMaxAge, textMaxAge);
            AddFieldBox(textInterests, textInterests);

            panelNameLine.Visible = false;
            panelAgeLine.Visible = false;
            panelGenderLine.Visible = false;
        }

        // Adds a rounded box around a pair of controls (view and edit) for a profile form field. The box is added to the parent control of the view field and styled with a corner radius. The field box and associated controls are stored for later updates based on the editing state.      
        private void AddFieldBox(Control viewField, Control editField)
        {
            if (viewField.Parent == null)
            {
                return;
            }

            RoundedPanel fieldBox = new RoundedPanel();
            fieldBox.CornerRadius = 8;
            viewField.Parent.Controls.Add(fieldBox);
            fieldBox.SendToBack();

            fieldBoxes.Add(fieldBox);
            fieldRows.Add(new Control[] { viewField, editField });
        }

        // Updates the appearance and visibility of the rounded boxes around the profile form fields based on whether the user is currently editing their profile. The boxes are styled with different colors and borders depending on the editing state, and their positions are adjusted to align with the associated controls.       
        private void UpdateFieldBoxes(bool isEditing)
        {
            Color boxColour = isEditing ? Color.White : Color.FromArgb(247, 247, 247);
            Color borderColour = isEditing ? Color.FromArgb(196, 120, 140) : Color.FromArgb(229, 231, 235);

            for (int index = 0; index < fieldBoxes.Count; index++)
            {
                Control field = isEditing ? fieldRows[index][1] : fieldRows[index][0];
                RoundedPanel fieldBox = fieldBoxes[index];

                fieldBox.Visible = isEditing || field != textInterests;
                fieldBox.Bounds = new Rectangle(field.Left - 10, field.Top - 7, field.Width + 20, field.Height + 14);
                fieldBox.BackColor = boxColour;
                fieldBox.BorderColor = borderColour;
                field.BackColor = boxColour;
            }

            roundedPanelBioBox.BackColor = boxColour;
            roundedPanelBioBox.BorderColor = borderColour;
            textBio.BackColor = boxColour;
        }

        // Displays the user's interests as rounded tags in the flowLayoutPanelInterests control. Each interest is trimmed and displayed as a label with alternating background colors. If no interests are provided, a placeholder label is shown instead.         
        private void ShowInterestTags()
        {
            flowLayoutPanelInterests.SuspendLayout();

            foreach (Control oldTag in flowLayoutPanelInterests.Controls.Cast<Control>().ToList())
            {
                flowLayoutPanelInterests.Controls.Remove(oldTag);
                oldTag.Dispose();
            }

            foreach (string interest in textInterests.Text.Split(','))
            {
                string trimmedInterest = interest.Trim();

                if (trimmedInterest == "")
                {
                    continue;
                }

                Label tagLabel = new Label();
                tagLabel.AutoSize = true;
                tagLabel.Font = new Font("Segoe UI", 9.6F);
                tagLabel.ForeColor = Color.FromArgb(128, 0, 32);
                tagLabel.BackColor = flowLayoutPanelInterests.Controls.Count % 2 == 0
                    ? Color.FromArgb(248, 214, 224)
                    : Color.FromArgb(253, 240, 244);
                tagLabel.Padding = new Padding(10, 5, 10, 5);
                tagLabel.Margin = new Padding(0, 0, 8, 8);
                tagLabel.Text = trimmedInterest;
                tagLabel.Size = tagLabel.PreferredSize;

                using (GraphicsPath tagPath = RoundedPanel.CreateRoundedPath(new Rectangle(0, 0, tagLabel.Width, tagLabel.Height), tagLabel.Height / 2))
                {
                    tagLabel.Region = new Region(tagPath);
                }

                flowLayoutPanelInterests.Controls.Add(tagLabel);
            }

            if (flowLayoutPanelInterests.Controls.Count == 0)
            {
                Label emptyLabel = new Label();
                emptyLabel.AutoSize = true;
                emptyLabel.Font = new Font("Segoe UI", 10.2F);
                emptyLabel.ForeColor = Color.FromArgb(107, 107, 107);
                emptyLabel.Text = "No interests added yet";
                flowLayoutPanelInterests.Controls.Add(emptyLabel);
            }

            flowLayoutPanelInterests.ResumeLayout();
        }

        // Handles the Paint event of the panelBanner, drawing a horizontal linear gradient background for the banner area. The gradient transitions from a dark red to a lighter red color, providing a visually appealing backdrop for the profile form.      
        private void PanelBanner_Paint(object? sender, PaintEventArgs e)
        {
            if (panelBanner.Width <= 0 || panelBanner.Height <= 0)
            {
                return;
            }

            using (LinearGradientBrush bannerBrush = new LinearGradientBrush(panelBanner.ClientRectangle,
                Color.FromArgb(96, 0, 24), Color.FromArgb(128, 0, 32), LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(bannerBrush, panelBanner.ClientRectangle);
            }
        }

        // Handles the Paint event of the pictureBoxProfile, drawing a circular placeholder image when no profile picture is set. The placeholder consists of a light gray background with a simple person icon in the center, providing a visual cue for users to upload their profile picture.
        private void PictureBoxProfile_Paint(object? sender, PaintEventArgs e)
        {
            if (pictureBoxProfile.Image != null)
            {
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int ring = pictureBoxProfile.Padding.Left;
            int size = pictureBoxProfile.Width - ring * 2;
            Rectangle circle = new Rectangle(ring, ring, size, size);

            using (GraphicsPath circlePath = new GraphicsPath())
            using (SolidBrush backBrush = new SolidBrush(Color.FromArgb(229, 231, 235)))
            using (SolidBrush personBrush = new SolidBrush(Color.FromArgb(156, 163, 175)))
            {
                circlePath.AddEllipse(circle);
                e.Graphics.FillPath(backBrush, circlePath);
                e.Graphics.SetClip(circlePath);

                int headSize = size * 34 / 100;
                e.Graphics.FillEllipse(personBrush, ring + (size - headSize) / 2, ring + size * 20 / 100, headSize, headSize);

                int bodyWidth = size * 64 / 100;
                e.Graphics.FillEllipse(personBrush, ring + (size - bodyWidth) / 2, ring + size * 60 / 100, bodyWidth, size * 56 / 100);

                e.Graphics.ResetClip();
            }
        }

        // Displays a location pin icon next to the user's location label, adjusting the size of the icon based on the font size of the location label. The icon is created from a resource image and scaled to fit appropriately within the layout of the profile form.
        private void ShowLocationIcon()
        {
            int textHeight = TextRenderer.MeasureText("Ag", labelDisplayLocation.Font).Height;
            int iconHeight = textHeight + 2;
            int iconWidth = iconHeight * 78 / 96;

            labelDisplayLocationIcon.AutoSize = false;
            labelDisplayLocationIcon.Text = "";
            labelDisplayLocationIcon.Size = new Size(iconWidth, iconHeight);
            labelDisplayLocationIcon.Image = new Bitmap(Properties.Resources.location_pin, iconWidth, iconHeight);
        }

        // Handles the Paint event of the labelPhotosIcon, drawing a custom photos icon with a rounded rectangle frame, a circular element, and a mountain-like shape. The icon is drawn using anti-aliasing for smooth edges and is scaled based on the size of the label.
        private void LabelPhotosIcon_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int size = Math.Min(labelPhotosIcon.Width, labelPhotosIcon.Height);
            float unit = size / 36f;
            float left = (labelPhotosIcon.Width - size) / 2f + 9 * unit;
            float top = (labelPhotosIcon.Height - size) / 2f + 10 * unit;
            float width = 18 * unit;
            float height = 15 * unit;

            using (Pen iconPen = new Pen(Color.FromArgb(128, 0, 32), Math.Max(1.5f, 1.6f * unit)))
            using (SolidBrush iconBrush = new SolidBrush(Color.FromArgb(128, 0, 32)))
            {
                iconPen.LineJoin = LineJoin.Round;

                using (GraphicsPath framePath = RoundedPanel.CreateRoundedPath(
                    new Rectangle((int)left, (int)top, (int)width, (int)height), (int)Math.Max(2, 3 * unit)))
                {
                    e.Graphics.DrawPath(iconPen, framePath);
                }

                e.Graphics.FillEllipse(iconBrush, left + 11.5f * unit, top + 3 * unit, 3 * unit, 3 * unit);

                PointF[] mountain =
                {
                    new PointF(left + 2 * unit, top + height - 2.5f * unit),
                    new PointF(left + 7 * unit, top + 6.5f * unit),
                    new PointF(left + 11 * unit, top + 10.5f * unit),
                    new PointF(left + 13 * unit, top + 8.5f * unit),
                    new PointF(left + width - 2 * unit, top + height - 2.5f * unit)
                };

                e.Graphics.DrawLines(iconPen, mountain);
            }
        }

        // Handles the Resize event of the panelBanner, invalidating the panel to trigger a repaint. This ensures that the gradient background is redrawn correctly when the size of the banner changes.
        private void PanelBanner_Resize(object? sender, EventArgs e)
        {
            panelBanner.Invalidate();
        }

        // Updates the profile picture placeholder by clearing the background image of the picture box and invalidating it to trigger a repaint. This is used when the user removes their profile picture or when no picture is set.
        private void UpdateProfilePlaceholder()
        {
            pictureBoxProfile.BackgroundImage = null;
            pictureBoxProfile.Invalidate();
        }

        // Handles the click event for the "Go Back" button, closing the profile form and returning to the previous screen.
        private void buttonGoBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Handles the click event for the "Settings" button, opening the AccountSettingsForm to allow the user to manage their account settings. If the account is deleted or deactivated, the profile form is closed.
        private void buttonSettings_Click(object sender, EventArgs e)
        {
            using (AccountSettingsForm settingsForm = new AccountSettingsForm(userID))
            {
                settingsForm.ShowDialog(this);

                if (settingsForm.AccountDeleted || settingsForm.AccountDeactivated)
                {
                    AccountDeleted = true;

                    this.Close();
                }
            }
        }

        private void pictureBoxProfile_Click(object sender, EventArgs e)
        {

        }

        private void textInterests_TextChanged(object sender, EventArgs e)
        {

        }
    }

    public class PhotoMenuRenderer : ToolStripProfessionalRenderer
    {
        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            e.Graphics.Clear(Color.FromArgb(250, 228, 234));
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle border = new Rectangle(0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);

            using (GraphicsPath borderPath = RoundedPanel.CreateRoundedPath(border, 10))
            using (Pen borderPen = new Pen(Color.FromArgb(232, 205, 213)))
            {
                e.Graphics.DrawPath(borderPen, borderPath);
            }
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle itemArea = new Rectangle(0, 0, e.Item.Width, e.Item.Height);
            Color fillColour = e.Item.Selected ? Color.FromArgb(246, 210, 222) : Color.FromArgb(250, 228, 234);
            string binIcon = e.Item.Text.Contains("Delete") ? "\uE74D" : "";

            using (SolidBrush fillBrush = new SolidBrush(fillColour))
            using (Font iconFont = new Font("Segoe MDL2 Assets", e.Item.Font.Size + 0.5f))
            using (Font textFont = new Font("Segoe UI", e.Item.Font.Size, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(e.Item.ForeColor))
            using (StringFormat tightFormat = new StringFormat(StringFormat.GenericTypographic))
            {
                e.Graphics.FillRectangle(fillBrush, itemArea);

                tightFormat.LineAlignment = StringAlignment.Center;

                SizeF iconSize = binIcon == "" ? SizeF.Empty : e.Graphics.MeasureString(binIcon, iconFont, PointF.Empty, tightFormat);
                SizeF textSize = e.Graphics.MeasureString(e.Item.Text, textFont, PointF.Empty, tightFormat);
                float gap = binIcon == "" ? 0 : textSize.Height * 0.4f;
                float left = (e.Item.Width - iconSize.Width - gap - textSize.Width) / 2f;

                RectangleF iconArea = new RectangleF(left, 1, iconSize.Width + 2, e.Item.Height);
                RectangleF boldIconArea = new RectangleF(left + 0.7f, 1, iconSize.Width + 2, e.Item.Height);
                RectangleF textArea = new RectangleF(left + iconSize.Width + gap, 0, textSize.Width + 4, e.Item.Height);

                e.Graphics.DrawString(binIcon, iconFont, textBrush, iconArea, tightFormat);
                e.Graphics.DrawString(binIcon, iconFont, textBrush, boldIconArea, tightFormat);
                e.Graphics.DrawString(e.Item.Text, textFont, textBrush, textArea, tightFormat);
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
        }
    }
}