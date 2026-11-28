using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using DateConnect.Data;
using DateConnect.Models;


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
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    // Retrieve the user's stored password hash
                    UserAccount? userAccount = databaseContext.UserAccounts
                        .FirstOrDefault(account => account.UserID == userID);

                    // Check whether the account exists
                    if (userAccount == null)
                    {
                        MessageBox.Show("Account not found.");
                        return;
                    }

                    string storedPassword = userAccount.Password;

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

                    using (var transaction = databaseContext.Database.BeginTransaction())
                    {
                        try
                        {
                            // Check whether the account password has changed
                            databaseContext.ChangeTracker.Clear();

                            UserAccount? currentUserAccount = databaseContext.UserAccounts
                                .FirstOrDefault(account =>
                                    account.UserID == userID &&
                                    account.Password == storedPassword);

                            if (currentUserAccount == null)
                            {
                                transaction.Rollback();
                                MessageBox.Show(
                                    "Account information has changed. Please try again.");
                                return;
                            }

                            // Delete the user's messages
                            List<DateConnect.Models.Message> messagesToDelete =
                                databaseContext.Messages
                                    .Where(message =>
                                        message.SenderID == userID ||
                                        message.ReceiverID == userID)
                                    .ToList();

                            databaseContext.Messages.RemoveRange(messagesToDelete);

                            // Delete the user's profile and related data
                            DatingProfile? profileToDelete = databaseContext.Profiles
                                .FirstOrDefault(profile => profile.UserID == userID);

                            if (profileToDelete != null)
                            {
                                // Delete the user's profile photos
                                List<ProfilePhoto> profilePhotosToDelete =
                                    databaseContext.ProfilePhotos
                                        .Where(photo => photo.UserID == userID)
                                        .ToList();

                                databaseContext.ProfilePhotos.RemoveRange(profilePhotosToDelete);

                                // Delete matches involving the user's profile
                                List<Match> matchesToDelete = databaseContext.Matches
                                    .Where(match =>
                                        match.Profile1ID == profileToDelete.ProfileID ||
                                        match.Profile2ID == profileToDelete.ProfileID)
                                    .ToList();

                                databaseContext.Matches.RemoveRange(matchesToDelete);

                                // Delete the user's matching decisions
                                List<LikeDislikeDecision> decisionsToDelete =
                                    databaseContext.MatchActions
                                        .Where(action =>
                                            action.UserID == userID ||
                                            action.TargetUserID == userID)
                                        .ToList();

                                databaseContext.MatchActions.RemoveRange(decisionsToDelete);

                                databaseContext.Profiles.Remove(profileToDelete);
                            }

                            // Delete the user's account
                            databaseContext.UserAccounts.Remove(currentUserAccount);

                            databaseContext.SaveChanges();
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
