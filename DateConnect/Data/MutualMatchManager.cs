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

                // Store the matching dates for the current profile
                Dictionary<int, DateTime?> matchedDates =
                    savedMatches
                        .Where(savedMatch =>
                            savedMatch.Profile1ID == profileID ||
                            savedMatch.Profile2ID == profileID)
                        .ToDictionary(
                            savedMatch => savedMatch.Profile1ID == profileID
                                ? savedMatch.Profile2ID
                                : savedMatch.Profile1ID,
                            savedMatch => savedMatch.MatchedAt);

                foreach (DatingProfile datingProfile in matches)
                {
                    // Retrieve the profile picture
                    if (datingProfile.ProfilePictureData != null)
                    {
                        datingProfile.ProfilePicture =
                            GetProfilePicture(datingProfile.ProfilePictureData);
                    }

                    // Retrieve the date when both profiles matched
                    if (matchedDates.TryGetValue(
                        datingProfile.ProfileID, out DateTime? matchedAt))
                    {
                        datingProfile.MatchedAt = matchedAt;
                    }
                }

                return matches;
            }
        }

        private static readonly MutualMatchHashTable mutualMatchHashTable = new MutualMatchHashTable();

        // Count mutual matches with an existing conversation
        public int GetConversationCount(
            int profileID, List<DatingProfile> matches)
        {
            using (DateConnectDbContext databaseContext =
                new DateConnectDbContext())
            {
                DatingProfile? currentProfile = databaseContext.Profiles
                    .FirstOrDefault(datingProfile =>
                        datingProfile.ProfileID == profileID);

                if (currentProfile == null)
                {
                    return 0;
                }

                int currentUserID = currentProfile.UserID;

                // Retrieve the user IDs of all mutual matches
                List<int> matchedUserIDs = matches
                    .Select(datingProfile => datingProfile.UserID)
                    .ToList();

                // Count distinct users who have exchanged messages
                return databaseContext.Messages
                    .Where(message =>
                        (message.SenderID == currentUserID &&
                         matchedUserIDs.Contains(message.ReceiverID))
                        ||
                        (message.ReceiverID == currentUserID &&
                         matchedUserIDs.Contains(message.SenderID)))
                    .Select(message =>
                        message.SenderID == currentUserID
                            ? message.ReceiverID
                            : message.SenderID)
                    .Distinct()
                    .Count();
            }
        }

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
