using DateConnect.DataStructures;
using Message = DateConnect.Models.Message;

namespace DateConnect.Tests;

[TestClass]
public sealed class ConversationHashTableTests
{
    private static ConversationData CreateConversation(int otherUserID, string text)
    {
        Message message = new Message { MessageText = text, SenderID = otherUserID };
        return new ConversationData(otherUserID, message);
    }

    [TestMethod]
    public void Insert_NewUser_SearchReturnsConversation()
    {
        ConversationHashTable table = new ConversationHashTable();
        ConversationData conversation = CreateConversation(12, "Hello");

        table.Insert(12, conversation);
        ConversationData? found = table.Search(12);

        Assert.AreSame(conversation, found);
        Assert.AreEqual(1, table.Count);
    }

    [TestMethod]
    public void Insert_ExistingUser_ReplacesConversationAndKeepsCount()
    {
        ConversationHashTable table = new ConversationHashTable();
        table.Insert(12, CreateConversation(12, "Hello"));
        ConversationData newer = CreateConversation(12, "Are you free on Friday?");

        table.Insert(12, newer);

        Assert.AreSame(newer, table.Search(12));
        Assert.AreEqual(1, table.Count);
    }

    [TestMethod]
    public void Remove_StoredUser_ReturnsTrueAndSearchReturnsNull()
    {
        ConversationHashTable table = new ConversationHashTable();
        table.Insert(12, CreateConversation(12, "Hello"));
        table.Insert(30, CreateConversation(30, "Hi"));

        bool removed = table.Remove(12);

        Assert.IsTrue(removed);
        Assert.IsNull(table.Search(12));
        Assert.IsNotNull(table.Search(30));
        Assert.AreEqual(1, table.Count);
    }

    [TestMethod]
    public void Constructor_NewTable_CountIsZero()
    {
        ConversationHashTable table;

        table = new ConversationHashTable();

        Assert.AreEqual(0, table.Count);
    }

    [TestMethod]
    public void Insert_MoreThanThreeQuartersFull_GrowsAndFindsEveryConversation()
    {
        ConversationHashTable table = new ConversationHashTable();

        for (int userID = 1; userID <= 200; userID++)
        {
            table.Insert(userID, CreateConversation(userID, "Message " + userID));
        }

        Assert.AreEqual(200, table.Count);
        for (int userID = 1; userID <= 200; userID++)
        {
            Assert.AreEqual("Message " + userID, table.Search(userID)!.LatestMessage.MessageText);
        }
    }

    [TestMethod]
    public void Remove_OnlyConversation_CountIsZero()
    {
        ConversationHashTable table = new ConversationHashTable();
        table.Insert(12, CreateConversation(12, "Hello"));

        table.Remove(12);

        Assert.AreEqual(0, table.Count);
        Assert.IsNull(table.Search(12));
    }

    [TestMethod]
    public void Clear_TableWithConversations_EmptiesTable()
    {
        ConversationHashTable table = new ConversationHashTable();
        table.Insert(12, CreateConversation(12, "Hello"));
        table.Insert(30, CreateConversation(30, "Hi"));

        table.Clear();

        Assert.AreEqual(0, table.Count);
        Assert.IsNull(table.Search(12));
        Assert.IsNull(table.Search(30));
    }

    [TestMethod]
    public void Search_MissingUser_ReturnsNull()
    {
        ConversationHashTable table = new ConversationHashTable();
        table.Insert(12, CreateConversation(12, "Hello"));

        ConversationData? found = table.Search(99);

        Assert.IsNull(found);
    }

    [TestMethod]
    public void Remove_MissingUser_ReturnsFalse()
    {
        ConversationHashTable table = new ConversationHashTable();
        table.Insert(12, CreateConversation(12, "Hello"));

        bool removed = table.Remove(99);

        Assert.IsFalse(removed);
        Assert.AreEqual(1, table.Count);
    }

    [TestMethod]
    public void Insert_NullConversation_ThrowsArgumentNullException()
    {
        ConversationHashTable table = new ConversationHashTable();

        Action insertNull = () => table.Insert(12, null!);

        Assert.ThrowsExactly<ArgumentNullException>(insertNull);
    }
}
