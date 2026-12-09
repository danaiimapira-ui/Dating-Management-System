using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DateConnect.Matching;
using DateConnect.Data;
using DateConnect.Models;
using DateConnect.Helpers;

namespace DateConnect
{
    public partial class RegisterForm : Form
    {
        private ComboBox comboBoxLocation = new ComboBox();

        public RegisterForm(LoginForm loginForm)
        {
            InitializeComponent();
            this.loginForm = loginForm;
            this.KeyPreview = true;
            this.KeyDown += RegisterForm_KeyDown;

            Control locationParent = textBoxLocation.Parent ?? this;
            comboBoxLocation.Location = textBoxLocation.Location;
            comboBoxLocation.Width = textBoxLocation.Width;
            comboBoxLocation.Font = textBoxLocation.Font;
            comboBoxLocation.Anchor = textBoxLocation.Anchor;
            comboBoxLocation.TabIndex = textBoxLocation.TabIndex;
            textBoxLocation.Visible = false;
            locationParent.Controls.Add(comboBoxLocation);
            LocationHelpers.Attach(comboBoxLocation, LocationHelpers.CreateService());

            comboBoxLocation.FlatStyle = FlatStyle.Flat;
            comboBoxLocation.BackColor = Color.White;
            comboBoxLocation.Enter += InputField_Enter;
            comboBoxLocation.Leave += InputField_Leave;
            comboBoxLocation.BackColorChanged += InputField_BackColorChanged;

            this.ActiveControl = textBoxName;

            textBoxName.TextChanged += RegisterField_Changed;
            textBoxUsername.TextChanged += RegisterField_Changed;
            textBoxPassword.TextChanged += RegisterField_Changed;
            textBoxConfirmPassword.TextChanged += RegisterField_Changed;
            textBoxEmail.TextChanged += RegisterField_Changed;
            textBoxAge.TextChanged += RegisterField_Changed;
            comboBoxGender.TextChanged += RegisterField_Changed;
            comboBoxLocation.TextChanged += RegisterField_Changed;
        }

        private readonly LoginForm loginForm;
        private readonly Color errorColour = Color.FromArgb(253, 226, 226);
        private bool isClearingForm = false;

        private readonly Color normalBorderColor = Color.FromArgb(223, 197, 204);
        private readonly Color focusBorderColor = Color.FromArgb(139, 30, 63);

        private async void buttonRegister_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text.Trim();
            string username = textBoxUsername.Text.Trim();
            string password = textBoxPassword.Text;
            string confirmPassword = textBoxConfirmPassword.Text;
            string email = textBoxEmail.Text.Trim();
            string ageText = textBoxAge.Text.Trim();
            string gender = comboBoxGender.Text.Trim();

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

            buttonRegister.Enabled = false;
            buttonRegister.Text = "Creating account...";

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    bool usernameExists = await databaseContext.UserAccounts
                        .AnyAsync(userAccount => userAccount.Username == username);

                    if (usernameExists)
                    {
                        labelMessage.Text = "Username already exists.";
                        textBoxUsername.BackColor = errorColour;
                        return;
                    }

                    bool emailExists = await databaseContext.UserAccounts
                        .AnyAsync(userAccount => userAccount.Email == email);

                    if (emailExists)
                    {
                        labelMessage.Text = "Email already exists.";
                        textBoxEmail.BackColor = errorColour;
                        return;
                    }

                    string hashedPassword = await Task.Run(() => PasswordHelper.HashPassword(password));

                    using (var transaction = await databaseContext.Database.BeginTransactionAsync())
                    {
                        try
                        {
                            UserAccount newUserAccount = new UserAccount
                            {
                                Username = username,
                                Email = email,
                                Password = hashedPassword,
                                Role = "User",
                                RegisteredAt = DateTime.Now
                            };

                            databaseContext.UserAccounts.Add(newUserAccount);
                            await databaseContext.SaveChangesAsync();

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

                            ActivityLog logEntry = new ActivityLog();
                            logEntry.Username = username;
                            logEntry.Action = "Registered";
                            databaseContext.ActivityLogs.Add(logEntry);

                            await databaseContext.SaveChangesAsync();

                            await transaction.CommitAsync();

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
            finally
            {
                buttonRegister.Enabled = true;
                buttonRegister.Text = "Register";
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

        private void labelShowPassword_Click(object sender, EventArgs e)
        {
            textBoxPassword.UseSystemPasswordChar = !textBoxPassword.UseSystemPasswordChar;
            labelShowPassword.Invalidate();
        }

        private void labelShowConfirmPassword_Click(object sender, EventArgs e)
        {
            textBoxConfirmPassword.UseSystemPasswordChar = !textBoxConfirmPassword.UseSystemPasswordChar;
            labelShowConfirmPassword.Invalidate();
        }

        private void labelShowPassword_Paint(object sender, PaintEventArgs e)
        {
            if (textBoxPassword.UseSystemPasswordChar)
            {
                DrawEyeLine(e.Graphics, labelShowPassword);
            }
        }

        private void labelShowConfirmPassword_Paint(object sender, PaintEventArgs e)
        {
            if (textBoxConfirmPassword.UseSystemPasswordChar)
            {
                DrawEyeLine(e.Graphics, labelShowConfirmPassword);
            }
        }

        private void DrawEyeLine(Graphics graphics, Label eyeLabel)
        {
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (Pen linePen = new Pen(eyeLabel.ForeColor, 2))
            {
                graphics.DrawLine(linePen, 7, 6, eyeLabel.Width - 7, eyeLabel.Height - 6);
            }
        }

        private void comboBoxGender_SelectedIndexChanged(object? sender, EventArgs e)
        {
            labelGenderPlaceholder.Visible = comboBoxGender.SelectedIndex == -1;
        }

        private void labelGenderPlaceholder_Click(object? sender, EventArgs e)
        {
            comboBoxGender.Focus();
            comboBoxGender.DroppedDown = true;
        }

        private void InputBox_Click(object? sender, EventArgs e)
        {
            if (sender is RoundedPanel box)
            {
                foreach (Control child in box.Controls)
                {
                    if ((child is TextBox || child is ComboBox) && child.Visible)
                    {
                        child.Focus();
                        return;
                    }
                }
            }
        }

        private void InputField_Enter(object? sender, EventArgs e)
        {
            if (sender is Control field && field.Parent is RoundedPanel box)
            {
                box.BorderColor = focusBorderColor;
            }
        }

        private void InputField_Leave(object? sender, EventArgs e)
        {
            if (sender is Control field && field.Parent is RoundedPanel box)
            {
                box.BorderColor = normalBorderColor;
            }
        }

        private void InputField_BackColorChanged(object? sender, EventArgs e)
        {
            if (sender is Control field && field.Parent is RoundedPanel box)
            {
                box.BackColor = field.BackColor;

                foreach (Control child in box.Controls)
                {
                    child.BackColor = field.BackColor;
                }

                box.Invalidate();
            }
        }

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