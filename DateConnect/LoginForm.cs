using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using DateConnect.Database;

namespace DateConnect
{
    public partial class LoginForm : Form
    {
        private List<FloatingHeart> hearts = new List<FloatingHeart>();
        private Random random = new Random();

        public LoginForm()
        {
            InitializeComponent();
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
                    "Please enter your username or email and password.";
                return;
            }

            try
            {
                DatabaseManager db = new DatabaseManager();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();


                    string query = @"
                        SELECT UserID, Password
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

                            reader.Close();

                            MainForm mainForm = new MainForm(userID, this);
                            mainForm.Show();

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

        private void panelPicture2_Paint(object sender, PaintEventArgs e)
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

        private void Subtitlelabel_Click(object sender, EventArgs e)
        {

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void timerHearts_Tick(object sender, EventArgs e)
        {
            if (hearts.Count < 10 && random.Next(0, 12) == 0)
            {
                FloatingHeart heart = new FloatingHeart();
                heart.X = random.Next(10, panelPicture2.Width - 30);
                heart.Y = panelPicture2.Height;
                heart.Speed = 0.5f + random.Next(0, 15) / 10f;
                heart.Size = random.Next(10, 15);
                hearts.Add(heart);
            }
            foreach (FloatingHeart heart in hearts)
            {
                heart.Y = heart.Y - heart.Speed;
            }
            hearts.RemoveAll(heart => heart.Y < -30);
            panelPicture2.Invalidate(true);
        }
    }
}