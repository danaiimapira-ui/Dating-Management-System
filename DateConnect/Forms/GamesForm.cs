using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DateConnect.Data;
using DateConnect.Helpers;
using DateConnect.Models;

namespace DateConnect.Forms
{
    // Games page showing the games, history, invitations and results
    public partial class GamesForm : Form
    {
        private const string MainView = "Main";
        private const string HistoryView = "History";
        private const string ResultsView = "Results";
        private const string YourTurnRow = "YourTurn";
        private const string WaitingRow = "Waiting";
        private const string HistoryRow = "History";

        private readonly int userID;
        private readonly System.Windows.Forms.Timer resizeTimer = new System.Windows.Forms.Timer();

        private string currentView = MainView;
        private int resultsSessionID;
        private bool resultsFromHistory;
        private int renderedWidth;
        private List<GameSession> sessions = new List<GameSession>();
        private Dictionary<int, GamePlayer> players = new Dictionary<int, GamePlayer>();

        private readonly Font headingFont = new Font("Segoe UI", 21F, FontStyle.Bold);
        private readonly Font subtitleFont = new Font("Segoe UI", 10.8F);
        private readonly Font cardTitleFont = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        private readonly Font nameFont = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
        private readonly Font textFont = new Font("Segoe UI", 10.2F);
        private readonly Font metaFont = new Font("Segoe UI", 9F);
        private readonly Font sectionFont = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        private readonly Font buttonFont = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold);
        private readonly Font iconFont = new Font("Segoe MDL2 Assets", 13F);
        private readonly Font scoreFont = new Font("Segoe UI", 26F, FontStyle.Bold);
        private readonly Font tickFont = new Font("Segoe MDL2 Assets", 11F);

        // Sets up the games page
        public GamesForm(int userID, int? resultsSessionID = null)
        {
            InitializeComponent();
            this.userID = userID;

            if (resultsSessionID.HasValue)
            {
                currentView = ResultsView;
                this.resultsSessionID = resultsSessionID.Value;
            }

            resizeTimer.Interval = 200;
            resizeTimer.Tick += ResizeTimer_Tick;
            FormClosed += (sender, e) => resizeTimer.Dispose();
            Load += (sender, e) => Render();
        }

