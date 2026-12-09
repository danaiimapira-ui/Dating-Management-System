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
    public partial class LoginForm : Form
    {
        private readonly Color normalBorderColor = Color.FromArgb(223, 197, 204);
        private readonly Color focusBorderColor = Color.FromArgb(139, 30, 63);

        private const int MaximumAttempts = 5;
        private int failedAttempts = 0;
        private DateTime lockedUntil = DateTime.MinValue;

        public LoginForm()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += LoginForm_KeyDown;
            this.Shown += LoginForm_Shown;
        }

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

        public void ClearLoginFields()
        {
            textBoxUsername.Clear();
            textBoxPassword.Clear();
            textBoxPassword.UseSystemPasswordChar = true;
            labelShowPassword.Invalidate();
        }

        private async void buttonLogin_Click(object sender, EventArgs e)
        {
            string usernameOrEmail = textBoxUsername.Text.Trim();
            string password = textBoxPassword.Text;

            if (usernameOrEmail == "" || password == "")
            {
                labelMessage.Text = "Please fill all fields.";
                return;
            }

            if (DateTime.Now < lockedUntil)
            {
                int secondsLeft = (int)Math.Ceiling((lockedUntil - DateTime.Now).TotalSeconds);
                labelMessage.Text = "Too many attempts. Try again in " + secondsLeft + " seconds.";
                return;
            }

            buttonLogin.Enabled = false;
            buttonLogin.Text = "Logging in...";

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    UserAccount? userAccount = await databaseContext.UserAccounts
                        .FirstOrDefaultAsync(account =>
                            account.Username == usernameOrEmail ||
                            account.Email == usernameOrEmail);

                    if (userAccount == null)
                    {
                        RecordFailedAttempt();
                        return;
                    }

                    bool isPasswordCorrect = await Task.Run(() =>
                        PasswordHelper.VerifyPassword(password, userAccount.Password));

                    if (!isPasswordCorrect)
                    {
                        RecordFailedAttempt();
                        return;
                    }

                    failedAttempts = 0;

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

                        ActivityLog logEntry = new ActivityLog();
                        logEntry.Username = userAccount.Username;
                        logEntry.Action = "Reactivated";
                        databaseContext.ActivityLogs.Add(logEntry);

                        await databaseContext.SaveChangesAsync();
                    }

                    labelMessage.Text = "";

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

        private void LoginForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                buttonLogin.PerformClick();
            }
        }

        private void textBoxUsername_TextChanged(object sender, EventArgs e)
        {
            labelMessage.Text = "";
        }

        private void textBoxPassword_TextChanged(object sender, EventArgs e)
        {
            labelMessage.Text = "";
        }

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

        private void labelForgotPassword_MouseEnter(object? sender, EventArgs e)
        {
            labelForgotPassword.Font = new Font(labelForgotPassword.Font, FontStyle.Bold | FontStyle.Underline);
        }

        private void labelForgotPassword_MouseLeave(object? sender, EventArgs e)
        {
            labelForgotPassword.Font = new Font(labelForgotPassword.Font, FontStyle.Bold);
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm(this);
            registerForm.Show();
            this.Hide();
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

        private void roundedPanelUsername_Click(object sender, EventArgs e)
        {
            textBoxUsername.Focus();
        }

        private void roundedPanelPassword_Click(object sender, EventArgs e)
        {
            textBoxPassword.Focus();
        }

        private void textBoxUsername_Enter(object sender, EventArgs e)
        {
            roundedPanelUsername.BorderColor = focusBorderColor;
        }

        private void textBoxUsername_Leave(object sender, EventArgs e)
        {
            roundedPanelUsername.BorderColor = normalBorderColor;
        }

        private void textBoxPassword_Enter(object sender, EventArgs e)
        {
            roundedPanelPassword.BorderColor = focusBorderColor;
        }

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