using System.Windows.Forms;
using System.Linq;
using System.Drawing;

namespace DateConnect.Forms
{
    public class ForgotPasswordForm : Form
    {
        private readonly TextBox textBoxEmail = new TextBox();

        private readonly TextBox textBoxNewPassword = new TextBox();
        private readonly TextBox textBoxConfirmPassword = new TextBox();
        private readonly Button buttonResetPassword = new Button();
        public ForgotPasswordForm()
        {
            Text = "Reset Password";
            StartPosition = FormStartPosition.CenterParent;
            Width = 450;
            Height = 350;

            BackColor = Color.FromArgb(255, 248, 245);
            ForeColor = Color.FromArgb(112, 34, 63);
            Font = new Font("Segeo UI", 10F, FontStyle.Regular);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            Controls.Add(new Label
            {
                Text = "Email address",
                Left = 30,
                Top = 30,
                Width = 120
            });

            textBoxEmail.Left = 30;
            textBoxEmail.Top = 55;
            textBoxEmail.Width = 350;
            Controls.Add(textBoxEmail);

            Controls.Add(new Label
            {
                Text = "New Password",
                Left = 30,
                Top = 95,
                Width = 120
            });

            textBoxNewPassword.Left = 30;
            textBoxNewPassword.Top = 120;
            textBoxNewPassword.Width = 350;
            textBoxNewPassword.UseSystemPasswordChar = true;
            Controls.Add(textBoxNewPassword);

            Controls.Add(new Label
            {
                Text = "Confirm password",
                Left = 30,
                Top = 160,
                Width = 140
            });

            textBoxConfirmPassword.Left = 30;
            textBoxConfirmPassword.Top = 185;
            textBoxConfirmPassword.Width = 350;
            textBoxConfirmPassword.UseSystemPasswordChar = true;
            Controls.Add(textBoxConfirmPassword);

            buttonResetPassword.Text = "Reset Password";
            buttonResetPassword.Left = 30;
            buttonResetPassword.Top = 235;
            buttonResetPassword.Width = 150;
            Controls.Add(buttonResetPassword);

            buttonResetPassword.Click += buttonResetPassword_Click;

            foreach (Control control in Controls)
            {
                if (control is Label label)
                {
                    label.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    label.ForeColor = Color.FromArgb(139, 30, 63);
                    label.BackColor = Color.Transparent;
                }
            }
            foreach (TextBox textBox in new[]
            {
                textBoxEmail,
                textBoxNewPassword,
                textBoxConfirmPassword
            })
            {
                textBox.Font = new Font("Segoe UI", 10F);
                textBox.BackColor = Color.White;
                textBox.ForeColor = Color.FromArgb(60, 50, 55);
                textBox.BorderStyle = BorderStyle.FixedSingle;
            }


            buttonResetPassword.BackColor = Color.FromArgb(139, 30, 63);
            buttonResetPassword.ForeColor = Color.White;
            buttonResetPassword.FlatStyle = FlatStyle.Flat;
            buttonResetPassword.FlatAppearance.BorderSize = 0;
            buttonResetPassword.FlatAppearance.MouseOverBackColor = Color.FromArgb(112, 22, 50);
            buttonResetPassword.Font = new Font("Segeo UI", 11F, FontStyle.Bold);
            buttonResetPassword.Width = 350;
            buttonResetPassword.Height = 44;

        }

        private void buttonResetPassword_Click(object sender, EventArgs e)
        {
            string email = textBoxEmail.Text.Trim();
            string newPassword = textBoxNewPassword.Text;
            string confirmPassword = textBoxConfirmPassword.Text;

            if (email == "" || newPassword == "" || confirmPassword == "")
            {
                MessageBox.Show("Please fill in every field.");
                return;
            }
            if (newPassword != confirmPassword)
            {
                MessageBox.Show("The new passwords do not match.");
                return;
            }
            try
            {
                using (var context = new DateConnect.Data.DateConnectContext())
                {
                    var account = context.UserAccounts.FirstOrDefault(user => user.Email == email);

                    if (account == null)
                    {
                        MessageBox.Show("No account was found with that email");
                        return;
                    }

                    account.Password = DateConnect.PasswordHelper.HashPassword(newPassword);
                    context.SaveChanges();
                }

                MessageBox.Show("Password updated successfully.");
                Close();
            }
            catch
            {
                MessageBox.Show("Could not update the password. Please try again.");
            }
        }

        private void InitializeComponent()
        {

        }
    }
}
