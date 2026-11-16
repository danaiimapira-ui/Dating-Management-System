using System;
using System.Windows.Forms;
using System.Drawing;
using Microsoft.Data.SqlClient;
using DateConnect.Database;
using DateConnect.Matching;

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

            Button buttonStartMatching = new Button();
            buttonStartMatching.Text = "Start Matching";
            buttonStartMatching.Size = new Size(140, 35);
            buttonStartMatching.Location = new Point(20, 100);   // change if it overlaps another control
            buttonStartMatching.Click += buttonStartMatching_Click;
            Controls.Add(buttonStartMatching);
            buttonStartMatching.BringToFront();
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

        // Opens the matching test screen
        private void buttonStartMatching_Click(object sender, EventArgs e)
        {
            try
            {
                // Reuse the connection string that DatabaseManager already uses
                DatabaseManager db = new DatabaseManager();
                string cs;
                using (SqlConnection connection = db.GetConnection())
                {
                    cs = connection.ConnectionString;
                }

                using (MatchTestForm matchForm = new MatchTestForm(userID, new MatchRepository(cs)))
                {
                    matchForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open matching: " + ex.Message);
            }
        }

        // Open the profile of the logged-in user
        private void buttonMyProfile_Click(object sender, EventArgs e)
        {
            // Create the Profile form for the logged-in user
            using (ProfileForm profileForm = new ProfileForm(userID))
            {
                profileForm.ShowDialog(this);

                if (profileForm.AccountDeleted)
                {
                    loginForm.ClearLoginFields();
                    loginForm.Show();
                    this.Close();
                }
            }
        }
    }
}
