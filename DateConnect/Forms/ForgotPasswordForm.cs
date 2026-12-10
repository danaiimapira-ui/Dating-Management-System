using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using DateConnect;
using DateConnect.Data;
using DateConnect.Helpers;
using DateConnect.Models;

namespace DateConnect
{
    public partial class ForgotPasswordForm : Form
    {
        private readonly Color normalBorderColour = Color.FromArgb(223, 197, 204);
        private readonly Color errorBorderColour = Color.FromArgb(200, 30, 30);
        private readonly Color requirementMetColour = Color.FromArgb(139, 30, 63);
        private readonly Color requirementNotMetColour = Color.FromArgb(70, 55, 62);

        private const int MaximumAttempts = 5;
        private int failedAttempts = 0;
        private DateTime lockedUntil = DateTime.MinValue;

        private int verifiedUserID = 0;

        public string ResetUsername { get; private set; } = "";

        public ForgotPasswordForm(string typedLogin)
        {
            InitializeComponent();

            if (typedLogin.Contains("@"))
            {
                textBoxEmail.Text = typedLogin;
            }
            else
            {
                textBoxUsername.Text = typedLogin;
            }

            textBoxUsername.TextChanged += VerifyField_Changed;
            textBoxEmail.TextChanged += VerifyField_Changed;
            textNewPassword.TextChanged += NewPasswordField_Changed;
            textConfirmNewPassword.TextChanged += NewPasswordField_Changed;

            UpdateRequirements("");
            ShowStep(1);
        }

        private void ShowStep(int step)
        {
            bool isFirstStep = step == 1;

            panelStepVerify.Visible = isFirstStep;
            panelStepInfo.Visible = isFirstStep;
            panelStepNewPassword.Visible = !isFirstStep;
            panelStepRequirements.Visible = !isFirstStep;

            if (isFirstStep)
            {
                labelSubtitle.Text = "Prove the account is yours to set a new password.";
                labelCardTitle.Text = "Verify your account";
                labelRequirementsTitle.Text = "How it works";
                AcceptButton = buttonContinue;
                ActiveControl = textBoxUsername.Text == "" ? textBoxUsername : textBoxEmail;
            }
            else
            {
                labelSubtitle.Text = "Choose a new password for @" + ResetUsername + ".";
                labelCardTitle.Text = "Password information";
                labelRequirementsTitle.Text = "Password requirements";
                AcceptButton = buttonSaveNewPassword;
                ActiveControl = textNewPassword;
            }
        }

        private void ButtonGoBack_Click(object? sender, EventArgs e)
        {
            if (panelStepNewPassword.Visible)
            {
                verifiedUserID = 0;
                textNewPassword.Clear();
                textConfirmNewPassword.Clear();
                ShowFieldResult(textNewPassword, labelNewPasswordError, "");
                ShowFieldResult(textConfirmNewPassword, labelNewPasswordError, "");
                ShowStep(1);
                return;
            }

            Close();
        }

        private async void ButtonContinue_Click(object? sender, EventArgs e)
        {
            string username = textBoxUsername.Text.Trim();
            string email = textBoxEmail.Text.Trim();

            if (username == "")
            {
                ShowFieldResult(textBoxUsername, labelVerifyError, "Enter your username.");
                textBoxUsername.Focus();
                return;
            }

            if (email == "")
            {
                ShowFieldResult(textBoxEmail, labelVerifyError, "Enter the email you registered with.");
                textBoxEmail.Focus();
                return;
            }

            if (DateTime.Now < lockedUntil)
            {
                int secondsLeft = (int)Math.Ceiling((lockedUntil - DateTime.Now).TotalSeconds);
                labelVerifyError.Text = "Too many attempts. Try again in " + secondsLeft + " seconds.";
                return;
            }

            buttonContinue.Enabled = false;
            buttonContinue.Text = "Checking...";

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    UserAccount? userAccount = await databaseContext.UserAccounts
                        .FirstOrDefaultAsync(account =>
                            account.Username == username &&
                            account.Email == email);

                    if (userAccount == null)
                    {
                        RecordFailedAttempt();
                        return;
                    }

                    if (userAccount.Role == "Admin")
                    {
                        labelVerifyError.Text = "Admin passwords can't be reset here.";
                        return;
                    }

                    if (userAccount.AccountStatus == "Banned")
                    {
                        labelVerifyError.Text = "This account has been banned, so its password can't be reset.";
                        return;
                    }

                    failedAttempts = 0;
                    verifiedUserID = userAccount.UserID;
                    ResetUsername = userAccount.Username;
                }

