using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace DateConnect
{
    public partial class LoginForm : Form
    {
        private Color normalBorderColor = Color.FromArgb(223, 197, 204);
        private Color focusBorderColor = Color.FromArgb(139, 30, 63);

        public LoginForm()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += LoginForm_KeyDown;
        }

        public void ClearLoginFields()
        {
            textBoxUsername.Clear();
            textBoxPassword.Clear();
            textBoxPassword.UseSystemPasswordChar = true;
            labelShowPassword.Invalidate();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string usernameOrEmail = textBoxUsername.Text.Trim();
            string password = textBoxPassword.Text;

            if (usernameOrEmail == "" || password == "")
            {
                labelMessage.Text =
                    "Please fill all fields.";
                return;
            }

            try
            {
                DatabaseManager db = new DatabaseManager();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();


                    string query = @"
                        SELECT UserID, Password, Role
                        FROM UserAccounts
                        WHERE Username = @Login OR Email = @Login";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Login", usernameOrEmail);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                labelMessage.Text = "Username or email does not exist.";
                                return;
                            }

                            // Retrieve the saved password hash from SQL Server
                            string storedPassword = reader["Password"].ToString() ?? "";

                            // Verify the entered password against the saved hash
                            bool isPasswordCorrect = PasswordHelper.VerifyPassword(
                                password,
                                storedPassword
                            );

                            // Check whether the password is correct
                            if (!isPasswordCorrect)
                            {
                                labelMessage.Text = "Incorrect password.";
                                return;
                            }

                            labelMessage.Text = "Login successful!";

                            int userID = Convert.ToInt32(reader["UserID"]);

                            string role = reader["Role"].ToString() ?? "User";

                            reader.Close();

                            if (role == "Admin")
                            {
                                AdminDashboardForm adminDashboardForm = new AdminDashboardForm(this);
                                adminDashboardForm.Show();
                            }
                            else
                            {
                                MainForm mainForm = new MainForm(userID, this);
                                mainForm.Show();
                            }

                            this.Hide();
                        }
                    }
                }
            }
            catch
            {
                labelMessage.Text = "Login failed. Please try again.";
            }
        }

        private void LoginForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                buttonLogin.PerformClick();
            }
        }

        private void textBoxUsername_TextChanged(object sender, EventArgs e)
        {
            labelMessage.Text = "";
        }

        private void textBoxPassword_TextChanged(object sender, EventArgs e)
        {
            labelMessage.Text = "";
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm(this);
            registerForm.Show();
            this.Hide();
        }

        private void labelShowPassword_Click(object sender, EventArgs e)
        {
            textBoxPassword.UseSystemPasswordChar = !textBoxPassword.UseSystemPasswordChar;
            labelShowPassword.Invalidate();
        }

        private void labelShowPassword_Paint(object sender, PaintEventArgs e)
        {
            if (textBoxPassword.UseSystemPasswordChar)
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                using (Pen linePen = new Pen(labelShowPassword.ForeColor, 2))
                {
                    e.Graphics.DrawLine(linePen, 7, 6, labelShowPassword.Width - 7, labelShowPassword.Height - 6);
                }
            }
        }

        private void roundedPanelUsername_Click(object sender, EventArgs e)
        {
            textBoxUsername.Focus();
        }

        private void roundedPanelPassword_Click(object sender, EventArgs e)
        {
            textBoxPassword.Focus();
        }

        private void textBoxUsername_Enter(object sender, EventArgs e)
        {
            roundedPanelUsername.BorderColor = focusBorderColor;
        }

        private void textBoxUsername_Leave(object sender, EventArgs e)
        {
            roundedPanelUsername.BorderColor = normalBorderColor;
        }

        private void textBoxPassword_Enter(object sender, EventArgs e)
        {
            roundedPanelPassword.BorderColor = focusBorderColor;
        }

        private void textBoxPassword_Leave(object sender, EventArgs e)
        {
            roundedPanelPassword.BorderColor = normalBorderColor;
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void labelSubtitle_Click(object sender, EventArgs e)
        {

        }
    }
}