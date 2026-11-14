using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using Microsoft.Data.SqlClient;
using DateConnect.Database;

namespace DateConnect
{
    public partial class ChangePasswordForm : Form
    {
        private int userID;
        public ChangePasswordForm(int userID)
        {
            InitializeComponent();
            this.userID = userID;
        }

        private void buttonGoBackChangePassword_Click(object sender, EventArgs e)
        {
            // Ask the user to confirm before leaving
            DialogResult result = MessageBox.Show(
                "Are you sure you want to go back? Any unsaved changes will be lost.",
                "Cancel Password Change",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question
            );

            // Only return to Account Settings if the user clicks OK
            if (result == DialogResult.OK)
            {
                this.Close();
            }
        }

        private void buttonSaveNewPassword_Click(object sender, EventArgs e)
        {
            // Hide any previous validation error
            labelChangePasswordError.Text = "";
            labelChangePasswordError.Visible = false;

            // Check whether the current password is empty
            if (string.IsNullOrWhiteSpace(textCurrentPassword.Text))
            {
                labelChangePasswordError.Text = "Please enter your current password.";
                labelChangePasswordError.Visible = true;

                textCurrentPassword.Focus();
                return;
            }

            // Check whether the new password is empty
            if (string.IsNullOrWhiteSpace(textNewPassword.Text))
            {
                labelChangePasswordError.Text = "Please enter a new password.";
                labelChangePasswordError.Visible = true;

                textNewPassword.Focus();
                return;
            }

            // Check whether the confirmation password is empty
            if (string.IsNullOrWhiteSpace(textConfirmNewPassword.Text))
            {
                labelChangePasswordError.Text = "Please confirm your new password.";
                labelChangePasswordError.Visible = true;

                textConfirmNewPassword.Focus();
                return;
            }

            // Check whether the new passwords match
            if (textNewPassword.Text != textConfirmNewPassword.Text)
            {
                labelChangePasswordError.Text = "New passwords do not match.";
                labelChangePasswordError.Visible = true;

                textConfirmNewPassword.Clear();

                textConfirmNewPassword.Focus();

                return;
            }

            // Get the new password entered by the user
            string newPassword = textNewPassword.Text;

            // Check that the new password meets the security requirements
            if (newPassword.Length < 6 ||
                !newPassword.Any(char.IsUpper) ||
                !newPassword.Any(char.IsLower) ||
                !newPassword.Any(char.IsDigit) ||
                !newPassword.Any(character => !char.IsLetterOrDigit(character)))
            {
                MessageBox.Show(
                    "Password must be at least 6 characters and contain an uppercase letter, a lowercase letter, a number, and a special character.",
                    "Weak Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                textNewPassword.Focus();
                return;
            }

            // Check that the new password is different from the current password
            if (textCurrentPassword.Text == newPassword)
            {
                MessageBox.Show(
                    "Your new password must be different from your current password.",
                    "Same Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                // Create an object of the DatabaseManager class
                DatabaseManager dbManager = new DatabaseManager();

                // Get the database connection using that object
                using (SqlConnection connection = dbManager.GetConnection())
                {
                    connection.Open();

                    // Retrieve the saved password hash for the logged-in user
                    string selectQuery =
                        "SELECT Password FROM UserAccounts WHERE UserID = @UserID";

                    string storedPassword;

                    using (SqlCommand command = new SqlCommand(selectQuery, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userID);

                        object result = command.ExecuteScalar();

                        // Check whether the account exists
                        if (result == null || result == DBNull.Value)
                        {
                            MessageBox.Show(
                                "Account not found.",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );
                            return;
                        }

                        storedPassword = result.ToString() ?? "";
                    }

                    // Verify that the current password is correct
                    bool isCurrentPasswordCorrect =
                        PasswordHelper.VerifyPassword(
                            textCurrentPassword.Text,
                            storedPassword
                        );

                    // Check whether the current password is incorrect
                    if (!isCurrentPasswordCorrect)
                    {
                        labelChangePasswordError.Text = "Incorrect current password. Please try again.";
                        labelChangePasswordError.Visible = true;

                        textCurrentPassword.Clear();

                        textCurrentPassword.Focus();

                        return;
                    }

                    // Hash the new password before saving it
                    string hashedNewPassword =
                        PasswordHelper.HashPassword(newPassword);

                    // Update the password in SQL Server
                    string updateQuery =
                        @"UPDATE UserAccounts
              SET Password = @NewPassword
              WHERE UserID = @UserID AND Password = @OldPassword";

                    using (SqlCommand command = new SqlCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@NewPassword", hashedNewPassword);
                        command.Parameters.AddWithValue("@UserID", userID);
                        command.Parameters.AddWithValue("@OldPassword", storedPassword);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected == 1)
                        {
                            MessageBox.Show(
                                "Password changed successfully!",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Your password could not be updated. Please try again.",
                                "Update Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                        }
                    }
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "A database error occurred. Please try again.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void checkBoxCurrentPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxCurrentPassword.Checked)
            {
                textCurrentPassword.UseSystemPasswordChar = false;
            }
            else
            {
                textCurrentPassword.UseSystemPasswordChar = true;
            }
        }

        private void checkBoxNewPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxNewPassword.Checked)
            {
                textNewPassword.UseSystemPasswordChar = false;
            }
            else
            {
                textNewPassword.UseSystemPasswordChar = true;
            }
        }

        private void checkBoxConfirmPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxConfirmPassword.Checked)
            {
                textConfirmNewPassword.UseSystemPasswordChar = false;
            }
            else
            {
                textConfirmNewPassword.UseSystemPasswordChar = true;
            }
        }

        private void ChangePasswordForm_Load(object sender, EventArgs e)
        {

        }

        private void labelConfirmNewPassword_Click(object sender, EventArgs e)
        {

        }

        private void panelOrangeCard_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

