using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using DateConnect.Data;
using DateConnect.Helpers;

namespace DateConnect.Forms
{
    public partial class PickMatchForm : Form
    {
        private readonly int userID;
        private readonly string gameType;

        private readonly Font nameFont = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
        private readonly Font statusFont = new Font("Segoe UI", 9F);
        private readonly Font initialsFont = new Font("Segoe UI", 10.2F, FontStyle.Bold);
        private readonly Font chevronFont = new Font("Segoe MDL2 Assets", 10.2F);

        public GamePlayer? SelectedPlayer { get; private set; }

        public PickMatchForm(int userID, string gameType)
        {
            InitializeComponent();
            this.userID = userID;
            this.gameType = gameType;

            labelSubtitle.Text = GameHelper.GetGameName(gameType) + " · only your matches show here";
            Load += (sender, e) => LoadMatches();
        }

        private int ScaleValue(int value)
        {
            return (int)Math.Round(value * DeviceDpi / 96f);
        }

        private void LoadMatches()
        {
            List<GamePlayer> players;
            HashSet<int> busyUserIDs;

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    players = GameHelper.GetMatchedPlayers(databaseContext, userID);

                    busyUserIDs = databaseContext.GameSessions
                        .Where(session => session.GameType == gameType &&
                                          session.Status == GameHelper.Waiting &&
                                          (session.Player1UserID == userID || session.Player2UserID == userID))
                        .Select(session => session.Player1UserID == userID ? session.Player2UserID : session.Player1UserID)
                        .ToHashSet();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load your matches: " + (ex.InnerException ?? ex).Message, "Games",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            flowLayoutPanelMatches.SuspendLayout();

            if (players.Count == 0)
            {
                Label emptyLabel = new Label();
                emptyLabel.AutoSize = false;
                emptyLabel.Font = statusFont;
                emptyLabel.ForeColor = GameStyle.MutedText;
                emptyLabel.Size = new Size(RowWidth(), ScaleValue(60));
                emptyLabel.Text = "You don't have any matches yet. When you match with someone, you can play together here.";
                flowLayoutPanelMatches.Controls.Add(emptyLabel);
            }

            foreach (GamePlayer player in players)
            {
                flowLayoutPanelMatches.Controls.Add(CreateRow(player, busyUserIDs.Contains(player.UserID)));
            }

            flowLayoutPanelMatches.ResumeLayout();
        }

        private int RowWidth()
        {
            return flowLayoutPanelMatches.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - ScaleValue(6);
        }

        private Control CreateRow(GamePlayer player, bool isBusy)
        {
            Panel row = new Panel();
            row.Size = new Size(RowWidth(), ScaleValue(60));
            row.Margin = new Padding(0, 0, 0, ScaleValue(4));
            row.BackColor = Color.White;
            row.Cursor = isBusy ? Cursors.Default : Cursors.Hand;

            int avatarSize = ScaleValue(40);
            Label avatarLabel = GameStyle.CreateAvatar(player.Name, player.Picture, avatarSize, initialsFont);
            avatarLabel.Location = new Point(ScaleValue(10), (row.Height - avatarSize) / 2);
            row.Controls.Add(avatarLabel);

            Label nameLabel = new Label();
            nameLabel.AutoSize = true;
            nameLabel.Font = nameFont;
            nameLabel.ForeColor = isBusy ? GameStyle.MutedText : GameStyle.DarkText;
            nameLabel.BackColor = Color.Transparent;
            nameLabel.UseMnemonic = false;
            nameLabel.Text = player.Name + (player.Age > 0 ? ", " + player.Age : "");
            row.Controls.Add(nameLabel);

            int textLeft = avatarLabel.Right + ScaleValue(12);

            if (isBusy)
            {
                Label statusLabel = new Label();
                statusLabel.AutoSize = true;
                statusLabel.Font = statusFont;
                statusLabel.ForeColor = GameStyle.MutedText;
                statusLabel.BackColor = Color.Transparent;
                statusLabel.Text = "You already have an open game";

                int textTop = (row.Height - nameLabel.PreferredHeight - statusLabel.PreferredHeight) / 2;
                nameLabel.Location = new Point(textLeft, textTop);
                statusLabel.Location = new Point(textLeft, textTop + nameLabel.PreferredHeight);
                row.Controls.Add(statusLabel);
            }
            else
            {
                nameLabel.Location = new Point(textLeft, (row.Height - nameLabel.PreferredHeight) / 2);

                Label chevronLabel = new Label();
                chevronLabel.AutoSize = false;
                chevronLabel.Size = new Size(ScaleValue(28), row.Height);
                chevronLabel.Location = new Point(row.Width - chevronLabel.Width - ScaleValue(8), 0);
                chevronLabel.Font = chevronFont;
                chevronLabel.ForeColor = GameStyle.MutedText;
                chevronLabel.BackColor = Color.Transparent;
                chevronLabel.TextAlign = ContentAlignment.MiddleCenter;
                chevronLabel.Text = "";
                row.Controls.Add(chevronLabel);

                foreach (Control part in row.Controls.Cast<Control>().Append(row).ToList())
                {
                    part.Cursor = Cursors.Hand;
                    part.Click += (sender, e) => ChoosePlayer(player);
                    part.MouseEnter += (sender, e) => SetRowColour(row, GameStyle.SoftRose);
                    part.MouseLeave += (sender, e) => SetRowColour(row, Color.White);
                }
            }

            using (GraphicsPath rowPath = RoundedPanel.CreateRoundedPath(new Rectangle(0, 0, row.Width, row.Height), 10))
            {
                row.Region = new Region(rowPath);
            }

            return row;
        }

        private void SetRowColour(Panel row, Color colour)
        {
            row.BackColor = colour;

            foreach (Control child in row.Controls)
            {
                child.Invalidate();
            }
        }

        private void ChoosePlayer(GamePlayer player)
        {
            SelectedPlayer = player;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
