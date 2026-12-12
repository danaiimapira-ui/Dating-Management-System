using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DateConnect.Data;
using DateConnect.Models;

namespace DateConnect.Helpers
{
    // Stores the profile details of a matched user who can be invited to a game
    public class GamePlayer
    {
        public int UserID { get; set; }

        public int ProfileID { get; set; }

        public string Name { get; set; } = "";

        public int Age { get; set; }

        public byte[]? Picture { get; set; }

        public string FirstName
        {
            get { return CommentHelper.GetFirstName(Name); }
        }
    }

    // Handles game questions, scores, players and notifications
    public static class GameHelper
    {
        public const string ThisOrThat = "ThisOrThat";
        public const string Compatibility = "Compatibility";
        public const string WouldYouRather = "WouldYouRather";
        public const string NeverHaveIEver = "NeverHaveIEver";
        public const string Waiting = "Waiting";
        public const string Completed = "Completed";
        public const string InviteType = "GAME_INVITE";
        public const string ResultType = "GAME_RESULT";
        public const int QuestionsPerGame = 10;

        private static readonly Random random = new Random();

        public static readonly string[] AllGameTypes = { ThisOrThat, Compatibility, WouldYouRather, NeverHaveIEver };

        // Returns the display name of the selected game
        public static string GetGameName(string gameType)
        {
            if (gameType == Compatibility) return "Compatibility Challenge";
            if (gameType == WouldYouRather) return "Would You Rather";
            if (gameType == NeverHaveIEver) return "Never Have I Ever";
            return "This or That";
        }

        // Returns the description of the selected game
        public static string GetGameDescription(string gameType)
        {
            if (gameType == Compatibility) return "10 deeper questions";
            if (gameType == WouldYouRather) return "10 funny dilemmas";
            if (gameType == NeverHaveIEver) return "10 confessions";
            return "10 quick picks";
        }

        // Returns the icon of the selected game
        public static string GetGameIcon(string gameType)
        {
            if (gameType == Compatibility) return "\uEB51";
            if (gameType == WouldYouRather) return "\uE897";
            if (gameType == NeverHaveIEver) return "\uE8E1";
            return "\uE8AB";
        }

        // Gets the questions for the selected game
        public static List<GameQuestion> GetQuestionBank(string gameType)
        {
            if (gameType == Compatibility) return GameQuestions.Compatibility;
            if (gameType == WouldYouRather) return GameQuestions.WouldYouRather;
            if (gameType == NeverHaveIEver) return GameQuestions.NeverHaveIEver;
            return GameQuestions.ThisOrThat;
        }

        // Randomly selects 10 questions for the game and returns their IDs as text
        public static string PickQuestionIDs(string gameType)
        {
            int count = GetQuestionBank(gameType).Count;

            List<int> questionIDs = Enumerable.Range(0, count)
                .OrderBy(index => random.Next())
                .Take(Math.Min(QuestionsPerGame, count))
                .ToList();

            return string.Join(",", questionIDs);
        }

        // Converts comma-separated numbers into a list of integers
        public static List<int> ParseNumbers(string? text)
        {
            List<int> numbers = new List<int>();

            if (string.IsNullOrWhiteSpace(text))
            {
                return numbers;
            }

            foreach (string part in text.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                if (int.TryParse(part, out int number))
                {
                    numbers.Add(number);
                }
            }

            return numbers;
        }

        // Gets the selected questions using their IDs
        public static List<GameQuestion> GetQuestions(string gameType, string questionIDs)
        {
            List<GameQuestion> bank = GetQuestionBank(gameType);

            return ParseNumbers(questionIDs)
                .Where(questionID => questionID >= 0 && questionID < bank.Count)
                .Select(questionID => bank[questionID])
                .ToList();
        }

        // Counts how many answers are the same for both players
        public static int CountMatchingAnswers(GameSession session)
        {
            List<int> firstAnswers = ParseNumbers(session.Player1Answers);
            List<int> secondAnswers = ParseNumbers(session.Player2Answers);
            int matching = 0;

            for (int index = 0; index < Math.Min(firstAnswers.Count, secondAnswers.Count); index++)
            {
                if (firstAnswers[index] == secondAnswers[index])
                {
                    matching++;
                }
            }

            return matching;
        }

        // Displays the game score as a percentage for compatibility or as a fraction for other games based on the matching answers
        public static string GetScoreText(GameSession session)
        {
            int total = ParseNumbers(session.QuestionIDs).Count;
            int matching = CountMatchingAnswers(session);

            if (session.GameType == Compatibility)
            {
                int percent = total == 0 ? 0 : (int)Math.Round(matching * 100.0 / total);
                return percent + "% match";
            }

            return matching + " / " + total;
        }

