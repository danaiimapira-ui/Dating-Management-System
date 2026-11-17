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

        private Color errorColour = Color.FromArgb(253, 226, 226);  

        public ChangePasswordForm(int userID)
        {
            InitializeComponent();
            this.userID = userID;

            textCurrentPassword.TextChanged += textCurrentPassword_TextChanged;   // NEW
            textCurrentPassword.Leave += textCurrentPassword_Leave;               // NEW
            textNewPassword.TextChanged += NewPasswordField_Changed;              // NEW
            textConfirmNewPassword.TextChanged += NewPasswordField_Changed;       // NEW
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
            labelErrorMessage.Text = "";         
            labelErrorMessage.Visible = false;

            // Check whether the current password is empty
            if (string.IsNullOrWhiteSpace(textCurrentPassword.Text))
            {
                labelErrorMessage.Text = "Please enter your current password.";
                labelErrorMessage.Visible = true;
                textCurrentPassword.BackColor = errorColour;
                textCurrentPassword.Focus();
                return;
            }

            // Check whether the new password is empty
            if (string.IsNullOrWhiteSpace(textNewPassword.Text))
            {
                labelErrorMessage.Text = "Please enter a new password.";   
                labelErrorMessage.Visible = true;                          
                textNewPassword.BackColor = errorColour;
                return;
            }

            // Check whether the confirmation password is empty
            if (string.IsNullOrWhiteSpace(textConfirmNewPassword.Text))
            {
                labelErrorMessage.Text = "Please confirm your new password.";   
                labelErrorMessage.Visible = true;                               
                textConfirmNewPassword.BackColor = errorColour;
                textConfirmNewPassword.Focus();
                return;
            }

            // Check whether the new passwords match
            if (textNewPassword.Text != textConfirmNewPassword.Text)
            {
                labelErrorMessage.Text = "New passwords do not match.";  
                labelErrorMessage.Visible = true;                         
                textConfirmNewPassword.BackColor = errorColour;

                textConfirmNewPassword.Clear();

                textConfirmNewPassword.Focus();

                return;
            }

            // Get the new password entered by the user
            string newPassword = textNewPassword.Text;

            // Check that the new password meets the security requirements
            if (GetPasswordError(newPassword) != "")
            {
                labelErrorMessage.Text = GetPasswordError(newPassword);
                labelErrorMessage.Visible = true;
                textNewPassword.BackColor = errorColour;

                textNewPassword.Focus();
                return;
            }

            // Check that the new password is different from the current password
            if (textCurrentPassword.Text == newPassword)
            {
                labelErrorMessage.Text = "Your new password must be different from your current password.";
                labelErrorMessage.Visible = true;
                textNewPassword.BackColor = errorColour;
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
                        labelErrorMessage.Text = "Wrong password.";
                        labelErrorMessage.Visible = true;
                        textCurrentPassword.BackColor = errorColour;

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

        private void textCurrentPassword_Leave(object? sender, EventArgs e)
        {
            if (textCurrentPassword.Text == "")
            {
                return;
            }

            try
            {
                if (IsCurrentPasswordCorrect())
                {
                    ShowFieldResult(textCurrentPassword, "");
                }
                else
                {
                    ShowFieldResult(textCurrentPassword, "Wrong password.");
                }
            }
            catch (SqlException)
            {
                labelErrorMessage.Text = "Could not check your password. Please try again.";
                labelErrorMessage.Visible = true;
            }
        }

        private void textCurrentPassword_TextChanged(object? sender, EventArgs e)
        {
            ShowFieldResult(textCurrentPassword, "");
        }

        private void NewPasswordField_Changed(object? sender, EventArgs e)
        {
            if (sender == textNewPassword)
            {
                ShowFieldResult(textNewPassword, GetNewPasswordError());

                if (textConfirmNewPassword.Text != "")
                {
                    if (GetConfirmPasswordError() == "")
                    {
                        textConfirmNewPassword.BackColor = Color.White;
                    }
                    else
                    {
                        textConfirmNewPassword.BackColor = errorColour;
                    }
                }
            }
            else if (sender == textConfirmNewPassword)
            {
                ShowFieldResult(textConfirmNewPassword, GetConfirmPasswordError());
            }
        }

        private void ShowFieldResult(TextBox field, string error)
        {
            if (error == "")
            {
                field.BackColor = Color.White;
                labelErrorMessage.Text = "";
            }
            else
            {
                field.BackColor = errorColour;
                labelErrorMessage.Text = error;
                labelErrorMessage.Visible = true;
            }
        }

        private string GetNewPasswordError()
        {
            string error = GetPasswordError(textNewPassword.Text);

            if (error != "")
            {
                return error;
            }

            if (textNewPassword.Text == textCurrentPassword.Text)
            {
                return "Your new password must be different from your current password.";
            }

            return "";
        }

        private string GetConfirmPasswordError()
        {
            if (textConfirmNewPassword.Text != textNewPassword.Text)
            {
                return "New passwords do not match.";
            }

            return "";
        }

        private bool IsCurrentPasswordCorrect()
        {
            DatabaseManager dbManager = new DatabaseManager();

            using (SqlConnection connection = dbManager.GetConnection())
            {
                connection.Open();

                string query = "SELECT Password FROM UserAccounts WHERE UserID = @UserID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        return false;
                    }

                    string storedPassword = result.ToString() ?? "";

                    return PasswordHelper.VerifyPassword(textCurrentPassword.Text, storedPassword);
                }
            }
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

