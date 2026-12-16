using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using DateConnect.Data;
using DateConnect.Models;
using DateConnect.Helpers;


namespace DateConnect
{
    // Allows users to permanently delete their account after password verification.
    public partial class DeleteAccountForm : Form
    {
        private int userID;

        private readonly Color normalBorderColor = Color.FromArgb(223, 197, 204);
        private readonly Color focusBorderColor = Color.FromArgb(139, 30, 63);

        // Tracks whether the account was successfully deleted.
        public bool AccountDeleted { get; private set; } = false;

        // Initialises the form with the current user's ID.
        public DeleteAccountForm(int userID)
        {
            InitializeComponent();
            this.userID = userID;
        }

        // Verifies the password and requests confirmation before deleting the account.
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
                    // Retrieves the current user's account from the database.
                    UserAccount? userAccount = databaseContext.UserAccounts
                        .FirstOrDefault(account => account.UserID == userID);

                    if (userAccount == null)
                    {
                        MessageBox.Show("Account not found.");
                        return;
                    }

                    string storedPassword = userAccount.Password;


                    // Verifies the entered password before allowing account deletion.
                    if (!PasswordHelper.VerifyPassword(currentPassword, storedPassword))
                    {
                        labelDeleteError.Text = "Incorrect password. Please try again.";
                        labelDeleteError.Visible = true;
                        textDeletePassword.Clear();
                        textDeletePassword.Focus();
                        return;
                    }

                    // Warns the user that account deletion is permanent.
                    DialogResult confirmation = MessageBox.Show(
                        "Are you sure you want to permanently delete your account?\n\n" +
                        "All your data including your profile and photo will be deleted.\n" +
                        "This action cannot be undone.",
                        "Confirm Account Deletion",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2
                    );

                    if (confirmation != DialogResult.Yes)
                    {
                        return;
                    }

                    // Ensures the account and related records are deleted together.
                    using (var transaction = databaseContext.Database.BeginTransaction())
                    {
                        try
                        {
                            // Checks that the account still exists and the password remains unchanged.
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

                            // Removes all messages sent or received by the user.
                            List<DateConnect.Models.Message> messagesToDelete =
                                databaseContext.Messages
                                    .Where(message =>
                                        message.SenderID == userID ||
                                        message.ReceiverID == userID)
                                    .ToList();

                            databaseContext.Messages.RemoveRange(messagesToDelete);

                            // Removes reports and block records involving the user.
                            databaseContext.Reports.RemoveRange(databaseContext.Reports
                                .Where(report => report.ReporterUserID == userID || report.ReportedUserID == userID));

                            databaseContext.BlockedUsers.RemoveRange(databaseContext.BlockedUsers
                                .Where(block => block.BlockerUserID == userID || block.BlockedUserID == userID));

                            // Removes the user's post likes, comments and game sessions.
                            databaseContext.PostLikes.RemoveRange(databaseContext.PostLikes
                                .Where(postLike => postLike.UserID == userID));

                            CommentHelper.RemoveUserComments(databaseContext, userID);

                            GameHelper.RemoveUserGames(databaseContext, userID);

                            // Removes match requests and notifications involving the user.
                            databaseContext.MatchRequests.RemoveRange(databaseContext.MatchRequests
                                .Where(request => request.SenderUserID == userID || request.ReceiverUserID == userID));

                            databaseContext.Notifications.RemoveRange(databaseContext.Notifications
                                .Where(notification => notification.UserID == userID || notification.RelatedUserID == userID));

                            // Retrieves the user's profile and removes its related data.
                            DatingProfile? profileToDelete = databaseContext.Profiles
                                .FirstOrDefault(profile => profile.UserID == userID);

                            if (profileToDelete != null)
                            {
                                // Removes the user's profile photos.
                                List<ProfilePhoto> profilePhotosToDelete =
                                    databaseContext.ProfilePhotos
                                        .Where(photo => photo.UserID == userID)
                                        .ToList();

                                databaseContext.ProfilePhotos.RemoveRange(profilePhotosToDelete);

                                // Removes mutual matches involving the user's profile.
                                List<Match> matchesToDelete = databaseContext.Matches
                                    .Where(match =>
                                        match.Profile1ID == profileToDelete.ProfileID ||
                                        match.Profile2ID == profileToDelete.ProfileID)
                                    .ToList();

                                databaseContext.Matches.RemoveRange(matchesToDelete);

                                // Removes like and dislike decisions involving the user.
                                List<LikeDislikeDecision> decisionsToDelete =
                                    databaseContext.MatchActions
                                        .Where(action =>
                                            action.UserID == userID ||
                                            action.TargetUserID == userID)
                                        .ToList();

                                databaseContext.MatchActions.RemoveRange(decisionsToDelete);

                                databaseContext.Profiles.Remove(profileToDelete);
                            }

                            // Records the account deletion in the activity log.
                            ActivityLog logEntry = new ActivityLog();
                            logEntry.Username = currentUserAccount.Username;
                            logEntry.Action = "Deleted";
                            databaseContext.ActivityLogs.Add(logEntry);

                            // Deletes the user account and commits the database changes.
                            databaseContext.UserAccounts.Remove(currentUserAccount);

                            databaseContext.SaveChanges();
                            transaction.Commit();
                        }
                        catch
                        {
                            // Rolls back the transaction if an error occurs.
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

        // Returns to the account settings.
        private void buttonGoBackDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Cancels the account deletion and closes the form.
        private void buttonCancelDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Clears the error message when the password is edited.
        private void textDeletePassword_TextChanged(object sender, EventArgs e)
        {
            labelDeleteError.Text = "";
        }

        // Highlights the password field when it receives focus.
        private void textDeletePassword_Enter(object sender, EventArgs e)
        {
            roundedPanelPassword.BorderColor = focusBorderColor;
        }

        // Restores the normal border colour when the password field loses focus.
        private void textDeletePassword_Leave(object sender, EventArgs e)
        {
            roundedPanelPassword.BorderColor = normalBorderColor;
        }

        // Focuses the password field when its surrounding panel is clicked.
        private void roundedPanelPassword_Click(object sender, EventArgs e)
        {
            textDeletePassword.Focus();
        }

        // Toggles password visibility and refreshes the icon.
        private void labelShowPassword_Click(object sender, EventArgs e)
        {
            textDeletePassword.UseSystemPasswordChar = !textDeletePassword.UseSystemPasswordChar;
            labelShowPassword.Invalidate();
        }

        // Draws a diagonal line across the icon when the password is hidden.
        private void labelShowPassword_Paint(object sender, PaintEventArgs e)
        {
            if (textDeletePassword.UseSystemPasswordChar)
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