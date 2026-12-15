using DateConnect.DataStructures;
using DateConnect.Models;

namespace DateConnect.Tests;

[TestClass]
public sealed class ProfileTreeTests
{
    private static DatingProfile CreateProfile(int profileID)
    {
        return new DatingProfile { ProfileID = profileID, Name = "User " + profileID };
    }

    private static ProfileTree CreateTree(params int[] profileIDs)
    {
        ProfileTree tree = new ProfileTree();
        foreach (int profileID in profileIDs)
        {
            tree.Insert(CreateProfile(profileID));
        }
        return tree;
    }

    private static List<int> GetAllIDs(ProfileTree tree)
    {
        return tree.GetAllProfiles().Select(profile => profile.ProfileID).ToList();
    }

    [TestMethod]
    public void Search_InsertedProfile_ReturnsThatProfile()
    {
        ProfileTree tree = CreateTree(50, 30, 70);
        DatingProfile emma = CreateProfile(40);
        tree.Insert(emma);

        DatingProfile? found = tree.Search(40);

        Assert.AreSame(emma, found);
    }

    [TestMethod]
    public void GetAllProfiles_UnsortedInserts_ReturnsSortedByProfileID()
    {
        ProfileTree tree = CreateTree(50, 30, 70, 20, 40, 80, 60);

        List<int> profileIDs = GetAllIDs(tree);

        CollectionAssert.AreEqual(new List<int> { 20, 30, 40, 50, 60, 70, 80 }, profileIDs);
    }

    [TestMethod]
    public void Height_ThreeLevelTree_ReturnsThree()
    {
        ProfileTree tree = CreateTree(50, 30, 70, 20, 40);

        int height = tree.Height();

        Assert.AreEqual(3, height);
    }

    [TestMethod]
    public void Height_BalancedSevenProfiles_ReturnsThree()
    {
        ProfileTree tree = CreateTree(50, 30, 70, 20, 40, 60, 80);

        int height = tree.Height();

        Assert.AreEqual(3, height);
    }

    [TestMethod]
    public void Constructor_EmptyTree_SearchNullHeightZeroAndNoProfiles()
    {
        ProfileTree tree;

        tree = new ProfileTree();

        Assert.IsNull(tree.Search(50));
        Assert.AreEqual(0, tree.Height());
        Assert.IsEmpty(tree.GetAllProfiles());
    }

    [TestMethod]
    public void Insert_SingleProfile_HeightIsOneAndFound()
    {
        ProfileTree tree = new ProfileTree();

        tree.Insert(CreateProfile(50));

        Assert.AreEqual(1, tree.Height());
        Assert.IsNotNull(tree.Search(50));
    }

    [TestMethod]
    public void Insert_IncreasingOrder_HeightEqualsNumberOfProfiles()
    {
        ProfileTree tree = new ProfileTree();

        for (int profileID = 1; profileID <= 6; profileID++)
        {
            tree.Insert(CreateProfile(profileID));
        }

        Assert.AreEqual(6, tree.Height());
        CollectionAssert.AreEqual(new List<int> { 1, 2, 3, 4, 5, 6 }, GetAllIDs(tree));
    }

    [TestMethod]
    public void Delete_Leaf_RemovesItAndKeepsRestSorted()
    {
        ProfileTree tree = CreateTree(50, 30, 70, 20, 40, 80);

        bool deleted = tree.Delete(20);

        Assert.IsTrue(deleted);
        Assert.IsNull(tree.Search(20));
        CollectionAssert.AreEqual(new List<int> { 30, 40, 50, 70, 80 }, GetAllIDs(tree));
        foreach (int profileID in new[] { 30, 40, 50, 70, 80 })
        {
            Assert.IsNotNull(tree.Search(profileID));
        }
    }

    [TestMethod]
    public void Delete_NodeWithOneChild_RemovesItAndKeepsRestSorted()
    {
        ProfileTree tree = CreateTree(50, 30, 70, 20, 40, 80);

        bool deleted = tree.Delete(70);

        Assert.IsTrue(deleted);
        Assert.IsNull(tree.Search(70));
        CollectionAssert.AreEqual(new List<int> { 20, 30, 40, 50, 80 }, GetAllIDs(tree));
        foreach (int profileID in new[] { 20, 30, 40, 50, 80 })
        {
            Assert.IsNotNull(tree.Search(profileID));
        }
    }

    [TestMethod]
    public void Delete_NodeWithTwoChildren_RemovesItAndKeepsRestSorted()
    {
        ProfileTree tree = CreateTree(50, 30, 70, 20, 40, 35, 80);

        bool deleted = tree.Delete(30);

        Assert.IsTrue(deleted);
        Assert.IsNull(tree.Search(30));
        CollectionAssert.AreEqual(new List<int> { 20, 35, 40, 50, 70, 80 }, GetAllIDs(tree));
        foreach (int profileID in new[] { 20, 35, 40, 50, 70, 80 })
        {
            Assert.IsNotNull(tree.Search(profileID));
        }
    }

    [TestMethod]
    public void Delete_Root_RemovesItAndKeepsRestSorted()
    {
        ProfileTree tree = CreateTree(50, 30, 70, 20, 40, 60, 80);

        bool deleted = tree.Delete(50);

        Assert.IsTrue(deleted);
        Assert.IsNull(tree.Search(50));
        CollectionAssert.AreEqual(new List<int> { 20, 30, 40, 60, 70, 80 }, GetAllIDs(tree));
        foreach (int profileID in new[] { 20, 30, 40, 60, 70, 80 })
        {
            Assert.IsNotNull(tree.Search(profileID));
        }
    }

    [TestMethod]
    public void Delete_OnlyProfile_LeavesEmptyTree()
    {
        ProfileTree tree = CreateTree(50);

        bool deleted = tree.Delete(50);

        Assert.IsTrue(deleted);
        Assert.AreEqual(0, tree.Height());
        Assert.IsEmpty(tree.GetAllProfiles());
    }

    [TestMethod]
    public void Search_MissingProfileID_ReturnsNull()
    {
        ProfileTree tree = CreateTree(50, 30, 70);

        DatingProfile? found = tree.Search(45);

        Assert.IsNull(found);
    }

    [TestMethod]
    public void Delete_MissingProfileID_ReturnsFalseAndChangesNothing()
    {
        ProfileTree tree = CreateTree(50, 30, 70);

        bool deleted = tree.Delete(45);

        Assert.IsFalse(deleted);
        CollectionAssert.AreEqual(new List<int> { 30, 50, 70 }, GetAllIDs(tree));
    }

    [TestMethod]
    public void Insert_NullProfile_ThrowsArgumentNullException()
    {
        ProfileTree tree = new ProfileTree();

        Action insertNull = () => tree.Insert(null!);

        Assert.ThrowsExactly<ArgumentNullException>(insertNull);
    }

    [TestMethod]
    public void Insert_DuplicateProfileID_ThrowsInvalidOperationException()
    {
        ProfileTree tree = CreateTree(50, 30, 70);

        Action insertDuplicate = () => tree.Insert(CreateProfile(30));

        Assert.ThrowsExactly<InvalidOperationException>(insertDuplicate);
    }
}
