using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using DateConnect.Database;

namespace DateConnect
{
    public partial class DeleteAccountForm : Form
    {
        // Store the logged-in user's ID
        private int userID;

        // Indicates whether the account was permanently deleted
        public bool AccountDeleted { get; private set; } = false;

        public DeleteAccountForm(int userID)
        {
            InitializeComponent();

            // Save the logged-in user's ID
            this.userID = userID;
        }

        private void DeleteAccountForm_Load(object sender, EventArgs e)
        {

        }

        private void labelDeleteWarning_Click(object sender, EventArgs e)
        {

        }

        private void buttonConfirmDelete_Click(object sender, EventArgs e)
        {
            string currentPassword = textDeletePassword.Text;
            labelDeleteError.Visible = false;

            if (string.IsNullOrWhiteSpace(currentPassword))
            {
                labelDeleteError.Text = "Please enter your current password.";
                labelDeleteError.Visible = true;
                textDeletePassword.Focus();
                return;
            }

            try
            {
                // Create the database manager
                DatabaseManager db = new DatabaseManager();
                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    // Retrieve the user's stored password hash
                    string query = @"SELECT Password
                             FROM UserAccounts
                             WHERE UserID = @UserID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userID);

                        object result = command.ExecuteScalar();

                        // Check whether the account exists
                        if (result == null || result == DBNull.Value)
                        {
                            MessageBox.Show("Account not found.");
                            return;
                        }

                        string storedPassword = Convert.ToString(result) ?? "";

                        // Verify whether the entered password is correct
                        if (!PasswordHelper.VerifyPassword(currentPassword, storedPassword))
                        {
                            labelDeleteError.Text = "Incorrect password. Please try again.";
                            labelDeleteError.Visible = true;
                            textDeletePassword.Clear();
                            textDeletePassword.Focus();
                            return;
                        }

                        // Ask the user for final confirmation
                        DialogResult confirmation = MessageBox.Show(
                            "Are you sure you want to permanently delete your account?\n\n" +
                            "All your data including your profile and photo will be deleted.\n" +
                            "This action cannot be undone.",
                            "Confirm Account Deletion",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning,
                            MessageBoxDefaultButton.Button2
                        );

                        // Cancel deletion if the user selects No
                        if (confirmation != DialogResult.Yes)
                        {
                            // Close Delete Account form
                            // Return to Account Settings without deleting anything
                            this.Close();
                            return;
                        }

                        using (SqlTransaction transaction = connection.BeginTransaction())
                        {
                            try
                            {
                                string checkQuery = @"SELECT COUNT(*)
                                              FROM UserAccounts WITH (UPDLOCK, HOLDLOCK)
                                              WHERE UserID = @UserID
                                              AND Password = @StoredPassword";

                                using (SqlCommand checkCommand =
                                    new SqlCommand(checkQuery, connection, transaction))
                                {
                                    checkCommand.Parameters.AddWithValue("@UserID", userID);
                                    checkCommand.Parameters.AddWithValue("@StoredPassword", storedPassword);

                                    int accountCount = Convert.ToInt32(checkCommand.ExecuteScalar());

                                    if (accountCount != 1)
                                    {
                                        transaction.Rollback();
                                        MessageBox.Show(
                                            "Account information has changed. Please try again.");
                                        return;
                                    }
                                }

                                // Delete the user's messages 
                                string deleteMessagesQuery =
                                    "DELETE FROM Messages WHERE SenderID = @UserID OR ReceiverID = @UserID";

                                using (SqlCommand messagesCommand =
                                    new SqlCommand(deleteMessagesQuery, connection, transaction))
                                {
                                    messagesCommand.Parameters.AddWithValue("@UserID", userID);
                                    messagesCommand.ExecuteNonQuery();
                                }

                                // Delete the user's profile 
                                string deleteProfileQuery =
                                    "DELETE FROM Profiles WHERE UserID = @UserID";

                                using (SqlCommand profileCommand =
                                    new SqlCommand(deleteProfileQuery, connection, transaction))
                                {
                                    profileCommand.Parameters.AddWithValue("@UserID", userID);
                                    profileCommand.ExecuteNonQuery();
                                }

                                // Delete the user's account
                                string deleteAccountQuery =
                                    "DELETE FROM UserAccounts WHERE UserID = @UserID";

                                int rowsAffected;

                                using (SqlCommand accountCommand =
                                    new SqlCommand(deleteAccountQuery, connection, transaction))
                                {
                                    accountCommand.Parameters.AddWithValue("@UserID", userID);
                                    rowsAffected = accountCommand.ExecuteNonQuery();
                                }

                                if (rowsAffected != 1)
                                {
                                    transaction.Rollback();
                                    MessageBox.Show("Account deletion failed.");
                                    return;
                                }
                                transaction.Commit();
                            }
                            catch
                            {
                                transaction.Rollback();
                                throw;
                            }
                        }

                        AccountDeleted = true;
                        textDeletePassword.Clear();
                        MessageBox.Show(
                            "Account deleted successfully!",
                            "DateConnect",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Account deletion failed: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void buttonGoBackDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonCancelDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void checkBoxDeletePassword_CheckedChanged(object sender, EventArgs e)
        {
            // Show the password when the checkbox is checked
            if (checkBoxDeletePassword.Checked)
            {
                textDeletePassword.UseSystemPasswordChar = false;
            }
            else
            {
                // Hide the password when the checkbox is unchecked
                textDeletePassword.UseSystemPasswordChar = true;
            }
        }
    }
}
