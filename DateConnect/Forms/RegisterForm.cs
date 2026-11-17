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

            textBoxName.TextChanged += RegisterField_Changed;
            textBoxUsername.TextChanged += RegisterField_Changed;
            textBoxPassword.TextChanged += RegisterField_Changed;
            textBoxConfirmPassword.TextChanged += RegisterField_Changed;
            textBoxEmail.TextChanged += RegisterField_Changed;
            textBoxAge.TextChanged += RegisterField_Changed;
            comboBoxGender.TextChanged += RegisterField_Changed;
            textBoxLocation.TextChanged += RegisterField_Changed;
        }

        private LoginForm loginForm;
        private Color errorColour = Color.FromArgb(253, 226, 226);
        private bool isClearingForm = false;

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text.Trim();
            string username = textBoxUsername.Text.Trim();
            string password = textBoxPassword.Text;
            string confirmPassword = textBoxConfirmPassword.Text;
            string email = textBoxEmail.Text.Trim();
            string ageText = textBoxAge.Text.Trim();
            string gender = comboBoxGender.Text.Trim();
            string location = textBoxLocation.Text.Trim();
            

            if (name == "" || username == "" || password == "" ||
                confirmPassword == "" || email == "" || ageText == "" ||
                gender == "" )
            {
                labelMessage.Text = "Please fill in all required fields.";
                return;
            }

            if (name.Length < 2 || name.Length > 100)
            {
                labelMessage.Text = "Name must contain 2 to 100 characters.";
                textBoxName.BackColor = errorColour;  
                textBoxName.Focus();                   
                return;
            }

            if (username.Length < 3 || username.Length > 100)
            {
                labelMessage.Text = "Username must contain 3 to 100 characters.";
                textBoxUsername.BackColor = errorColour;
                textBoxUsername.Focus();
                return;
            }

            if (password.Length < 6 ||
                !password.Any(char.IsUpper) ||
                !password.Any(char.IsLower) ||
                !password.Any(char.IsDigit) ||
                !password.Any(character => !char.IsLetterOrDigit(character)))
            {
                labelMessage.Text = GetPasswordError(password);   
                textBoxPassword.BackColor = errorColour;          
                textBoxPassword.Focus();                          
                return;
            }


            if (location.Length < 2 || location.Length > 100 ||
                !location.Any(char.IsLetter))
            {
                labelMessage.Text = "Location must contain 2 to 100 characters and at least one letter.";
                textBoxLocation.BackColor = errorColour;
                textBoxLocation.Focus();
                return;
            }


            if (password != confirmPassword)
            {
                labelMessage.Text = "Passwords do not match.";
                textBoxConfirmPassword.BackColor = errorColour;   
                textBoxConfirmPassword.Focus();
                return;
            }

            if (!int.TryParse(ageText, out int age) || age < 18 || age > 100)
            {
                labelMessage.Text = "Please enter a valid age between 18 and 100.";
                textBoxAge.BackColor = errorColour;   
                textBoxAge.Focus();
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                labelMessage.Text = "Please enter a valid email address.";
                textBoxEmail.BackColor = errorColour;  
                textBoxEmail.Focus();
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
                            textBoxUsername.BackColor = errorColour;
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
                            textBoxEmail.BackColor = errorColour;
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

                                command.Parameters.AddWithValue("@Interests", "");

                                command.Parameters.AddWithValue("@Bio", "");

                                command.Parameters.AddWithValue("@UserID", userID);

                                command.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            isClearingForm = true;
                            textBoxName.Clear();
                            textBoxName.Clear();
                            textBoxUsername.Clear();
                            textBoxPassword.Clear();
                            textBoxConfirmPassword.Clear();
                            textBoxEmail.Clear();
                            textBoxAge.Clear();
                            comboBoxGender.SelectedIndex = -1;
                            comboBoxGender.Text = "";
                            textBoxLocation.Clear();
                            isClearingForm = false;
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

        // Runs every time the user types in a field (real-time validation)
        private void RegisterField_Changed(object? sender, EventArgs e)
        {
            if (isClearingForm)
            {
                return;
            }

            Control? field = sender as Control;

            if (field == null)
            {
                return;
            }

            string error = GetFieldError(field);

            if (error == "")
            {
                field.BackColor = Color.White;
                labelMessage.Text = "";
            }
            else
            {
                field.BackColor = errorColour;
                labelMessage.Text = error;
            }

            // If the password changes, check the confirm box again
            if (field == textBoxPassword && textBoxConfirmPassword.Text != "")
            {
                if (GetFieldError(textBoxConfirmPassword) == "")
                {
                    textBoxConfirmPassword.BackColor = Color.White;
                }
                else
                {
                    textBoxConfirmPassword.BackColor = errorColour;
                }
            }
        }

        // Returns "" if the field is correct, otherwise the same message as the Register button
        private string GetFieldError(Control field)
        {
            string text = field.Text.Trim();

            if (field == textBoxName)
            {
                if (text.Length < 2 || text.Length > 100)
                {
                    return "Name must contain 2 to 100 characters.";
                }
            }
            else if (field == textBoxUsername)
            {
                if (text.Length < 3 || text.Length > 100)
                {
                    return "Username must contain 3 to 100 characters.";
                }
            }
            else if (field == textBoxPassword)
            {
                return GetPasswordError(textBoxPassword.Text);
            }
            else if (field == textBoxConfirmPassword)
            {
                if (textBoxConfirmPassword.Text != textBoxPassword.Text)
                {
                    return "Passwords do not match.";
                }
            }
            else if (field == textBoxEmail)
            {
                if (!text.Contains("@") || !text.Contains("."))
                {
                    return "Please enter a valid email address.";
                }
            }
            else if (field == textBoxAge)
            {
                if (!int.TryParse(text, out int age) || age < 18 || age > 100)
                {
                    return "Please enter a valid age between 18 and 100.";
                }
            }
            else if (field == comboBoxGender)
            {
                if (text == "")
                {
                    return "Please choose your gender.";
                }
            }
            else if (field == textBoxLocation)
            {
                if (text.Length < 2 || text.Length > 100 || !text.Any(char.IsLetter))
                {
                    return "Location must contain 2 to 100 characters and at least one letter.";
                }
            }

            return "";
        }

        // Password rules (the same as in Change Password).
        // Returns "" if valid, otherwise lists only what is still missing.
        private string GetPasswordError(string password)
        {
            List<string> missing = new List<string>();

            if (password.Length < 6)
            {
                missing.Add("at least 6 characters");
            }

            if (!password.Any(char.IsUpper))
            {
                missing.Add("an uppercase letter");
            }

            if (!password.Any(char.IsLower))
            {
                missing.Add("a lowercase letter");
            }

            if (!password.Any(char.IsDigit))
            {
                missing.Add("a number");
            }

            if (!password.Any(character => !char.IsLetterOrDigit(character)))
            {
                missing.Add("a special character");
            }

            if (missing.Count == 0)
            {
                return "";
            }

            return "Password still needs: " + string.Join(", ", missing) + ".";
        }
    }
}