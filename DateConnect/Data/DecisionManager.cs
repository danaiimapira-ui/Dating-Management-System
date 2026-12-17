using System;
using System.Linq;
using DateConnect.Models;

namespace DateConnect.Data
{
    // Manages like and dislike decisions and identifies mutual matches.
    public class DecisionManager
    {
        // Saves a user's decision and checks for a mutual match.
        public bool RecordDecision(int fromProfileID, int toProfileID, string decision)
        {
            // Prevents users from selecting their own profile or submitting invalid decisions.
            if (fromProfileID == toProfileID)
                throw new ArgumentException("You cannot like your own profile.");

            if (decision != "LIKE" && decision != "DISLIKE")
                throw new ArgumentException("Invalid decision.");

            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                // Ensures the decision and match are saved together.
                using (var transaction = databaseContext.Database.BeginTransaction())
                {
                    try
                    {
                        // Retrieves both profiles and verifies that they exist.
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

                        // Checks whether the user has previously made a decision.
                        LikeDislikeDecision? existingDecision =
                            databaseContext.MatchActions.FirstOrDefault(action =>
                                action.UserID == fromUserID &&
                                action.TargetUserID == toUserID);

                        // Updates the existing decision or creates a new one.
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
                            // Checks whether the other user has already liked the current user.
                            mutualMatch = databaseContext.MatchActions.Any(action =>
                                action.UserID == toUserID &&
                                action.TargetUserID == fromUserID &&
                                action.Action == "LIKE");

                            if (mutualMatch)
                            {
                                // Orders the profile IDs to prevent duplicate matches.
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

                        // Updates the mutual match hash table after saving the changes.
                        if (mutualMatch)
                        {
                            MutualMatchManager.AddToHashTable(fromProfileID, toProfileID);
                        }

                        return mutualMatch;
                    }
                    catch
                    {
                        // Rolls back uncommitted changes if an error occurs.
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