                ShowStep(2);
            }
            catch (Exception)
            {
                labelVerifyError.Text = "Couldn't check your details. Try again.";
            }
            finally
            {
                buttonContinue.Enabled = true;
                buttonContinue.Text = "Continue";
            }
        }

        private void RecordFailedAttempt()
        {
            failedAttempts++;

            if (failedAttempts >= MaximumAttempts)
            {
                failedAttempts = 0;
                lockedUntil = DateTime.Now.AddMinutes(1);
                labelVerifyError.Text = "Too many attempts. Please wait 1 minute.";
            }
            else
            {
                labelVerifyError.Text = "That username and email don't match an account.";
            }
        }

        private void VerifyField_Changed(object? sender, EventArgs e)
        {
            if (sender is TextBox field)
            {
                ShowFieldResult(field, labelVerifyError, "");
            }
        }

        private async void ButtonSaveNewPassword_Click(object? sender, EventArgs e)
        {
            string newPassword = textNewPassword.Text;

            if (newPassword == "")
            {
                ShowFieldResult(textNewPassword, labelNewPasswordError, "Please enter a new password.");
                textNewPassword.Focus();
                return;
            }

            string passwordError = GetPasswordError(newPassword);

            if (passwordError != "")
            {
                ShowFieldResult(textNewPassword, labelNewPasswordError, passwordError);
                textNewPassword.Focus();
                return;
            }

            if (textConfirmNewPassword.Text == "")
            {
                ShowFieldResult(textConfirmNewPassword, labelNewPasswordError, "Please confirm your new password.");
                textConfirmNewPassword.Focus();
                return;
            }

            if (textConfirmNewPassword.Text != newPassword)
            {
                textConfirmNewPassword.Clear();
                ShowFieldResult(textConfirmNewPassword, labelNewPasswordError, "New passwords do not match.");
                textConfirmNewPassword.Focus();
                return;
            }

            buttonSaveNewPassword.Enabled = false;
            buttonSaveNewPassword.Text = "Saving...";

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    UserAccount? userAccount = await databaseContext.UserAccounts
                        .FirstOrDefaultAsync(account => account.UserID == verifiedUserID);

                    if (userAccount == null)
                    {
                        MessageBox.Show("This account no longer exists.", "Reset Password",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Close();
                        return;
                    }

                    bool sameAsOldPassword = await Task.Run(() =>
                        PasswordHelper.VerifyPassword(newPassword, userAccount.Password));

                    if (sameAsOldPassword)
                    {
                        ShowFieldResult(textNewPassword, labelNewPasswordError,
                            "Your new password must be different from your old password.");
                        textNewPassword.Focus();
                        return;
                    }

                    userAccount.Password = await Task.Run(() => PasswordHelper.HashPassword(newPassword));

                    databaseContext.Notifications.Add(new Notification
                    {
                        UserID = userAccount.UserID,
                        Title = "Password reset",
                        Message = "Your password was reset from the login page. If this wasn't you, contact the admin.",
                        NotificationType = "ACCOUNT",
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    });

                    ActivityLog logEntry = new ActivityLog();
                    logEntry.Username = userAccount.Username;
                    logEntry.Action = "Reset password";
                    databaseContext.ActivityLogs.Add(logEntry);

                    await databaseContext.SaveChangesAsync();
                }

                MessageBox.Show("Your password has been changed. You can log in now.", "Reset Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception)
            {
                MessageBox.Show("A database error occurred. Please try again.", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                buttonSaveNewPassword.Enabled = true;
                buttonSaveNewPassword.Text = "Save New Password";
            }
        }

        private void NewPasswordField_Changed(object? sender, EventArgs e)
        {
            if (sender == textNewPassword)
            {
                UpdateRequirements(textNewPassword.Text);

                if (textNewPassword.Text == "")
                {
                    ShowFieldResult(textNewPassword, labelNewPasswordError, "");
                }
                else
                {
                    ShowFieldResult(textNewPassword, labelNewPasswordError, GetPasswordError(textNewPassword.Text));
                }
            }
            else if (sender == textConfirmNewPassword)
            {
                string error = textConfirmNewPassword.Text != textNewPassword.Text
                    ? "New passwords do not match."
                    : "";

                ShowFieldResult(textConfirmNewPassword, labelNewPasswordError, error);
            }
        }

        private void UpdateRequirements(string password)
        {
            ShowRequirement(labelRequirementLength, "At least 6 characters", password.Length >= 6);
            ShowRequirement(labelRequirementUppercase, "An uppercase letter", password.Any(char.IsUpper));
            ShowRequirement(labelRequirementLowercase, "A lowercase letter", password.Any(char.IsLower));
            ShowRequirement(labelRequirementNumber, "A number", password.Any(char.IsDigit));
            ShowRequirement(labelRequirementSpecial, "A special character",
                password.Any(character => !char.IsLetterOrDigit(character)));
        }

        private void ShowRequirement(Label requirementLabel, string text, bool isMet)
        {
            if (isMet)
            {
                requirementLabel.Text = "✓   " + text;
                requirementLabel.ForeColor = requirementMetColour;
            }
            else
            {
                requirementLabel.Text = "○   " + text;
                requirementLabel.ForeColor = requirementNotMetColour;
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

        private void ShowFieldResult(TextBox field, Label errorLabel, string error)
        {
            if (field.Parent is RoundedPanel fieldBox)
            {
                fieldBox.BorderColor = error == "" ? normalBorderColour : errorBorderColour;
                fieldBox.Invalidate();
            }

            errorLabel.Text = error;
        }

        private void FieldBox_Click(object? sender, EventArgs e)
        {
            if (sender is RoundedPanel fieldBox)
            {
                foreach (Control child in fieldBox.Controls)
                {
                    if (child is TextBox)
                    {
                        child.Focus();
                        return;
                    }
                }
            }
        }

        private void LabelShowPassword_Click(object? sender, EventArgs e)
        {
            if (sender is not Label eyeLabel)
            {
                return;
            }

            TextBox passwordBox = GetPasswordBoxForEye(eyeLabel);
            passwordBox.UseSystemPasswordChar = !passwordBox.UseSystemPasswordChar;
            eyeLabel.Invalidate();
        }

        private void LabelShowPassword_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Label eyeLabel || !GetPasswordBoxForEye(eyeLabel).UseSystemPasswordChar)
            {
                return;
            }

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (Pen linePen = new Pen(eyeLabel.ForeColor, 2))
            {
                e.Graphics.DrawLine(linePen, 7, 6, eyeLabel.Width - 7, eyeLabel.Height - 6);
            }
        }

        private TextBox GetPasswordBoxForEye(Label eyeLabel)
        {
            if (eyeLabel == labelShowConfirmPassword)
            {
                return textConfirmNewPassword;
            }

            return textNewPassword;
        }
    }
}
