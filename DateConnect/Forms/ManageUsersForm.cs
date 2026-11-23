using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using DateConnect.Models;
using DateConnect.DataStructures;
using System.Diagnostics;

namespace DateConnect
{
    public partial class ManageUsersForm : Form
    {
        private ProfileTree profileTree = new ProfileTree();

        private List<DatingProfile> allProfiles = new List<DatingProfile>();
        private List<DatingProfile> currentProfiles = new List<DatingProfile>();
        public string LastSearchTime { get; private set; } = "–";

        public int TreeHeight
        {
            get { return profileTree.Height(); }
        }

        public ManageUsersForm()
        {
            InitializeComponent();
            SetUpColumns();
            comboBoxSort.SelectedIndex = 0;
            LoadUsers();
            ShowProfilesInTable(profileTree.GetAllProfiles());
        }
        private void SetUpColumns()
        {
            dataGridViewUsers.Columns.Add("ProfileID", "ID");
            dataGridViewUsers.Columns.Add("Username", "Username");
            dataGridViewUsers.Columns.Add("Name", "Name");
            dataGridViewUsers.Columns.Add("Email", "Email");
            dataGridViewUsers.Columns.Add("Age", "Age");
            dataGridViewUsers.Columns.Add("Gender", "Gender");
            dataGridViewUsers.Columns.Add("Location", "Location");
            dataGridViewUsers.Columns.Add("Joined", "Joined");

            dataGridViewUsers.Columns["ProfileID"]!.FillWeight = 50;
            dataGridViewUsers.Columns["Username"]!.FillWeight = 120;
            dataGridViewUsers.Columns["Name"]!.FillWeight = 120;
            dataGridViewUsers.Columns["Email"]!.FillWeight = 160;
            dataGridViewUsers.Columns["Age"]!.FillWeight = 50;
            dataGridViewUsers.Columns["Gender"]!.FillWeight = 80;
            dataGridViewUsers.Columns["Location"]!.FillWeight = 120;
            dataGridViewUsers.Columns["Joined"]!.FillWeight = 90;

            foreach (DataGridViewColumn column in dataGridViewUsers.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }
        private void LoadUsers()
        {
            allProfiles.Clear();
            profileTree = new ProfileTree();

            try
            {
                DatabaseManager db = new DatabaseManager();
                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT Profiles.ProfileID, Profiles.UserID, Profiles.Name,
                                            Profiles.Age, Profiles.Gender, Profiles.Location,
                                            UserAccounts.Username, UserAccounts.Email, UserAccounts.RegisteredAt
                                     FROM Profiles
                                     JOIN UserAccounts ON Profiles.UserID = UserAccounts.UserID
                                     WHERE UserAccounts.Role = 'User'
                                     ORDER BY Profiles.ProfileID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DatingProfile profile = new DatingProfile();
                            profile.ProfileID = (int)reader["ProfileID"];
                            profile.UserID = (int)reader["UserID"];
                            profile.Name = reader["Name"].ToString() ?? "";
                            profile.Age = (int)reader["Age"];
                            profile.Gender = reader["Gender"].ToString() ?? "";
                            profile.Location = reader["Location"].ToString() ?? "";
                            profile.Username = reader["Username"].ToString() ?? "";
                            profile.Email = reader["Email"].ToString() ?? "";
                            profile.RegisteredAt = (DateTime)reader["RegisteredAt"];

                            allProfiles.Add(profile);
                        }
                    }
                }

