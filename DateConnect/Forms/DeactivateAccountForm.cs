using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DateConnect.Data;
using DateConnect.Helpers;
using DateConnect.Models;

namespace DateConnect
{
    public partial class DeactivateAccountForm : Form
    {
        private int userID;

        private Color normalBorderColor = Color.FromArgb(223, 197, 204);
        private Color focusBorderColor = Color.FromArgb(139, 30, 63);

        public bool AccountDeactivated { get; private set; } = false;

        public DeactivateAccountForm(int userID)
        {
            InitializeComponent();
            this.userID = userID;
        }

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
                    UserAccount? userAccount = databaseContext.UserAccounts
                        .FirstOrDefault(account => account.UserID == userID);

                    if (userAccount == null)
                    {
                        labelError.Text = "Account not found.";
                        return;
                    }

                    if (!PasswordHelper.VerifyPassword(password, userAccount.Password))
                    {
                        textBoxPassword.Clear();
                        labelError.Text = "Incorrect password.";
                        textBoxPassword.Focus();
                        return;
                    }

                    userAccount.AccountStatus = "Deactivated";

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

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonGoBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBoxPassword_TextChanged(object sender, EventArgs e)
        {
            labelError.Text = "";
        }

        private void textBoxPassword_Enter(object sender, EventArgs e)
        {
            roundedPanelPassword.BorderColor = focusBorderColor;
        }

        private void textBoxPassword_Leave(object sender, EventArgs e)
        {
            roundedPanelPassword.BorderColor = normalBorderColor;
        }

        private void roundedPanelPassword_Click(object sender, EventArgs e)
        {
            textBoxPassword.Focus();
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
    }
}