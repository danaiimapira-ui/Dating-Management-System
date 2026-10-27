using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DateConnect
{
    public partial class AccountSettingsForm : Form
    {
        // Store the logged-in user's ID
        private int userID;

        public bool AccountDeleted { get; private set; } = false;
        public AccountSettingsForm(int userID)
        {
            InitializeComponent();
            this.userID = userID;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void buttonGoBackSettings_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonChangePassword_Click(object sender, EventArgs e)
        {
            ChangePasswordForm changePasswordForm = new ChangePasswordForm(userID);
            changePasswordForm.ShowDialog();
        }

        private void buttonDeleteAccount_Click(object sender, EventArgs e)
        {
            using (DeleteAccountForm deleteAccountForm = new DeleteAccountForm(userID))
            {
                deleteAccountForm.ShowDialog(this);

                if (deleteAccountForm.AccountDeleted)
                {
                    AccountDeleted = true;
                    this.Close();
                }
            }
        }
    }
}