                InsertBalanced(allProfiles, 0, allProfiles.Count - 1);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load users: " + ex.Message);
            }
        }

        private void InsertBalanced(List<DatingProfile> profiles, int start, int end)
        {
            if (start > end)
            {
                return;
            }

            int middle = (start + end) / 2;
            profileTree.Insert(profiles[middle]);

            InsertBalanced(profiles, start, middle - 1);
            InsertBalanced(profiles, middle + 1, end);
        }

        private void ShowProfilesInTable(List<DatingProfile> profiles)
        {
            dataGridViewUsers.Rows.Clear();
            currentProfiles = profiles;

            List<DatingProfile> sortedProfiles = SortProfiles(profiles);

            foreach (DatingProfile profile in sortedProfiles)
            {
                dataGridViewUsers.Rows.Add(
                    profile.ProfileID,
                    profile.Username,
                    profile.Name,
                    profile.Email,
                    profile.Age,
                    profile.Gender,
                    profile.Location,
                    profile.RegisteredAt.ToString("dd MMM yyyy"));
            }

            labelSearchResult.ForeColor = Color.FromArgb(8, 80, 65);
            labelSearchResult.Text = "Showing " + profiles.Count + " users";
        }

        private List<DatingProfile> SortProfiles(List<DatingProfile> profiles)
        {
            List<DatingProfile> sortedProfiles = new List<DatingProfile>(profiles);

            if (comboBoxSort.SelectedIndex == 0)
            {
                sortedProfiles.Sort((first, second) =>
                    string.Compare(first.Name, second.Name, StringComparison.OrdinalIgnoreCase));
            }
            else if (comboBoxSort.SelectedIndex == 1)
            {
                sortedProfiles.Sort((first, second) =>
                    first.ProfileID.CompareTo(second.ProfileID));
            }
            else if (comboBoxSort.SelectedIndex == 2)
            {
                sortedProfiles.Sort((first, second) =>
                {
                    int result = string.Compare(first.Gender, second.Gender, StringComparison.OrdinalIgnoreCase);
                    if (result == 0)
                    {
                        result = string.Compare(first.Name, second.Name, StringComparison.OrdinalIgnoreCase);
                    }
                    return result;
                });
            }
            else if (comboBoxSort.SelectedIndex == 3)
            {
                sortedProfiles.Sort((first, second) =>
                {
                    int result = first.Age.CompareTo(second.Age);
                    if (result == 0)
                    {
                        result = string.Compare(first.Name, second.Name, StringComparison.OrdinalIgnoreCase);
                    }
                    return result;
                });
            }
            else if (comboBoxSort.SelectedIndex == 4)
            {
                sortedProfiles.Sort((first, second) =>
                {
                    int result = string.Compare(first.Location, second.Location, StringComparison.OrdinalIgnoreCase);
                    if (result == 0)
                    {
                        result = string.Compare(first.Name, second.Name, StringComparison.OrdinalIgnoreCase);
                    }
                    return result;
                });
            }

            return sortedProfiles;
        }

        private void buttonGoBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonDeleteUser_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count == 0)
            {
                labelSearchResult.ForeColor = Color.Firebrick;
                labelSearchResult.Text = "Please select a user to delete.";
                return;
            }

            int profileID = Convert.ToInt32(dataGridViewUsers.SelectedRows[0].Cells["ProfileID"].Value);

            DatingProfile? profile = profileTree.Search(profileID);

            if (profile == null)
            {
                labelSearchResult.ForeColor = Color.Firebrick;
                labelSearchResult.Text = "User could not be found.";
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete " + profile.Username + "?\nThis cannot be undone.",
                "Delete user",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DatabaseManager db = new DatabaseManager();
                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            string messagesQuery = "DELETE FROM Messages WHERE SenderID = @UserID OR ReceiverID = @UserID";
                            using (SqlCommand command = new SqlCommand(messagesQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@UserID", profile.UserID);
                                command.ExecuteNonQuery();
                            }

                            string matchesQuery = "DELETE FROM Matches WHERE Profile1ID = @ProfileID OR Profile2ID = @ProfileID";
                            using (SqlCommand command = new SqlCommand(matchesQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@ProfileID", profile.ProfileID);
                                command.ExecuteNonQuery();
                            }

                            string matchActionsQuery = "DELETE FROM MatchActions WHERE UserID = @UserID OR TargetUserID = @UserID";
                            using (SqlCommand command = new SqlCommand(matchActionsQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@UserID", profile.UserID);
                                command.ExecuteNonQuery();
                            }

                            string profileQuery = "DELETE FROM Profiles WHERE UserID = @UserID";
                            using (SqlCommand command = new SqlCommand(profileQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@UserID", profile.UserID);
                                command.ExecuteNonQuery();
                            }

                            string accountQuery = "DELETE FROM UserAccounts WHERE UserID = @UserID";
                            using (SqlCommand command = new SqlCommand(accountQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@UserID", profile.UserID);
                                command.ExecuteNonQuery();
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                profileTree.Delete(profileID);
                allProfiles.Remove(profile);
                ShowProfilesInTable(profileTree.GetAllProfiles());

                labelSearchResult.ForeColor = Color.FromArgb(8, 80, 65);
                labelSearchResult.Text = profile.Username + " was deleted.";
            }
            catch (Exception ex)
            {
                labelSearchResult.ForeColor = Color.Firebrick;
                labelSearchResult.Text = "Could not delete user: " + ex.Message;
            }
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            string searchText = textBoxSearch.Text.Trim();

            if (searchText == "")
            {
                labelSearchResult.ForeColor = Color.Firebrick;
                labelSearchResult.Text = "Please type an ID or a name to search.";
                return;
            }

            Stopwatch stopwatch = new Stopwatch();

            if (int.TryParse(searchText, out int profileID))
            {
                stopwatch.Start();
                DatingProfile? profile = profileTree.Search(profileID);
                stopwatch.Stop();

                double searchTime = stopwatch.Elapsed.TotalMilliseconds;
                LastSearchTime = searchTime.ToString("0.000") + " ms";

                if (profile == null)
                {
                    ShowProfilesInTable(new List<DatingProfile>());
                    labelSearchResult.ForeColor = Color.Firebrick;
                    labelSearchResult.Text = "No user found with ID " + profileID + ".";
                    return;
                }

                List<DatingProfile> result = new List<DatingProfile>();
                result.Add(profile);
                ShowProfilesInTable(result);

                labelSearchResult.ForeColor = Color.FromArgb(8, 80, 65);
                labelSearchResult.Text = "Found ID " + profileID + " using the profile tree in "
                                         + searchTime.ToString("0.000") + " ms";
            }
            else
            {
                string searchLower = searchText.ToLower();
                List<DatingProfile> matches = new List<DatingProfile>();

                stopwatch.Start();
                foreach (DatingProfile profile in allProfiles)
                {
                    if (profile.Name.ToLower().Contains(searchLower) ||
                        profile.Username.ToLower().Contains(searchLower))
                    {
                        matches.Add(profile);
                    }
                }
                stopwatch.Stop();

                double searchTime = stopwatch.Elapsed.TotalMilliseconds;
                LastSearchTime = searchTime.ToString("0.000") + " ms";

                ShowProfilesInTable(matches);

                if (matches.Count == 0)
                {
                    labelSearchResult.ForeColor = Color.Firebrick;
                    labelSearchResult.Text = "No users match '" + searchText + "'.";
                    return;
                }

                string userWord = "users";
                if (matches.Count == 1)
                {
                    userWord = "user";
                }

                labelSearchResult.ForeColor = Color.FromArgb(8, 80, 65);
                labelSearchResult.Text = "Found " + matches.Count + " " + userWord + " matching '"
                                         + searchText + "' in " + searchTime.ToString("0.000") + " ms";
            }
        }

        private void buttonShowAllUsers_Click(object sender, EventArgs e)
        {
            textBoxSearch.Clear();
            ShowProfilesInTable(profileTree.GetAllProfiles());
        }

        private void comboBoxSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = labelSearchResult.Text;
            Color messageColour = labelSearchResult.ForeColor;

            ShowProfilesInTable(currentProfiles);

            labelSearchResult.Text = message;
            labelSearchResult.ForeColor = messageColour;
        }

        private void dataGridViewUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            int profileID = Convert.ToInt32(dataGridViewUsers.Rows[e.RowIndex].Cells["ProfileID"].Value);

            UserDetailsForm userDetailsForm = new UserDetailsForm(profileID);
            userDetailsForm.ShowDialog(this);
        }
    }
}
