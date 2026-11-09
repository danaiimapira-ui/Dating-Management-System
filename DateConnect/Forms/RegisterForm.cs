using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using Microsoft.Data.SqlClient;
using DateConnect.Database;

namespace DateConnect
{
    public partial class RegisterForm : Form
    {
        public RegisterForm(LoginForm loginForm)
        {
            InitializeComponent();
            this.loginForm = loginForm;

            // Attach validation methods to the corresponding input fields
            textBoxName.TextChanged += ValidateName;
            textBoxUsername.TextChanged += ValidateUsername;
            textBoxUsername.Leave += CheckUsernameAvailability;
            textBoxPassword.TextChanged += ValidatePassword;
            textBoxConfirmPassword.TextChanged += ValidateConfirmPassword;
            textBoxEmail.TextChanged += ValidateEmail;
            textBoxAge.TextChanged += ValidateAge;
            textBoxLocation.TextChanged += ValidateLocation;
            textBoxInterests.TextChanged += ValidateInterests;
            textBoxBio.TextChanged += ValidateBio;

            // Clear the general error message when a field changes
            textBoxName.TextChanged += ClearErrorMessage;
            textBoxUsername.TextChanged += ClearErrorMessage;
            textBoxPassword.TextChanged += ClearErrorMessage;
            textBoxConfirmPassword.TextChanged += ClearErrorMessage;
            textBoxEmail.TextChanged += ClearErrorMessage;
            textBoxAge.TextChanged += ClearErrorMessage;
            textBoxLocation.TextChanged += ClearErrorMessage;
            textBoxInterests.TextChanged += ClearErrorMessage;
            textBoxBio.TextChanged += ClearErrorMessage;
            comboBoxGender.SelectedIndexChanged += ClearErrorMessage;
        }

        private LoginForm loginForm;
        private List<FloatingHeart> hearts = new List<FloatingHeart>();
        private Random random = new Random();

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            // Get the values entered in the registration form
            string name = textBoxName.Text.Trim();
            string username = textBoxUsername.Text.Trim();
            string password = textBoxPassword.Text;
            string confirmPassword = textBoxConfirmPassword.Text;
            string email = textBoxEmail.Text.Trim();
            string ageText = textBoxAge.Text.Trim();
            string gender = comboBoxGender.Text.Trim();
            string location = textBoxLocation.Text.Trim();
            string interests = textBoxInterests.Text.Trim();
            string bio = textBoxBio.Text.Trim();

            // Check that all required fields are completed
            if (name == "" || username == "" || password == "" ||
                confirmPassword == "" || email == "" || ageText == "" ||
                gender == "" || location == "" || interests == "" || bio == "")
            {
                labelMessage.Text = "Please fill in all required fields.";
                return;
            }

            if (name.Length < 2 || name.Length > 100)
            {
                labelMessage.Text = "Name must contain 2 to 100 characters.";
                return;
            }

            if (username.Length < 3 || username.Length > 50)
            {
                labelMessage.Text = "Username must contain 3 to 50 characters.";
                return;
            }
 
            if (password.Length < 6 ||
                !password.Any(char.IsUpper) ||
                !password.Any(char.IsLower) ||
                !password.Any(char.IsDigit) ||
                !password.Any(character => !char.IsLetterOrDigit(character)))
            {
                labelMessage.Text = "Password must be at least 6 characters and contain an uppercase letter, a lowercase letter, a number, and a special character.";
                return;
            }

            if (location.Length < 2 || location.Length > 100 ||
                !location.Any(char.IsLetter))
            {
                labelMessage.Text = "Location must contain 2 to 100 characters and at least one letter.";
                return;
            }

            if (interests.Length < 2 || interests.Length > 500 ||
                !interests.Any(char.IsLetter))
            {
                labelMessage.Text = "Interests must contain 2 to 500 characters and at least one letter.";
                return;
            }

            if (bio.Length < 2 || bio.Length > 500 ||
                !bio.Any(char.IsLetter))
            {
                labelMessage.Text = "Bio must contain 2 to 500 characters and at least one letter.";
                return;
            }

            if (password != confirmPassword)
            {
                labelMessage.Text = "Passwords do not match.";
                return;
            }

