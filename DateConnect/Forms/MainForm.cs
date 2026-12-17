using DateConnect.Data;
using DateConnect.Forms;
using DateConnect.MachineLearning;
using DateConnect.Matching;
using DateConnect.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace DateConnect
{
    public partial class MainForm : Form
    {
        private int userID;
        private LoginForm loginForm;
        private bool isLoggingOut = false;
        private Button buttonNotification = null!;
        private Label labelUnreadMessages = null!;
        private Label labelNotificationCount = null!;
        private System.Windows.Forms.Timer notificationCountTimer = null!;
        private readonly MatchRepository mlRepository = new MatchRepository();
        private readonly MatchPredictionModel mlModel = new MatchPredictionModel();
        private System.Windows.Forms.Timer mlRetrainingTimer = null!;
        private bool isMlRetrainingCheckRunning = false;
        public MainForm(int userID, LoginForm loginForm)
        {
            InitializeComponent();
            this.userID = userID;
            this.loginForm = loginForm;
            SetupHomePage();

            // Notifications button
            buttonNotification = new Button();
            buttonNotification.Text = "Notifications";
            buttonNotification.Size = new Size(140, 35);
            buttonNotification.Location = new Point(20, 140);
            buttonNotification.Click += buttonNotification_Click;
            Controls.Add(buttonNotification);

            // Unread notification badge
            labelNotificationCount = new Label();
            labelNotificationCount.Size = new Size(28, 28);
            labelNotificationCount.Location = new Point(145, 143);
            labelNotificationCount.BackColor = Color.Red;
            labelNotificationCount.ForeColor = Color.White;
            labelNotificationCount.Font = new Font(
                "Segoe UI", 9F, FontStyle.Bold);
            labelNotificationCount.TextAlign = ContentAlignment.MiddleCenter;
            labelNotificationCount.BorderStyle = BorderStyle.None;
            labelNotificationCount.Visible = false;

            Controls.Add(labelNotificationCount);
            labelNotificationCount.BringToFront();

            // Automatically refresh unread notification count
            notificationCountTimer = new System.Windows.Forms.Timer();
            notificationCountTimer.Interval = 5000;
            notificationCountTimer.Tick += async (s, e) =>
                await LoadUnreadNotificationCountAsync();

            // Automatic ML.NET retraining timer
            mlRetrainingTimer = new System.Windows.Forms.Timer();
            mlRetrainingTimer.Interval = 24 * 60 * 60 * 1000;
            mlRetrainingTimer.Tick += async (s, e) =>
                await CheckMlRetrainingAsync();
            mlRetrainingTimer.Start();

            Shown += async (s, e) =>
                await CheckMlRetrainingAsync();

            PlaceNotificationBell();

            // Stop timers when MainForm closes
            FormClosed += (s, e) =>
            {
                notificationCountTimer.Stop();
                notificationCountTimer.Dispose();

                mlRetrainingTimer.Stop();
                mlRetrainingTimer.Dispose();

                if (!isLoggingOut)
                {
                    loginForm.Close();
                }
            };
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            MakeUnreadBadgeRound();
            timerUnreadMessages.Tick += timerUnreadMessages_Tick;
            timerUnreadMessages.Start();
            notificationCountTimer.Start();

            // Loads the counts and Top Picks together after the window appears
            await Task.WhenAll(
                LoadWelcomeNameAsync(),
                UpdateUnreadMessageCountAsync(),
                LoadUnreadNotificationCountAsync(),
                LoadTopPicksAsync());
        }

        // Shows the logged-in user's first name in the welcome banner
        private async Task LoadWelcomeNameAsync()
        {
            try
            {
                string? fullName = await Task.Run(() =>
                {
                    using DateConnectDbContext databaseContext = new DateConnectDbContext();

                    return databaseContext.Profiles
                        .Where(profile => profile.UserID == userID)
                        .Select(profile => profile.Name)
                        .FirstOrDefault();
                });

                if (IsDisposed)
                    return;

                string firstName = string.IsNullOrWhiteSpace(fullName)
                    ? ""
                    : fullName.Trim().Split(' ')[0];

                lblWelcomeTitle.Text = firstName == ""
                    ? "Welcome!"
                    : "Welcome, " + firstName + "!";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Could not load welcome name: " + ex.Message);
            }
        }

        private async Task LoadTopPicksAsync()
        {
            try
            {
                var repository = new MatchRepository();
                MatchProfile? viewer = await
        repository.LoadProfileAsync(userID);
                if (viewer == null)
                {
                    lblTopPicksSubtitle.Text = "Create your profile to see suggestions.";
                    return;
                }
                var candidates = await repository.LoadAllProfilesAsync();
                var excludedUsers = await repository.LoadExcludedUsersAsync(userID);
                var history = await repository.LoadActionsAsync(userID);

                // Scores the profiles on a background thread so the screen stays responsive
                var ranking = await Task.Run(() =>
                {
                    var engine = new MatchEngine(viewer, candidates);
                    engine.LoadExcludedUsers(excludedUsers);
                    engine.LoadHistory(history);
                    return engine.PreviewRanking();
                });
                int count = Math.Min(3, ranking.Count);

                foreach (Panel oldCard in pickCards)
                {
                    panelContent.Controls.Remove(oldCard);
                    oldCard.Dispose();
                }
                pickCards.Clear();

                for (int i = 0; i < count; i++)
                {
                    var match = ranking[i];
                    var profile = match.Profile;

                    string firstInterest = profile.InterestLabels.Count > 0
                        ? profile.InterestLabels[0]
                        : "";
                    string secondInterest = profile.InterestLabels.Count > 1
                        ? profile.InterestLabels[1]
                        : "";
                    string initials = string.IsNullOrWhiteSpace(profile.Name)
                        ? "?"
                        : profile.Name.Trim().Substring(0, 1).ToUpperInvariant();

                    byte[]? profilePhoto = await
                    repository.LoadProfilePhotoAsync(profile.UserId);

                    pickCards.Add(CreatePickCard(
                            $"{profile.Name}, {profile.Age}",
                            profile.LocationName,
                            $"{match.Compat.BaseScore:0}% compatible",
                            firstInterest,
                            secondInterest,
                            initials,
                            profilePhoto,
                            profile.UserId));
                }
                if (count == 0)
                    lblTopPicksSubtitle.Text = "No suggestions available yet";
                panelContent.Controls.AddRange(pickCards.ToArray());
                LayoutHome();
            }
            catch (Exception ex)
            {
                lblTopPicksSubtitle.Text = "Could not load suggestions";
                MessageBox.Show(ex.ToString(), "Top Picks loading error");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            isLoggingOut = true;
            loginForm.Show();
            loginForm.ClearLoginFields();
            this.Close();
        }

        // Opens the matching test screen
        private void buttonStartMatching_Click(object? sender, EventArgs e)
        {
            try
            {
                ShowPage(new MatchingSystemForm(userID, new MatchRepository()), navButtons[1]);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open matching: " + ex.Message);
            }
        }

        // Opens the notifications screen
        private void buttonNotification_Click(object? sender, EventArgs e)
        {
            try
            {
                ShowPage(new NotificationsForm(userID), null, () => _ = LoadUnreadNotificationCountAsync());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open notifications: " + ex.Message);
            }
        }

        // Open the profile of the logged-in user
        private void buttonMyProfile_Click(object sender, EventArgs e)
        {
            ProfileForm profileForm = new ProfileForm(userID);

            ShowPage(profileForm, null, () =>
            {
                if (profileForm.AccountDeleted)
                {
                    isLoggingOut = true;
                    loginForm.ClearLoginFields();
                    loginForm.Show();
                    this.Close();
                }
            });
        }

        private void buttonMutualMatches_Click(object sender, EventArgs e)
        {
            int profileID = GetProfileID();

            if (profileID == 0)
            {
                MessageBox.Show("Profile not found.");
                return;
            }

            ShowPage(new MutualMatchesForm(profileID) { AutoScroll = true }, navButtons[2]);
        }

        private int GetProfileID()
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                DatingProfile? profile = databaseContext.Profiles
                    .FirstOrDefault(profile => profile.UserID == userID);

                if (profile != null)
                {
                    return profile.ProfileID;
                }
            }

            return 0;
        }

        private void buttonMessaging_Click(object sender, EventArgs e)
        {
            ShowPage(new MessagingForm(userID), navButtons[3], () => _ = UpdateUnreadMessageCountAsync());
        }

        private void buttonAskCupid_Click(object sender, EventArgs e)
        {
            ShowPage(new ChatbotForm(userID), navButtons[4]);
        }


        private void buttonFeed_Click(object sender, EventArgs e)
        {
            ShowPage(new FeedForm(userID), buttonFeed);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            ShowPage(new SearchHistoryForm(userID, searchBox), navButtons[5]);
        }

        // Makes the unread message badge circular
        private void MakeUnreadBadgeRound()
        {
            labelUnreadMessages.AutoSize = false;
            labelUnreadMessages.Size = new Size(Scaled(28), Scaled(28));
            labelUnreadMessages.Padding = new Padding(0);
            labelUnreadMessages.Margin = new Padding(0);
            labelUnreadMessages.BackColor = Color.White;
            labelUnreadMessages.ForeColor = homeBurgundy;
            labelUnreadMessages.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            labelUnreadMessages.TextAlign = ContentAlignment.MiddleCenter;
            labelUnreadMessages.UseCompatibleTextRendering = true;
            labelUnreadMessages.Paint -= LabelUnreadMessages_Paint;
            labelUnreadMessages.Paint += LabelUnreadMessages_Paint;
            labelUnreadMessages.BringToFront();
        }

        private void LabelUnreadMessages_Paint(object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.Clear(labelUnreadMessages.Parent?.BackColor ?? BackColor);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (SolidBrush circleBrush = new SolidBrush(labelUnreadMessages.BackColor))
            {
                graphics.FillEllipse(circleBrush, 0, 0, labelUnreadMessages.Width - 1, labelUnreadMessages.Height - 1);
            }

            TextRenderer.DrawText(graphics, labelUnreadMessages.Text, labelUnreadMessages.Font,
                labelUnreadMessages.ClientRectangle, labelUnreadMessages.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }

        // Counts unread messages on a background thread and updates the badge
        private async Task UpdateUnreadMessageCountAsync()
        {
            try
            {
                int unreadCount = await Task.Run(() =>
                {
                    using DateConnectDbContext databaseContext = new DateConnectDbContext();

                    return databaseContext.Messages
                        .Count(message => message.ReceiverID == userID
                                       && !message.IsRead);
                });

                if (IsDisposed)
                    return;

                labelUnreadMessages.Text = unreadCount > 99
                    ? "99+"
                    : unreadCount.ToString();

                labelUnreadMessages.Visible = unreadCount > 0;
                labelUnreadMessages.BringToFront();
                labelUnreadMessages.Invalidate();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Could not load unread message count: " + ex.Message);
            }
        }

        // Refreshes the unread message count every five seconds
        private async void timerUnreadMessages_Tick(object? sender, EventArgs e)
        {
            await UpdateUnreadMessageCountAsync();
        }

        // Counts unread notifications on a background thread and updates the bell badge
        private async Task LoadUnreadNotificationCountAsync()
        {
            try
            {
                int unreadCount = await Task.Run(() =>
                {
                    using DateConnectDbContext context = new DateConnectDbContext();

                    int unreadNotifications = context.Notifications.Count(
                        notification =>
                            notification.UserID == userID &&
                                !notification.IsRead);

                    int unreadMessageSenders = context.Messages
                        .Where(message => message.ReceiverID == userID && !message.IsRead)
                        .Select(message => message.SenderID)
                        .Distinct()
                        .Count();

                    return unreadNotifications + unreadMessageSenders;
                });

                if (IsDisposed)
                    return;

                if (unreadCount > 0)
                {
                    labelNotificationCount.Text =
                        unreadCount > 99 ? "99+" : unreadCount.ToString();

                    labelNotificationCount.Visible = true;
                }
                else
                {
                    labelNotificationCount.Visible = false;
                }
            }
            catch (Exception ex)
            {
                // Do not interrupt the main screen if counting fails.
                System.Diagnostics.Debug.Write("Could not load notification count:" + ex.Message);
            }
        }

        // Search Users lives in Controls/SearchUsersControl
        private void buttonSearch_Click(object sender, EventArgs e)
        {
            try
            {
                // Search Users is a control, so it is wrapped in a form that ShowPage can display
                var searchControl = new DateConnect.Controls.SearchUsersControl(userID);
                searchControl.Dock = DockStyle.Fill;

                Form host = new Form { BackColor = homePageBack };
                host.Controls.Add(searchControl);

                ShowPage(host, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Could not open Search Users");
            }
        }

        // ---------- Colours (same burgundy as MessagingForm) ----------
        private static readonly Color homeBurgundy = Color.FromArgb(128, 0, 32);
        private static readonly Color homeBurgundyLight = Color.FromArgb(174, 48, 84);
        private static readonly Color homePaleRose = Color.FromArgb(250, 228, 234);
        private static readonly Color homePageBack = Color.FromArgb(246, 242, 243);
        private static readonly Color homeBorder = Color.FromArgb(232, 205, 213);
        private static readonly Color homeText = Color.FromArgb(40, 30, 35);
        private static readonly Color homeMuted = Color.FromArgb(110, 100, 105);

        // ---------- Controls created in code ----------
        private DateConnect.Controls.TopBarSearch searchBox = null!;
        private Panel panelContent = null!;
        private Label lblConnectionsTitle = null!;
        private Label lblConnectionsSubtitle = null!;
        private Label lblHomeFooter = null!;
        private Panel cardMutual = null!;
        private Panel cardMessages = null!;
        private Panel cardCupid = null!;

        // Step B will fill this list with the three profile cards
        private readonly List<Panel> pickCards = new List<Panel>();

        private void SetupHomePage()
        {
            MinimumSize = new Size(Scaled(1100), Scaled(650));

            WindowState = FormWindowState.Maximized;

            // ---- Scrolling area on the right-hand side ----
            panelContent = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = homePageBack
            };
            Controls.Add(panelContent);
            panelContent.BringToFront(); // Fill panels must be docked last
            panelContent.SizeChanged += (s, e) => LayoutHome();
            panelContent.MouseEnter += (s, e) => panelContent.Focus();

            SetupPageHost();


            // The Home title, banner and Top Picks labels move into the scrolling area.
            // (lblTopPicksTitle and lblTopPicksSubtitle were accidentally inside the banner.)
            foreach (Control c in new Control[]
            {
                lblHomeTitle, lblHomeSubtitle, panelWelcome,
                lblTopPicksTitle, lblTopPicksSubtitle
            })
            {
                c.Parent?.Controls.Remove(c);
                panelContent.Controls.Add(c);
            }

            // ---- Text colours and sizes ----
            lblHomeTitle.ForeColor = homeText;
            lblHomeSubtitle.ForeColor = homeMuted;
            lblTopPicksTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTopPicksTitle.ForeColor = homeText;
            lblTopPicksSubtitle.ForeColor = homeMuted;

            SetupHeader();
            SetupSidebar();
            SetupBanner();

            // ---- Your Connections section ----
            lblConnectionsTitle = MakeHomeLabel("Your Connections", 17F, FontStyle.Bold, homeText);
            lblConnectionsSubtitle = MakeHomeLabel("Keep in touch with the people you meet.", 12F, FontStyle.Regular, homeMuted);

            cardMutual = CreateLinkCard("Mutual Matches", "Explore your connections", "♥", false,
                () => buttonMutualMatches_Click(this, EventArgs.Empty));
            cardMessages = CreateLinkCard("Messages", "Continue your conversations", "✉", false,
                () => buttonMessaging_Click(this, EventArgs.Empty));
            cardCupid = CreateLinkCard("Ask Cupid", "Your personal AI dating assistant.", "♥", true,
                () => buttonAskCupid_Click(this, EventArgs.Empty));

            lblHomeFooter = MakeHomeLabel("DateConnect · Find your connection", 10F, FontStyle.Regular, homeMuted);
            lblHomeFooter.AutoSize = false;
            lblHomeFooter.TextAlign = ContentAlignment.MiddleCenter;

            panelContent.Controls.AddRange(new Control[]
            {
                lblConnectionsTitle, lblConnectionsSubtitle,
                cardMutual, cardMessages, cardCupid, lblHomeFooter
            });


            panelContent.Controls.AddRange(pickCards.ToArray());

            LayoutHome();
        }

        // ---------- Top bar ----------
        private void SetupHeader()
        {
            lblBrand.Text = "♥ DateConnect";

            // The ☰ icon hides and shows the sidebar
            lblMenu.Cursor = Cursors.Hand;
            lblMenu.Click += (s, e) => panelSidebar.Visible = !panelSidebar.Visible;

            // "My Profile" in the top bar runs the same code as your old My Profile button
            lblProfile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblProfile.Cursor = Cursors.Hand;
            lblProfile.Click += (s, e) => buttonMyProfile_Click(this, EventArgs.Empty);

            int profileRight = lblProfile.Right;
            lblProfile.Text = "👤";
            lblProfile.Left = profileRight - lblProfile.Width;
            new ToolTip(components).SetToolTip(lblProfile, "My Profile");

            panelHeader.Controls.Remove(txtMainSearch);

            searchBox = new DateConnect.Controls.TopBarSearch(userID, page => ShowPage(page, null));
            panelHeader.Controls.Add(searchBox);
        }

        // Fits the search box between the brand name and the bell on any screen size
        private void LayoutHeaderSearch()
        {
            if (searchBox == null || buttonNotification == null)
                return;

            int spaceLeft = lblBrand.Right + Scaled(30);
            int spaceRight = buttonNotification.Left - Scaled(20);
            int availableWidth = spaceRight - spaceLeft;

            bool searchFits = availableWidth >= searchBox.SmallestWidth;
            searchBox.Visible = searchFits;
            if (!searchFits)
                return;

            int boxWidth = Math.Min(searchBox.WidestWidth, availableWidth);
            int boxLeft = Math.Max(spaceLeft, (panelHeader.ClientSize.Width - boxWidth) / 2);

            if (boxLeft + boxWidth > spaceRight)
                boxLeft = spaceRight - boxWidth;

            searchBox.SetBounds(boxLeft, (panelHeader.ClientSize.Height - searchBox.Height) / 2,
                boxWidth, searchBox.Height);
        }

        // ---------- Sidebar ----------
        private void SetupSidebar()
        {
            // Hidden, not deleted: their old click code is still used
            labelWelcome.Visible = false;     // the "DateConnect" label
            buttonMyProfile.Visible = false;  // now in the top bar
            buttonSearch.Visible = false;     // now the top search box

            // buttonMessaging was sitting loose on the form: put it in the sidebar
            buttonMessaging.Parent?.Controls.Remove(buttonMessaging);
            panelSidebar.Controls.Add(buttonMessaging);
            buttonMessaging.Visible = true;

            buttonFeed.Parent?.Controls.Remove(buttonFeed);
            panelSidebar.Controls.Add(buttonFeed);

            // New sidebar button for Start Matching
            Button buttonNavStartMatching = new Button();
            panelSidebar.Controls.Add(buttonNavStartMatching);
            buttonNavStartMatching.Click += (s, e) => OpenStartMatching();

            Button[] nav =
            {
                buttonHome, buttonNavStartMatching, buttonMutualMatches,
                buttonMessaging, buttonAskCupid, buttonSearchHistory, buttonFeed
            };

            navButtons = nav;

            // Make sure every nav button really lives inside the sidebar panel
            foreach (Button navBtn in nav)
            {
                if (navBtn.Parent != panelSidebar)
                    panelSidebar.Controls.Add(navBtn);
                navBtn.BringToFront();
            }

            string[] names =
            {
                "Home", "Start Matching", "Mutual Matches",
                "Messages", "Ask Cupid", "Search History", "Moments"
            };

            for (int i = 0; i < nav.Length; i++)
            {
                StyleNavButton(nav[i], names[i], Scaled(30 + i * 64), i == 0);
            }

            string[] iconGlyphs =
            {
                "\uE80F", // Home
                "\uE006", // Start Matching (heart)
                "\uE716", // Mutual Matches (people)
                "\uE8BD", // Messages
                "\uE82F", // Ask Cupid (lightbulb)
                "\uE81C", // Search History
                "\uE722"  // Moments (camera)
            };

            for (int i = 0; i < nav.Length; i++)
                AddNavIcon(nav[i], iconGlyphs[i]);

            // Unread-messages badge on the Messages button
            labelUnreadMessages = new Label
            {
                AutoSize = false,
                Size = new Size(Scaled(28), Scaled(28)),
                Location = new Point(buttonMessaging.Width - Scaled(28 + 16), Scaled(13)),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = homeBurgundy,
                Visible = false
            };

            // Puts the unread badge on the Messages button and makes it open Messages too
            buttonMessaging.Controls.Add(labelUnreadMessages);
            labelUnreadMessages.Click += (s, e) => buttonMessaging_Click(this, EventArgs.Empty);

            // Home scrolls the page back to the top
            buttonHome.Click += (s, e) => ShowHome();

            // Logout stays at the bottom of the sidebar
            StyleNavButton(buttonLogout, "Logout", 0, false);
            AddNavIcon(buttonLogout, "\uE7E8"); // Logout
            panelSidebar.Resize += (s, e) => PositionLogout();
            PositionLogout();

        }
        private void PositionLogout()
        {
            buttonLogout.Location = new Point(Scaled(15), panelSidebar.Height - buttonLogout.Height - Scaled(24));
        }

        private void StyleNavButton(Button b, string text, int top, bool selected)
        {
            b.AutoSize = false;
            b.Text = text;
            b.Size = new Size(panelSidebar.ClientSize.Width - Scaled(30), Scaled(54));
            b.Location = new Point(Scaled(15), top);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = homeBurgundyLight;
            b.UseVisualStyleBackColor = false;
            b.BackColor = selected ? homeBurgundyLight : homeBurgundy;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 13F);
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.Padding = new Padding(Scaled(20), 0, 0, 0);
            b.Cursor = Cursors.Hand;
            b.Visible = true;
            b.Dock = DockStyle.None;
            b.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            ApplyRoundedRegion(b, 14);
        }

        private void AddNavIcon(Button b, string glyph)
        {
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.Padding = new Padding(Scaled(46), 0, 0, 0);

            b.Paint += (s, e) =>
            {
                using (Font iconFont = new Font("Segoe MDL2 Assets", 13F))
                {
                    TextRenderer.DrawText(e.Graphics, glyph, iconFont,
                        new Rectangle(Scaled(12), 0, Scaled(32), b.Height), b.ForeColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            };
        }

        private Panel panelPage = null!;
        private Form? currentPage;
        private readonly Stack<Form> previousPages = new Stack<Form>();
        private Button[] navButtons = Array.Empty<Button>();

        private void SetupPageHost()
        {
            panelPage = new Panel { Dock = DockStyle.Fill, BackColor = homePageBack, Visible = false };
            Controls.Add(panelPage);
            panelPage.BringToFront();
        }

        private void ShowPage(Form page, Button? nav, Action? afterClose = null)
        {
            try
            {
                // Create the area for pages if it was not created at start-up
                if (panelPage == null)
                    SetupPageHost();

                if (!CloseCurrentPage())
                {
                    page.Dispose();
                    return;
                }

                AddPage(page, afterClose);
                HighlightNav(nav);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Could not open page");
            }
        }

        public static bool TryShowPage(Control from, Form page, Action? afterClose = null)
        {
            MainForm? mainForm = FindMainForm(from);

            if (mainForm == null || mainForm.IsDisposed)
            {
                return false;
            }

            mainForm.ShowPageOnTop(page, afterClose);
            return true;
        }

        private static MainForm? FindMainForm(Control from)
        {
            Control? control = from;

            while (control != null)
            {
                MainForm? mainForm = control as MainForm;

                if (mainForm != null)
                {
                    return mainForm;
                }

                control = control.Parent;
            }

            return null;
        }

        public static void ShowPageOrDialog(IWin32Window owner, Form page, Action? afterClose = null)
        {
            Control? ownerControl = owner as Control;

            if (ownerControl != null && TryShowPage(ownerControl, page, afterClose))
            {
                return;
            }

            using (page)
            {
                page.ShowDialog(owner);
            }

            if (afterClose != null)
            {
                afterClose();
            }
        }

        private void ShowPageOnTop(Form page, Action? afterClose)
        {
            try
            {
                if (currentPage != null)
                {
                    currentPage.Hide();
                    previousPages.Push(currentPage);
                    currentPage = null;
                }

                AddPage(page, afterClose);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Could not open page");
            }
        }

        private void AddPage(Form page, Action? afterClose)
        {
            panelContent.Visible = false;
            panelPage.Visible = true;
            panelPage.BringToFront();

            currentPage = page;
            page.TopLevel = false;

            if (page.FormBorderStyle == FormBorderStyle.FixedDialog)
            {
                Size dialogSize = page.ClientSize;
                page.FormBorderStyle = FormBorderStyle.None;
                page.ClientSize = dialogSize;
                page.Anchor = AnchorStyles.None;
                page.Location = new Point(
                    Math.Max(0, (panelPage.ClientSize.Width - page.Width) / 2),
                    Math.Max(0, (panelPage.ClientSize.Height - page.Height) / 2));
            }
            else
            {
                page.FormBorderStyle = FormBorderStyle.None;
                page.MinimumSize = Size.Empty;
                page.Dock = DockStyle.Fill;
            }

            page.FormClosed += (s, e) => OnPageClosed(page, afterClose);

            panelPage.Controls.Add(page);
            page.Show();
            page.BringToFront();
        }

        private void OnPageClosed(Form page, Action? afterClose)
        {
            bool wasShowing = currentPage == page;

            if (wasShowing)
            {
                currentPage = null;
            }

            if (afterClose != null)
            {
                afterClose();
            }

            if (IsDisposed || Disposing)
            {
                return;
            }

            if (wasShowing && currentPage == null)
            {
                ShowPreviousPage();
            }
        }

        private void ShowPreviousPage()
        {
            while (previousPages.Count > 0)
            {
                Form previous = previousPages.Pop();

                if (!previous.IsDisposed)
                {
                    currentPage = previous;
                    previous.Show();
                    return;
                }
            }

            ShowHome();
        }

        private bool CloseCurrentPage()
        {
            Form? old = currentPage;
            currentPage = null; // so its FormClosed does not jump back to Home

            if (old != null)
            {
                bool closed = false;
                old.FormClosed += (s, e) => closed = true;
                old.Close();

                if (!closed && !old.IsDisposed)
                {
                    currentPage = old;
                    return false;
                }

                old.Dispose();
            }

            while (previousPages.Count > 0)
            {
                Form previous = previousPages.Pop();
                previous.Close();
                previous.Dispose();
            }

            return true;
        }

        private void ShowHome()
        {
            if (!CloseCurrentPage())
                return;

            panelPage.Visible = false;
            panelContent.Visible = true;
            panelContent.AutoScrollPosition = new Point(0, 0);
            HighlightNav(buttonHome);
        }

        private void HighlightNav(Button? active)
        {
            foreach (Button b in navButtons)
                b.BackColor = b == active ? homeBurgundyLight : homeBurgundy;
        }


        // ---------- Welcome banner ----------
        private void SetupBanner()
        {
            lblBannerEyebrow.Location = new Point(Scaled(40), Scaled(24));
            lblWelcomeTitle.Location = new Point(Scaled(36), Scaled(48));

            lblWelcomeSubtitle.Font = new Font("Segoe UI", 12F);
            lblWelcomeSubtitle.Location = new Point(Scaled(40), Scaled(108));

            lblWelcomeDescription.Font = new Font("Segoe UI", 12F);
            lblWelcomeDescription.Location = new Point(Scaled(40), Scaled(134));

            buttonStartMatching.AutoSize = false;
            buttonStartMatching.Size = new Size(Scaled(210), Scaled(46));
            buttonStartMatching.Location = new Point(Scaled(40), Scaled(174));
            buttonStartMatching.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonStartMatching.Cursor = Cursors.Hand;
            buttonStartMatching.Click += (s, e) => OpenStartMatching();

            foreach (Label bannerLabel in new Label[]
            {
                lblBannerEyebrow, lblWelcomeTitle, lblWelcomeSubtitle, lblWelcomeDescription
            })
            {
                bannerLabel.BackColor = Color.Transparent;
            }

            ApplyRoundedRegion(buttonStartMatching, 12);
            ApplyRoundedRegion(panelWelcome, 18);

            panelWelcome.Paint += (s, e) =>
            {
                if (panelWelcome.Width <= 0 || panelWelcome.Height <= 0) return;

                using (LinearGradientBrush gradient = new LinearGradientBrush(
                    panelWelcome.ClientRectangle,
                    Color.FromArgb(105, 0, 27),     // deep burgundy (top-left)
                    Color.FromArgb(168, 38, 76),    // warm rose (bottom-right)
                    LinearGradientMode.ForwardDiagonal))
                {
                    e.Graphics.FillRectangle(gradient, panelWelcome.ClientRectangle);
                }
            };

            panelWelcome.Paint += PaintHeroHearts;
            panelWelcome.Resize += (s, e) => panelWelcome.Invalidate();

        }

        private void PlaceNotificationBell()
        {
            if (buttonNotification == null || labelNotificationCount == null)
                return;

            buttonNotification.Parent?.Controls.Remove(buttonNotification);
            labelNotificationCount.Parent?.Controls.Remove(labelNotificationCount);

            // The bell
            buttonNotification.Text = "🔔";
            buttonNotification.Font = new Font("Segoe UI", 16F);
            buttonNotification.FlatStyle = FlatStyle.Flat;
            buttonNotification.FlatAppearance.BorderSize = 0;
            buttonNotification.UseVisualStyleBackColor = false;
            buttonNotification.BackColor = homeBurgundy;
            buttonNotification.ForeColor = Color.White;
            buttonNotification.Size = new Size(Scaled(56), Scaled(48));
            buttonNotification.Cursor = Cursors.Hand;
            buttonNotification.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonNotification.Visible = true;

            // The number badge
            labelNotificationCount.AutoSize = false;
            labelNotificationCount.TextAlign = ContentAlignment.MiddleCenter;
            labelNotificationCount.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            labelNotificationCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ApplyRoundedRegion(labelNotificationCount, 11);

            panelHeader.Controls.Add(buttonNotification);
            panelHeader.Controls.Add(labelNotificationCount);

            bool snapping = false;

            void Snap()
            {
                if (snapping)
                    return;

                snapping = true;
                try
                {
                    buttonNotification.Location = new Point(lblProfile.Left - buttonNotification.Width - Scaled(20), Scaled(11));
                    buttonNotification.BringToFront();

                    labelNotificationCount.Size = new Size(Scaled(22), Scaled(22));
                    labelNotificationCount.Location = new Point(buttonNotification.Right - Scaled(28), Scaled(6));
                    labelNotificationCount.BackColor = Color.White;
                    labelNotificationCount.ForeColor = homeBurgundy;
                    labelNotificationCount.BringToFront();

                    LayoutHeaderSearch();
                }
                finally
                {
                    snapping = false;
                }
            }

            lblProfile.LocationChanged += (s, e) => Snap();
            panelHeader.Resize += (s, e) => Snap();
            labelNotificationCount.LocationChanged += (s, e) => Snap();
            labelNotificationCount.SizeChanged += (s, e) => Snap();
            labelNotificationCount.BackColorChanged += (s, e) => Snap();
            labelNotificationCount.ForeColorChanged += (s, e) => Snap();

            Snap();

            // Keep the bell visible even when there are no notifications
            buttonNotification.VisibleChanged += (s, e) =>
            {
                if (!buttonNotification.Visible)
                    buttonNotification.Visible = true;
            };
        }

        private static readonly Color heroHeartColor = Color.FromArgb(140, 255, 214, 224);

        private void PaintHeroHearts(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float w = panelWelcome.ClientSize.Width;
            float k = panelWelcome.ClientSize.Height / 230f;

            using Pen pen = new Pen(heroHeartColor, 2.5f * k);
            pen.LineJoin = LineJoin.Round;

            DrawHeart(g, pen, new RectangleF(w - 420 * k, 4 * k, 350 * k, 255 * k)); // big heart
            DrawHeart(g, pen, new RectangleF(w - 370 * k, 44 * k, 245 * k, 179 * k)); // heart inside it
            DrawHeart(g, pen, new RectangleF(w - 160 * k, 14 * k, 90 * k, 80 * k)); // small heart, top right
            DrawHeart(g, pen, new RectangleF(w - 463 * k, 149 * k, 60 * k, 52 * k)); // small heart, left
        }

        private static void DrawHeart(Graphics g, Pen pen, RectangleF r)
        {
            PointF P(float x, float y) => new PointF(r.X + x * r.Width, r.Y + y * r.Height);

            using GraphicsPath path = new GraphicsPath();
            path.AddBezier(P(0.50f, 1.00f), P(0.15f, 0.78f), P(0.00f, 0.50f), P(0.00f, 0.30f));
            path.AddBezier(P(0.00f, 0.30f), P(0.00f, 0.10f), P(0.12f, 0.00f), P(0.25f, 0.00f));
            path.AddBezier(P(0.25f, 0.00f), P(0.38f, 0.00f), P(0.47f, 0.10f), P(0.50f, 0.22f));
            path.AddBezier(P(0.50f, 0.22f), P(0.53f, 0.10f), P(0.62f, 0.00f), P(0.75f, 0.00f));
            path.AddBezier(P(0.75f, 0.00f), P(0.88f, 0.00f), P(1.00f, 0.10f), P(1.00f, 0.30f));
            path.AddBezier(P(1.00f, 0.30f), P(1.00f, 0.50f), P(0.85f, 0.78f), P(0.50f, 1.00f));
            path.CloseFigure();

            g.DrawPath(pen, path);
        }

        private void OpenStartMatching()
        {
            buttonStartMatching_Click(this, EventArgs.Empty);
        }

        // ---------- Positions everything; runs on start and on every resize ----------
        private void LayoutHome()
        {
            if (panelContent == null || panelContent.IsDisposed || cardCupid == null)
                return;

            panelContent.AutoScrollPosition = new Point(0, 0);

            int left = Scaled(30);
            int gap = Scaled(16);
            int width = Math.Max(Scaled(600), panelContent.ClientSize.Width - left * 2);
            int y = Scaled(15);

            lblHomeTitle.Location = new Point(left, y);
            lblHomeSubtitle.Location = new Point(left + Scaled(4), y + Scaled(54));

            panelWelcome.SetBounds(left, y + Scaled(92), width, Scaled(230));
            y = panelWelcome.Bottom + Scaled(28);

            // Top Picks
            lblTopPicksTitle.Location = new Point(left, y);
            lblTopPicksSubtitle.Location = new Point(left + Scaled(2), y + Scaled(38));
            y += Scaled(78);

            int cardHeight = Scaled(215);
            if (pickCards.Count > 0)
            {
                int cardWidth = (width - gap * (pickCards.Count - 1)) / pickCards.Count;
                for (int i = 0; i < pickCards.Count; i++)
                {
                    pickCards[i].SetBounds(left + i * (cardWidth + gap), y, cardWidth, cardHeight);
                }
            }
            y += cardHeight + Scaled(28);

            // Your Connections
            lblConnectionsTitle.Location = new Point(left, y);
            lblConnectionsSubtitle.Location = new Point(left + Scaled(2), y + Scaled(38));
            y += Scaled(78);

            int half = (width - gap) / 2;
            int linkCardHeight = Scaled(92);
            cardMutual.SetBounds(left, y, half, linkCardHeight);
            cardMessages.SetBounds(left + half + gap, y, half, linkCardHeight);
            y += linkCardHeight + gap;
            cardCupid.SetBounds(left, y, width, linkCardHeight);
            y += linkCardHeight + Scaled(24);

            lblHomeFooter.SetBounds(left, y, width, Scaled(30));
            y += Scaled(60);


            panelContent.AutoScrollMinSize = new Size(0, y);
        }

        // ---------- Small helpers ----------
        private static Label MakeHomeLabel(string text, float size, FontStyle style, Color color)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", size, style),
                ForeColor = color,
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }

        private static readonly Color[] avatarColours =
{
    Color.FromArgb(248, 225, 230),
    Color.FromArgb(250, 232, 220),
    Color.FromArgb(236, 223, 233),
    Color.FromArgb(244, 236, 222)
};

        private Panel CreatePickCard(
            string name, string location, string compatibility,
            string interest1, string interest2, string initials,
            byte[]? profilePhoto, int otherUserId)
        {
            Panel card = new Panel
            {
                BackColor = Color.White,
                Size = new Size(Scaled(350), Scaled(215))
            };
            ApplyRoundedRegion(card, 14);

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = HomeRoundedPath(
                    new Rectangle(0, 0, card.Width - 1, card.Height - 1), Scaled(14)))
                using (Pen pen = new Pen(homeBorder))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            };

            // ---- Photo (cropped to fill) or coloured initial ----
            Image? photoImage = null;
            if (profilePhoto != null && profilePhoto.Length > 0)
            {
                using (var stream = new System.IO.MemoryStream(profilePhoto))
                using (Image sourceImage = Image.FromStream(stream))
                {
                    photoImage = new Bitmap(sourceImage);
                }
            }

            int colourIndex = 0;
            foreach (char ch in name) colourIndex += ch;
            Color photoBack = avatarColours[colourIndex % avatarColours.Length];

            Panel photoPanel = new Panel
            {
                Location = new Point(Scaled(14), Scaled(14)),
                Size = new Size(Scaled(125), Scaled(187)),
                BackColor = photoBack
            };
            ApplyRoundedRegion(photoPanel, 12);

            photoPanel.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;

                Rectangle rect = new Rectangle(0, 0, photoPanel.Width, photoPanel.Height);

                if (photoImage != null)
                {
                    float scale = Math.Max(rect.Width / (float)photoImage.Width,
                                           rect.Height / (float)photoImage.Height);
                    float srcW = rect.Width / scale;
                    float srcH = rect.Height / scale;
                    float srcX = (photoImage.Width - srcW) / 2f;
                    float srcY = (photoImage.Height - srcH) / 2f;

                    g.DrawImage(photoImage, rect,
                        srcX, srcY, srcW, srcH, GraphicsUnit.Pixel);
                }
                else
                {
                    using (Font f = new Font("Segoe UI", 32F, FontStyle.Bold))
                    using (Brush b = new SolidBrush(homeBurgundy))
                    using (StringFormat sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    })
                    {
                        g.DrawString(initials, f, b, rect, sf);
                    }
                }
            };
            photoPanel.Disposed += (s, e) => photoImage?.Dispose();

            // ---- Name and location (same size on every card) ----
            Label nameLabel = MakeHomeLabel(name, 11F, FontStyle.Bold, homeText);
            nameLabel.AutoSize = false;
            nameLabel.Size = new Size(Scaled(185), Scaled(24));
            nameLabel.AutoEllipsis = true;
            nameLabel.Location = new Point(Scaled(152), Scaled(14));
            nameLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            Label locationLabel = MakeHomeLabel(location, 9F, FontStyle.Regular, homeMuted);
            locationLabel.AutoSize = false;
            locationLabel.Size = new Size(Scaled(185), Scaled(20));
            locationLabel.AutoEllipsis = true;
            locationLabel.Location = new Point(Scaled(152), Scaled(40));
            locationLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // ---- Compatibility text + score bar ----
            Label matchLabel = MakeHomeLabel(compatibility, 9.5F, FontStyle.Bold, homeBurgundy);
            matchLabel.Location = new Point(Scaled(152), Scaled(70));

            int percent = 0;
            foreach (char ch in compatibility)
            {
                if (!char.IsDigit(ch)) break;
                percent = percent * 10 + (ch - '0');
            }
            if (percent > 100) percent = 100;

            Panel scoreBar = new Panel
            {
                Location = new Point(Scaled(152), Scaled(94)),
                Size = new Size(Scaled(155), Scaled(6)),
                BackColor = Color.Transparent
            };
            scoreBar.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath track = HomeRoundedPath(
                    new Rectangle(0, 0, scoreBar.Width - 1, scoreBar.Height - 1), Scaled(3)))
                using (Brush trackBrush = new SolidBrush(homePaleRose))
                {
                    e.Graphics.FillPath(trackBrush, track);
                }

                int fillWidth = (scoreBar.Width - 1) * percent / 100;
                if (fillWidth >= Scaled(6))
                {
                    using (GraphicsPath fill = HomeRoundedPath(
                        new Rectangle(0, 0, fillWidth, scoreBar.Height - 1), Scaled(3)))
                    using (Brush fillBrush = new SolidBrush(homeBurgundy))
                    {
                        e.Graphics.FillPath(fillBrush, fill);
                    }
                }
            };

            scoreBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            scoreBar.Resize += (s, e) => scoreBar.Invalidate();

            // ---- Interest chips (sized to their text) ----
            int chipX = Scaled(152);
            Label? MakeChip(string text)
            {
                if (string.IsNullOrWhiteSpace(text)) return null;

                int width = TextRenderer.MeasureText(text, new Font("Segoe UI", 9F)).Width + Scaled(22);
                Label chip = new Label
                {
                    Text = text,
                    Location = new Point(chipX, Scaled(112)),
                    Size = new Size(width, Scaled(26)),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = homeText,
                    BackColor = homePaleRose
                };
                ApplyRoundedRegion(chip, 12);
                chipX += width + Scaled(6);
                return chip;
            }
            Label? chip1 = MakeChip(interest1);
            Label? chip2 = MakeChip(interest2);

            // ---- View Profile button ----
            Button viewProfile = new Button
            {
                Text = "View Profile",
                Location = new Point(Scaled(152), Scaled(154)),
                Size = new Size(Scaled(180), Scaled(38)),
                BackColor = homeBurgundy,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand
            };
            viewProfile.FlatAppearance.BorderSize = 0;
            viewProfile.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 0, 28);
            ApplyRoundedRegion(viewProfile, 10);
            viewProfile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            viewProfile.Resize += (s, e) => ApplyRoundedRegion(viewProfile, 10);
            viewProfile.Click += (s, e) => OpenPickProfile(otherUserId);

            card.Controls.AddRange(new Control[]
            {
        photoPanel, nameLabel, locationLabel, matchLabel, scoreBar, viewProfile
            });
            if (chip1 != null) card.Controls.Add(chip1);
            if (chip2 != null) card.Controls.Add(chip2);

            return card;
        }

        private void OpenPickProfile(int otherUserId)
        {
            try
            {
                int profileID;
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    DatingProfile? profile = databaseContext.Profiles
                        .FirstOrDefault(photo => photo.UserID == otherUserId);
                    if (profile == null)
                        return;
                    profileID = profile.ProfileID;
                }

                if (!ViewProfileForm.TryGetProfileIds(this, userID, profileID, out int currentProfileID))
                    return;

                ViewProfileForm viewProfileForm = new ViewProfileForm(currentProfileID, profileID);
                ShowPage(viewProfileForm, null, () =>
                {
                    // Refresh the picks if the person liked or unliked someone
                    if (viewProfileForm.MatchChanged)
                        _ = LoadTopPicksAsync();
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open profile:" + ex.Message);
            }
        }

        // White rounded card with an icon, title, subtitle and arrow
        private Panel CreateLinkCard(string title, string subtitle, string glyph, bool filled, Action onClick)
        {
            Panel card = new Panel { BackColor = Color.White, Cursor = Cursors.Hand };
            ApplyRoundedRegion(card, 14);

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using GraphicsPath path = HomeRoundedPath(new Rectangle(0, 0, card.Width - 1, card.Height - 1), Scaled(14));
                using Pen pen = new Pen(homeBorder);
                e.Graphics.DrawPath(pen, path);
            };

            Label icon = new Label
            {
                Text = glyph,
                AutoSize = false,
                Size = new Size(Scaled(60), Scaled(60)),
                Location = new Point(Scaled(18), Scaled(16)),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 18F),
                BackColor = filled ? homeBurgundy : homePaleRose,
                ForeColor = filled ? Color.White : homeBurgundy
            };
            ApplyRoundedRegion(icon, filled ? 30 : 12);

            Label labelTitle = MakeHomeLabel(title, 13F, FontStyle.Bold, filled ? homeBurgundy : homeText);
            labelTitle.Location = new Point(Scaled(96), Scaled(18));

            Label labelSubtitle = MakeHomeLabel(subtitle, 10F, FontStyle.Regular, homeMuted);
            labelSubtitle.Location = new Point(Scaled(98), Scaled(50));

            Label arrow = MakeHomeLabel("→", 16F, FontStyle.Regular, homeBurgundy);
            arrow.Location = new Point(0, Scaled(28));
            card.SizeChanged += (s, e) => arrow.Left = card.Width - Scaled(55);

            card.Controls.AddRange(new Control[] { icon, labelTitle, labelSubtitle, arrow });
            MakeClickable(card, onClick);
            return card;
        }

        // Makes the whole card (and everything on it) clickable
        private static void MakeClickable(Control control, Action onClick)
        {
            control.Cursor = Cursors.Hand;
            control.Click += (s, e) => onClick();

            foreach (Control child in control.Controls)
            {
                MakeClickable(child, onClick);
            }
        }

        // Converts a size designed at 100% display scaling to the current scaling
        private int Scaled(int value) => LogicalToDeviceUnits(value);

        // Rounded corners for any control; keeps them when it is resized
        private void ApplyRoundedRegion(Control control, int radius)
        {
            void Apply()
            {
                if (control.Width <= 0 || control.Height <= 0)
                    return;

                using GraphicsPath path = HomeRoundedPath(new Rectangle(0, 0, control.Width, control.Height), Scaled(radius));
                control.Region = new Region(path);
            }

            control.SizeChanged += (s, e) => Apply();
            Apply();
        }

        private static GraphicsPath HomeRoundedPath(Rectangle r, int radius)
        {
            int d = Math.Max(1, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Checks whether automatic ML.NET retraining is due.
        private async Task CheckMlRetrainingAsync()
        {
            if (isMlRetrainingCheckRunning)
                return;

            isMlRetrainingCheckRunning = true;

            try
            {
                // Loads the model and checks for retraining on a background thread
                string loadMessage = await Task.Run(() =>
                {
                    mlModel.LoadModel(out string message);
                    return message;
                });

                System.Diagnostics.Debug.WriteLine(
                    "ML.NET model: " + loadMessage);

                var result = await Task.Run(() =>
                    mlModel.TryRunScheduledRetrainingAsync(mlRepository));

                System.Diagnostics.Debug.WriteLine(
                    "ML.NET scheduled check: " + result.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "ML.NET automatic retraining error: " + ex.Message);
            }
            finally
            {
                isMlRetrainingCheckRunning = false;
            }
        }
    }
}