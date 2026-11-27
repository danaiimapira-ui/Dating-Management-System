using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace DateConnect
{
    public partial class LoginForm : Form
    
    {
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
            labelMessage.Text = "";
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
            // Hide the old error message when the user starts typing
            labelMessage.Text = "";
        }

        private void textBoxPassword_TextChanged(object sender, EventArgs e)
        {
            // Hide the old error message when the user starts typing
            labelMessage.Text = "";
        }

        private void labelRegisterPrompt_Click(object sender, EventArgs e)
        {
        }

        private void labelMessage_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void linkRegister_LinkClicked(
            object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegisterForm registerForm = new RegisterForm(this);
            registerForm.Show();
            this.Hide();
        }

        private void checkBoxLoginPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxLoginPassword.Checked)
            {
                textBoxPassword.UseSystemPasswordChar = false;
            }
            else
            {
                textBoxPassword.UseSystemPasswordChar = true;
            }
        }

        private void Subtitlelabel_Click(object sender, EventArgs e)
        {

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void labelPassword_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}