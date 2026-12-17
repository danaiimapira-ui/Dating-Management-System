using DateConnect.Helpers;
using DateConnect.Models;

namespace DateConnect.Tests;

[TestClass]
public sealed class GameHelperTests
{
    private static GameSession CreateSession(string gameType, string questionIDs, string player1Answers, string? player2Answers)
    {
        GameSession session = new GameSession();
        session.GameType = gameType;
        session.QuestionIDs = questionIDs;
        session.Player1Answers = player1Answers;
        session.Player2Answers = player2Answers;
        return session;
    }

    [TestMethod]
    public void ParseNumbers_CommaSeparatedNumbers_ReturnsThemInOrder()
    {
        string text = "4,0,12";

        List<int> numbers = GameHelper.ParseNumbers(text);

        CollectionAssert.AreEqual(new List<int> { 4, 0, 12 }, numbers);
    }

    [TestMethod]
    public void ParseNumbers_NullOrBlank_ReturnsEmptyList()
    {
        List<int> fromNull = GameHelper.ParseNumbers(null);
        List<int> fromBlank = GameHelper.ParseNumbers("   ");

        Assert.AreEqual(0, fromNull.Count);
        Assert.AreEqual(0, fromBlank.Count);
    }

    [TestMethod]
    public void ParseNumbers_SpacesEmptyPartsAndWords_SkipsInvalidParts()
    {
        string text = "1, 2,abc,,3";

        List<int> numbers = GameHelper.ParseNumbers(text);

        CollectionAssert.AreEqual(new List<int> { 1, 2, 3 }, numbers);
    }

    [TestMethod]
    public void GetQuestions_ValidIDs_ReturnsThoseQuestionsFromTheBank()
    {
        string questionIDs = "2,0";

        List<GameQuestion> questions = GameHelper.GetQuestions(GameHelper.ThisOrThat, questionIDs);

        Assert.AreEqual(2, questions.Count);
        Assert.AreSame(GameQuestions.ThisOrThat[2], questions[0]);
        Assert.AreSame(GameQuestions.ThisOrThat[0], questions[1]);
    }

    [TestMethod]
    public void GetQuestions_IDsOutOfRange_SkipsThem()
    {
        int tooHigh = GameQuestions.Compatibility.Count;
        string questionIDs = "-1,0," + tooHigh;

        List<GameQuestion> questions = GameHelper.GetQuestions(GameHelper.Compatibility, questionIDs);

        Assert.AreEqual(1, questions.Count);
        Assert.AreSame(GameQuestions.Compatibility[0], questions[0]);
    }

    [TestMethod]
    public void PickQuestionIDs_AnyGame_ReturnsTenDifferentValidIDs()
    {
        foreach (string gameType in GameHelper.AllGameTypes)
        {
            int bankSize = GameHelper.GetQuestionBank(gameType).Count;

            List<int> questionIDs = GameHelper.ParseNumbers(GameHelper.PickQuestionIDs(gameType));

            Assert.AreEqual(GameHelper.QuestionsPerGame, questionIDs.Count, gameType);
            Assert.AreEqual(questionIDs.Count, new HashSet<int>(questionIDs).Count, gameType);
            foreach (int questionID in questionIDs)
            {
                Assert.IsTrue(questionID >= 0 && questionID < bankSize, gameType);
            }
        }
    }

    [TestMethod]
    public void GetQuestionBank_EachGame_HasEnoughQuestionsWithAtLeastTwoOptions()
    {
        foreach (string gameType in GameHelper.AllGameTypes)
        {
            List<GameQuestion> bank = GameHelper.GetQuestionBank(gameType);

            Assert.IsTrue(bank.Count >= GameHelper.QuestionsPerGame, gameType);
            foreach (GameQuestion question in bank)
            {
                Assert.IsTrue(question.Options.Length >= 2, question.Summary);
            }
        }
    }

    [TestMethod]
    public void GetQuestionBank_UnknownGameType_ReturnsThisOrThatBank()
    {
        List<GameQuestion> bank = GameHelper.GetQuestionBank("Chess");

        Assert.AreSame(GameQuestions.ThisOrThat, bank);
    }

    [TestMethod]
    public void GetGameName_EachGameType_ReturnsItsDisplayName()
    {
        Assert.AreEqual("This or That", GameHelper.GetGameName(GameHelper.ThisOrThat));
        Assert.AreEqual("Compatibility Challenge", GameHelper.GetGameName(GameHelper.Compatibility));
        Assert.AreEqual("Would You Rather", GameHelper.GetGameName(GameHelper.WouldYouRather));
        Assert.AreEqual("Never Have I Ever", GameHelper.GetGameName(GameHelper.NeverHaveIEver));
    }

    [TestMethod]
    public void GetGameName_UnknownGameType_ReturnsThisOrThat()
    {
        string name = GameHelper.GetGameName("");

        Assert.AreEqual("This or That", name);
    }

    [TestMethod]
    public void CountMatchingAnswers_SomeAnswersTheSame_CountsOnlyThose()
    {
        GameSession session = CreateSession(GameHelper.ThisOrThat, "0,1,2,3", "0,1,1,0", "0,0,1,1");

        int matching = GameHelper.CountMatchingAnswers(session);

        Assert.AreEqual(2, matching);
    }

    [TestMethod]
    public void CountMatchingAnswers_SecondPlayerNotAnsweredYet_ReturnsZero()
    {
        GameSession session = CreateSession(GameHelper.ThisOrThat, "0,1,2", "0,1,1", null);

        int matching = GameHelper.CountMatchingAnswers(session);

        Assert.AreEqual(0, matching);
    }

