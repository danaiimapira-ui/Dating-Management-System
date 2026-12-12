using System;
using System.Windows.Forms;

namespace DateConnect
{
    // Admin settings page where the admin can change their password
    public partial class AdminSettingsForm : Form
    {
        private readonly int adminUserID;

        // Initialises the form and stores the admin's user ID
        public AdminSettingsForm(int adminUserID)
        {
            InitializeComponent();
            this.adminUserID = adminUserID;
        }

        // Opens the change password form
        private void ButtonChangePassword_Click(object sender, EventArgs e)
        {
            ChangePasswordForm changePasswordForm = new ChangePasswordForm(adminUserID);
            changePasswordForm.TopLevel = false;
            changePasswordForm.FormBorderStyle = FormBorderStyle.None;
            changePasswordForm.Dock = DockStyle.Fill;
            changePasswordForm.FormClosed += ChangePasswordForm_FormClosed;

            panelHeader.Visible = false;
            panelContent.Visible = false;

            Controls.Add(changePasswordForm);
            changePasswordForm.Show();
            changePasswordForm.BringToFront();
        }

        // Shows the settings form again when the change password form is closed
        private void ChangePasswordForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            panelHeader.Visible = true;
            panelContent.Visible = true;
        }
    }
}