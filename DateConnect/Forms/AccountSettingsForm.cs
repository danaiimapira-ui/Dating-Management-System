using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace DateConnect
{
    public partial class AccountSettingsForm : Form
    {
        private int userID;

        public bool AccountDeleted { get; private set; } = false;
        public bool AccountDeactivated { get; private set; } = false;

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

        private void buttonDeactivateAccount_Click(object sender, EventArgs e)
        {
            using (DeactivateAccountForm deactivateAccountForm = new DeactivateAccountForm(userID))
            {
                deactivateAccountForm.ShowDialog(this);

                if (deactivateAccountForm.AccountDeactivated)
                {
                    AccountDeactivated = true;
                    this.Close();
                }
            }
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