using DateConnect.Data;
using DateConnect.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using DateConnect.Helpers;

namespace DateConnect.Forms
{
    // Displays mutual matches, pending requests, conversation statistics and games
    public partial class MutualMatchesForm : Form
    {
        private readonly int currentProfileID;
        private List<DatingProfile> allMatches = new List<DatingProfile>();
        private readonly MutualMatchManager mutualMatchManager = new MutualMatchManager();
        private readonly MatchRequestManager requestManager = new MatchRequestManager();

        // Initialises the mutual matches form with the current user's profile ID
        public MutualMatchesForm(int profileID)
        {
            InitializeComponent();
            currentProfileID = profileID;

            // Load the current user's matches and pending requests when the form opens
            dataGridViewMatches.CellPainting += dataGridViewMatches_CellPainting;
            dataGridViewMatches.CellClick += dataGridViewMatches_CellClick;

            textBoxSearch.TextChanged += textBoxSearch_TextChanged;

            StyleMatchesGrid();

            // Apply circular backgrounds to the statistics icons
            MakeIconCircular(labelMutualUsersIcon);
            MakeIconCircular(labelMutualMatchesIcon);
            MakeIconCircular(labelConversationsIcon);

            using (GraphicsPath gamesIconPath = new GraphicsPath())
            {
                gamesIconPath.AddEllipse(0, 0, labelGamesIcon.Width, labelGamesIcon.Height);
                labelGamesIcon.Region = new Region(gamesIconPath);
            }

            ResizeStatisticsPanels();

            roundedPanelTotalMatches.Parent!.Resize += (sender, e) =>
            {
                ResizeStatisticsPanels();
            };

            // Load the current user's matches when the form opens
            LoadMatches();
            LoadPendingRequests();
            UpdateGamesCard();
        }

        // Display the mutual matches in the DataGridView
        private void LoadMatches()
        {
            List<DatingProfile> matches = mutualMatchManager.GetMatches(currentProfileID);
            allMatches = matches;

            dataGridViewMatches.DataSource = null;
            dataGridViewMatches.Columns.Clear();
            dataGridViewMatches.AutoGenerateColumns = true;
            dataGridViewMatches.DataSource = matches;

            ConfigureProfileGrid(dataGridViewMatches);

            // Displays the total number of mutual matches
            labelTotalMutualMatches.Text = matches.Count.ToString();

            // Counts new mutual matches from the last seven days
            labelTotalNewMutualMatches.Text = matches
                .Count(p => p.MatchedAt.HasValue &&
                            p.MatchedAt.Value >= DateTime.UtcNow.AddDays(-7))
                .ToString();

            // Displays the number of mutual matches with existing conversations
            labelTotalConversations.Text = mutualMatchManager
                .GetConversationCount(currentProfileID, matches)
                .ToString();
        }

