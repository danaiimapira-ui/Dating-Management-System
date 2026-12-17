using DateConnect.Helpers;
using DateConnect.Models;

namespace DateConnect.Tests;

[TestClass]
public sealed class CommentHelperTests
{
    private static PostComment CreateComment(int commentID, int? parentCommentID)
    {
        PostComment comment = new PostComment();
        comment.CommentID = commentID;
        comment.ParentCommentID = parentCommentID;
        comment.CommentText = "Comment " + commentID;
        return comment;
    }

    private static List<PostComment> CreateThread()
    {
        List<PostComment> comments = new List<PostComment>();
        comments.Add(CreateComment(1, null));
        comments.Add(CreateComment(2, 1));
        comments.Add(CreateComment(3, 2));
        comments.Add(CreateComment(4, null));
        comments.Add(CreateComment(5, 4));
        return comments;
    }

    private static List<int> GetIDs(List<PostComment> comments)
    {
        List<int> commentIDs = new List<int>();
        foreach (PostComment comment in comments)
        {
            commentIDs.Add(comment.CommentID);
        }
        return commentIDs;
    }

    [TestMethod]
    public void GetFirstName_FullNameWithExtraSpaces_ReturnsFirstWord()
    {
        string firstName = CommentHelper.GetFirstName("  Emma   Stone ");

        Assert.AreEqual("Emma", firstName);
    }

    [TestMethod]
    public void GetFirstName_EmptyName_ReturnsSomeone()
    {
        string firstName = CommentHelper.GetFirstName("");

        Assert.AreEqual("Someone", firstName);
    }

    [TestMethod]
    public void BuildNotificationMessage_ShortComment_ReturnsWholeComment()
    {
        string message = CommentHelper.BuildNotificationMessage("Emma", "Nice photo", false);

        Assert.AreEqual("Emma commented on your post: \"Nice photo\"", message);
    }

    [TestMethod]
    public void BuildNotificationMessage_Reply_UsesRepliedWording()
    {
        string message = CommentHelper.BuildNotificationMessage("Emma", "Thanks!", true);

        Assert.AreEqual("Emma replied to your comment: \"Thanks!\"", message);
    }

    [TestMethod]
    public void BuildNotificationMessage_ExactlyFortyCharacters_IsNotShortened()
    {
        string commentText = new string('a', 40);

        string message = CommentHelper.BuildNotificationMessage("Emma", commentText, false);

        Assert.AreEqual("Emma commented on your post: \"" + commentText + "\"", message);
    }

    [TestMethod]
    public void BuildNotificationMessage_FortyOneCharacters_ShortensWithDots()
    {
        string commentText = new string('a', 41);

        string message = CommentHelper.BuildNotificationMessage("Emma", commentText, false);

        Assert.AreEqual("Emma commented on your post: \"" + new string('a', 40) + "...\"", message);
    }

    [TestMethod]
    public void BuildNotificationMessage_CutEndsOnSpace_TrimsSpaceBeforeDots()
    {
        string commentText = new string('a', 39) + " and more words";

        string message = CommentHelper.BuildNotificationMessage("Emma", commentText, false);

        Assert.AreEqual("Emma commented on your post: \"" + new string('a', 39) + "...\"", message);
    }

    [TestMethod]
    public void GetCommentsWithReplies_TopComment_ReturnsItAndAllNestedReplies()
    {
        List<PostComment> comments = CreateThread();

        List<PostComment> thread = CommentHelper.GetCommentsWithReplies(comments, new List<int> { 1 });

        CollectionAssert.AreEqual(new List<int> { 1, 2, 3 }, GetIDs(thread));
    }

    [TestMethod]
    public void GetCommentsWithReplies_ReplyInTheMiddle_ReturnsItAndRepliesBelowOnly()
    {
        List<PostComment> comments = CreateThread();

        List<PostComment> thread = CommentHelper.GetCommentsWithReplies(comments, new List<int> { 2 });

        CollectionAssert.AreEqual(new List<int> { 2, 3 }, GetIDs(thread));
    }

    [TestMethod]
    public void GetCommentsWithReplies_TwoStartComments_ReturnsBothThreads()
    {
        List<PostComment> comments = CreateThread();

        List<PostComment> thread = CommentHelper.GetCommentsWithReplies(comments, new List<int> { 3, 4 });

        CollectionAssert.AreEqual(new List<int> { 3, 4, 5 }, GetIDs(thread));
    }

    [TestMethod]
    public void GetCommentsWithReplies_NoStartComments_ReturnsEmptyList()
    {
        List<PostComment> comments = CreateThread();

        List<PostComment> thread = CommentHelper.GetCommentsWithReplies(comments, new List<int>());

        Assert.AreEqual(0, thread.Count);
    }

    [TestMethod]
    public void GetCommentsWithReplies_MissingCommentID_ReturnsEmptyList()
    {
        List<PostComment> comments = CreateThread();

        List<PostComment> thread = CommentHelper.GetCommentsWithReplies(comments, new List<int> { 99 });

        Assert.AreEqual(0, thread.Count);
    }
}
