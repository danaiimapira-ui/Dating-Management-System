using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;

namespace DateConnect.Data
{
    public class MutualMatchManager
    {
        public List<DatingProfile> GetMatches(int profileID)
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                // Refresh the hash table with the saved mutual matches
                mutualMatchHashTable.Clear();

                List<Match> savedMatches = databaseContext.Matches.ToList();

                foreach (Match savedMatch in savedMatches)
                {
                    mutualMatchHashTable.Insert(
                        savedMatch.Profile1ID,
                        savedMatch.Profile2ID);
                }

                List<DatingProfile> matches = databaseContext.Profiles
                    .ToList()
                    .Where(datingProfile =>
                        mutualMatchHashTable.Contains(profileID, datingProfile.ProfileID))
                    .ToList();

                foreach (DatingProfile datingProfile in matches)
                {
                    if (datingProfile.ProfilePictureData != null)
                    {
                        datingProfile.ProfilePicture =
                            GetProfilePicture(datingProfile.ProfilePictureData);
                    }
                }

                return matches;
            }
        }

        private static readonly MutualMatchHashTable mutualMatchHashTable = new MutualMatchHashTable();

        public static void AddToHashTable(int profile1ID, int profile2ID)
        {
            mutualMatchHashTable.Insert(profile1ID, profile2ID);
        }

        private Image GetProfilePicture(byte[] imageData)
        {
            using (MemoryStream stream = new MemoryStream(imageData))
            {
                using (Image image = Image.FromStream(stream))
                {
                    return new Bitmap(image);
                }
            }
        }

        public void Unmatch(int currentProfileID, int matchedProfileID)
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                using (var transaction = databaseContext.Database.BeginTransaction())
                {
                    try
                    {
                        DatingProfile? currentProfile = databaseContext.Profiles
                            .FirstOrDefault(profile =>
                                profile.ProfileID == currentProfileID);

                        DatingProfile? matchedProfile = databaseContext.Profiles
                            .FirstOrDefault(profile =>
                                profile.ProfileID == matchedProfileID);

                        if (currentProfile == null || matchedProfile == null)
                        {
                            throw new InvalidOperationException(
                                "Unable to find one or both profiles.");
                        }

                        List<Match> matchesToDelete = databaseContext.Matches
                            .Where(match =>
                                (match.Profile1ID == currentProfileID &&
                                 match.Profile2ID == matchedProfileID)
                                ||
                                (match.Profile1ID == matchedProfileID &&
                                 match.Profile2ID == currentProfileID))
                            .ToList();

                        List<LikeDislikeDecision> actionsToDelete =
                            databaseContext.MatchActions
                                .Where(action =>
                                    (action.UserID == currentProfile.UserID &&
                                     action.TargetUserID == matchedProfile.UserID)
                                    ||
                                    (action.UserID == matchedProfile.UserID &&
                                     action.TargetUserID == currentProfile.UserID))
                                .ToList();

                        databaseContext.Matches.RemoveRange(matchesToDelete);

                        databaseContext.MatchActions.RemoveRange(actionsToDelete);

                        databaseContext.SaveChanges();

                        transaction.Commit();

                        // Remove the mutual match from the hash table
                        mutualMatchHashTable.Remove(currentProfileID, matchedProfileID);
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
