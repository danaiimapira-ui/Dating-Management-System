using DateConnect.Data;
using DateConnect.Helpers;
using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace DateConnect
{
    public partial class ChangePasswordForm : Form
    {
        private readonly int userID;

        private readonly Color normalBorderColour = Color.FromArgb(223, 197, 204);
        private readonly Color errorBorderColour = Color.FromArgb(200, 30, 30);
        private readonly Color requirementMetColour = Color.FromArgb(139, 30, 63);
        private readonly Color requirementNotMetColour = Color.FromArgb(70, 55, 62);

        public ChangePasswordForm(int userID)
        {
            InitializeComponent();
            this.userID = userID;

            textCurrentPassword.TextChanged += TextCurrentPassword_TextChanged;
            textCurrentPassword.Leave += TextCurrentPassword_Leave;
            textNewPassword.TextChanged += NewPasswordField_Changed;
            textConfirmNewPassword.TextChanged += NewPasswordField_Changed;

            UpdateRequirements("");
        }

        private void ButtonGoBack_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to go back? Any unsaved changes will be lost.",
                "Cancel Password Change",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.OK)
            {
                this.Close();
            }
        }

        private void ButtonSaveNewPassword_Click(object sender, EventArgs e)
        {
            labelErrorMessage.Text = "";

            if (string.IsNullOrWhiteSpace(textCurrentPassword.Text))
            {
                ShowFieldResult(textCurrentPassword, "Please enter your current password.");
                textCurrentPassword.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textNewPassword.Text))
            {
                ShowFieldResult(textNewPassword, "Please enter a new password.");
                textNewPassword.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textConfirmNewPassword.Text))
            {
                ShowFieldResult(textConfirmNewPassword, "Please confirm your new password.");
                textConfirmNewPassword.Focus();
                return;
            }

            if (textNewPassword.Text != textConfirmNewPassword.Text)
            {
                textConfirmNewPassword.Clear();
                ShowFieldResult(textConfirmNewPassword, "New passwords do not match.");
                textConfirmNewPassword.Focus();
                return;
            }

            string newPassword = textNewPassword.Text;

            if (GetPasswordError(newPassword) != "")
            {
                ShowFieldResult(textNewPassword, GetPasswordError(newPassword));
                textNewPassword.Focus();
                return;
            }

            if (textCurrentPassword.Text == newPassword)
            {
                ShowFieldResult(textNewPassword, "Your new password must be different from your current password.");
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
                        MessageBox.Show("Account not found.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!PasswordHelper.VerifyPassword(textCurrentPassword.Text, userAccount.Password))
                    {
                        textCurrentPassword.Clear();
                        ShowFieldResult(textCurrentPassword, "Wrong password.");
                        textCurrentPassword.Focus();
                        return;
                    }

                    userAccount.Password = PasswordHelper.HashPassword(newPassword);

                    databaseContext.Notifications.Add(new Notification
                    {
                        UserID = userID,
                        Title = "Password updated",
                        Message = "Your account password was changed.",
                        NotificationType = "ACCOUNT",
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    });

                    databaseContext.SaveChanges();

                }

                MessageBox.Show("Password changed successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception)
            {
                MessageBox.Show("A database error occurred. Please try again.", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TextCurrentPassword_Leave(object? sender, EventArgs e)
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
            catch (Exception)
            {
                labelErrorMessage.Text = "Could not check your password. Please try again.";
            }
        }

        private void TextCurrentPassword_TextChanged(object? sender, EventArgs e)
        {
            ShowFieldResult(textCurrentPassword, "");
        }

        private void NewPasswordField_Changed(object? sender, EventArgs e)
        {
            if (sender == textNewPassword)
            {
                UpdateRequirements(textNewPassword.Text);

                if (textNewPassword.Text == "")
                {
                    ShowFieldResult(textNewPassword, "");
                }
                else
                {
                    ShowFieldResult(textNewPassword, GetNewPasswordError());
                }
            }
            else if (sender == textConfirmNewPassword)
            {
                ShowFieldResult(textConfirmNewPassword, GetConfirmPasswordError());
            }
        }

        private void ShowFieldResult(TextBox field, string error)
        {
            RoundedPanel? fieldBox = field.Parent as RoundedPanel;

            if (fieldBox != null)
            {
                if (error == "")
                {
                    fieldBox.BorderColor = normalBorderColour;
                }
                else
                {
                    fieldBox.BorderColor = errorBorderColour;
                }

                fieldBox.Invalidate();
            }

            labelErrorMessage.Text = error;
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
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                UserAccount? userAccount = databaseContext.UserAccounts
                    .FirstOrDefault(account => account.UserID == userID);

                if (userAccount == null)
                {
                    return false;
                }

                return PasswordHelper.VerifyPassword(textCurrentPassword.Text, userAccount.Password);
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

        private void LabelShowPassword_Click(object? sender, EventArgs e)
        {
            Label? eyeLabel = sender as Label;

            if (eyeLabel == null)
            {
                return;
            }

            TextBox passwordBox = GetPasswordBoxForEye(eyeLabel);
            passwordBox.UseSystemPasswordChar = !passwordBox.UseSystemPasswordChar;
            eyeLabel.Invalidate();
        }

        private void LabelShowPassword_Paint(object? sender, PaintEventArgs e)
        {
            Label? eyeLabel = sender as Label;

            if (eyeLabel == null || !GetPasswordBoxForEye(eyeLabel).UseSystemPasswordChar)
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
            if (eyeLabel == labelShowNewPassword)
            {
                return textNewPassword;
            }

            if (eyeLabel == labelShowConfirmPassword)
            {
                return textConfirmNewPassword;
            }

            return textCurrentPassword;
        }

        private void PasswordBox_Click(object? sender, EventArgs e)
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
    }
}