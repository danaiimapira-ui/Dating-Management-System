using DateConnect.Data;
using DateConnect.Matching;
using DateConnect.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DateConnect
{
    // How the user and one other person stand. An enum is a fixed list of named values.
    public enum CardMatchState
    {
        None,        // no pending like (also after a rejected one, like ViewProfileForm)
        Liked,       // the user liked them and waits for an answer
        LikedYou,    // they liked the user
        Matched,
        OwnProfile
    }

    // The user's matches and pending likes, loaded once and then used for every card.
    // A HashSet is a list without repeats that can check "is it in here?" very fast.
    public class MatchStates
    {
        private readonly int userID;
        private readonly HashSet<int> matchedProfileIDs;
        private readonly HashSet<int> likedUserIDs;
        private readonly HashSet<int> likedByUserIDs;

        public MatchStates(int userID, HashSet<int> matchedProfileIDs,
                           HashSet<int> likedUserIDs, HashSet<int> likedByUserIDs)
        {
            this.userID = userID;
            this.matchedProfileIDs = matchedProfileIDs;
            this.likedUserIDs = likedUserIDs;
            this.likedByUserIDs = likedByUserIDs;
        }

        // Same order of checks as ViewProfileForm, so both always agree
        public CardMatchState GetState(DatingProfile profile)
        {
            if (profile.UserID == userID) return CardMatchState.OwnProfile;
            if (matchedProfileIDs.Contains(profile.ProfileID)) return CardMatchState.Matched;
            if (likedUserIDs.Contains(profile.UserID)) return CardMatchState.Liked;
            if (likedByUserIDs.Contains(profile.UserID)) return CardMatchState.LikedYou;

            return CardMatchState.None;
        }
    }

    // Likes and matches for the search results. The rules themselves are in my
    // teammates' MatchRequestManager and MatchRepository; this only calls them.
    public class MatchStateInfo
    {
        // Two queries in total, however many cards there are.
        // MatchActions is not used: Start Matching's Reset deletes its rows.
        public async Task<MatchStates> GetStatesAsync(int userID)
        {
            using (DateConnectDbContext context = new DateConnectDbContext())
            {
                // A match stores two ProfileIDs: take the one that isn't the user's
                List<int> matchedProfileIDs = await (
                    from me in context.Profiles
                    where me.UserID == userID
                    from match in context.Matches
                    where match.Profile1ID == me.ProfileID || match.Profile2ID == me.ProfileID
                    select match.Profile1ID == me.ProfileID ? match.Profile2ID : match.Profile1ID)
                    .ToListAsync();

                // A request stores UserIDs
                List<MatchRequest> pending = await context.MatchRequests
                    .AsNoTracking()
                    .Where(request => request.Status == "PENDING" &&
                                      (request.SenderUserID == userID || request.ReceiverUserID == userID))
                    .ToListAsync();

                return new MatchStates(
                    userID,
                    matchedProfileIDs.ToHashSet(),
                    pending.Where(request => request.SenderUserID == userID)
                           .Select(request => request.ReceiverUserID).ToHashSet(),
                    pending.Where(request => request.ReceiverUserID == userID)
                           .Select(request => request.SenderUserID).ToHashSet());
            }
        }

        // Likes someone exactly as Start Matching does: SendRequest (the request,
        // the notifications, and the match if they already liked the user), then
        // the LIKE that the matching system learns from.
        // Returns two values at once (a "tuple"): whether it worked, and the message.
        public async Task<(bool Sent, string Message)> LikeAsync(int userID, int otherUserID)
        {
            // SendRequest isn't async, so Task.Run moves it to a background
            // thread and the window doesn't freeze
            (bool sent, string message) = await Task.Run(() =>
            {
                bool success = new MatchRequestManager().SendRequest(userID, otherUserID, out string text);
                return (success, text);
            });

            if (sent)
            {
                await new MatchRepository().SaveActionAsync(userID, otherUserID, true);
            }

            return (sent, message);
        }
    }
}
