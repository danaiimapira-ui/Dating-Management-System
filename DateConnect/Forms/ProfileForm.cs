using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using System.Linq;
using DateConnect.Matching;
using DateConnect.Data;
using DateConnect.Models;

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

        // Location search box
        private ComboBox comboLocation = new ComboBox();
        private DateConnect.Matching.PlaceResult? originalPlace = null;
        private string originalLocationText = "";

        private Image? originalProfilePicture = null;

        private int userID;
        private int selectedPhotoID;

        public bool AccountDeleted { get; private set; } = false;

        public ProfileForm(int userID)
        {
            InitializeComponent();
            this.userID = userID;

            // Location search box
            Control locationParent = textLocation.Parent ?? this;
            comboLocation.Location = textLocation.Location;
            comboLocation.Width = textLocation.Width;
            comboLocation.Font = textLocation.Font;
            comboLocation.Anchor = textLocation.Anchor;
            comboLocation.TabIndex = textLocation.TabIndex;
            textLocation.Visible = false;
            locationParent.Controls.Add(comboLocation);
            LocationHelpers.Attach(comboLocation, LocationHelpers.CreateService());
            comboLocation.Enabled = false;

            using (GraphicsPath circle = new GraphicsPath())
            {
                circle.AddEllipse(0, 0, pictureBoxProfile.Width, pictureBoxProfile.Height);
                pictureBoxProfile.Region = new Region(circle);
            }
            buttonUploadProfilePicture.Visible = false;
            buttonRemoveProfilePicture.Visible = false;
            LoadProfile();
            LoadPhotos();
        }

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

                    comboLocation.Items.Clear();
                    comboLocation.Text = "";

                    Location? savedLocation = databaseContext.Locations
                        .FirstOrDefault(existingLocation =>
                            existingLocation.LocationID == profile.LocationID);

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

        private void LoadPhotos()
        {
            flowLayoutPanelPhotos.SuspendLayout();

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

                    foreach (ProfilePhoto savedPhoto in savedPhotos)
                    {
                        PictureBox photoBox = new PictureBox();
                        photoBox.Size = new Size(350, 350);
                        photoBox.Margin = new Padding(8);
                        photoBox.SizeMode = PictureBoxSizeMode.Zoom;
                        photoBox.BackColor = Color.White;
                        photoBox.Tag = savedPhoto.PhotoID;

                        Button menuButton = new Button();
                        menuButton.Text = "⋮";
                        menuButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                        menuButton.Size = new Size(34, 34);
                        menuButton.Location = new Point(photoBox.Width - 42, 8);
                        menuButton.FlatStyle = FlatStyle.Flat;
                        menuButton.FlatAppearance.BorderSize = 0;
                        menuButton.Padding = new Padding(0);
                        menuButton.TextAlign = ContentAlignment.MiddleCenter;
                        menuButton.ForeColor = Color.Black;
                        menuButton.BackColor = Color.FromArgb(255, 209, 220);
                        menuButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 182, 193);
                        menuButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 182, 193);
                        menuButton.UseCompatibleTextRendering = true;
                        menuButton.Cursor = Cursors.Hand;
                        menuButton.Tag = savedPhoto.PhotoID;
                        menuButton.Click += buttonPhotoMenu_Click;

                        using (GraphicsPath circle = new GraphicsPath())
                        {
                            circle.AddEllipse(0, 0, menuButton.Width, menuButton.Height);
                            menuButton.Region = new Region(circle);
                        }

                        photoBox.Controls.Add(menuButton);

                        using (MemoryStream stream = new MemoryStream(savedPhoto.Photo))
                        using (Image savedImage = Image.FromStream(stream))
                        {
                            photoBox.Image = new Bitmap(savedImage);
                        }

                        flowLayoutPanelPhotos.Controls.Add(photoBox);
                        photoCount++;
                    }
                }

                labelMyPhotos.Text = "My Photos (" + photoCount + ")";
            }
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
                        byte[] photoBytes = File.ReadAllBytes(openFileDialog.FileName);

                        if (photoBytes.Length > 5 * 1024 * 1024)
                        {
                            MessageBox.Show(
                                "This photo is too big. Please choose a photo smaller than 5 MB.",
                                "Photo Too Big",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                            return;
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

        private void buttonPhotoMenu_Click(object? sender, EventArgs e)
        {
            Button? menuButton = sender as Button;

            if (menuButton == null)
            {
                return;
            }

            selectedPhotoID = Convert.ToInt32(menuButton.Tag);

            contextMenuStripPhoto.Show(menuButton, new Point(0, menuButton.Height));
        }

        private void deletePhotoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this photo?",
                "Delete Photo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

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

        // Edit Profile Button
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

            buttonUploadProfilePicture.Enabled = true;
            buttonUploadProfilePicture.Visible = true;
            buttonRemoveProfilePicture.Visible = true;
            buttonEditProfile.Visible = false;
            buttonSaveChanges.Visible = true;
            buttonCancel.Visible = true;
        }

        // Cancel button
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

            Image? currentPicture = pictureBoxProfile.Image;
            pictureBoxProfile.Image = null;
            currentPicture?.Dispose();

            pictureBoxProfile.Image = originalProfilePicture;
            originalProfilePicture = null;

            buttonUploadProfilePicture.Text = pictureBoxProfile.Image == null ? "Upload Picture" : "Change Picture";
            UpdateProfilePlaceholder();

            textName.ReadOnly = true;
            textAge.ReadOnly = true;
            comboGender.Enabled = false;
            comboLocation.Enabled = false;
            textInterests.ReadOnly = true;
            textBio.ReadOnly = true;
            textMinAge.ReadOnly = true;
            textMaxAge.ReadOnly = true;

            // Hide picture buttons after cancelling
            buttonUploadProfilePicture.Visible = false;
            buttonRemoveProfilePicture.Visible = false;

            // Return to View Profile mode
            buttonEditProfile.Visible = true;
            buttonSaveChanges.Visible = false;
            buttonCancel.Visible = false;
        }

        // Upload Profile Picture button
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
                        // Load the selected picture
                        using (Image selectedImage = Image.FromFile(openFileDialog.FileName))
                        {
                            Image? oldImage = pictureBoxProfile.Image;
                            pictureBoxProfile.Image = new Bitmap(selectedImage);
                            oldImage?.Dispose();
                        }

                        // Change the button text
                        buttonUploadProfilePicture.Text = "Change Picture";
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

        // Save Changes button
        private void buttonSaveChanges_Click(object sender, EventArgs e)
        {
            labelProfileError.Text = "";
            labelProfileError.Visible = false;

            // The place the user chose from the search results (null if none was chosen)
            DateConnect.Matching.PlaceResult? place = LocationHelpers.GetSelected(comboLocation);

            // Check that a place was chosen
            if (place == null)
            {
                labelProfileError.Text = "Please search for your location and choose a place from the list.";
                labelProfileError.Visible = true;
                comboLocation.Focus();
                return;
            }

            // Check whether the Interests field is empty
            if (string.IsNullOrWhiteSpace(textInterests.Text))
            {
                labelProfileError.Text = "Please enter your interests.";
                labelProfileError.Visible = true;

                textInterests.Focus();
                return;
            }

            // Check whether the Bio field is empty
            if (string.IsNullOrWhiteSpace(textBio.Text))
            {
                labelProfileError.Text = "Please enter your bio.";
                labelProfileError.Visible = true;
                textBio.Focus();
                return;
            }

            // Check whether the Name field is empty
            if (string.IsNullOrWhiteSpace(textName.Text))
            {
                labelProfileError.Text = "Please enter your name.";
                labelProfileError.Visible = true;
                textName.Focus();
                return;
            }

            if (!int.TryParse(textAge.Text, out int age) || age < 18 || age > 100)
            {
                labelProfileError.Text = "Please enter a valid age between 18 and 100.";
                labelProfileError.Visible = true;
                textAge.Focus();
                return;
            }

            // Check whether Minimum Preferred Age is valid
            if (!int.TryParse(textMinAge.Text, out int minAge) || minAge < 18 || minAge > 100)
            {
                labelProfileError.Text = "Please enter a minimum preferred age between 18 and 100.";
                labelProfileError.Visible = true;
                textMinAge.Focus();
                return;
            }

            // Check whether Maximum Preferred Age is valid
            if (!int.TryParse(textMaxAge.Text, out int maxAge) || maxAge < 18 || maxAge > 100)
            {
                labelProfileError.Text = "Please enter a maximum preferred age between 18 and 100.";
                labelProfileError.Visible = true;
                textMaxAge.Focus();
                return;
            }

            if (minAge > maxAge)
            {
                labelProfileError.Text =
                    "Your minimum preferred age cannot be higher than your maximum preferred age.";

                labelProfileError.Visible = true;
                textMinAge.Focus();
                return;
            }

            if (textName.Text.Length > 100 ||
                comboGender.Text.Length > 20 ||
                textInterests.Text.Length > 500 ||
                textBio.Text.Length > 500)
            {
                labelProfileError.Text =
                    "Some of your profile information is too long. Please shorten it before saving.";

                labelProfileError.Visible = true;

                return;
            }

            // Save the updated profile information to SQL Server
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

                    byte[]? pictureBytes = null;

                    if (pictureBoxProfile.Image != null)
                    {
                        using (MemoryStream stream = new MemoryStream())
                        {
                            pictureBoxProfile.Image.Save(
                                stream,
                                System.Drawing.Imaging.ImageFormat.Png
                            );

                            pictureBytes = stream.ToArray();
                        }
                    }

                    profile.ProfilePictureData = pictureBytes;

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

                buttonUploadProfilePicture.Visible = false;
                buttonRemoveProfilePicture.Visible = false;
                buttonEditProfile.Visible = true;
                buttonSaveChanges.Visible = false;
                buttonCancel.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save your profile: " + ex.Message,
                    "Save Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Remove Picture Button
        private void buttonRemoveProfilePicture_Click(object sender, EventArgs e)
        {
            Image? oldImage = pictureBoxProfile.Image;
            pictureBoxProfile.Image = null;
            oldImage?.Dispose();
            buttonUploadProfilePicture.Text = "Upload Picture";
            UpdateProfilePlaceholder();
        }

        // Show the placeholder icon only when there is no profile picture,
        // so it never shows behind a small or non-square photo
        private void UpdateProfilePlaceholder()
        {
            if (pictureBoxProfile.Image == null)
            {
                pictureBoxProfile.BackgroundImage = Properties.Resources.profile_placeholder;
            }
            else
            {
                pictureBoxProfile.BackgroundImage = null;
            }
        }

        // Back button to go back to MainForm

        private void buttonGoBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Settings Button
        private void buttonSettings_Click(object sender, EventArgs e)
        {
            using (AccountSettingsForm settingsForm = new AccountSettingsForm(userID))
            {
                settingsForm.ShowDialog(this);

                if (settingsForm.AccountDeleted)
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
}
