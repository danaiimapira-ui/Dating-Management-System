using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace DateConnect
{
    public partial class DeactivateAccountForm : Form
    {
        private int userID;

        private Color normalBorderColor = Color.FromArgb(223, 197, 204);
        private Color focusBorderColor = Color.FromArgb(139, 30, 63);

        public bool AccountDeactivated { get; private set; } = false;

        public DeactivateAccountForm(int userID)
        {
            InitializeComponent();
            this.userID = userID;
        }

        private void buttonDeactivate_Click(object sender, EventArgs e)
        {
            string password = textBoxPassword.Text;

            if (password == "")
            {
                labelError.Text = "Please enter your password.";
                textBoxPassword.Focus();
                return;
            }

            try
            {
                DatabaseManager db = new DatabaseManager();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT Password FROM UserAccounts WHERE UserID = @UserID";
                    string storedPassword;

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userID);
                        storedPassword = command.ExecuteScalar()?.ToString() ?? "";
                    }

                    if (!PasswordHelper.VerifyPassword(password, storedPassword))
                    {
                        textBoxPassword.Clear();
                        labelError.Text = "Incorrect password.";
                        textBoxPassword.Focus();
                        return;
                    }

                    query = @"
                        UPDATE UserAccounts SET AccountStatus = 'Deactivated' WHERE UserID = @UserID;

                        INSERT INTO ActivityLog (Username, Action)
                        SELECT Username, 'Deactivated' FROM UserAccounts WHERE UserID = @UserID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userID);
                        command.ExecuteNonQuery();
                    }
                }

                AccountDeactivated = true;

                MessageBox.Show(
                    "Your account has been deactivated.\n\nLog in again any time to reactivate it.",
                    "Account deactivated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                labelError.Text = "Could not deactivate account: " + ex.Message;
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBoxPassword_TextChanged(object sender, EventArgs e)
        {
            labelError.Text = "";
        }

        private void textBoxPassword_Enter(object sender, EventArgs e)
        {
            roundedPanelPassword.BorderColor = focusBorderColor;
        }

        private void textBoxPassword_Leave(object sender, EventArgs e)
        {
            roundedPanelPassword.BorderColor = normalBorderColor;
        }

        private void roundedPanelPassword_Click(object sender, EventArgs e)
        {
            textBoxPassword.Focus();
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
    }
}