            if (!int.TryParse(ageText, out int age) || age < 18 || age > 100)
            {
                labelMessage.Text = "Please enter a valid age between 18 and 100.";
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(email,@"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                labelMessage.Text = "Please enter a valid email address.";
                return;
            }

            try
            {
                DatabaseManager db = new DatabaseManager();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    // Check whether the username is already registered
                    string usernameQuery = @"
                        SELECT COUNT(*)
                        FROM UserAccounts
                        WHERE Username = @Username";

                    using (SqlCommand command = new SqlCommand(usernameQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);

                        int usernameCount = Convert.ToInt32(command.ExecuteScalar());

                        if (usernameCount > 0)
                        {
                            labelMessage.Text = "Username already exists.";
                            return;
                        }
                    }

                    string emailQuery = @"
                        SELECT COUNT(*)
                        FROM UserAccounts
                        WHERE Email = @Email";

                    using (SqlCommand command = new SqlCommand(emailQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);

                        int emailCount = Convert.ToInt32(command.ExecuteScalar());

                        if (emailCount > 0)
                        {
                            labelMessage.Text = "Email already exists.";
                            return;
                        }
                    }

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            string query = @"INSERT INTO UserAccounts (Username, Email, Password) VALUES 
                                (@Username, @Email, @Password);

                                SELECT SCOPE_IDENTITY();";

                            int userID;

                            using (SqlCommand command = new SqlCommand(query, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@Username", username);

                                command.Parameters.AddWithValue("@Email", email);

                                // Hash the password before saving it to SQL Server
                                string hashedPassword = PasswordHelper.HashPassword(password);

                                // Save the hashed password instead of the original password
                                command.Parameters.AddWithValue("@Password", hashedPassword);

                                userID = Convert.ToInt32(command.ExecuteScalar());
                            }

                            query = @"INSERT INTO Profiles (Name, Age, Gender, Location, Interests, Bio, UserID) VALUES
                                    (@Name, @Age, @Gender, @Location, @Interests, @Bio, @UserID);";

                            using (SqlCommand command = new SqlCommand(query, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@Name", name);

                                command.Parameters.AddWithValue("@Age", age);

                                command.Parameters.AddWithValue("@Gender", gender);

                                command.Parameters.AddWithValue("@Location", location);

                                command.Parameters.AddWithValue("@Interests", interests);

                                command.Parameters.AddWithValue("@Bio", bio);

                                command.Parameters.AddWithValue("@UserID", userID);

                                command.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            // Clear the registration fields after successful registration
                            textBoxName.Clear();
                            textBoxUsername.Clear();
                            textBoxPassword.Clear();
                            textBoxConfirmPassword.Clear();
                            textBoxEmail.Clear();
                            textBoxAge.Clear();
                            comboBoxGender.SelectedIndex = -1;
                            comboBoxGender.Text = "";
                            textBoxLocation.Clear();
                            textBoxInterests.Clear();
                            textBoxBio.Clear();

                            // Clear individual validation messages
                            labelNameError.Text = "";
                            labelUsernameError.Text = "";
                            labelPasswordError.Text = "";
                            labelConfirmPasswordError.Text = "";
                            labelEmailError.Text = "";
                            labelAgeError.Text = "";
                            labelLocationError.Text = "";
                            labelInterestsError.Text = "";
                            labelBioError.Text = "";

                            labelMessage.Text = "Registration successful! You can now log in.";
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                labelMessage.Text = "Registration failed: " + ex.Message;
            }
        }

        private void ValidateName(object? sender, EventArgs e)
        {
            string name = textBoxName.Text.Trim();

            if (name.Length < 2 || name.Length > 100)
                labelNameError.Text = "Name must contain 2 to 100 characters.";
            else
                labelNameError.Text = "";
        }

        private void ValidateUsername(object? sender, EventArgs e)
        {
            string username = textBoxUsername.Text.Trim();

            if (username.Length < 3 || username.Length > 50)
            {
                labelUsernameError.Text = "Username must contain 3 to 50 characters.";
            }
            else
            {
                labelUsernameError.Text = "";
            }
        }

        private void CheckUsernameAvailability(object? sender, EventArgs e)
        {
            string username = textBoxUsername.Text.Trim();

            if (username.Length < 3 || username.Length > 50)
            {
                return;
            }

            try
            {
                DatabaseManager db = new DatabaseManager();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT COUNT(*) FROM UserAccounts WHERE Username = @Username";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);

                        int count = Convert.ToInt32(command.ExecuteScalar());

                        if (count > 0)
                            labelUsernameError.Text = "Username already exists.";
                        else
                            labelUsernameError.Text = "";
                    }
                }
            }
            catch
            {
                labelUsernameError.Text = "Unable to check username availability.";
            }
        }

        private void ValidatePassword(object? sender, EventArgs e)
        {
            string password = textBoxPassword.Text;
            List<string> errors = new List<string>();

            if (password.Length < 6)
                errors.Add("at least 6 characters");

            if (!password.Any(char.IsUpper))
                errors.Add("one uppercase letter");

            if (!password.Any(char.IsLower))
                errors.Add("one lowercase letter");

            if (!password.Any(char.IsDigit))
                errors.Add("one number");

            if (!password.Any(c => !char.IsLetterOrDigit(c)))
                errors.Add("one special character");

            if (errors.Count > 0)
            {
                labelPasswordError.Text =
                    "Password needs " + string.Join(", ", errors);
            }
            else
            {
                labelPasswordError.Text = "";
            }

            if (textBoxConfirmPassword.Text != "")
            {
                ValidateConfirmPassword(sender, e);
            }
        }

        private void ValidateConfirmPassword(object? sender, EventArgs e)
        {
            if (textBoxConfirmPassword.Text == "")
            {
                labelConfirmPasswordError.Text = "";
            }
            else if (textBoxConfirmPassword.Text != textBoxPassword.Text)
            {
                labelConfirmPasswordError.Text = "Passwords do not match.";
            }
            else
            {
                labelConfirmPasswordError.Text = "";
            }
        }

        private void ValidateEmail(object? sender, EventArgs e)
        {
            string email = textBoxEmail.Text.Trim();

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                labelEmailError.Text = "Please enter a valid email address.";
            }
            else
            {
                labelEmailError.Text = "";
            }
        }

