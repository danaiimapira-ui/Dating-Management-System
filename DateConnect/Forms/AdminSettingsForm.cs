using System;
using System.Windows.Forms;

namespace DateConnect
{
    public partial class AdminSettingsForm : Form
    {
        private readonly int adminUserID;

        public AdminSettingsForm(int adminUserID)
        {
            InitializeComponent();
            this.adminUserID = adminUserID;
        }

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

        private void ChangePasswordForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            panelHeader.Visible = true;
            panelContent.Visible = true;
        }
    }
}