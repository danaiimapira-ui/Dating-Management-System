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
    public partial class DeleteAccountForm : Form
    {
        // Store the logged-in user's ID
        private int userID;

        private readonly Color normalBorderColor = Color.FromArgb(223, 197, 204);
        private readonly Color focusBorderColor = Color.FromArgb(139, 30, 63);
        public bool AccountDeleted { get; private set; } = false;

        public DeleteAccountForm(int userID)
        {
            InitializeComponent();

            // Save the logged-in user's ID
            this.userID = userID;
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
                    UserAccount? userAccount = databaseContext.UserAccounts
                        .FirstOrDefault(account => account.UserID == userID);

                    if (userAccount == null)
                    {
                        MessageBox.Show("Account not found.");
                        return;
                    }

                    string storedPassword = userAccount.Password;

                    if (!PasswordHelper.VerifyPassword(currentPassword, storedPassword))
                    {
                        labelDeleteError.Text = "Incorrect password. Please try again.";
                        labelDeleteError.Visible = true;
                        textDeletePassword.Clear();
                        textDeletePassword.Focus();
                        return;
                    }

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

                    using (var transaction = databaseContext.Database.BeginTransaction())
                    {
                        try
                        {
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

                            databaseContext.Reports.RemoveRange(databaseContext.Reports
                                .Where(report => report.ReporterUserID == userID || report.ReportedUserID == userID));

                            databaseContext.BlockedUsers.RemoveRange(databaseContext.BlockedUsers
                                .Where(block => block.BlockerUserID == userID || block.BlockedUserID == userID));

                            databaseContext.PostLikes.RemoveRange(databaseContext.PostLikes
                                .Where(postLike => postLike.UserID == userID));

                            CommentHelper.RemoveUserComments(databaseContext, userID);

                            GameHelper.RemoveUserGames(databaseContext, userID);

                            databaseContext.MatchRequests.RemoveRange(databaseContext.MatchRequests
                                .Where(request => request.SenderUserID == userID || request.ReceiverUserID == userID));

                            databaseContext.Notifications.RemoveRange(databaseContext.Notifications
                                .Where(notification => notification.UserID == userID || notification.RelatedUserID == userID));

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

                                List<LikeDislikeDecision> decisionsToDelete =
                                    databaseContext.MatchActions
                                        .Where(action =>
                                            action.UserID == userID ||
                                            action.TargetUserID == userID)
                                        .ToList();

                                databaseContext.MatchActions.RemoveRange(decisionsToDelete);

                                databaseContext.Profiles.Remove(profileToDelete);
                            }

                            ActivityLog logEntry = new ActivityLog();
                            logEntry.Username = currentUserAccount.Username;
                            logEntry.Action = "Deleted";
                            databaseContext.ActivityLogs.Add(logEntry);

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

        private void textDeletePassword_TextChanged(object sender, EventArgs e)
        {
            labelDeleteError.Text = "";
        }

        private void textDeletePassword_Enter(object sender, EventArgs e)
        {
            roundedPanelPassword.BorderColor = focusBorderColor;
        }

        private void textDeletePassword_Leave(object sender, EventArgs e)
        {
            roundedPanelPassword.BorderColor = normalBorderColor;
        }

        private void roundedPanelPassword_Click(object sender, EventArgs e)
        {
            textDeletePassword.Focus();
        }

        private void labelShowPassword_Click(object sender, EventArgs e)
        {
            textDeletePassword.UseSystemPasswordChar = !textDeletePassword.UseSystemPasswordChar;
            labelShowPassword.Invalidate();
        }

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