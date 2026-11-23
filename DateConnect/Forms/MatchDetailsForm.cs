using DateConnect.Data;
using DateConnect.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DateConnect.Forms
{
    public partial class MatchDetailsForm : Form
    {
        private DatingProfile selectedProfile;
        private readonly int currentProfileID;
        private readonly MutualMatchManager mutualMatchManager = new MutualMatchManager();

        public MatchDetailsForm(DatingProfile profile, int profileID)
        {
            InitializeComponent();
            selectedProfile = profile;
            currentProfileID = profileID;

            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            labelName.Text = $"{selectedProfile.Name}, {selectedProfile.Age}";
            labelLocation.Text = "Address: " + selectedProfile.Location;
            labelGender.Text = "Gender: " + selectedProfile.Gender;

            labelInterests.Text = "Interests: " + selectedProfile.Interests;
            labelBio.Text = "About me: " + selectedProfile.Bio;

            if (selectedProfile.ProfilePicture != null)
            {
                pictureBoxProfile.Image = selectedProfile.ProfilePicture;
            }
            else
            {
                pictureBoxProfile.Image = Properties.Resources.profile_placeholder;
            }
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonUnmatch_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to unmatch this person?",
                "Confirm Unmatch",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                mutualMatchManager.Unmatch(currentProfileID, selectedProfile.ProfileID);

                MessageBox.Show("You have successfully unmatched this person.");

                this.Close();
            }
        }
    }
}
