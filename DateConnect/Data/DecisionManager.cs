using System;
using System.Linq;
using DateConnect.Models;

namespace DateConnect.Data
{
    public class DecisionManager
    {
        // Saves a user's decision and checks for a mutual match
        public bool RecordDecision(int fromProfileID, int toProfileID, string decision)
        {
            if (fromProfileID == toProfileID)
                throw new ArgumentException("You cannot like your own profile.");

            if (decision != "LIKE" && decision != "DISLIKE")
                throw new ArgumentException("Invalid decision.");

            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                using (var transaction = databaseContext.Database.BeginTransaction())
                {
                    try
                    {
                        DatingProfile? fromProfile = databaseContext.Profiles
                            .FirstOrDefault(profile =>
                                profile.ProfileID == fromProfileID);

                        if (fromProfile == null)
                            throw new ArgumentException("The current profile does not exist.");

                        DatingProfile? toProfile = databaseContext.Profiles
                            .FirstOrDefault(profile =>
                                profile.ProfileID == toProfileID);

                        if (toProfile == null)
                            throw new ArgumentException("The selected profile does not exist.");

                        int fromUserID = fromProfile.UserID;
                        int toUserID = toProfile.UserID;

                        LikeDislikeDecision? existingDecision =
                            databaseContext.MatchActions.FirstOrDefault(action =>
                                action.UserID == fromUserID &&
                                action.TargetUserID == toUserID);

                        if (existingDecision != null)
                        {
                            existingDecision.Action = decision;
                            existingDecision.ActionAt = DateTime.Now;
                        }
                        else
                        {
                            LikeDislikeDecision newDecision = new LikeDislikeDecision
                            {
                                UserID = fromUserID,
                                TargetUserID = toUserID,
                                Action = decision,
                                ActionAt = DateTime.Now
                            };

                            databaseContext.MatchActions.Add(newDecision);
                        }

                        bool mutualMatch = false;

                        if (decision == "LIKE")
                        {
                            mutualMatch = databaseContext.MatchActions.Any(action =>
                                action.UserID == toUserID &&
                                action.TargetUserID == fromUserID &&
                                action.Action == "LIKE");

                            if (mutualMatch)
                            {
                                int firstProfileID = Math.Min(fromProfileID, toProfileID);
                                int secondProfileID = Math.Max(fromProfileID, toProfileID);

                                bool matchExists = databaseContext.Matches.Any(match =>
                                    match.Profile1ID == firstProfileID &&
                                    match.Profile2ID == secondProfileID);

                                if (!matchExists)
                                {
                                    Match newMatch = new Match
                                    {
                                        Profile1ID = firstProfileID,
                                        Profile2ID = secondProfileID
                                    };

                                    databaseContext.Matches.Add(newMatch);
                                }
                            }
                        }

                        databaseContext.SaveChanges();

                        transaction.Commit();

                        if (mutualMatch)
                        {
                            MutualMatchManager.AddToHashTable(fromProfileID, toProfileID);
                        }

                        return mutualMatch;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
