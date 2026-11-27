using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using Microsoft.Data.SqlClient;
using DateConnect.Database;
using DateConnect.Matching;

namespace DateConnect
{
    public partial class RegisterForm : Form
    {
        // Location search box (created in code, it takes the place of textBoxLocation)
        private ComboBox comboBoxLocation = new ComboBox();

        public RegisterForm(LoginForm loginForm)
        {
            InitializeComponent();
            this.loginForm = loginForm;

            // Replace the old location text box with a search box: type a place, press Find, choose a result
            Control locationParent = textBoxLocation.Parent ?? this;
            comboBoxLocation.Location = textBoxLocation.Location;
            comboBoxLocation.Width = textBoxLocation.Width;
            comboBoxLocation.Font = textBoxLocation.Font;
            comboBoxLocation.Anchor = textBoxLocation.Anchor;
            comboBoxLocation.TabIndex = textBoxLocation.TabIndex;
            textBoxLocation.Visible = false;
            locationParent.Controls.Add(comboBoxLocation);
            LocationHelpers.Attach(comboBoxLocation, LocationHelpers.CreateService());

            // When the user types in any field, hide the old error message
            textBoxName.TextChanged += ClearErrorMessage;
            textBoxUsername.TextChanged += ClearErrorMessage;
            textBoxPassword.TextChanged += ClearErrorMessage;
            textBoxConfirmPassword.TextChanged += ClearErrorMessage;
            textBoxEmail.TextChanged += ClearErrorMessage;
            textBoxAge.TextChanged += ClearErrorMessage;
            comboBoxGender.SelectedIndexChanged += ClearErrorMessage;
            comboBoxLocation.SelectedIndexChanged += ClearErrorMessage;
        }

        private LoginForm loginForm;

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text.Trim();
            string username = textBoxUsername.Text.Trim();
            string password = textBoxPassword.Text;
            string confirmPassword = textBoxConfirmPassword.Text;
            string email = textBoxEmail.Text.Trim();
            string ageText = textBoxAge.Text.Trim();
            string gender = comboBoxGender.Text.Trim();

            // The place the user chose from the search results (null if none was chosen)
            PlaceResult place = LocationHelpers.GetSelected(comboBoxLocation);


            if (name == "" || username == "" || password == "" ||
                confirmPassword == "" || email == "" || ageText == "" ||
                gender == "")
            {
                labelMessage.Text = "Please fill in all required fields.";
                return;
            }

            if (name.Length < 2 || name.Length > 100)
            {
                labelMessage.Text = "Name must contain 2 to 100 characters.";
                return;
            }

            if (username.Length < 3 || username.Length > 100)
            {
                labelMessage.Text = "Username must contain 3 to 100 characters.";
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


            if (place == null)
            {
                labelMessage.Text = "Please enter your location.";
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

            if (!email.Contains("@") || !email.Contains("."))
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

                            // Save the chosen place in the Locations table (or reuse it) and get its ID
                            int locationId = LocationHelpers.GetOrCreateLocationId(connection, place, transaction);

                            query = @"INSERT INTO Profiles (Name, Age, Gender, Location, LocationID, Interests, Bio, UserID) VALUES
                                    (@Name, @Age, @Gender, @Location, @LocationID, @Interests, @Bio, @UserID);";

                            using (SqlCommand command = new SqlCommand(query, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@Name", name);

                                command.Parameters.AddWithValue("@Age", age);

                                command.Parameters.AddWithValue("@Gender", gender);

                                command.Parameters.AddWithValue("@Location", place.Display);

                                command.Parameters.AddWithValue("@LocationID", locationId);

                                command.Parameters.AddWithValue("@Interests", "");

                                command.Parameters.AddWithValue("@Bio", "");

                                command.Parameters.AddWithValue("@UserID", userID);

                                command.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            textBoxName.Clear();
                            textBoxUsername.Clear();
                            textBoxPassword.Clear();
                            textBoxConfirmPassword.Clear();
                            textBoxEmail.Clear();
                            textBoxAge.Clear();
                            comboBoxGender.SelectedIndex = -1;
                            comboBoxGender.Text = "";
                            comboBoxLocation.Items.Clear();
                            comboBoxLocation.Text = "";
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

        private void buttonBackToLogin_Click(object sender, EventArgs e)
        {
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

        private void ClearErrorMessage(object sender, EventArgs e)
        {
            labelMessage.Text = "";
        }
    }
}
