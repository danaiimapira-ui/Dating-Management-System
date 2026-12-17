using DateConnect.Models;

namespace DateConnect.Tests;

[TestClass]
public sealed class MatchStatesTests
{
    private const int MyUserID = 1;

    private static DatingProfile CreateProfile(int profileID, int userID)
    {
        return new DatingProfile { ProfileID = profileID, UserID = userID };
    }

    private static MatchStates CreateStates(int[] matchedProfileIDs, int[] likedUserIDs, int[] likedByUserIDs)
    {
        return new MatchStates(MyUserID,
            new HashSet<int>(matchedProfileIDs),
            new HashSet<int>(likedUserIDs),
            new HashSet<int>(likedByUserIDs));
    }

    [TestMethod]
    public void GetState_OwnProfileEvenIfInEveryList_ReturnsOwnProfile()
    {
        MatchStates states = CreateStates(new[] { 101 }, new[] { MyUserID }, new[] { MyUserID });
        DatingProfile mine = CreateProfile(101, MyUserID);

        CardMatchState state = states.GetState(mine);

        Assert.AreEqual(CardMatchState.OwnProfile, state);
    }

    [TestMethod]
    public void GetState_MatchedAndAlsoLiked_ReturnsMatched()
    {
        MatchStates states = CreateStates(new[] { 205 }, new[] { 5 }, new[] { 5 });
        DatingProfile other = CreateProfile(205, 5);

        CardMatchState state = states.GetState(other);

        Assert.AreEqual(CardMatchState.Matched, state);
    }

    [TestMethod]
    public void GetState_LikedAndLikedYou_ReturnsLiked()
    {
        MatchStates states = CreateStates(new int[0], new[] { 5 }, new[] { 5 });
        DatingProfile other = CreateProfile(205, 5);

        CardMatchState state = states.GetState(other);

        Assert.AreEqual(CardMatchState.Liked, state);
    }

    [TestMethod]
    public void GetState_OnlyLikedYou_ReturnsLikedYou()
    {
        MatchStates states = CreateStates(new int[0], new int[0], new[] { 5 });
        DatingProfile other = CreateProfile(205, 5);

        CardMatchState state = states.GetState(other);

        Assert.AreEqual(CardMatchState.LikedYou, state);
    }

    [TestMethod]
    public void GetState_InNoList_ReturnsNone()
    {
        MatchStates states = CreateStates(new[] { 300 }, new[] { 7 }, new[] { 8 });
        DatingProfile other = CreateProfile(205, 5);

        CardMatchState state = states.GetState(other);

        Assert.AreEqual(CardMatchState.None, state);
    }

    [TestMethod]
    public void GetState_MatchedListUsesProfileIDNotUserID_ReturnsNone()
    {
        MatchStates states = CreateStates(new[] { 5 }, new int[0], new int[0]);
        DatingProfile other = CreateProfile(205, 5);

        CardMatchState state = states.GetState(other);

        Assert.AreEqual(CardMatchState.None, state);
    }
}