        // Opens a game from a notification
        public static void OpenGame(IWin32Window owner, int userID, int gameSessionID)
        {
            GameSession? session;
            bool stillMatched = false;

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    session = databaseContext.GameSessions.FirstOrDefault(savedSession =>
                        savedSession.GameSessionID == gameSessionID &&
                        (savedSession.Player1UserID == userID || savedSession.Player2UserID == userID));

                    if (session != null)
                    {
                        int otherUserID = session.Player1UserID == userID ? session.Player2UserID : session.Player1UserID;

                        stillMatched = GameHelper.GetMatchedPlayers(databaseContext, userID)
                            .Any(player => player.UserID == otherUserID);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open the game: " + (ex.InnerException ?? ex).Message, "Games",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (session == null || !stillMatched)
            {
                MessageBox.Show("This game is no longer available.", "Games",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool showResults = session.Status == GameHelper.Completed;

            if (session.Status == GameHelper.Waiting && session.Player2UserID == userID)
            {
                GamePlayForm playForm = new GamePlayForm(userID, gameSessionID);

                if (!playForm.IsReady)
                {
                    playForm.Dispose();
                    return;
                }

                MainForm.ShowPageOrDialog(owner, playForm, () => OpenResultsIfFinished(owner, userID, playForm));
                return;
            }

            MainForm.ShowPageOrDialog(owner, new GamesForm(userID, showResults ? gameSessionID : (int?)null));
        }

        private static void OpenResultsIfFinished(IWin32Window owner, int userID, GamePlayForm playForm)
        {
            if (playForm.CompletedSessionID.HasValue)
            {
                MainForm.ShowPageOrDialog(owner, new GamesForm(userID, playForm.CompletedSessionID.Value));
            }
        }

        // Adjusts sizes according to screen scaling
        private int ScaleValue(int value)
        {
            return (int)Math.Round(value * DeviceDpi / 96f);
        }

        private int GetOtherUserID(GameSession session)
        {
            return session.Player1UserID == userID ? session.Player2UserID : session.Player1UserID;
        }

        private int GetColumnWidth()
        {
            int availableWidth = panelBody.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - ScaleValue(48);
            return Math.Max(ScaleValue(560), Math.Min(ScaleValue(880), availableWidth));
        }

        private void panelBody_Resize(object? sender, EventArgs e)
        {
            CenterContent();

            if (IsHandleCreated && renderedWidth != 0 && GetColumnWidth() != renderedWidth)
            {
                resizeTimer.Stop();
                resizeTimer.Start();
            }
        }

        private void ResizeTimer_Tick(object? sender, EventArgs e)
        {
            resizeTimer.Stop();

            if (GetColumnWidth() != renderedWidth)
            {
                Render();
            }
        }

        private void CenterContent()
        {
            flowLayoutPanelContent.Left = Math.Max(ScaleValue(12),
                (panelBody.ClientSize.Width - flowLayoutPanelContent.Width) / 2);
        }

        // Loads games played with mutual matches
        private bool LoadGames()
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    players = GameHelper.GetMatchedPlayers(databaseContext, userID)
                        .ToDictionary(player => player.UserID);

                    sessions = databaseContext.GameSessions
                        .Where(session => session.Player1UserID == userID || session.Player2UserID == userID)
                        .ToList()
                        .Where(session => players.ContainsKey(GetOtherUserID(session)))
                        .ToList();
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load your games: " + (ex.InnerException ?? ex).Message, "Games",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Loads the current page
        private void Render()
        {
            if (!LoadGames())
            {
                return;
            }

            int width = GetColumnWidth();
            renderedWidth = width;

            flowLayoutPanelContent.SuspendLayout();

            foreach (Control oldControl in flowLayoutPanelContent.Controls.Cast<Control>().ToList())
            {
                flowLayoutPanelContent.Controls.Remove(oldControl);
                oldControl.Dispose();
            }

            if (currentView == ResultsView)
            {
                GameSession? session = sessions.FirstOrDefault(savedSession =>
                    savedSession.GameSessionID == resultsSessionID &&
                    savedSession.Status == GameHelper.Completed);

                if (session == null)
                {
                    MessageBox.Show("These results are no longer available.", "Games",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    currentView = MainView;
                }
                else
                {
                    flowLayoutPanelContent.Controls.Add(CreateResultsCard(session, width));
                }
            }

            if (currentView == HistoryView)
            {
                flowLayoutPanelContent.Controls.Add(CreateHistoryCard(width));
            }

            if (currentView == MainView)
            {
                flowLayoutPanelContent.Controls.Add(CreateIntro(width));
                flowLayoutPanelContent.Controls.Add(CreateGameCards(width));
                flowLayoutPanelContent.Controls.Add(CreateYourGamesCard(width));
            }

            UpdateHeader();
            flowLayoutPanelContent.ResumeLayout();
            panelBody.AutoScrollPosition = new Point(0, 0);
            CenterContent();
        }

        // Changes the header depending on the page
        private void UpdateHeader()
        {
            if (currentView == HistoryView)
            {
                labelHeaderTitle.Text = "Game history";
            }
            else if (currentView == ResultsView)
            {
                labelHeaderTitle.Text = "Results";
            }
            else
            {
                labelHeaderTitle.Text = "Games";
            }

            buttonGoBack.Text = currentView == MainView ? "Go back" : "Back";
            buttonHistory.Visible = currentView == MainView;
        }

        // Goes back to the previous page
        private void buttonGoBack_Click(object? sender, EventArgs e)
        {
            if (currentView == MainView)
            {
                Close();
                return;
            }

            currentView = currentView == ResultsView && resultsFromHistory ? HistoryView : MainView;
            Render();
        }

        private void buttonHistory_Click(object? sender, EventArgs e)
        {
            currentView = HistoryView;
            Render();
        }

        // Shows the results of completed games
        private void ShowResults(int gameSessionID, bool fromHistory)
        {
            resultsSessionID = gameSessionID;
            resultsFromHistory = fromHistory;
            currentView = ResultsView;
            Render();
        }

        private Label CreateText(string text, Font font, Color colour, int maxWidth, Color backColour)
        {
            Label textLabel = new Label();
            textLabel.AutoSize = false;
            textLabel.Font = font;
            textLabel.ForeColor = colour;
            textLabel.BackColor = backColour;
            textLabel.UseMnemonic = false;
            textLabel.Text = text;

            Size preferredSize = textLabel.GetPreferredSize(new Size(Math.Max(1, maxWidth), 0));
            textLabel.Size = new Size(Math.Min(maxWidth, preferredSize.Width), preferredSize.Height);

            return textLabel;
        }

        private Label CreateCentredText(string text, Font font, Color colour, int left, int width, int top)
        {
            Label textLabel = CreateText(text, font, colour, width, Color.White);
            textLabel.Width = width;
            textLabel.TextAlign = ContentAlignment.MiddleCenter;
            textLabel.Location = new Point(left, top);
            return textLabel;
        }

        private RoundedPanel CreateCard(int width)
        {
            RoundedPanel card = new RoundedPanel();
            card.BackColor = Color.White;
            card.BorderColor = GameStyle.CardBorder;
            card.CornerRadius = 14;
            card.Width = width;
            card.Margin = new Padding(0, 0, 0, ScaleValue(14));
            return card;
        }

        private RoundedButton CreateSizedButton(string text, bool isPrimary, string iconText = "")
        {
            RoundedButton button = isPrimary
                ? GameStyle.CreatePrimaryButton(text, buttonFont)
                : GameStyle.CreateOutlineButton(text, buttonFont);

            button.IconText = iconText;

            int width = TextRenderer.MeasureText(text, buttonFont).Width + ScaleValue(32);

            if (iconText != "")
            {
                width += ScaleValue(26);
            }

            button.Size = new Size(width, ScaleValue(38));
            return button;
        }

        private Control CreateIntro(int width)
        {
            Panel introPanel = new Panel();
            introPanel.Width = width;
            introPanel.BackColor = GameStyle.Cream;
            introPanel.Margin = new Padding(0, 0, 0, ScaleValue(14));

            Label headingLabel = CreateText("Play with your matches", headingFont, GameStyle.Header, width, GameStyle.Cream);
            headingLabel.Location = new Point(0, 0);
            introPanel.Controls.Add(headingLabel);

            Label subtitleLabel = CreateText("Answer the same questions and see how much you have in common.",
                subtitleFont, GameStyle.MutedText, width, GameStyle.Cream);
            subtitleLabel.Location = new Point(ScaleValue(3), headingLabel.Bottom);
            introPanel.Controls.Add(subtitleLabel);

            introPanel.Height = subtitleLabel.Bottom;
            return introPanel;
        }

        // Shows the list of games
        private Control CreateGameCards(int width)
        {
            int gap = ScaleValue(14);
            int cardWidth = (width - gap) / 2;
            int cardHeight = ScaleValue(96);

            int rows = (GameHelper.AllGameTypes.Length + 1) / 2;

            Panel gridPanel = new Panel();
            gridPanel.Size = new Size(width, rows * cardHeight + (rows - 1) * gap);
            gridPanel.BackColor = GameStyle.Cream;
            gridPanel.Margin = new Padding(0, 0, 0, ScaleValue(14));

            for (int index = 0; index < GameHelper.AllGameTypes.Length; index++)
            {
                string gameType = GameHelper.AllGameTypes[index];
                Control gameCard = CreateGameCard(gameType, GameHelper.GetGameDescription(gameType), cardWidth, cardHeight);
                gameCard.Location = new Point((index % 2) * (cardWidth + gap), (index / 2) * (cardHeight + gap));
                gridPanel.Controls.Add(gameCard);
            }

            return gridPanel;
        }

        // Creates a card for each game
        private Control CreateGameCard(string gameType, string description, int width, int height)
        {
            RoundedPanel card = new RoundedPanel();
            card.BackColor = Color.White;
            card.BorderColor = GameStyle.CardBorder;
            card.CornerRadius = 14;
            card.Size = new Size(width, height);

            int padding = ScaleValue(16);
            int iconSize = ScaleValue(44);

            Label iconLabel = GameStyle.CreateIconCircle(GameHelper.GetGameIcon(gameType), iconSize, iconFont);
            iconLabel.Location = new Point(padding, (height - iconSize) / 2);
            card.Controls.Add(iconLabel);

            RoundedButton playButton = CreateSizedButton("Play", true);
            playButton.Location = new Point(width - padding - playButton.Width, (height - playButton.Height) / 2);
            playButton.Click += (sender, e) => BeginInvoke(new Action(() => StartNewGame(gameType, null)));
            card.Controls.Add(playButton);

            int textLeft = iconLabel.Right + ScaleValue(12);
            int textWidth = Math.Max(ScaleValue(60), playButton.Left - textLeft - ScaleValue(10));

            Label nameLabel = CreateText(GameHelper.GetGameName(gameType), nameFont, GameStyle.DarkText, textWidth, Color.White);
            Label descriptionLabel = CreateText(description, metaFont, GameStyle.MutedText, textWidth, Color.White);

            int textTop = (height - nameLabel.Height - descriptionLabel.Height) / 2;
            nameLabel.Location = new Point(textLeft, textTop);
            descriptionLabel.Location = new Point(textLeft, nameLabel.Bottom);
            card.Controls.Add(nameLabel);
            card.Controls.Add(descriptionLabel);

            return card;
        }

        // Shows whose turn it is to play
        private Control CreateYourGamesCard(int width)
        {
            RoundedPanel card = CreateCard(width);
            int padding = ScaleValue(18);
            int innerWidth = width - padding * 2;
            int top = ScaleValue(16);

            Label titleLabel = CreateText("Your games", cardTitleFont, GameStyle.DarkText, innerWidth, Color.White);
            titleLabel.Location = new Point(padding, top);
            card.Controls.Add(titleLabel);
            top = titleLabel.Bottom;

            List<GameSession> yourTurn = sessions
                .Where(session => session.Status == GameHelper.Waiting && session.Player2UserID == userID)
                .OrderByDescending(session => session.CreatedAt)
                .ToList();

            List<GameSession> waiting = sessions
                .Where(session => session.Status == GameHelper.Waiting && session.Player1UserID == userID)
                .OrderByDescending(session => session.CreatedAt)
                .ToList();

            top = AddSection(card, "Your turn (" + yourTurn.Count + ")", yourTurn,
                "When a match invites you to a game, it shows here.", YourTurnRow, padding, innerWidth, top);

            top = AddSection(card, "Waiting for them (" + waiting.Count + ")", waiting,
                "No games waiting for an answer.", WaitingRow, padding, innerWidth, top);

            card.Height = top + ScaleValue(12);
            return card;
        }

        // Adds a section such as Your turn or Waiting to the games list
        private int AddSection(RoundedPanel card, string title, List<GameSession> sectionSessions, string emptyText,
            string rowType, int left, int width, int top)
        {
            Label sectionLabel = CreateText(title, sectionFont, GameStyle.Burgundy, width, Color.White);
            sectionLabel.Location = new Point(left, top + ScaleValue(12));
            card.Controls.Add(sectionLabel);
            top = sectionLabel.Bottom + ScaleValue(6);

            if (sectionSessions.Count == 0)
            {
                Label emptyLabel = CreateText(emptyText, metaFont, GameStyle.MutedText, width, Color.White);
                emptyLabel.Location = new Point(left, top);
                card.Controls.Add(emptyLabel);
                return emptyLabel.Bottom + ScaleValue(4);
            }

            foreach (GameSession session in sectionSessions)
            {
                top = AddGameRow(card, session, rowType, left, width, top, true);
            }

            return top;
        }

        // Adds a game to the list with its details
        private int AddGameRow(RoundedPanel card, GameSession session, string rowType, int left, int width, int top, bool drawLine)
        {
            if (drawLine)
            {
                Panel linePanel = new Panel();
                linePanel.BackColor = GameStyle.Line;
                linePanel.Location = new Point(left, top);
                linePanel.Size = new Size(width, 1);
                card.Controls.Add(linePanel);
                top += 1;
            }

            int rowHeight = ScaleValue(62);
            int iconSize = ScaleValue(38);
            GamePlayer otherPlayer = players[GetOtherUserID(session)];
            int sessionID = session.GameSessionID;

            Label iconLabel = GameStyle.CreateIconCircle(GameHelper.GetGameIcon(session.GameType), iconSize, iconFont);
            iconLabel.Location = new Point(left, top + (rowHeight - iconSize) / 2);
            card.Controls.Add(iconLabel);

            Control rightControl;

            if (rowType == WaitingRow)
            {
                rightControl = CreateText("Waiting...", metaFont, GameStyle.MutedText, ScaleValue(120), Color.White);
            }
            else if (rowType == HistoryRow)
            {
                RoundedButton resultsButton = CreateSizedButton("View results", false);
                resultsButton.Click += (sender, e) => BeginInvoke(new Action(() => ShowResults(sessionID, true)));
                rightControl = resultsButton;
            }
            else
            {
                RoundedButton playButton = CreateSizedButton("Play", true);
                playButton.Click += (sender, e) => BeginInvoke(new Action(() => PlaySession(sessionID)));
                rightControl = playButton;
            }

            rightControl.Location = new Point(left + width - rightControl.Width, top + (rowHeight - rightControl.Height) / 2);
            card.Controls.Add(rightControl);

            int textLeft = iconLabel.Right + ScaleValue(12);
            int textWidth = Math.Max(ScaleValue(80), rightControl.Left - textLeft - ScaleValue(12));

            Label titleLabel = CreateText(GameHelper.GetGameName(session.GameType) + " · " + otherPlayer.FirstName,
                nameFont, GameStyle.DarkText, textWidth, Color.White);
            Label metaLabel = CreateText(GetRowMeta(session, rowType), metaFont, GameStyle.MutedText, textWidth, Color.White);

            int textTop = top + (rowHeight - titleLabel.Height - metaLabel.Height) / 2;
            titleLabel.Location = new Point(textLeft, textTop);
            metaLabel.Location = new Point(textLeft, titleLabel.Bottom);
            card.Controls.Add(titleLabel);
            card.Controls.Add(metaLabel);

            return top + rowHeight;
        }

        // Returns the game details based on the row type
        private string GetRowMeta(GameSession session, string rowType)
        {
            if (rowType == HistoryRow)
            {
                return FormatDate(session.CompletedAt ?? session.CreatedAt) + " · " + GameHelper.GetScoreText(session);
            }

            if (rowType == WaitingRow)
            {
                return "You finished " + GetTimeAgo(session.CreatedAt);
            }

            return "Started " + GetTimeAgo(session.CreatedAt);
        }

        // Shows completed games
        private Control CreateHistoryCard(int width)
        {
            RoundedPanel card = CreateCard(width);
            int padding = ScaleValue(18);
            int innerWidth = width - padding * 2;

            List<GameSession> finished = sessions
                .Where(session => session.Status == GameHelper.Completed)
                .OrderByDescending(session => session.CompletedAt ?? session.CreatedAt)
                .ToList();

            if (finished.Count == 0)
            {
                Label emptyLabel = CreateText("No finished games yet. When you and a match both answer, your results show here.",
                    textFont, GameStyle.MutedText, innerWidth, Color.White);
                emptyLabel.Location = new Point(padding, ScaleValue(20));
                card.Controls.Add(emptyLabel);
                card.Height = emptyLabel.Bottom + ScaleValue(20);
                return card;
            }

            int top = ScaleValue(8);
            bool isFirstRow = true;

            foreach (GameSession session in finished)
            {
                top = AddGameRow(card, session, HistoryRow, padding, innerWidth, top, !isFirstRow);
                isFirstRow = false;
            }

            card.Height = top + ScaleValue(8);
            return card;
        }

        // Shows the score and answers of both players
        private Control CreateResultsCard(GameSession session, int width)
        {
            RoundedPanel card = CreateCard(width);
            int padding = ScaleValue(22);
            int innerWidth = width - padding * 2;
            int top = ScaleValue(18);

            GamePlayer otherPlayer = players[GetOtherUserID(session)];
            string firstName = otherPlayer.FirstName;

            Label subtitleLabel = CreateCentredText(
                GameHelper.GetGameName(session.GameType) + " with " + firstName + " · " + FormatDate(session.CompletedAt ?? session.CreatedAt),
                metaFont, GameStyle.MutedText, padding, innerWidth, top);
            card.Controls.Add(subtitleLabel);
            top = subtitleLabel.Bottom + ScaleValue(2);

            Label scoreLabel = CreateCentredText(GameHelper.GetScoreText(session), scoreFont, GameStyle.Burgundy, padding, innerWidth, top);
            card.Controls.Add(scoreLabel);
            top = scoreLabel.Bottom;

            Label lineLabel = CreateCentredText(GameHelper.GetScoreLine(session), subtitleFont, GameStyle.DarkText, padding, innerWidth, top);
            card.Controls.Add(lineLabel);
            top = lineLabel.Bottom + ScaleValue(18);

            List<GameQuestion> questions = GameHelper.GetQuestions(session.GameType, session.QuestionIDs);
            bool isStarter = session.Player1UserID == userID;
            List<int> myAnswers = GameHelper.ParseNumbers(isStarter ? session.Player1Answers : session.Player2Answers);
            List<int> theirAnswers = GameHelper.ParseNumbers(isStarter ? session.Player2Answers : session.Player1Answers);

            int tickWidth = ScaleValue(32);
            int columnsWidth = innerWidth - tickWidth;
            int questionWidth = columnsWidth * 44 / 100;
            int answerWidth = (columnsWidth - questionWidth) / 2;
            int gap = ScaleValue(10);
            int youLeft = padding + questionWidth;
            int theyLeft = youLeft + answerWidth;

            Label questionHeading = CreateText("Question", metaFont, GameStyle.MutedText, questionWidth - gap, Color.White);
            questionHeading.Location = new Point(padding, top);
            Label youHeading = CreateText("You", metaFont, GameStyle.MutedText, answerWidth - gap, Color.White);
            youHeading.Location = new Point(youLeft, top);
            Label theyHeading = CreateText(firstName, metaFont, GameStyle.MutedText, answerWidth - gap, Color.White);
            theyHeading.Location = new Point(theyLeft, top);
            card.Controls.Add(questionHeading);
            card.Controls.Add(youHeading);
            card.Controls.Add(theyHeading);
            top = questionHeading.Bottom + ScaleValue(6);

            for (int index = 0; index < questions.Count; index++)
            {
                GameQuestion question = questions[index];

                Panel linePanel = new Panel();
                linePanel.BackColor = GameStyle.Line;
                linePanel.Location = new Point(padding, top);
                linePanel.Size = new Size(innerWidth, 1);
                card.Controls.Add(linePanel);
                top += 1;

                string questionText = session.GameType == GameHelper.Compatibility ? question.Text : question.Summary;
                bool isSame = index < myAnswers.Count && index < theirAnswers.Count && myAnswers[index] == theirAnswers[index];

                Label questionLabel = CreateText(questionText, textFont, GameStyle.DarkText, questionWidth - gap, Color.White);
                Label myLabel = CreateText(GetOptionText(question, myAnswers, index), textFont, GameStyle.DarkText, answerWidth - gap, Color.White);
                Label theirLabel = CreateText(GetOptionText(question, theirAnswers, index), textFont, GameStyle.DarkText, answerWidth - gap, Color.White);

                int rowHeight = Math.Max(questionLabel.Height, Math.Max(myLabel.Height, theirLabel.Height)) + ScaleValue(16);

                questionLabel.Location = new Point(padding, top + (rowHeight - questionLabel.Height) / 2);
                myLabel.Location = new Point(youLeft, top + (rowHeight - myLabel.Height) / 2);
                theirLabel.Location = new Point(theyLeft, top + (rowHeight - theirLabel.Height) / 2);

                Label tickLabel = new Label();
                tickLabel.AutoSize = false;
                tickLabel.Bounds = new Rectangle(padding + innerWidth - tickWidth, top, tickWidth, rowHeight);
                tickLabel.Font = tickFont;
                tickLabel.ForeColor = isSame ? GameStyle.Match : GameStyle.NoMatch;
                tickLabel.BackColor = Color.White;
                tickLabel.TextAlign = ContentAlignment.MiddleCenter;
                tickLabel.Text = isSame ? "\uE73E" : "\uE711";

                card.Controls.Add(questionLabel);
                card.Controls.Add(myLabel);
                card.Controls.Add(theirLabel);
                card.Controls.Add(tickLabel);

                top += rowHeight;
            }

            top += ScaleValue(18);

            RoundedButton messageButton = CreateSizedButton("Message " + firstName, true, "\uE8BD");
            RoundedButton playAgainButton = CreateSizedButton("Play again", false);
            int buttonGap = ScaleValue(10);
            int buttonsLeft = padding + (innerWidth - messageButton.Width - buttonGap - playAgainButton.Width) / 2;

            messageButton.Location = new Point(buttonsLeft, top);
            playAgainButton.Location = new Point(messageButton.Right + buttonGap, top);

            string gameType = session.GameType;
            messageButton.Click += (sender, e) => BeginInvoke(new Action(() => OpenMessages(otherPlayer)));
            playAgainButton.Click += (sender, e) => BeginInvoke(new Action(() => PlayAgain(gameType, otherPlayer)));

            card.Controls.Add(messageButton);
            card.Controls.Add(playAgainButton);

            card.Height = messageButton.Bottom + ScaleValue(22);
            return card;
        }

        // Gets the selected answer
        private string GetOptionText(GameQuestion question, List<int> answers, int index)
        {
            if (index < answers.Count && answers[index] >= 0 && answers[index] < question.Options.Length)
            {
                return question.Options[answers[index]];
            }

            return "-";
        }

        // Starts a new game with a match
        private void StartNewGame(string gameType, GamePlayer? player)
        {
            if (player != null)
            {
                PlayNewGame(gameType, player);
                return;
            }

            PickMatchForm pickMatchForm = new PickMatchForm(userID, gameType);

            MainForm.ShowPageOrDialog(this, pickMatchForm, () => PlayChosenMatch(gameType, pickMatchForm));
        }

        private void PlayChosenMatch(string gameType, PickMatchForm pickMatchForm)
        {
            GamePlayer? player = pickMatchForm.SelectedPlayer;

            if (player == null || IsDisposed)
            {
                return;
            }

            PlayNewGame(gameType, player);
        }

        private void PlayNewGame(string gameType, GamePlayer player)
        {
            GamePlayForm playForm = new GamePlayForm(userID, gameType, player);

            if (!playForm.IsReady)
            {
                playForm.Dispose();
                ShowMainView();
                return;
            }

            MainForm.ShowPageOrDialog(this, playForm, ShowMainView);
        }

        private void ShowMainView()
        {
            if (IsDisposed)
            {
                return;
            }

            currentView = MainView;
            Render();
        }

        // Plays a game a match invited you to
        private void PlaySession(int gameSessionID)
        {
            GamePlayForm playForm = new GamePlayForm(userID, gameSessionID);

            if (!playForm.IsReady)
            {
                playForm.Dispose();
                Render();
                return;
            }

            MainForm.ShowPageOrDialog(this, playForm, () => ShowSessionOutcome(playForm));
        }

        private void ShowSessionOutcome(GamePlayForm playForm)
        {
            if (IsDisposed)
            {
                return;
            }

            if (playForm.CompletedSessionID.HasValue)
            {
                ShowResults(playForm.CompletedSessionID.Value, false);
                return;
            }

            Render();
        }

        // Plays the same game again
        private void PlayAgain(string gameType, GamePlayer otherPlayer)
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    if (GameHelper.HasOpenGame(databaseContext, userID, otherPlayer.UserID, gameType))
                    {
                        MessageBox.Show("You already have an open " + GameHelper.GetGameName(gameType) + " with " +
                            otherPlayer.FirstName + ". You can find it under Your games.", "Games",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not start a new game: " + (ex.InnerException ?? ex).Message, "Games",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            StartNewGame(gameType, otherPlayer);
        }

        // Opens the chat with the other player
        private void OpenMessages(GamePlayer otherPlayer)
        {
            MainForm.ShowPageOrDialog(this, new MessagingForm(userID, otherPlayer.UserID, otherPlayer.Name));
        }

        // Shows how long ago the game was started
        private string GetTimeAgo(DateTime time)
        {
            TimeSpan age = DateTime.Now - time;

            if (age.TotalMinutes < 1)
            {
                return "just now";
            }

            if (age.TotalHours < 1)
            {
                return (int)age.TotalMinutes + "m ago";
            }

            if (age.TotalDays < 1)
            {
                return (int)age.TotalHours + "h ago";
            }

            if (time.Date == DateTime.Today.AddDays(-1))
            {
                return "yesterday";
            }

            if (age.TotalDays < 7)
            {
                return (int)age.TotalDays + "d ago";
            }

            return "on " + time.ToString("dd MMM yyyy");
        }

        // Shows a date as Today, Yesterday or the date
        private string FormatDate(DateTime date)
        {
            if (date.Date == DateTime.Today)
            {
                return "Today";
            }

            if (date.Date == DateTime.Today.AddDays(-1))
            {
                return "Yesterday";
            }

            return date.ToString("dd MMM yyyy");
        }
    }
}