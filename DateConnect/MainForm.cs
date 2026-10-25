using System;
using System.Windows.Forms;

namespace DateConnect
{
    public partial class MainForm : Form
    {
        private int userID;
        private LoginForm loginForm;
        public MainForm(int userID, LoginForm loginForm)
        {
            InitializeComponent();
            this.userID = userID;
            this.loginForm = loginForm;

            labelWelcome.Text = "Welcome!";
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            loginForm.Show();
            loginForm.ClearLoginFields();
            this.Close();
        }
    }
}