        private void ValidateAge(object? sender, EventArgs e)
        {
            if (!int.TryParse(textBoxAge.Text, out int age) ||
                age < 18 || age > 100)
            {
                labelAgeError.Text = "Age must be between 18 and 100.";
            }
            else
            {
                labelAgeError.Text = "";
            }
        }

        private void ValidateLocation(object? sender, EventArgs e)
        {
            string location = textBoxLocation.Text.Trim();

            if (location.Length < 2 || location.Length > 100 ||
                !location.Any(char.IsLetter))
            {
                labelLocationError.Text =
                    "Location must contain 2 to 100 characters and at least one letter.";
            }
            else
            {
                labelLocationError.Text = "";
            }
        }

        private void ValidateInterests(object? sender, EventArgs e)
        {
            string interests = textBoxInterests.Text.Trim();

            if (interests.Length < 2 || interests.Length > 500 ||
                !interests.Any(char.IsLetter))
            {
                labelInterestsError.Text =
                    "Interests must contain 2 to 500 characters and at least one letter.";
            }
            else
            {
                labelInterestsError.Text = "";
            }
        }

        private void ValidateBio(object? sender, EventArgs e)
        {
            string bio = textBoxBio.Text.Trim();

            if (bio.Length < 2 || bio.Length > 500 ||
                !bio.Any(char.IsLetter))
            {
                labelBioError.Text =
                    "Bio must contain 2 to 500 characters and at least one letter.";
            }
            else
            {
                labelBioError.Text = "";
            }
        }

        private void buttonBackToLogin_Click(object sender, EventArgs e)
        {
            loginForm.ClearLoginFields();
            loginForm.Show();
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
        }

        private void checkBoxPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxPassword.Checked)
            {
                textBoxPassword.UseSystemPasswordChar = false;
            }
            else
            {
                textBoxPassword.UseSystemPasswordChar = true;
            }
        }

        private void textBoxConfirmPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBoxConfirmPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxConfirmPassword.Checked)
            {
                textBoxConfirmPassword.UseSystemPasswordChar = false;
            }
            else
            {
                textBoxConfirmPassword.UseSystemPasswordChar = true;
            }
        }

        private void comboBoxGender_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void timerHearts_Tick(object sender, EventArgs e)
        {
            if (hearts.Count < 14 && random.Next(0, 12) == 0)
            {
                FloatingHeart heart = new FloatingHeart();
                heart.X = random.Next(10, panelPicture.Width - 30);
                heart.Y = panelPicture.Height;
                heart.Speed = 0.5f + random.Next(0, 15) / 10f;
                heart.Size = random.Next(12, 18);
                hearts.Add(heart);
            }

            foreach (FloatingHeart heart in hearts)
            {
                heart.Y = heart.Y - heart.Speed;
            }

            hearts.RemoveAll(heart => heart.Y < -30);
            panelPicture.Invalidate(true);
        }
        private void panelPicture_Paint(object sender, PaintEventArgs e)
        {
            using (SolidBrush heartBrush = new SolidBrush(Color.FromArgb(160, 255, 255, 255)))
            {
                foreach (FloatingHeart heart in hearts)
                {
                    using (Font heartFont = new Font("Segoe UI Symbol", heart.Size))
                    {
                        e.Graphics.DrawString("♥", heartFont, heartBrush, heart.X, heart.Y);
                    }
                }
            }
        }

        private void RegisterTitle_Click(object sender, EventArgs e)
        {

        }

        private void textBoxName_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelSlogan_Click(object sender, EventArgs e)
        {

        }
        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }

        private void ClearErrorMessage(object? sender, EventArgs e)
        {
            labelMessage.Text = "";
        }

        private void labelPasswordError_Click(object sender, EventArgs e)
        {

        }
    }
}