        // Returns a message based on how many answers matched
        public static string GetScoreLine(GameSession session)
        {
            int total = Math.Max(1, ParseNumbers(session.QuestionIDs).Count);
            double share = CountMatchingAnswers(session) / (double)total;

            if (share >= 0.8)
            {
                return "Two of a kind!";
            }

            if (share >= 0.5)
            {
                return "You have a lot in common!";
            }

            if (share >= 0.3)
            {
                return "A few things in common, and plenty to talk about.";
            }

            return "Opposites attract!";
        }

        // Returns active matched users who are not blocked by either user
        public static List<GamePlayer> GetMatchedPlayers(DateConnectDbContext databaseContext, int userID)
        {
            int? profileID = databaseContext.Profiles
                .Where(profile => profile.UserID == userID)
                .Select(profile => (int?)profile.ProfileID)
                .FirstOrDefault();

            if (!profileID.HasValue)
            {
                return new List<GamePlayer>();
            }

            int myProfileID = profileID.Value;

            List<int> matchedProfileIDs = databaseContext.Matches
                .Where(match => match.Profile1ID == myProfileID || match.Profile2ID == myProfileID)
                .Select(match => match.Profile1ID == myProfileID ? match.Profile2ID : match.Profile1ID)
                .ToList();

            HashSet<int> blockedUserIDs = databaseContext.BlockedUsers
                .Where(block => block.BlockerUserID == userID || block.BlockedUserID == userID)
                .Select(block => block.BlockerUserID == userID ? block.BlockedUserID : block.BlockerUserID)
                .ToHashSet();

            List<GamePlayer> players = (
                from profile in databaseContext.Profiles
                join account in databaseContext.UserAccounts
                    on profile.UserID equals account.UserID
                where matchedProfileIDs.Contains(profile.ProfileID) && account.AccountStatus == "Active"
                select new GamePlayer
                {
                    UserID = profile.UserID,
                    ProfileID = profile.ProfileID,
                    Name = profile.Name,
                    Age = profile.Age,
                    Picture = profile.ProfilePictureData
                }).ToList();

            return players
                .Where(player => !blockedUserIDs.Contains(player.UserID))
                .OrderBy(player => player.Name)
                .ToList();
        }

        // Checks if the same game is already waiting to be completed between two users
        public static bool HasOpenGame(DateConnectDbContext databaseContext, int userID, int otherUserID, string gameType)
        {
            return databaseContext.GameSessions.Any(session =>
                session.GameType == gameType &&
                session.Status == Waiting &&
                ((session.Player1UserID == userID && session.Player2UserID == otherUserID) ||
                 (session.Player1UserID == otherUserID && session.Player2UserID == userID)));
        }

        // Counts the games waiting for the user to play
        public static int CountYourTurn(int userID)
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                HashSet<int> matchedUserIDs = GetMatchedPlayers(databaseContext, userID)
                    .Select(player => player.UserID)
                    .ToHashSet();

