using DateConnect.Data;
using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DateConnect
{
    // Manages password changes, blocked accounts, account deactivation and deletion.
    public partial class AccountSettingsForm : Form
    {
        private int userID;

        // Tracks whether the account has been deleted or deactivated.
        public bool AccountDeleted { get; private set; } = false;
        public bool AccountDeactivated { get; private set; } = false;

        // Initialises the account settings and displays the number of blocked accounts.
        public AccountSettingsForm(int userID)
        {
            InitializeComponent();
            this.userID = userID;
            UpdateBlockedText();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        // Closes the account settings form.
        private void buttonGoBackSettings_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Opens the change password form within the account settings.
        private void buttonChangePassword_Click(object sender, EventArgs e)
        {
            ChangePasswordForm changePasswordForm = new ChangePasswordForm(userID);
            changePasswordForm.TopLevel = false;
            changePasswordForm.FormBorderStyle = FormBorderStyle.None;
            changePasswordForm.Dock = DockStyle.Fill;
            changePasswordForm.FormClosed += ChangePasswordForm_FormClosed;

            panelBody.Visible = false;

            Controls.Add(changePasswordForm);
            changePasswordForm.Show();
            changePasswordForm.BringToFront();
        }

        // Restores the settings panel when the change password form closes.
        private void ChangePasswordForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            panelBody.Visible = true;
        }

        // Retrieves and displays the number of accounts blocked by the current user.
        private void UpdateBlockedText()
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    int blockedCount = databaseContext.BlockedUsers.Count(block => block.BlockerUserID == userID);

                    if (blockedCount == 0)
                    {
                        labelBlockedText.Text = "You haven't blocked anyone.";
                    }
                    else if (blockedCount == 1)
                    {
                        labelBlockedText.Text = "You have blocked 1 account.";
                    }
                    else
                    {
                        labelBlockedText.Text = "You have blocked " + blockedCount + " accounts.";
                    }
                }
            }
            catch
            {
                // Displays a default message if the blocked account count cannot be retrieved.
                labelBlockedText.Text = "See who you've blocked and unblock them.";
            }
        }

        // Opens the blocked accounts form to view and unblock users.
        private void buttonBlockedAccounts_Click(object? sender, EventArgs e)
        {
            BlockedAccountsForm blockedAccountsForm = new BlockedAccountsForm(userID);
            blockedAccountsForm.TopLevel = false;
            blockedAccountsForm.FormBorderStyle = FormBorderStyle.None;
            blockedAccountsForm.Dock = DockStyle.Fill;
            blockedAccountsForm.FormClosed += BlockedAccountsForm_FormClosed;

            panelBody.Visible = false;

            Controls.Add(blockedAccountsForm);
            blockedAccountsForm.Show();
            blockedAccountsForm.BringToFront();
        }

        // Refreshes the blocked account count and restores the settings panel.
        private void BlockedAccountsForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            UpdateBlockedText();
            panelBody.Visible = true;
        }

        // Opens the account deactivation form.
        private void buttonDeactivateAccount_Click(object sender, EventArgs e)
        {
            DeactivateAccountForm deactivateAccountForm = new DeactivateAccountForm(userID);
            deactivateAccountForm.TopLevel = false;
            deactivateAccountForm.FormBorderStyle = FormBorderStyle.None;
            deactivateAccountForm.Dock = DockStyle.Fill;
            deactivateAccountForm.FormClosed += DeactivateAccountForm_FormClosed;

            panelBody.Visible = false;

            Controls.Add(deactivateAccountForm);
            deactivateAccountForm.Show();
            deactivateAccountForm.BringToFront();
        }

        // Closes the settings form if the account was deactivated or restores the settings panel.
        private void DeactivateAccountForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            DeactivateAccountForm? deactivateAccountForm = sender as DeactivateAccountForm;

            if (deactivateAccountForm != null && deactivateAccountForm.AccountDeactivated)
            {
                AccountDeactivated = true;
                this.Close();
                return;
            }

            panelBody.Visible = true;
        }

        // Opens the account deletion form.
        private void buttonDeleteAccount_Click(object sender, EventArgs e)
        {
            DeleteAccountForm deleteAccountForm = new DeleteAccountForm(userID);
            deleteAccountForm.TopLevel = false;
            deleteAccountForm.FormBorderStyle = FormBorderStyle.None;
            deleteAccountForm.Dock = DockStyle.Fill;
            deleteAccountForm.FormClosed += DeleteAccountForm_FormClosed;

            panelBody.Visible = false;

            Controls.Add(deleteAccountForm);
            deleteAccountForm.Show();
            deleteAccountForm.BringToFront();
        }

        // Closes the settings form if the account was deleted or restores the settings panel.
        private void DeleteAccountForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            DeleteAccountForm? deleteAccountForm = sender as DeleteAccountForm;

            if (deleteAccountForm != null && deleteAccountForm.AccountDeleted)
            {
                AccountDeleted = true;
                this.Close();
                return;
            }

            panelBody.Visible = true;
        }

        // Draws a circular pause symbol on the account deactivation icon.
        private void labelDeactivateIcon_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int size = labelDeactivateIcon.Width / 3;
            int x = labelDeactivateIcon.Width / 2 + 2;
            int y = labelDeactivateIcon.Height / 2 + 2;
            Rectangle badge = new Rectangle(x, y, size, size);

            int centreX = x + size / 2;
            int centreY = y + size / 2;
            int barHeight = size * 2 / 5;

            using (SolidBrush backgroundBrush = new SolidBrush(roundedPanelDeactivateIcon.BackColor))
            using (Pen ringPen = new Pen(labelDeactivateIcon.ForeColor, 2))
            using (SolidBrush barBrush = new SolidBrush(labelDeactivateIcon.ForeColor))
            {
                e.Graphics.FillEllipse(backgroundBrush, Rectangle.Inflate(badge, 3, 3));
                e.Graphics.DrawEllipse(ringPen, badge);
                e.Graphics.FillRectangle(barBrush, centreX - 4, centreY - barHeight / 2, 2, barHeight);
                e.Graphics.FillRectangle(barBrush, centreX + 2, centreY - barHeight / 2, 2, barHeight);
            }
        }
    }
}