    [TestMethod]
    public void CountMatchingAnswers_DifferentNumberOfAnswers_ComparesOnlyTheShorterList()
    {
        GameSession session = CreateSession(GameHelper.ThisOrThat, "0,1,2,3", "1,1,1,1", "1,1");

        int matching = GameHelper.CountMatchingAnswers(session);

        Assert.AreEqual(2, matching);
    }

    [TestMethod]
    public void GetScoreText_CompatibilityGame_ReturnsPercentage()
    {
        GameSession session = CreateSession(GameHelper.Compatibility, "0,1,2,3,4,5,6,7,8,9",
            "0,0,0,0,0,0,0,0,0,0", "0,0,0,0,0,0,0,1,1,1");

        string score = GameHelper.GetScoreText(session);

        Assert.AreEqual("70% match", score);
    }

    [TestMethod]
    public void GetScoreText_CompatibilityWithThreeQuestions_RoundsPercentage()
    {
        GameSession session = CreateSession(GameHelper.Compatibility, "0,1,2", "0,0,0", "0,0,1");

        string score = GameHelper.GetScoreText(session);

        Assert.AreEqual("67% match", score);
    }

    [TestMethod]
    public void GetScoreText_CompatibilityWithNoQuestions_ReturnsZeroPercent()
    {
        GameSession session = CreateSession(GameHelper.Compatibility, "", "", "");

        string score = GameHelper.GetScoreText(session);

        Assert.AreEqual("0% match", score);
    }

    [TestMethod]
    public void GetScoreText_OtherGame_ReturnsMatchingOutOfTotal()
    {
        GameSession session = CreateSession(GameHelper.WouldYouRather, "0,1,2,3", "0,1,0,1", "0,1,1,0");

        string score = GameHelper.GetScoreText(session);

        Assert.AreEqual("2 / 4", score);
    }

    [TestMethod]
    public void GetScoreLine_EightOutOfTen_ReturnsTwoOfAKind()
    {
        GameSession session = CreateSession(GameHelper.ThisOrThat, "0,1,2,3,4,5,6,7,8,9",
            "0,0,0,0,0,0,0,0,0,0", "0,0,0,0,0,0,0,0,1,1");

        string line = GameHelper.GetScoreLine(session);

        Assert.AreEqual("Two of a kind!", line);
    }

    [TestMethod]
    public void GetScoreLine_FiveOutOfTen_ReturnsALotInCommon()
    {
        GameSession session = CreateSession(GameHelper.ThisOrThat, "0,1,2,3,4,5,6,7,8,9",
            "0,0,0,0,0,0,0,0,0,0", "0,0,0,0,0,1,1,1,1,1");

        string line = GameHelper.GetScoreLine(session);

        Assert.AreEqual("You have a lot in common!", line);
    }

    [TestMethod]
    public void GetScoreLine_ThreeOutOfTen_ReturnsAFewThingsInCommon()
    {
        GameSession session = CreateSession(GameHelper.ThisOrThat, "0,1,2,3,4,5,6,7,8,9",
            "0,0,0,0,0,0,0,0,0,0", "0,0,0,1,1,1,1,1,1,1");

        string line = GameHelper.GetScoreLine(session);

        Assert.AreEqual("A few things in common, and plenty to talk about.", line);
    }

    [TestMethod]
    public void GetScoreLine_TwoOutOfTen_ReturnsOppositesAttract()
    {
        GameSession session = CreateSession(GameHelper.ThisOrThat, "0,1,2,3,4,5,6,7,8,9",
            "0,0,0,0,0,0,0,0,0,0", "0,0,1,1,1,1,1,1,1,1");

        string line = GameHelper.GetScoreLine(session);

        Assert.AreEqual("Opposites attract!", line);
    }

    [TestMethod]
    public void GetScoreLine_NoQuestions_ReturnsOppositesAttractWithoutCrashing()
    {
        GameSession session = CreateSession(GameHelper.ThisOrThat, "", "", null);

        string line = GameHelper.GetScoreLine(session);

        Assert.AreEqual("Opposites attract!", line);
    }

    [TestMethod]
    public void CreateNotification_GameInvite_FillsEveryFieldAndIsUnread()
    {
        Notification notification = GameHelper.CreateNotification(5, 9, 42, GameHelper.InviteType, "New game", "Emma invited you");

        Assert.AreEqual(5, notification.UserID);
        Assert.AreEqual(9, notification.RelatedUserID);
        Assert.AreEqual(42, notification.RelatedGameID);
        Assert.AreEqual("GAME_INVITE", notification.NotificationType);
        Assert.AreEqual("New game", notification.Title);
        Assert.AreEqual("Emma invited you", notification.Message);
        Assert.IsFalse(notification.IsRead);
    }

    [TestMethod]
    public void FirstName_FullName_ReturnsFirstWord()
    {
        GamePlayer player = new GamePlayer();
        player.Name = "Emma Rose Stone";

        string firstName = player.FirstName;

        Assert.AreEqual("Emma", firstName);
    }

    [TestMethod]
    public void GetInitials_FullName_ReturnsFirstAndLastInitials()
    {
        string initials = GameStyle.GetInitials("emma rose stone");

        Assert.AreEqual("ES", initials);
    }

    [TestMethod]
    public void GetInitials_OneName_ReturnsOneInitial()
    {
        string initials = GameStyle.GetInitials("emma");

        Assert.AreEqual("E", initials);
    }

    [TestMethod]
    public void GetInitials_EmptyOrSpaces_ReturnsQuestionMark()
    {
        Assert.AreEqual("?", GameStyle.GetInitials(""));
        Assert.AreEqual("?", GameStyle.GetInitials("   "));
    }
}
