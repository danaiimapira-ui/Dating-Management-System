using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DateConnect.Data;
using DateConnect.Models;

namespace DateConnect
{
    // Displays blocked accounts and allows the current user to unblock them.
    public partial class BlockedAccountsForm : Form
    {
        private readonly int userID;

        // Defines the colours and fonts used in the blocked accounts list.
        private readonly Color burgundy = Color.FromArgb(139, 30, 63);
        private readonly Color paleRose = Color.FromArgb(250, 228, 234);
        private readonly Color inputBorder = Color.FromArgb(223, 197, 204);
        private readonly Color lineColour = Color.FromArgb(240, 225, 230);
        private readonly Color darkText = Color.FromArgb(40, 30, 35);
        private readonly Color mutedText = Color.FromArgb(130, 100, 112);

        private readonly Font nameFont = new Font("Segoe UI", 11.4F, FontStyle.Bold);
        private readonly Font usernameFont = new Font("Segoe UI", 10.2F);
        private readonly Font dateFont = new Font("Segoe UI", 9.6F);
        private readonly Font initialsFont = new Font("Segoe UI", 12F, FontStyle.Bold);
        private readonly Font buttonFont = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);

        // Initialises the form and loads the current user's blocked accounts.
        public BlockedAccountsForm(int userID)
        {
            InitializeComponent();
            this.userID = userID;
            flowLayoutPanelBlocked.Resize += FlowLayoutPanelBlocked_Resize;
            LoadBlockedAccounts();
        }

        // Adjusts dimensions according to the screen's display scaling.
        private int ScaleForScreen(int value)
        {
            return (int)Math.Round(value * DeviceDpi / 96f);
        }

