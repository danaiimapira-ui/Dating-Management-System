using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using DateConnect.Database;
using DateConnect.Matching;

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
        private PlaceResult originalPlace = null;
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
                DatabaseManager db = new DatabaseManager();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();
                    string query = @"
                SELECT p.Name, p.Age, p.Gender, p.Location, p.Interests, p.Bio,
                       p.MinPreferredAge, p.MaxPreferredAge, p.ProfilePicture,
                       l.Name AS PlaceName, l.District, l.Latitude, l.Longitude
                FROM Profiles p
                LEFT JOIN Locations l ON l.LocationID = p.LocationID
                WHERE p.UserID = @UserID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Display the saved profile information
                                textName.Text = reader["Name"].ToString();
                                textAge.Text = reader["Age"].ToString();
                                comboGender.Text = reader["Gender"].ToString();
                                textInterests.Text = reader["Interests"].ToString();
                                textBio.Text = reader["Bio"].ToString();
                                textMinAge.Text = reader["MinPreferredAge"].ToString();
                                textMaxAge.Text = reader["MaxPreferredAge"].ToString();

                                // Show the saved place
                                if (reader["Latitude"] != DBNull.Value && reader["Longitude"] != DBNull.Value)
                                {
                                    PlaceResult saved = new PlaceResult();
                                    saved.Name = reader["PlaceName"].ToString() ?? "";
                                    saved.Region = reader["District"].ToString() ?? "";
                                    saved.Latitude = Convert.ToDouble(reader["Latitude"]);
                                    saved.Longitude = Convert.ToDouble(reader["Longitude"]);
                                    LocationHelpers.SetSaved(comboLocation, saved);
                                }
                                else
                                {
                                    // Older profile with typed text only
                                    comboLocation.Items.Clear();
                                    comboLocation.Text = reader["Location"].ToString() ?? "";
                                }

                                if (reader["ProfilePicture"] != DBNull.Value)
                                {
                                    byte[] pictureBytes = (byte[])reader["ProfilePicture"];

                                    using (MemoryStream stream = new MemoryStream(pictureBytes))
                                    using (Image savedImage = Image.FromStream(stream))
                                    {
                                        pictureBoxProfile.Image = new Bitmap(savedImage);
                                    }

                                    buttonUploadProfilePicture.Text = "Change Picture";
                                }

                                UpdateProfilePlaceholder();
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Your profile has not been created yet.",
                                    "Profile Not Found",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load your profile: " + ex.Message,
                    "Profile Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void LoadPhotos()
        {
            flowLayoutPanelPhotos.SuspendLayout();

            while (flowLayoutPanelPhotos.Controls.Count > 0)
            {
                Control oldPhoto = flowLayoutPanelPhotos.Controls[0];
                flowLayoutPanelPhotos.Controls.Remove(oldPhoto);
                oldPhoto.Dispose();
            }

            int photoCount = 0;

            try
            {
                DatabaseManager db = new DatabaseManager();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"
                SELECT PhotoID, Photo
                FROM ProfilePhotos
                WHERE UserID = @UserID
                ORDER BY UploadedAt DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                byte[] photoBytes = (byte[])reader["Photo"];

                                PictureBox photoBox = new PictureBox();
                                photoBox.Size = new Size(350, 350);
                                photoBox.Margin = new Padding(8);
                                photoBox.SizeMode = PictureBoxSizeMode.Zoom;
                                photoBox.BackColor = Color.White;

                                photoBox.Tag = reader["PhotoID"];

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

                                using (GraphicsPath circle = new GraphicsPath())
                                {
                                    circle.AddEllipse(0, 0, menuButton.Width, menuButton.Height);
                                    menuButton.Region = new Region(circle);
                                }
                                menuButton.Tag = reader["PhotoID"];
                                menuButton.Click += buttonPhotoMenu_Click;
                                photoBox.Controls.Add(menuButton);

                                using (MemoryStream stream = new MemoryStream(photoBytes))
                                using (Image savedImage = Image.FromStream(stream))
                                {
                                    photoBox.Image = new Bitmap(savedImage);
                                }

                                flowLayoutPanelPhotos.Controls.Add(photoBox);
                                photoCount++;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load your photos: " + ex.Message,
                    "Photos Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            labelMyPhotos.Text = "My Photos (" + photoCount + ")";
            flowLayoutPanelPhotos.ResumeLayout();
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

                        DatabaseManager db = new DatabaseManager();

                        using (SqlConnection connection = db.GetConnection())
                        {
                            connection.Open();

                            string query = @"
                    INSERT INTO ProfilePhotos (Photo, UserID)
                    VALUES (@Photo, @UserID)";

                            using (SqlCommand command = new SqlCommand(query, connection))
                            {
                                command.Parameters.Add("@Photo", SqlDbType.VarBinary, -1).Value = photoBytes;
                                command.Parameters.AddWithValue("@UserID", userID);
                                command.ExecuteNonQuery();
                            }
                        }

                        // Show the new photo straight away
                        LoadPhotos();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Unable to add your photo: " + ex.Message,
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
                DatabaseManager db = new DatabaseManager();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"
                DELETE FROM ProfilePhotos
                WHERE PhotoID = @PhotoID AND UserID = @UserID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PhotoID", selectedPhotoID);
                        command.Parameters.AddWithValue("@UserID", userID);
                        command.ExecuteNonQuery();
                    }
                }

                foreach (Control photo in flowLayoutPanelPhotos.Controls)
                {
                    if (Convert.ToInt32(photo.Tag) == selectedPhotoID)
                    {
                        flowLayoutPanelPhotos.Controls.Remove(photo);
                        photo.Dispose();
                        break;
                    }
                }

                labelMyPhotos.Text = "My Photos (" + flowLayoutPanelPhotos.Controls.Count + ")";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete the photo: " + ex.Message,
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
            PlaceResult place = LocationHelpers.GetSelected(comboLocation);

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
                DatabaseManager db = new DatabaseManager();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    // Save the chosen place in the Locations table (or reuse it) and get its ID
                    int locationId = LocationHelpers.GetOrCreateLocationId(connection, place);

                    // Update the profile belonging to the logged-in user
                    string query = @"
            UPDATE Profiles
            SET Name = @Name,
                Age = @Age,
                Gender = @Gender,
                Location = @Location,
                LocationID = @LocationID,
                Interests = @Interests,
                Bio = @Bio,
                MinPreferredAge = @MinAge,
                MaxPreferredAge = @MaxAge,
                ProfilePicture = @ProfilePicture
                WHERE UserID = @UserID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", textName.Text.Trim());
                        command.Parameters.AddWithValue("@Age", age);
                        command.Parameters.AddWithValue("@Gender", comboGender.Text.Trim());
                        command.Parameters.AddWithValue("@Location", place.Display);
                        command.Parameters.AddWithValue("@LocationID", locationId);
                        command.Parameters.AddWithValue("@Interests", textInterests.Text.Trim());
                        command.Parameters.AddWithValue("@Bio", textBio.Text.Trim());
                        command.Parameters.AddWithValue("@MinAge", minAge);
                        command.Parameters.AddWithValue("@MaxAge", maxAge);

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

                        // Send the picture to SQL Server
                        // If there is no picture, save NULL
                        command.Parameters.Add("@ProfilePicture", SqlDbType.VarBinary, -1).Value =
                            pictureBytes == null ? DBNull.Value : pictureBytes;

                        command.Parameters.AddWithValue("@UserID", userID);

                        int rowsUpdated = command.ExecuteNonQuery();

                        if (rowsUpdated == 0)
                        {
                            MessageBox.Show(
                                "Your profile could not be found.",
                                "Profile Not Found",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );
                            return;
                        }
                    }
                }

                // Confirm that the profile was saved
                MessageBox.Show(
                    "Your profile has been updated successfully!",
                    "Profile Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Return to view mode
                textName.ReadOnly = true;
                textAge.ReadOnly = true;
                comboGender.Enabled = false;
                comboLocation.Enabled = false;
                textInterests.ReadOnly = true;
                textBio.ReadOnly = true;
                textMinAge.ReadOnly = true;
                textMaxAge.ReadOnly = true;

                // Hide picture buttons after saving
                buttonUploadProfilePicture.Visible = false;
                buttonRemoveProfilePicture.Visible = false;

                // Show Edit Profile again
                buttonEditProfile.Visible = true;

                // Hide Save Changes and Cancel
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
