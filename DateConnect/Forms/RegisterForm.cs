using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using DateConnect.Matching;
using DateConnect.Data;
using DateConnect.Models;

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
            this.KeyPreview = true;
            this.KeyDown += RegisterForm_KeyDown;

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
            textBoxName.TextChanged += RegisterField_Changed;
            textBoxUsername.TextChanged += RegisterField_Changed;
            textBoxPassword.TextChanged += RegisterField_Changed;
            textBoxConfirmPassword.TextChanged += RegisterField_Changed;
            textBoxEmail.TextChanged += RegisterField_Changed;
            textBoxAge.TextChanged += RegisterField_Changed;
            comboBoxGender.TextChanged += RegisterField_Changed;
            comboBoxLocation.TextChanged += RegisterField_Changed;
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

            // The place the user chose from the search results (null if none was chosen)
            DateConnect.Matching.PlaceResult? place = LocationHelpers.GetSelected(comboBoxLocation);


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
                textBoxName.BackColor = errorColour;
                textBoxName.Focus();
                return;
            }

            if (username.Length < 3 || username.Length > 50)
            {
                labelMessage.Text = "Username must contain 3 to 50 characters.";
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


            if (place == null)
            {
                labelMessage.Text = "Please enter your location.";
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
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    bool usernameExists = databaseContext.UserAccounts
                        .Any(userAccount => userAccount.Username == username);

                    if (usernameExists)
                    {
                        labelMessage.Text = "Username already exists.";
                        textBoxUsername.BackColor = errorColour;
                        return;
                    }

                    bool emailExists = databaseContext.UserAccounts
                        .Any(userAccount => userAccount.Email == email);

                    if (emailExists)
                    {
                        labelMessage.Text = "Email already exists.";
                        textBoxEmail.BackColor = errorColour;
                        return;
                    }

                    using (var transaction = databaseContext.Database.BeginTransaction())
                    {
                        try
                        {
                            string hashedPassword = PasswordHelper.HashPassword(password);

                            UserAccount newUserAccount = new UserAccount
                            {
                                Username = username,
                                Email = email,
                                Password = hashedPassword,
                                Role = "User",
                                RegisteredAt = DateTime.Now
                            };

                            databaseContext.UserAccounts.Add(newUserAccount);
                            databaseContext.SaveChanges();

                            int locationID = LocationHelpers.GetOrCreateLocationId(
                                databaseContext, place);

                            DatingProfile newProfile = new DatingProfile
                            {
                                Name = name,
                                Age = age,
                                Gender = gender,
                                Location = place.Display,
                                LocationID = locationID,
                                Interests = "",
                                Bio = "",
                                UserID = newUserAccount.UserID
                            };

                            databaseContext.Profiles.Add(newProfile);
                            databaseContext.SaveChanges();

                            transaction.Commit();

                            isClearingForm = true;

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
                isClearingForm = false;
                string errorMessage = ex.InnerException?.Message ?? ex.Message;
                labelMessage.Text = "Registration failed: " + errorMessage;
            }
        }

        private void RegisterForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                buttonRegister.PerformClick();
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
                if (text.Length < 3 || text.Length > 50)
                {
                    return "Username must contain 3 to 50 characters.";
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
            else if (field == comboBoxLocation)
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
