using DateConnect.Data;
using DateConnect.DataStructures;
using DateConnect.Helpers;
using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace DateConnect
{
    // Admin page for searching, sorting, viewing, banning and deleting users
    public partial class ManageUsersForm : Form
    {
        private ProfileTree profileTree = new ProfileTree();

        private List<DatingProfile> allProfiles = new List<DatingProfile>();
        private List<DatingProfile> currentProfiles = new List<DatingProfile>();
        public string LastSearchTime { get; private set; } = "–";
        private Font sortChosenFont = new Font("Segoe UI", 10.2F, FontStyle.Bold);
        private Font sortTickFont = new Font("Segoe MDL2 Assets", 10.2F);
        private int chosenSortIndex = 0;
        private Font statusFont = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold);

        // Notifies other forms when a user is banned, unbanned or deleted
        public event EventHandler? UsersChanged;

        // Returns the height of the profile tree
        public int TreeHeight
        {
            get { return profileTree.Height(); }
        }

        // Initialises the user table, sorting options and profile list
        public ManageUsersForm()
        {
            InitializeComponent();
            FitSortListToText();
            SetUpColumns();
            comboBoxSort.SelectedIndex = 0;
            dataGridViewUsers.SelectionChanged += DataGridViewUsers_SelectionChanged;
            LoadUsers();
            ShowProfilesInTable(profileTree.GetAllProfiles());
        }

        // Reloads all the users from the database and shows them all in the table
        public void RefreshUsers()
        {
            textBoxSearch.Clear();
            LoadUsers();
            ShowProfilesInTable(profileTree.GetAllProfiles());
        }

        // Sizes the sort dropdown so every option fits
        private void FitSortListToText()
        {
            int textHeight = TextRenderer.MeasureText("Ag", sortChosenFont).Height;
            comboBoxSort.ItemHeight = textHeight + 16;
            comboBoxSort.DropDownHeight = comboBoxSort.ItemHeight * comboBoxSort.Items.Count + 6;

            int widestText = 0;

            foreach (object item in comboBoxSort.Items)
            {
                widestText = Math.Max(widestText, TextRenderer.MeasureText(item.ToString(), sortChosenFont).Width);
            }

            int tickWidth = TextRenderer.MeasureText("\uE73E", sortTickFont).Width;
            comboBoxSort.DropDownWidth = Math.Max(roundedPanelSort.Width, widestText + tickWidth + 50);
        }

        // Adds the table columns and sets their widths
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
            dataGridViewUsers.Columns.Add("Status", "Status");

            dataGridViewUsers.Columns["ProfileID"]!.FillWeight = 50;
            dataGridViewUsers.Columns["Username"]!.FillWeight = 120;
            dataGridViewUsers.Columns["Name"]!.FillWeight = 120;
            dataGridViewUsers.Columns["Email"]!.FillWeight = 160;
            dataGridViewUsers.Columns["Age"]!.FillWeight = 50;
            dataGridViewUsers.Columns["Gender"]!.FillWeight = 80;
            dataGridViewUsers.Columns["Location"]!.FillWeight = 120;
            dataGridViewUsers.Columns["Joined"]!.FillWeight = 90;
            dataGridViewUsers.Columns["Status"]!.FillWeight = 90;

            foreach (DataGridViewColumn column in dataGridViewUsers.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        // Loads user profiles and account information from the database into the profile tree
        private void LoadUsers()
        {
            allProfiles.Clear();
            profileTree = new ProfileTree();

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    allProfiles = (
                        from profile in databaseContext.Profiles
                        join userAccount in databaseContext.UserAccounts
                            on profile.UserID equals userAccount.UserID
                        where userAccount.Role == "User"
                        orderby profile.ProfileID
                        select new DatingProfile
                        {
                            ProfileID = profile.ProfileID,
                            UserID = profile.UserID,
                            Name = profile.Name,
                            Age = profile.Age,
                            Gender = profile.Gender,
                            Location = profile.Location,
                            Username = userAccount.Username,
                            Email = userAccount.Email,
                            RegisteredAt = userAccount.RegisteredAt,
                            AccountStatus = userAccount.AccountStatus
                        }
                    ).ToList();
                }

                InsertBalanced(allProfiles, 0, allProfiles.Count - 1);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load users: " + ex.Message);
            }
        }

        // Recursively inserts profiles into the tree to keep it balanced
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

        // Sorts and displays the profiles in the users table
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
                    profile.RegisteredAt.ToString("dd MMM yyyy"),
                    profile.AccountStatus);
            }

            labelSearchResult.Text = "";
            UpdateBanButton();
        }

        // Retrieves the selected profile from the profile tree using its ID
        private DatingProfile? GetSelectedProfile()
        {
            if (dataGridViewUsers.SelectedRows.Count == 0)
            {
                return null;
            }

            int profileID = Convert.ToInt32(dataGridViewUsers.SelectedRows[0].Cells["ProfileID"].Value);
            return profileTree.Search(profileID);
        }

        // Updates the ban button text (Ban or Unban) based on the selected user's account status 
        private void UpdateBanButton()
        {
            DatingProfile? profile = GetSelectedProfile();
            buttonBanUser.Text = profile != null && profile.AccountStatus == "Banned" ? "Unban user" : "Ban user";
        }

        // Updates the ban button when a different user is selected
        private void DataGridViewUsers_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateBanButton();
        }

        // Bans or unbans the selected user after confirmation
        private void buttonBanUser_Click(object? sender, EventArgs e)
        {
            DatingProfile? profile = GetSelectedProfile();

            if (profile == null)
            {
                labelSearchResult.ForeColor = Color.Firebrick;
                labelSearchResult.Text = "Please select a user to ban or unban.";
                return;
            }

            bool isBanned = profile.AccountStatus == "Banned";

            string question = isBanned
                ? "Unban " + profile.Username + "?\n\nThey will be able to log in again and their profile will be visible to other users."
                : "Ban " + profile.Username + "?\n\nThey won't be able to log in and their profile will be hidden from other users.";

            DialogResult answer = MessageBox.Show(
                question,
                isBanned ? "Unban user" : "Ban user",
                MessageBoxButtons.YesNo,
                isBanned ? MessageBoxIcon.Question : MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (isBanned)
                {
                    AccountBanManager.UnbanAccount(profile.UserID);
                    profile.AccountStatus = "Active";
                }
                else
                {
                    AccountBanManager.BanAccount(profile.UserID);
                    profile.AccountStatus = "Banned";
                }

                int profileID = profile.ProfileID;
                ShowProfilesInTable(currentProfiles);
                SelectProfileRow(profileID);

                labelSearchResult.ForeColor = Color.FromArgb(130, 100, 112);
                labelSearchResult.Text = profile.Username + (isBanned ? " was unbanned." : " was banned.");

                UsersChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                labelSearchResult.ForeColor = Color.Firebrick;
                labelSearchResult.Text = "Could not update user: " + (ex.InnerException ?? ex).Message;
            }
        }

        // Selects the corresponding row using the profile ID
        private void SelectProfileRow(int profileID)
        {
            foreach (DataGridViewRow row in dataGridViewUsers.Rows)
            {
                if (Convert.ToInt32(row.Cells["ProfileID"].Value) == profileID)
                {
                    row.Selected = true;
                    dataGridViewUsers.CurrentCell = row.Cells["Name"];
                    break;
                }
            }

            UpdateBanButton();
        }

        // Sorts profiles by name, ID, gender, age, location or account status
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
            else if (comboBoxSort.SelectedIndex == 5)
            {
                sortedProfiles.Sort((first, second) =>
                {
                    int result = string.Compare(first.AccountStatus, second.AccountStatus, StringComparison.OrdinalIgnoreCase);
                    if (result == 0)
                    {
                        result = string.Compare(first.Name, second.Name, StringComparison.OrdinalIgnoreCase);
                    }
                    return result;
                });
            }

            return sortedProfiles;
        }

        // Deletes the selected user's account, profile and related data after confirmation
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
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                using (var transaction = databaseContext.Database.BeginTransaction())
                {
                    try
                    {
                        // Delete the user's messages
                        var userMessages = databaseContext.Messages
                            .Where(message => message.SenderID == profile.UserID ||
                                              message.ReceiverID == profile.UserID)
                            .ToList();

                        databaseContext.Messages.RemoveRange(userMessages);

                        // Delete the user's profile photos
                        var userPhotos = databaseContext.ProfilePhotos
                            .Where(photo => photo.UserID == profile.UserID)
                            .ToList();

                        databaseContext.ProfilePhotos.RemoveRange(userPhotos);

                        // Delete matches involving the user's profile
                        var userMatches = databaseContext.Matches
                            .Where(match => match.Profile1ID == profile.ProfileID ||
                                            match.Profile2ID == profile.ProfileID)
                            .ToList();

                        databaseContext.Matches.RemoveRange(userMatches);

                        // Delete the user's like and dislike decisions
                        var userActions = databaseContext.MatchActions
                            .Where(action => action.UserID == profile.UserID ||
                                             action.TargetUserID == profile.UserID)
                            .ToList();

                        databaseContext.MatchActions.RemoveRange(userActions);

                        // Delete reports involving the user
                        var userReports = databaseContext.Reports
                            .Where(report => report.ReporterUserID == profile.UserID ||
                                             report.ReportedUserID == profile.UserID)
                            .ToList();

                        databaseContext.Reports.RemoveRange(userReports);

                        // Delete blocks involving the user
                        var userBlocks = databaseContext.BlockedUsers
                            .Where(block => block.BlockerUserID == profile.UserID ||
                                            block.BlockedUserID == profile.UserID)
                            .ToList();

                        databaseContext.BlockedUsers.RemoveRange(userBlocks);

                        // Find the user's post likes
                        var userPostLikes = databaseContext.PostLikes
                            .Where(postLike => postLike.UserID == profile.UserID)
                            .ToList();

                        // Delete match requests involving the user
                        databaseContext.MatchRequests.RemoveRange(databaseContext.MatchRequests
                            .Where(request => request.SenderUserID == profile.UserID || request.ReceiverUserID == profile.UserID));

                        // Delete notifications involving the user
                        databaseContext.Notifications.RemoveRange(databaseContext.Notifications
                            .Where(notification => notification.UserID == profile.UserID || notification.RelatedUserID == profile.UserID));

                        // Delete the user's post likes
                        databaseContext.PostLikes.RemoveRange(userPostLikes);

                        CommentHelper.RemoveUserComments(databaseContext, profile.UserID);

                        GameHelper.RemoveUserGames(databaseContext, profile.UserID);

                        // Find and delete the user's profile
                        DatingProfile? databaseProfile = databaseContext.Profiles
                            .FirstOrDefault(databaseProfile => databaseProfile.UserID == profile.UserID);

                        if (databaseProfile != null)
                        {
                            databaseContext.Profiles.Remove(databaseProfile);
                        }

                        // Find and delete the user's account
                        UserAccount? userAccount = databaseContext.UserAccounts
                            .FirstOrDefault(userAccount => userAccount.UserID == profile.UserID);

                        if (userAccount != null)
                        {
                            databaseContext.UserAccounts.Remove(userAccount);
                        }

                        databaseContext.SaveChanges();
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }

                // Updates the profile tree and user list after deleting the account
                profileTree.Delete(profileID);
                allProfiles.Remove(profile);
                ShowProfilesInTable(profileTree.GetAllProfiles());

                labelSearchResult.ForeColor = Color.FromArgb(130, 100, 112);
                labelSearchResult.Text = profile.Username + " was deleted.";

                UsersChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                labelSearchResult.ForeColor = Color.Firebrick;
                labelSearchResult.Text = "Could not delete user: " + ex.Message;
            }
        }

        // Searches by ID using the tree or by name or username and shows the search time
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

            // Searches for a profile by ID using the binary search tree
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

                labelSearchResult.ForeColor = Color.FromArgb(130, 100, 112);
                labelSearchResult.Text = "Found ID " + profileID + " using the profile tree in "
                                         + searchTime.ToString("0.000") + " ms";
            }
            else
            {
                // Searches for matching names or usernames without considering letter case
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

                labelSearchResult.ForeColor = Color.FromArgb(130, 100, 112);
                labelSearchResult.Text = "Found " + matches.Count + " " + userWord + " matching '"
                                         + searchText + "' in " + searchTime.ToString("0.000") + " ms";
            }
        }

        // Clears the search and displays all user profiles
        private void buttonShowAllUsers_Click(object sender, EventArgs e)
        {
            textBoxSearch.Clear();
            ShowProfilesInTable(profileTree.GetAllProfiles());
        }

        // Updates the table based on the selected sorting option
        private void comboBoxSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = labelSearchResult.Text;
            Color messageColour = labelSearchResult.ForeColor;

            ShowProfilesInTable(currentProfiles);

            labelSearchResult.Text = message;
            labelSearchResult.ForeColor = messageColour;
        }

        // Draws each sort option with a highlight and a tick on the chosen one
        private void comboBoxSort_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
            {
                return;
            }

            string text = comboBoxSort.Items[e.Index]?.ToString() ?? "";
            bool isClosedBox = (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;
            bool isChosen = e.Index == chosenSortIndex;
            bool isUnderMouse = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            e.Graphics.FillRectangle(Brushes.White, e.Bounds);

            if (isClosedBox)
            {
                TextRenderer.DrawText(e.Graphics, text, comboBoxSort.Font, e.Bounds, Color.FromArgb(40, 30, 35),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                return;
            }

            Rectangle rowArea = new Rectangle(e.Bounds.X + 4, e.Bounds.Y + 2, e.Bounds.Width - 8, e.Bounds.Height - 4);

            if (isChosen || isUnderMouse)
            {
                Color rowColour = isChosen ? Color.FromArgb(240, 226, 231) : Color.FromArgb(250, 242, 245);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath rowPath = RoundedPanel.CreateRoundedPath(rowArea, 6))
                using (SolidBrush rowBrush = new SolidBrush(rowColour))
                {
                    e.Graphics.FillPath(rowBrush, rowPath);
                }
            }

            Font textFont = isChosen ? sortChosenFont : comboBoxSort.Font;
            Color textColour = isChosen ? Color.FromArgb(139, 30, 63) : Color.FromArgb(40, 30, 35);
            int tickWidth = TextRenderer.MeasureText("\uE73E", sortTickFont).Width + 8;
            Rectangle textArea = new Rectangle(rowArea.X + 10, rowArea.Y, rowArea.Width - tickWidth - 16, rowArea.Height);

            TextRenderer.DrawText(e.Graphics, text, textFont, textArea, textColour,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            if (isChosen)
            {
                Rectangle tickArea = new Rectangle(rowArea.Right - tickWidth - 6, rowArea.Y, tickWidth, rowArea.Height);
                TextRenderer.DrawText(e.Graphics, "\uE73E", sortTickFont, tickArea, Color.FromArgb(139, 30, 63),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        // Highlights the sorting dropdown and stores the selected option
        private void comboBoxSort_DropDown(object? sender, EventArgs e)
        {
            chosenSortIndex = comboBoxSort.SelectedIndex;
            roundedPanelSort.BorderColor = Color.FromArgb(139, 30, 63);
            labelSortArrow.Text = "\uE70E";
        }

        // Restores the border colour and arrow when the dropdown closes
        private void comboBoxSort_DropDownClosed(object? sender, EventArgs e)
        {
            roundedPanelSort.BorderColor = Color.FromArgb(223, 197, 204);
            labelSortArrow.Text = "\uE70D";
        }

        // Opens the sorting dropdown when the arrow is clicked
        private void labelSortArrow_Click(object? sender, EventArgs e)
        {
            comboBoxSort.Focus();
            comboBoxSort.DroppedDown = true;
        }

        // Opens the user's details when a table row is double-clicked
        private void dataGridViewUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            int profileID = Convert.ToInt32(dataGridViewUsers.Rows[e.RowIndex].Cells["ProfileID"].Value);

            ShowUserDetails(profileID);
        }

        // Opens the user details form
        private void ShowUserDetails(int profileID)
        {
            UserDetailsForm userDetailsForm = new UserDetailsForm(profileID);
            userDetailsForm.TopLevel = false;
            userDetailsForm.FormBorderStyle = FormBorderStyle.None;
            userDetailsForm.MinimumSize = new Size(0, 0);
            userDetailsForm.Dock = DockStyle.Fill;

            userDetailsForm.FormClosed += userDetailsForm_FormClosed;

            ShowUserList(false);

            Controls.Add(userDetailsForm);
            userDetailsForm.Show();
            userDetailsForm.BringToFront();
        }

        // Restores the user list when the user details form closes
        private void userDetailsForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            ShowUserList(true);
        }

        // Shows or hides the user list
        private void ShowUserList(bool isVisible)
        {
            panelHeader.Visible = isVisible;
            panelSearchBar.Visible = isVisible;
            panelUsers.Visible = isVisible;
            panelBottomBar.Visible = isVisible;
        }

        // Opens the selected user's details
        private void buttonViewProfile_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count == 0)
            {
                labelSearchResult.ForeColor = Color.Firebrick;
                labelSearchResult.Text = "Please select a user to view.";
                return;
            }

            int profileID = Convert.ToInt32(dataGridViewUsers.SelectedRows[0].Cells["ProfileID"].Value);

            ShowUserDetails(profileID);
        }

        // Colours the status grey for deactivated or banned users
        private void dataGridViewUsers_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.CellStyle == null || dataGridViewUsers.Columns[e.ColumnIndex].Name != "Status")
            {
                return;
            }

            if (e.Value?.ToString() == "Deactivated" || e.Value?.ToString() == "Banned")
            {
                e.CellStyle.ForeColor = Color.FromArgb(140, 130, 134);
            }
            else
            {
                e.CellStyle.ForeColor = Color.FromArgb(139, 30, 63);
            }

            e.CellStyle.Font = statusFont;
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
        }
    }
}