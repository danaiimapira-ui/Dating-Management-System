using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DateConnect.Data;
using DateConnect.Helpers;
using DateConnect.Models;

namespace DateConnect
{
    // Allows users to deactivate their account after verifying their password.
    public partial class DeactivateAccountForm : Form
    {
        private int userID;

        private Color normalBorderColor = Color.FromArgb(223, 197, 204);
        private Color focusBorderColor = Color.FromArgb(139, 30, 63);

        // Tracks whether the account was successfully deactivated.
        public bool AccountDeactivated { get; private set; } = false;

        // Initialises the form with the current user's ID.
        public DeactivateAccountForm(int userID)
        {
            InitializeComponent();
            this.userID = userID;
        }

        // Validates the password and deactivates the user's account.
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
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    // Retrieves the current user's account from the database.
                    UserAccount? userAccount = databaseContext.UserAccounts
                        .FirstOrDefault(account => account.UserID == userID);

                    if (userAccount == null)
                    {
                        labelError.Text = "Account not found.";
                        return;
                    }

                    // Verifies the entered password before allowing deactivation.
                    if (!PasswordHelper.VerifyPassword(password, userAccount.Password))
                    {
                        textBoxPassword.Clear();
                        labelError.Text = "Incorrect password.";
                        textBoxPassword.Focus();
                        return;
                    }

                    userAccount.AccountStatus = "Deactivated";

                    // Records the account deactivation in the activity log.
                    ActivityLog logEntry = new ActivityLog();
                    logEntry.Username = userAccount.Username;
                    logEntry.Action = "Deactivated";
                    databaseContext.ActivityLogs.Add(logEntry);

                    databaseContext.SaveChanges();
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

        // Cancels the deactivation and closes the form.
        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Returns to the account settings.
        private void buttonGoBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Clears the error message when the password is edited.
        private void textBoxPassword_TextChanged(object sender, EventArgs e)
        {
            labelError.Text = "";
        }

        // Highlights the password field when it receives focus.
        private void textBoxPassword_Enter(object sender, EventArgs e)
        {
            roundedPanelPassword.BorderColor = focusBorderColor;
        }

        // Restores the normal border colour when the password field loses focus.
        private void textBoxPassword_Leave(object sender, EventArgs e)
        {
            roundedPanelPassword.BorderColor = normalBorderColor;
        }

        // Focuses the password field when its surrounding panel is clicked.
        private void roundedPanelPassword_Click(object sender, EventArgs e)
        {
            textBoxPassword.Focus();
        }

        // Toggles password visibility and refreshes the icon.
        private void labelShowPassword_Click(object sender, EventArgs e)
        {
            textBoxPassword.UseSystemPasswordChar = !textBoxPassword.UseSystemPasswordChar;
            labelShowPassword.Invalidate();
        }

        // Draws a diagonal line across the icon when the password is hidden.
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