        // Calculates the row width while allowing space for the vertical scrollbar.
        private int RowWidth()
        {
            return Math.Max(ScaleForScreen(400), flowLayoutPanelBlocked.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
        }

        // Retrieves and displays blocked accounts, starting with the most recently blocked.
        private void LoadBlockedAccounts()
        {
            flowLayoutPanelBlocked.SuspendLayout();

            // Removes previous controls before refreshing the list.
            foreach (Control oldControl in flowLayoutPanelBlocked.Controls.Cast<Control>().ToList())
            {
                oldControl.Dispose();
            }

            flowLayoutPanelBlocked.Controls.Clear();

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    // Retrieves account details and any available profile information.
                    var blockedAccounts = (
                        from block in databaseContext.BlockedUsers
                        join account in databaseContext.UserAccounts
                            on block.BlockedUserID equals account.UserID
                        join profile in databaseContext.Profiles
                            on block.BlockedUserID equals profile.UserID into profileGroup
                        from profile in profileGroup.DefaultIfEmpty()
                        where block.BlockerUserID == userID
                        orderby block.BlockedAt descending
                        select new
                        {
                            BlockedUserID = block.BlockedUserID,
                            BlockedAt = block.BlockedAt,
                            Username = account.Username,
                            Name = profile != null ? profile.Name : account.Username,
                            Picture = profile != null ? profile.ProfilePictureData : null
                        }
                    ).ToList();

                    foreach (var blockedAccount in blockedAccounts)
                    {
                        flowLayoutPanelBlocked.Controls.Add(CreateRow(blockedAccount.BlockedUserID, blockedAccount.Name,
                            blockedAccount.Username, blockedAccount.BlockedAt, blockedAccount.Picture));
                    }

                    // Displays a message if the user has no blocked accounts.
                    if (blockedAccounts.Count == 0)
                    {
                        Label emptyLabel = new Label();
                        emptyLabel.AutoSize = true;
                        emptyLabel.Font = new Font("Segoe UI", 11F);
                        emptyLabel.ForeColor = mutedText;
                        emptyLabel.Margin = new Padding(4, 16, 4, 4);
                        emptyLabel.Text = "You haven't blocked anyone.";
                        flowLayoutPanelBlocked.Controls.Add(emptyLabel);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load your blocked accounts: " + (ex.InnerException ?? ex).Message);
            }
            finally
            {
                flowLayoutPanelBlocked.ResumeLayout();
            }
        }

        // Creates a row containing the blocked user's details and an Unblock button.
        private Panel CreateRow(int blockedUserID, string name, string username, DateTime blockedAt, byte[]? picture)
        {
            Panel rowPanel = new Panel();
            rowPanel.BackColor = Color.White;
            rowPanel.Size = new Size(RowWidth(), ScaleForScreen(78));
            rowPanel.Margin = new Padding(0);

            int avatarSize = ScaleForScreen(48);

            Label avatarLabel = new Label();
            avatarLabel.AutoSize = false;
            avatarLabel.Size = new Size(avatarSize, avatarSize);
            avatarLabel.Location = new Point(0, (rowPanel.Height - avatarSize) / 2);
            avatarLabel.BackColor = paleRose;
            avatarLabel.ForeColor = burgundy;
            avatarLabel.Font = initialsFont;
            avatarLabel.TextAlign = ContentAlignment.MiddleCenter;

            // Displays the profile picture or the user's initials if no picture is available.
            if (picture != null)
            {
                using (MemoryStream stream = new MemoryStream(picture))
                using (Image savedImage = Image.FromStream(stream))
                {
                    avatarLabel.Image = new Bitmap(savedImage, avatarSize, avatarSize);
                }
            }
            else
            {
                avatarLabel.Text = GetInitials(name);
            }

            // Creates a circular avatar.
            using (GraphicsPath circlePath = new GraphicsPath())
            {
                circlePath.AddEllipse(0, 0, avatarSize, avatarSize);
                avatarLabel.Region = new Region(circlePath);
            }

            rowPanel.Controls.Add(avatarLabel);

            int textLeft = avatarSize + ScaleForScreen(16);

            // Displays the user's name, username and the date they were blocked.
            Label nameLabel = new Label();
            nameLabel.AutoSize = true;
            nameLabel.Font = nameFont;
            nameLabel.ForeColor = darkText;
            nameLabel.Text = name;
            nameLabel.Location = new Point(textLeft, ScaleForScreen(14));
            rowPanel.Controls.Add(nameLabel);

            Label usernameLabel = new Label();
            usernameLabel.AutoSize = true;
            usernameLabel.Font = usernameFont;
            usernameLabel.ForeColor = mutedText;
            usernameLabel.Text = "@" + username;
            usernameLabel.Location = new Point(nameLabel.Left + nameLabel.PreferredWidth + ScaleForScreen(4),
                nameLabel.Top + (nameLabel.PreferredHeight - usernameLabel.PreferredHeight) / 2 + ScaleForScreen(1));
            rowPanel.Controls.Add(usernameLabel);

            Label dateLabel = new Label();
            dateLabel.AutoSize = true;
            dateLabel.Font = dateFont;
            dateLabel.ForeColor = mutedText;
            dateLabel.Text = "Blocked " + blockedAt.ToString("dd MMM yyyy");
            dateLabel.Location = new Point(textLeft, ScaleForScreen(42));
            rowPanel.Controls.Add(dateLabel);

            // Creates and positions the Unblock button on the right side of the row.
            RoundedButton unblockButton = new RoundedButton();
            unblockButton.Text = "Unblock";
            unblockButton.IconText = "";
            unblockButton.BackColor = Color.White;
            unblockButton.ForeColor = burgundy;
            unblockButton.BorderColor = inputBorder;
            unblockButton.HoverBackColor = paleRose;
            unblockButton.CornerRadius = 10;
            unblockButton.FlatStyle = FlatStyle.Flat;
            unblockButton.Font = buttonFont;
            unblockButton.Cursor = Cursors.Hand;
            unblockButton.UseVisualStyleBackColor = false;
            unblockButton.Size = new Size(ScaleForScreen(120), ScaleForScreen(40));
            unblockButton.Location = new Point(rowPanel.Width - unblockButton.Width - ScaleForScreen(8),
                (rowPanel.Height - unblockButton.Height) / 2);
            unblockButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            unblockButton.Click += (sender, e) => UnblockUser(blockedUserID, name);
            rowPanel.Controls.Add(unblockButton);

            // Adds a separator between account rows.
            Panel linePanel = new Panel();
            linePanel.BackColor = lineColour;
            linePanel.Dock = DockStyle.Bottom;
            linePanel.Height = 1;
            rowPanel.Controls.Add(linePanel);

            return rowPanel;
        }

        // Returns the initials of the user's first and last names.
        private string GetInitials(string name)
        {
            string[] parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
            {
                return "?";
            }

            if (parts.Length == 1)
            {
                return parts[0].Substring(0, 1).ToUpper();
            }

            return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpper();
        }

        // Requests confirmation before unblocking the selected user.
        private void UnblockUser(int blockedUserID, string name)
        {
            DialogResult answer = MessageBox.Show(
                "Unblock " + name + "?\n\nThey will be able to find you and message you again.",
                "Unblock user",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    // Removes the selected user's block record from the database.
                    List<BlockedUser> blocks = databaseContext.BlockedUsers
                        .Where(block => block.BlockerUserID == userID && block.BlockedUserID == blockedUserID)
                        .ToList();

                    databaseContext.BlockedUsers.RemoveRange(blocks);
                    databaseContext.SaveChanges();
                }
                // Refreshes the list after successfully unblocking the user.
                LoadBlockedAccounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to unblock this user: " + (ex.InnerException ?? ex).Message, "Unblock Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Adjusts the width of each account row when the panel is resized.
        private void FlowLayoutPanelBlocked_Resize(object? sender, EventArgs e)
        {
            int width = RowWidth();

            foreach (Control control in flowLayoutPanelBlocked.Controls)
            {
                if (control is Panel)
                {
                    control.Width = width;
                }
            }
        }

        // Closes the blocked accounts form.
        private void ButtonGoBack_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
