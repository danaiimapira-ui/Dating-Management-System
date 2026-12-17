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
    // Handles game questions, player answers and game completion
    public partial class GamePlayForm : Form
    {
        private readonly int userID;
        private readonly bool isNewGame;
        private readonly int gameSessionID;
        private readonly List<RoundedButton> optionButtons = new List<RoundedButton>();

        private string gameType = GameHelper.ThisOrThat;
        private string questionIDs = "";
        private int otherUserID;
        private string otherName = "";
        private string myName = "";
        private List<GameQuestion> questions = new List<GameQuestion>();
        private int[] answers = new int[0];
        private int currentIndex = 0;
        private bool answersSent = false;
        private bool closeWithoutAsking = false;

        private readonly Font largeOptionFont = new Font("Segoe UI Semibold", 13.2F, FontStyle.Bold);
        private readonly Font optionFont = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
        private readonly Font orFont = new Font("Segoe UI", 10.2F);
        private readonly Font sentFont = new Font("Segoe UI", 10.8F);

        public bool IsReady { get; private set; }

        public int? CompletedSessionID { get; private set; }

        // Sets up a new game with a match
        public GamePlayForm(int userID, string gameType, GamePlayer otherPlayer)
        {
            InitializeComponent();
            this.userID = userID;
            this.gameType = gameType;
            isNewGame = true;
            otherUserID = otherPlayer.UserID;
            otherName = otherPlayer.Name;
            questionIDs = GameHelper.PickQuestionIDs(gameType);

            IsReady = LoadMyName();
            SetUpGame();
        }

        // Opens a game the match started
        public GamePlayForm(int userID, int gameSessionID)
        {
            InitializeComponent();
            this.userID = userID;
            this.gameSessionID = gameSessionID;
            isNewGame = false;

            IsReady = LoadSession() && LoadMyName();
            SetUpGame();
        }

        private int ScaleValue(int value)
        {
            return (int)Math.Round(value * DeviceDpi / 96f);
        }

        // Gets the current user's name from the database
        private bool LoadMyName()
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    myName = databaseContext.Profiles
                        .Where(profile => profile.UserID == userID)
                        .Select(profile => profile.Name)
                        .FirstOrDefault() ?? "";
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Could not load your profile: " + (ex.InnerException ?? ex).Message, MessageBoxIcon.Error);
                return false;
            }

            if (myName == "")
            {
                ShowMessage("Please create your profile before playing.", MessageBoxIcon.Information);
                return false;
            }

            return true;
        }

        // Checks if the game is still available and loads its details
        private bool LoadSession()
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    GameSession? session = databaseContext.GameSessions.FirstOrDefault(savedSession =>
                        savedSession.GameSessionID == gameSessionID &&
                        savedSession.Player2UserID == userID);

                    if (session == null || session.Status != GameHelper.Waiting || session.Player2Answers != null)
                    {
                        ShowMessage("This game has already been finished or is no longer available.", MessageBoxIcon.Information);
                        return false;
                    }

                    int starterID = session.Player1UserID;

                    GamePlayer? starter = GameHelper.GetMatchedPlayers(databaseContext, userID)
                        .FirstOrDefault(player => player.UserID == starterID);

                    if (starter == null)
                    {
                        ShowMessage("This game is no longer available.", MessageBoxIcon.Information);
                        return false;
                    }

                    gameType = session.GameType;
                    questionIDs = session.QuestionIDs;
                    otherUserID = starter.UserID;
                    otherName = starter.Name;
                    return true;
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Could not load the game: " + (ex.InnerException ?? ex).Message, MessageBoxIcon.Error);
                return false;
            }
        }

        // Loads the questions and sets up the game
        private void SetUpGame()
        {
            questions = GameHelper.GetQuestions(gameType, questionIDs);
            answers = Enumerable.Repeat(-1, questions.Count).ToArray();

            if (questions.Count == 0)
            {
                IsReady = false;
            }

            string firstName = CommentHelper.GetFirstName(otherName);
            labelHeaderTitle.Text = GameHelper.GetGameName(gameType) + " with " + firstName;
            labelHidden.Text = firstName + " can't see your answers yet";
            Text = GameHelper.GetGameName(gameType) + " - DateConnect";

            panelOptions.Resize += (sender, e) => BuildOptions();
            panelProgressTrack.Resize += (sender, e) => UpdateProgress();
            FormClosing += GamePlayForm_FormClosing;

            ShowQuestion();
        }

        private void ShowMessage(string message, MessageBoxIcon icon)
        {
            MessageBox.Show(message, "Games", MessageBoxButtons.OK, icon);
        }


        // Shows the current question and answer options
        private void ShowQuestion()
        {
            if (questions.Count == 0)
            {
                return;
            }

            labelProgress.Text = "Question " + (currentIndex + 1) + " of " + questions.Count;
            labelQuestion.Text = questions[currentIndex].Text;
            labelError.Text = "";
            buttonBack.Visible = currentIndex > 0;
            buttonNext.Text = currentIndex == questions.Count - 1 ? "Send answers" : "Next";

            UpdateProgress();
            BuildOptions();
        }

        // Updates the progress bar
        private void UpdateProgress()
        {
            if (questions.Count == 0)
            {
                return;
            }

            panelProgressFill.Size = new Size(
                panelProgressTrack.Width * (currentIndex + 1) / questions.Count,
                panelProgressTrack.Height);
        }

        // Creates the answer buttons for each question
        private void BuildOptions()
        {
            if (answersSent || questions.Count == 0)
            {
                return;
            }

            panelOptions.SuspendLayout();

            foreach (Control oldControl in panelOptions.Controls.Cast<Control>().ToList())
            {
                panelOptions.Controls.Remove(oldControl);
                oldControl.Dispose();
            }

            optionButtons.Clear();

            GameQuestion question = questions[currentIndex];
            int width = panelOptions.ClientSize.Width;

            if (question.Options.Length == 2)
            {
                int orWidth = ScaleValue(48);
                int cardWidth = (width - orWidth) / 2;
                int cardHeight = Math.Min(ScaleValue(150), panelOptions.ClientSize.Height);

                for (int index = 0; index < 2; index++)
                {
                    RoundedButton optionButton = CreateOptionButton(question.Options[index], index, largeOptionFont);
                    optionButton.Bounds = new Rectangle(index == 0 ? 0 : cardWidth + orWidth, 0, cardWidth, cardHeight);
                    panelOptions.Controls.Add(optionButton);
                }

                Label orLabel = new Label();
                orLabel.AutoSize = false;
                orLabel.Bounds = new Rectangle(cardWidth, 0, orWidth, cardHeight);
                orLabel.Font = orFont;
                orLabel.ForeColor = GameStyle.MutedText;
                orLabel.BackColor = GameStyle.Cream;
                orLabel.TextAlign = ContentAlignment.MiddleCenter;
                orLabel.Text = "or";
                panelOptions.Controls.Add(orLabel);
            }
            else
            {
                int buttonHeight = ScaleValue(50);
                int gap = ScaleValue(10);
                int top = 0;

                for (int index = 0; index < question.Options.Length; index++)
                {
                    RoundedButton optionButton = CreateOptionButton(question.Options[index], index, optionFont);
                    optionButton.Bounds = new Rectangle(0, top, width, buttonHeight);
                    panelOptions.Controls.Add(optionButton);
                    top += buttonHeight + gap;
                }
            }

            panelOptions.ResumeLayout();
        }

        private RoundedButton CreateOptionButton(string text, int index, Font font)
        {
            RoundedButton optionButton = new RoundedButton();
            optionButton.Text = text;
            optionButton.Font = font;
            optionButton.CornerRadius = 12;
            optionButton.Cursor = Cursors.Hand;
            optionButton.UseMnemonic = false;
            optionButton.Click += (sender, e) => SelectOption(index);

            optionButtons.Add(optionButton);
            StyleOption(optionButton, answers[currentIndex] == index);

            return optionButton;
        }

        // Highlights the selected answer
        private void StyleOption(RoundedButton optionButton, bool isSelected)
        {
            optionButton.BackColor = isSelected ? GameStyle.PaleRose : Color.White;
            optionButton.HoverBackColor = isSelected ? GameStyle.PaleRose : GameStyle.SoftRose;
            optionButton.BorderColor = isSelected ? GameStyle.Burgundy : GameStyle.InputBorder;
            optionButton.BorderThickness = isSelected ? 2 : 1;
            optionButton.ForeColor = isSelected ? GameStyle.Burgundy : GameStyle.DarkText;
        }

        // Saves the selected answer
        private void SelectOption(int index)
        {
            answers[currentIndex] = index;
            labelError.Text = "";

            for (int buttonIndex = 0; buttonIndex < optionButtons.Count; buttonIndex++)
            {
                StyleOption(optionButtons[buttonIndex], buttonIndex == index);
            }
        }

        // Goes back to the previous question
        private void buttonBack_Click(object? sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                ShowQuestion();
            }
        }

        // Goes to the next question if an answer is selected
        private void buttonNext_Click(object? sender, EventArgs e)
        {
            if (answersSent)
            {
                closeWithoutAsking = true;
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            if (answers[currentIndex] < 0)
            {
                labelError.Text = "Pick an answer to continue.";
                return;
            }

            if (currentIndex < questions.Count - 1)
            {
                currentIndex++;
                ShowQuestion();
                return;
            }

            SendAnswers();
        }

        private void buttonQuit_Click(object? sender, EventArgs e)
        {
            Close();
        }

        // Asks before leaving an unfinished game
        private void GamePlayForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (answersSent || closeWithoutAsking || !answers.Any(answer => answer >= 0))
            {
                return;
            }

            DialogResult leaveGame = MessageBox.Show("Leave the game?\n\nYour answers so far won't be saved.", "Games",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (leaveGame != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }

        // Saves the answers and sends the game invitation or completion notification
        private void SendAnswers()
        {
            string answerText = string.Join(",", answers);
            string myFirstName = CommentHelper.GetFirstName(myName);
            string otherFirstName = CommentHelper.GetFirstName(otherName);
            string gameName = GameHelper.GetGameName(gameType);

            buttonNext.Enabled = false;

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                using (var transaction = databaseContext.Database.BeginTransaction())
                {
                    bool stillMatched = GameHelper.GetMatchedPlayers(databaseContext, userID)
                        .Any(player => player.UserID == otherUserID);

                    if (!stillMatched)
                    {
                        ShowMessage("You can no longer play with " + otherFirstName + ".", MessageBoxIcon.Information);
                        closeWithoutAsking = true;
                        Close();
                        return;
                    }

                    if (isNewGame)
                    {
                        if (GameHelper.HasOpenGame(databaseContext, userID, otherUserID, gameType))
                        {
                            ShowMessage("You already have an open " + gameName + " with " + otherFirstName + ".",
                                MessageBoxIcon.Information);
                            closeWithoutAsking = true;
                            Close();
                            return;
                        }

                        GameSession newSession = new GameSession
                        {
                            GameType = gameType,
                            Player1UserID = userID,
                            Player2UserID = otherUserID,
                            QuestionIDs = questionIDs,
                            Player1Answers = answerText,
                            Status = GameHelper.Waiting,
                            CreatedAt = DateTime.Now
                        };

                        databaseContext.GameSessions.Add(newSession);
                        databaseContext.SaveChanges();

                        databaseContext.Notifications.Add(GameHelper.CreateNotification(
                            otherUserID, userID, newSession.GameSessionID, GameHelper.InviteType, "Game invite",
                            myFirstName + " wants to play " + gameName + " with you."));

                        databaseContext.SaveChanges();
                        transaction.Commit();

                        ShowSentScreen(otherFirstName);
                        return;
                    }

                    GameSession? session = databaseContext.GameSessions.FirstOrDefault(savedSession =>
                        savedSession.GameSessionID == gameSessionID &&
                        savedSession.Player2UserID == userID);

                    if (session == null || session.Status != GameHelper.Waiting || session.Player2Answers != null)
                    {
                        ShowMessage("This game has already been finished or is no longer available.", MessageBoxIcon.Information);
                        closeWithoutAsking = true;
                        Close();
                        return;
                    }

                    session.Player2Answers = answerText;
                    session.Status = GameHelper.Completed;
                    session.CompletedAt = DateTime.Now;

                    List<Notification> inviteNotifications = databaseContext.Notifications
                        .Where(notification => notification.UserID == userID &&
                                               notification.NotificationType == GameHelper.InviteType &&
                                               notification.RelatedGameID == gameSessionID &&
                                               !notification.IsRead)
                        .ToList();

                    foreach (Notification inviteNotification in inviteNotifications)
                    {
                        inviteNotification.IsRead = true;
                    }

                    bool resultAlreadySent = databaseContext.Notifications.Any(notification =>
                        notification.UserID == session.Player1UserID &&
                        notification.NotificationType == GameHelper.ResultType &&
                        notification.RelatedGameID == gameSessionID);

                    if (!resultAlreadySent)
                    {
                        databaseContext.Notifications.Add(GameHelper.CreateNotification(
                            session.Player1UserID, userID, gameSessionID, GameHelper.ResultType, "Results are ready",
                            "Your " + gameName + " with " + myFirstName + " is complete. See how you matched!"));
                    }

                    databaseContext.SaveChanges();
                    transaction.Commit();
                }

                answersSent = true;
                CompletedSessionID = gameSessionID;
                closeWithoutAsking = true;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                ShowMessage("Could not send your answers: " + (ex.InnerException ?? ex).Message, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    buttonNext.Enabled = true;
                }
            }
        }

        // Shows a confirmation once the answers are sent
        private void ShowSentScreen(string otherFirstName)
        {
            answersSent = true;

            foreach (Control oldControl in panelOptions.Controls.Cast<Control>().ToList())
            {
                panelOptions.Controls.Remove(oldControl);
                oldControl.Dispose();
            }

            labelProgress.Visible = false;
            labelHidden.Visible = false;
            panelProgressTrack.Visible = false;
            buttonBack.Visible = false;
            buttonQuit.Visible = false;
            labelError.Text = "";
            labelQuestion.Text = "Answers sent";

            Label sentLabel = new Label();
            sentLabel.AutoSize = false;
            sentLabel.Dock = DockStyle.Top;
            sentLabel.Height = ScaleValue(70);
            sentLabel.Font = sentFont;
            sentLabel.ForeColor = GameStyle.MutedText;
            sentLabel.BackColor = GameStyle.Cream;
            sentLabel.TextAlign = ContentAlignment.TopCenter;
            sentLabel.UseMnemonic = false;
            sentLabel.Text = "We told " + otherFirstName + " it's their turn.\nYou'll get a notification when your results are ready.";
            panelOptions.Controls.Add(sentLabel);

            buttonNext.Text = "Back to games";
        }
    }
}