using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DateConnect.Data;
using DateConnect.Helpers;
using DateConnect.Models;
using Microsoft.EntityFrameworkCore;

namespace DateConnect
{
    // Manages user authentication, account reactivation and role-based navigation.
    public partial class LoginForm : Form
    {
        private readonly Color normalBorderColor = Color.FromArgb(223, 197, 204);
        private readonly Color focusBorderColor = Color.FromArgb(139, 30, 63);

        // Tracks failed login attempts and the temporary lockout period.
        private const int MaximumAttempts = 5;
        private int failedAttempts = 0;
        private DateTime lockedUntil = DateTime.MinValue;

        // Initialises the login form and registers keyboard and form events.
        public LoginForm()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += LoginForm_KeyDown;
            this.Shown += LoginForm_Shown;
        }

        // Runs an initial database query in the background when the form opens.
        private async void LoginForm_Shown(object? sender, EventArgs e)
        {
            await Task.Run(() =>
            {
                try
                {
                    using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                    {
                        databaseContext.UserAccounts.Any();
                    }
                }
                catch
                {
                }
            });
        }

        // Clears the login fields and restores password masking.
        public void ClearLoginFields()
        {
            textBoxUsername.Clear();
            textBoxPassword.Clear();
            textBoxPassword.UseSystemPasswordChar = true;
            labelShowPassword.Invalidate();
        }

        // Validates login credentials and opens the appropriate form based on the user's role.
        private async void buttonLogin_Click(object sender, EventArgs e)
        {
            string usernameOrEmail = textBoxUsername.Text.Trim();
            string password = textBoxPassword.Text;

            if (usernameOrEmail == "" || password == "")
            {
                labelMessage.Text = "Please fill all fields.";
                return;
            }

            // Prevents further login attempts until the temporary lockout expires.
            if (DateTime.Now < lockedUntil)
            {
                int secondsLeft = (int)Math.Ceiling((lockedUntil - DateTime.Now).TotalSeconds);
                labelMessage.Text = "Too many attempts. Try again in " + secondsLeft + " seconds.";
                return;
            }

            // Prevents repeated submissions while login is in progress.
            buttonLogin.Enabled = false;
            buttonLogin.Text = "Logging in...";

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    // Searches for an account using the entered username or email.
                    UserAccount? userAccount = await databaseContext.UserAccounts
                        .FirstOrDefaultAsync(account =>
                            account.Username == usernameOrEmail ||
                            account.Email == usernameOrEmail);

                    if (userAccount == null)
                    {
                        RecordFailedAttempt();
                        return;
                    }

                    // Verifies the entered password against the stored password hash.
                    bool isPasswordCorrect = await Task.Run(() =>
                        PasswordHelper.VerifyPassword(password, userAccount.Password));

                    if (!isPasswordCorrect)
                    {
                        RecordFailedAttempt();
                        return;
                    }

                    failedAttempts = 0;

                    // Prevents banned users from accessing the application.
                    if (userAccount.AccountStatus == "Banned")
                    {
                        labelMessage.Text = "This account has been banned.";
                        MessageBox.Show(
                            "This account has been banned for breaking the community rules.",
                            "Account banned",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        return;
                    }

                    // Asks users with deactivated accounts whether they want to reactivate them.
                    if (userAccount.AccountStatus == "Deactivated")
                    {
                        DialogResult answer = MessageBox.Show(
                            "Welcome back! Your account is deactivated.\n\nDo you want to reactivate it and log in?",
                            "Reactivate account",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (answer == DialogResult.No)
                        {
                            labelMessage.Text = "Your account is still deactivated.";
                            return;
                        }

                        userAccount.AccountStatus = "Active";

                        // Records the account reactivation in the activity log.
                        ActivityLog logEntry = new ActivityLog();
                        logEntry.Username = userAccount.Username;
                        logEntry.Action = "Reactivated";
                        databaseContext.ActivityLogs.Add(logEntry);

                        await databaseContext.SaveChangesAsync();
                    }

                    labelMessage.Text = "";

                    // Opens the admin dashboard or main form according to the user's role.
                    if (userAccount.Role == "Admin")
                    {
                        AdminDashboardForm adminDashboardForm = new AdminDashboardForm(userAccount.UserID, this);
                        adminDashboardForm.Show();
                    }
                    else
                    {
                        MainForm mainForm = new MainForm(userAccount.UserID, this);
                        mainForm.Show();
                    }

                    this.Hide();
                }
            }
            catch
            {
                labelMessage.Text = "Login failed. Please try again.";
            }
            finally
            {
                buttonLogin.Enabled = true;
                buttonLogin.Text = "Log in";
            }
        }

        // Temporarily blocks login attempts for one minute after five failed attempts.
        private void RecordFailedAttempt()
        {
            failedAttempts++;

            if (failedAttempts >= MaximumAttempts)
            {
                failedAttempts = 0;
                lockedUntil = DateTime.Now.AddMinutes(1);
                labelMessage.Text = "Too many attempts. Please wait 1 minute.";
            }
            else
            {
                labelMessage.Text = "Incorrect username or password.";
            }
        }

        // Submits the login form when the Enter key is pressed.
        private void LoginForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                buttonLogin.PerformClick();
            }
        }

        // Clears the error message when the username or email is edited.
        private void textBoxUsername_TextChanged(object sender, EventArgs e)
        {
            labelMessage.Text = "";
        }

        // Clears the error message when the password is edited.
        private void textBoxPassword_TextChanged(object sender, EventArgs e)
        {
            labelMessage.Text = "";
        }

        // Opens the password reset form and resets login attempts after a successful reset.
        private void labelForgotPassword_Click(object? sender, EventArgs e)
        {
            using (ForgotPasswordForm forgotPasswordForm = new ForgotPasswordForm(textBoxUsername.Text.Trim()))
            {
                if (forgotPasswordForm.ShowDialog(this) == DialogResult.OK)
                {
                    textBoxUsername.Text = forgotPasswordForm.ResetUsername;
                    textBoxPassword.Clear();
                    failedAttempts = 0;
                    lockedUntil = DateTime.MinValue;
                    labelMessage.Text = "";
                    textBoxPassword.Focus();
                }
            }
        }

        // Underlines the Forgot Password label when the mouse hovers over it.
        private void labelForgotPassword_MouseEnter(object? sender, EventArgs e)
        {
            labelForgotPassword.Font = new Font(labelForgotPassword.Font, FontStyle.Bold | FontStyle.Underline);
        }

        // Removes the underline when the mouse leaves the label.
        private void labelForgotPassword_MouseLeave(object? sender, EventArgs e)
        {
            labelForgotPassword.Font = new Font(labelForgotPassword.Font, FontStyle.Bold);
        }

        // Opens the registration form and hides the login form.
        private void buttonRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm(this);
            registerForm.Show();
            this.Hide();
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

        // Focuses the username field when its surrounding panel is clicked.
        private void roundedPanelUsername_Click(object sender, EventArgs e)
        {
            textBoxUsername.Focus();
        }

        // Focuses the password field when its surrounding panel is clicked.
        private void roundedPanelPassword_Click(object sender, EventArgs e)
        {
            textBoxPassword.Focus();
        }

        // Highlights the username field when it receives focus.
        private void textBoxUsername_Enter(object sender, EventArgs e)
        {
            roundedPanelUsername.BorderColor = focusBorderColor;
        }

        // Restores the normal border colour when the username field loses focus.
        private void textBoxUsername_Leave(object sender, EventArgs e)
        {
            roundedPanelUsername.BorderColor = normalBorderColor;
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

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void labelSubtitle_Click(object sender, EventArgs e)
        {

        }
    }
}