        // Display both sent and received pending requests.
        private void LoadPendingRequests()
        {
            dataGridViewPending.DataSource = null;
            dataGridViewPending.Columns.Clear();

            try
            {
                using (DateConnectDbContext context =
                    new DateConnectDbContext())
                {
                    DatingProfile? currentProfile =
                        context.Profiles.FirstOrDefault(
                            profile => profile.ProfileID == currentProfileID);

                    if (currentProfile == null)
                    {
                        MessageBox.Show("Your profile could not be found.");
                        return;
                    }

                    int currentUserID = currentProfile.UserID;

                    // Retrieve both sent and received pending requests.
                    var pendingRequests = context.MatchRequests
                        .Where(request =>
                            request.Status == "PENDING" &&
                            (request.SenderUserID == currentUserID ||
                             request.ReceiverUserID == currentUserID))
                        .OrderByDescending(request => request.CreatedAt)
                        .ToList();

                    // Get the other user's ID from each request.
                    List<int> otherUserIDs = pendingRequests
                        .Select(request =>
                            request.SenderUserID == currentUserID
                                ? request.ReceiverUserID
                                : request.SenderUserID)
                        .Distinct()
                        .ToList();

                    // Retrieve the corresponding profiles.
                    var pendingProfiles = context.Profiles
                        .Where(profile => otherUserIDs.Contains(profile.UserID))
                        .ToList();

                    dataGridViewPending.AutoGenerateColumns = true;
                    dataGridViewPending.DataSource = pendingProfiles;

                    ConfigureProfileGrid(dataGridViewPending);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load pending requests: " + ex.Message,
                    "Pending Requests Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Configures the visible columns, formatting and row heights of the profile table
        private void ConfigureProfileGrid(DataGridView grid)
        {
            string[] hiddenColumns =
            {
        "ProfileID", "UserID", "ProfilePictureData",
        "MinPreferredAge", "MaxPreferredAge",
        "Username", "Interests", "Bio", "Email",
        "LocationID", "AccountStatus"
    };

            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (Array.IndexOf(hiddenColumns, column.Name) >= 0 ||
                    column.Name.StartsWith("Regist", StringComparison.OrdinalIgnoreCase))
                {
                    column.Visible = false;
                }
            }

            if (grid.Columns["ProfilePicture"] is DataGridViewImageColumn imageColumn)
            {
                imageColumn.HeaderText = "Profile";
                imageColumn.DisplayIndex = 0;
                imageColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                imageColumn.Width = ScaleValue(84);
                imageColumn.MinimumWidth = ScaleValue(84);
                imageColumn.HeaderCell.Style.WrapMode = DataGridViewTriState.False;
                imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
                imageColumn.DefaultCellStyle.NullValue = null;
                imageColumn.DefaultCellStyle.Padding = new Padding(ScaleValue(6));
            }

            if (grid.Columns["Name"] is DataGridViewColumn nameColumn)
            {
                nameColumn.HeaderText = "";
                nameColumn.DisplayIndex = 1;
                nameColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                nameColumn.FillWeight = 180;
                nameColumn.DefaultCellStyle.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            }

            if (grid.Columns["Age"] is DataGridViewColumn ageColumn)
            {
                ageColumn.DisplayIndex = 2;
                ageColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                ageColumn.FillWeight = 50;
            }

            if (grid.Columns["Gender"] is DataGridViewColumn genderColumn)
            {
                genderColumn.DisplayIndex = 3;
                genderColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                genderColumn.FillWeight = 75;
            }
            

            if (grid.Columns["Location"] is DataGridViewColumn locationColumn)
            {
                locationColumn.DisplayIndex = 4;
                locationColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                locationColumn.FillWeight = 120;
            }

            if (grid.Columns["MatchedAt"] is DataGridViewColumn matchedOnColumn)
            {
                matchedOnColumn.HeaderText = "Matched on";
                matchedOnColumn.DisplayIndex = 5;
                matchedOnColumn.DefaultCellStyle.Format = "d MMM yyyy";
                matchedOnColumn.DefaultCellStyle.NullValue = "Unknown";
                matchedOnColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                matchedOnColumn.FillWeight = 100;
            }

            foreach (DataGridViewRow row in grid.Rows)
            {
                row.Height = ScaleValue(64);
            }

            grid.ClearSelection();
        }

        // Adjusts dimensions according to the screen's display scaling
        private int ScaleValue(int value)
        {
            return (int)Math.Round(value * DeviceDpi / 96f);
        }

        // Reload the matches when the refresh button is clicked
        private void buttonRefresh_Click(object? sender, EventArgs e)
        {
            LoadPendingRequests();
            LoadMatches();
            UpdateGamesCard();
        }

        // Retrieves the current user's ID using their profile ID
        private int GetCurrentUserID()
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                return databaseContext.Profiles
                    .Where(profile => profile.ProfileID == currentProfileID)
                    .Select(profile => profile.UserID)
                    .FirstOrDefault();
            }
        }

        // Updates the games card with the number of games awaiting the user's turn
        private void UpdateGamesCard()
        {
            try
            {
                int yourTurn = GameHelper.CountYourTurn(GetCurrentUserID());

                if (yourTurn == 0)
                {
                    labelGamesSubtitle.Text = "Challenge your matches to a game";
                }
                else if (yourTurn == 1)
                {
                    labelGamesSubtitle.Text = "1 game waiting for you";
                }
                else
                {
                    labelGamesSubtitle.Text = yourTurn + " games waiting for you";
                }
            }
            catch (Exception)
            {
                labelGamesSubtitle.Text = "Challenge your matches to a game";
            }
        }