                return databaseContext.GameSessions
                    .Where(session => session.Player2UserID == userID && session.Status == Waiting)
                    .Select(session => session.Player1UserID)
                    .ToList()
                    .Count(starterID => matchedUserIDs.Contains(starterID));
            }
        }

        // Creates notifications for game invitations and results
        public static Notification CreateNotification(int userID, int relatedUserID, int gameSessionID,
            string notificationType, string title, string message)
        {
            return new Notification
            {
                UserID = userID,
                Title = title,
                Message = message,
                NotificationType = notificationType,
                RelatedUserID = relatedUserID,
                RelatedGameID = gameSessionID,
                IsRead = false,
                CreatedAt = DateTime.Now
            };
        }

        // Deletes all game sessions a user played when an account is deleted
        public static void RemoveUserGames(DateConnectDbContext databaseContext, int userID)
        {
            databaseContext.GameSessions.RemoveRange(databaseContext.GameSessions
                .Where(session => session.Player1UserID == userID || session.Player2UserID == userID));
        }
    }

    // Defines the colours and appearance of the game interface
    public static class GameStyle
    {
        public static readonly Color Header = Color.FromArgb(128, 0, 32);
        public static readonly Color HeaderHover = Color.FromArgb(96, 0, 24);
        public static readonly Color Burgundy = Color.FromArgb(139, 30, 63);
        public static readonly Color BurgundyHover = Color.FromArgb(112, 22, 50);
        public static readonly Color PaleRose = Color.FromArgb(250, 228, 234);
        public static readonly Color SoftRose = Color.FromArgb(253, 244, 247);
        public static readonly Color Cream = Color.FromArgb(255, 248, 245);
        public static readonly Color CardBorder = Color.FromArgb(232, 205, 213);
        public static readonly Color InputBorder = Color.FromArgb(223, 197, 204);
        public static readonly Color Line = Color.FromArgb(240, 225, 230);
        public static readonly Color DarkText = Color.FromArgb(40, 30, 35);
        public static readonly Color MutedText = Color.FromArgb(130, 100, 112);
        public static readonly Color Match = Color.FromArgb(59, 109, 17);
        public static readonly Color NoMatch = Color.FromArgb(163, 45, 45);

        // Creates a rounded burgundy button
        public static RoundedButton CreatePrimaryButton(string text, Font font)
        {
            RoundedButton button = new RoundedButton();
            button.Text = text;
            button.Font = font;
            button.BackColor = Burgundy;
            button.BorderColor = Burgundy;
            button.HoverBackColor = BurgundyHover;
            button.ForeColor = Color.White;
            button.CornerRadius = 10;
            button.Cursor = Cursors.Hand;
            return button;
        }

        // Creates a rounded button with a white background and border
        public static RoundedButton CreateOutlineButton(string text, Font font)
        {
            RoundedButton button = new RoundedButton();
            button.Text = text;
            button.Font = font;
            button.BackColor = Color.White;
            button.BorderColor = InputBorder;
            button.HoverBackColor = PaleRose;
            button.ForeColor = Burgundy;
            button.CornerRadius = 10;
            button.Cursor = Cursors.Hand;
            return button;
        }

        // Creates an icon with a circular background
        public static Label CreateIconCircle(string glyph, int size, Font iconFont)
        {
            Label iconLabel = new Label();
            iconLabel.AutoSize = false;
            iconLabel.Size = new Size(size, size);
            iconLabel.BackColor = PaleRose;
            iconLabel.ForeColor = Burgundy;
            iconLabel.Font = iconFont;
            iconLabel.Text = glyph;
            iconLabel.Paint += Circle_Paint;
            return iconLabel;
        }

        // Creates a circular avatar using the profile picture or initials
        public static Label CreateAvatar(string name, byte[]? picture, int size, Font initialsFont)
        {
            Label avatarLabel = new Label();
            avatarLabel.AutoSize = false;
            avatarLabel.Size = new Size(size, size);
            avatarLabel.BackColor = PaleRose;
            avatarLabel.ForeColor = Burgundy;
            avatarLabel.Font = initialsFont;
            avatarLabel.Text = GetInitials(name);
            avatarLabel.Paint += Circle_Paint;

            Bitmap? circleImage = CreateSquareImage(picture, size);

            if (circleImage != null)
            {
                avatarLabel.Tag = circleImage;
                avatarLabel.Text = "";
                avatarLabel.Disposed += (sender, e) => circleImage.Dispose();
            }

            return avatarLabel;
        }

        // Gets the initials from the user's name or returns "?" if the name is empty
        public static string GetInitials(string name)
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

        // Crops the profile photo to a square and resizes it for the avatar circle
        private static Bitmap? CreateSquareImage(byte[]? picture, int size)
        {
            if (picture == null || picture.Length == 0)
            {
                return null;
            }

            try
            {
                using (MemoryStream pictureStream = new MemoryStream(picture))
                using (Image savedImage = Image.FromStream(pictureStream))
                {
                    int side = Math.Min(savedImage.Width, savedImage.Height);
                    Rectangle cropArea = new Rectangle((savedImage.Width - side) / 2, (savedImage.Height - side) / 2, side, side);
                    Bitmap squareImage = new Bitmap(size, size);

                    using (Graphics graphics = Graphics.FromImage(squareImage))
                    {
                        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        graphics.DrawImage(savedImage, new Rectangle(0, 0, size, size), cropArea, GraphicsUnit.Pixel);
                    }

                    return squareImage;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        // Draws the circular background with a picture, icon or initials
        private static void Circle_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Label circleLabel)
            {
                return;
            }

            Graphics graphics = e.Graphics;
            graphics.Clear(circleLabel.Parent?.BackColor ?? Color.White);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle circleArea = new Rectangle(0, 0, circleLabel.Width - 1, circleLabel.Height - 1);

            if (circleLabel.Tag is Image circleImage)
            {
                using (TextureBrush pictureBrush = new TextureBrush(circleImage))
                {
                    graphics.FillEllipse(pictureBrush, circleArea);
                }

                return;
            }

            using (SolidBrush circleBrush = new SolidBrush(circleLabel.BackColor))
            {
                graphics.FillEllipse(circleBrush, circleArea);
            }

            TextRenderer.DrawText(graphics, circleLabel.Text, circleLabel.Font, circleLabel.ClientRectangle,
                circleLabel.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }
    }
}