        // Opens the games form and refreshes the match and game information when it closes
        private void buttonOpenGames_Click(object? sender, EventArgs e)
        {
            int userID;

            try
            {
                userID = GetCurrentUserID();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open games: " + (ex.InnerException ?? ex).Message, "Games",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (userID == 0)
            {
                MessageBox.Show("Your profile could not be found.", "Games",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MainForm.ShowPageOrDialog(this, new GamesForm(userID), RefreshAfterGames);
        }

        private void RefreshAfterGames()
        {
            if (!IsDisposed)
            {
                LoadMatches();
                UpdateGamesCard();
            }
        }

        // Filter mutual matches based on the search text
        private void textBoxSearch_TextChanged(object? sender, EventArgs e)
        {
            string searchText = textBoxSearch.Text.Trim();

            List<DatingProfile> filteredMatches = allMatches
                .Where(datingProfile =>
                    datingProfile.Name.Contains(
                        searchText, StringComparison.OrdinalIgnoreCase) ||
                    datingProfile.Location.Contains(
                        searchText, StringComparison.OrdinalIgnoreCase) ||
                    datingProfile.Gender.Contains(
                        searchText, StringComparison.OrdinalIgnoreCase) ||
                    datingProfile.Age.ToString().Contains(searchText))
                .ToList();

            dataGridViewMatches.DataSource = filteredMatches;
            dataGridViewMatches.ClearSelection();
        }

        // Open the selected mutual match's details
        private void dataGridViewMatches_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            // Ignore clicks on column headers
            if (e.RowIndex < 0)
                return;

            // Retrieve the selected mutual match
            if (dataGridViewMatches.Rows[e.RowIndex].DataBoundItem
                is DatingProfile selectedProfile)
            {
                ViewProfileForm viewProfileForm =
                    new ViewProfileForm(currentProfileID, selectedProfile.ProfileID);

                MainForm.ShowPageOrDialog(this, viewProfileForm, ReloadMatches);
            }
        }

        // Opens the selected profile from the confirmed matches or pending requests tab
        private void buttonViewProfile_Click(object? sender, EventArgs e)
        {
            DatingProfile? profile = null;

            // Check which tab is currently selected.
            if (tabControlMatches.SelectedTab == tabPagePending)
            {
                profile = dataGridViewPending.CurrentRow?.DataBoundItem
                    as DatingProfile;
            }
            else if (tabControlMatches.SelectedTab == tabPageConfirmed)
            {
                profile = dataGridViewMatches.CurrentRow?.DataBoundItem
                    as DatingProfile;
            }

            if (profile == null)
            {
                MessageBox.Show("Please select a profile first.");
                return;
            }

            ViewProfileForm viewProfileForm =
                new ViewProfileForm(currentProfileID, profile.ProfileID);

            MainForm.ShowPageOrDialog(this, viewProfileForm, ReloadMatches);
        }

        private void ReloadMatches()
        {
            if (!IsDisposed)
            {
                LoadMatches();
            }
        }

        // Adjusts the width and position of the statistics panels when the window is resized
        private void ResizeStatisticsPanels()
        {
            int margin = ScaleValue(24);
            int spacing = ScaleValue(16);

            int availableWidth = roundedPanelTotalMatches.Parent!.ClientSize.Width;

            int panelWidth =
                (availableWidth - (margin * 2) - (spacing * 2)) / 3;

            if (panelWidth <= 0)
                return;

            roundedPanelTotalMatches.Width = panelWidth;
            roundedPanelNewMatches.Width = panelWidth;
            roundedPanelConversations.Width = panelWidth;

            roundedPanelTotalMatches.Left = margin;

            roundedPanelNewMatches.Left = roundedPanelTotalMatches.Right + spacing;

            roundedPanelConversations.Left = roundedPanelNewMatches.Right + spacing;
        }

        // Closes the mutual matches form
        private void buttonBack_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void labelMutualMessage_Click(object sender, EventArgs e)
        {

        }

        private void labelMutualMatch_Click(object sender, EventArgs e)
        {

        }

        private void labelMutualMatchesIcon_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewMatches_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void labelSubtitle_Click(object sender, EventArgs e)
        {

        }

        private void labelMutualAssistantSubtitle_Click(object sender, EventArgs e)
        {

        }

        // Draws a circular profile picture or displays the user's initial
        private void dataGridViewMatches_CellPainting(
            object? sender, DataGridViewCellPaintingEventArgs e)
        {        
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dataGridViewMatches.Columns[e.ColumnIndex].Name
                != "ProfilePicture")
                return;

            if (e.Graphics == null)
                return;

            e.PaintBackground(e.CellBounds, true);

            int pictureSize = Math.Min(
                ScaleValue(48),
                Math.Min(e.CellBounds.Width - ScaleValue(12),
                        e.CellBounds.Height - ScaleValue(12)));

            if (pictureSize <= 0)
                return;

            int x = e.CellBounds.X +
                (e.CellBounds.Width - pictureSize) / 2;

            int y = e.CellBounds.Y +
                (e.CellBounds.Height - pictureSize) / 2;

            Rectangle pictureBounds =
                new Rectangle(x, y, pictureSize, pictureSize);

            GraphicsState graphicsState = e.Graphics.Save();

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using GraphicsPath path = new GraphicsPath();
            path.AddEllipse(pictureBounds);

            // Scales and crops the profile picture to fit the circular area
            if (e.Value is Image profilePicture)
            {
                e.Graphics.SetClip(path);

                float scale = Math.Max(
                    (float)pictureSize / profilePicture.Width,
                    (float)pictureSize / profilePicture.Height);

                float width = profilePicture.Width * scale;
                float height = profilePicture.Height * scale;

                e.Graphics.DrawImage(
                    profilePicture,
                    x + (pictureSize - width) / 2,
                    y + (pictureSize - height) / 2,
                    width,
                    height);
            }
            else
            {
                // Displays the user's initial when no profile picture is available
                using SolidBrush backgroundBrush =
                    new SolidBrush(ColorTranslator.FromHtml("#F6E8ED"));

                e.Graphics.FillEllipse(backgroundBrush, pictureBounds);

                string name = Convert.ToString(
                    dataGridViewMatches.Rows[e.RowIndex]
                    .Cells["Name"].Value) ?? "";

                string initial = string.IsNullOrWhiteSpace(name)
                    ? "?"
                    : name.Trim().Substring(0, 1).ToUpper();

                TextRenderer.DrawText(
                    e.Graphics,
                    initial,
                    dataGridViewMatches.Font,
                    pictureBounds,
                    ColorTranslator.FromHtml("#8B1E3F"),
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter);
            }

            e.Graphics.Restore(graphicsState);

            e.Paint(e.CellBounds, DataGridViewPaintParts.Border);

            e.Handled = true;
        }

        // Configures the colours, fonts, borders and selection style of the matches table
        private void StyleMatchesGrid()
        {
            dataGridViewMatches.BackgroundColor = Color.White;
            dataGridViewMatches.BorderStyle = BorderStyle.None;

            dataGridViewMatches.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dataGridViewMatches.GridColor =
                ColorTranslator.FromHtml("#EEEEEE");

            dataGridViewMatches.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            dataGridViewMatches.EnableHeadersVisualStyles = false;

            dataGridViewMatches.ColumnHeadersDefaultCellStyle.BackColor =
                Color.White;

            dataGridViewMatches.ColumnHeadersDefaultCellStyle.ForeColor =
                ColorTranslator.FromHtml("#8B1E3F");

            dataGridViewMatches.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold);

            dataGridViewMatches.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dataGridViewMatches.ColumnHeadersHeight = ScaleValue(40);

            // Add spacing below the column headings
            dataGridViewMatches.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(0, 0, 0, ScaleValue(4));

            dataGridViewMatches.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dataGridViewMatches.DefaultCellStyle.BackColor =
                Color.White;

            dataGridViewMatches.DefaultCellStyle.ForeColor =
                Color.FromArgb(40, 30, 35);

            dataGridViewMatches.DefaultCellStyle.SelectionBackColor =
                ColorTranslator.FromHtml("#F6E8ED");

            dataGridViewMatches.DefaultCellStyle.SelectionForeColor =
                ColorTranslator.FromHtml("#8B1E3F");

            dataGridViewMatches.DefaultCellStyle.Font =
                new Font("Segoe UI", 10.2F);

            dataGridViewMatches.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;

            dataGridViewMatches.RowTemplate.Height = ScaleValue(64);

            dataGridViewMatches.RowHeadersVisible = false;
            dataGridViewMatches.AllowUserToResizeRows = false;

            dataGridViewMatches.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridViewMatches.Cursor = Cursors.Hand;
        }

        // Closes the mutual matches form when the rounded back button is clicked
        private void roundedMutualButtonGoBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Make the statistics icons circular
        private void MakeIconCircular(Label iconLabel)
        {
            iconLabel.AutoSize = false;
            int iconSize = ScaleValue(40);
            iconLabel.Size = new Size(iconSize, iconSize);

            if (iconLabel.Parent != null)
            {
                iconLabel.Location = new Point(
                    iconLabel.Parent.Width - iconSize - ScaleValue(18),
                    (iconLabel.Parent.Height - iconSize) / 2);
            }
            iconLabel.TextAlign = ContentAlignment.MiddleCenter;

            using GraphicsPath graphicsPath = new GraphicsPath();

            graphicsPath.AddEllipse(
                0, 0, iconLabel.Width, iconLabel.Height);

            iconLabel.Region = new Region(graphicsPath);
        }
    }
}