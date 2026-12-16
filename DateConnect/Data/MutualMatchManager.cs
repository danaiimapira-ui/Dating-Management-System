using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;

namespace DateConnect.Data
{
    // Manages mutual matches, conversation counts and unmatching.
    public class MutualMatchManager
    {
        // Retrieves all mutual matches for the current profile.
        public List<DatingProfile> GetMatches(int profileID)
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                // Refreshes the hash table with mutual matches stored in the database.
                mutualMatchHashTable.Clear();

                List<Match> savedMatches = databaseContext.Matches.ToList();

                foreach (Match savedMatch in savedMatches)
                {
                    mutualMatchHashTable.Insert(
                        savedMatch.Profile1ID,
                        savedMatch.Profile2ID);
                }

                // Uses the hash table to identify matching profiles.
                List<DatingProfile> matches = databaseContext.Profiles
                    .ToList()
                    .Where(datingProfile =>
                        mutualMatchHashTable.Contains(profileID, datingProfile.ProfileID))
                    .ToList();

                // Stores each matched profile ID and its corresponding match date.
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
                    // Loads the profile picture if available.
                    if (datingProfile.ProfilePictureData != null)
                    {
                        datingProfile.ProfilePicture =
                            GetProfilePicture(datingProfile.ProfilePictureData);
                    }

                    // Assigns the corresponding match date to each profile.
                    if (matchedDates.TryGetValue(
                        datingProfile.ProfileID, out DateTime? matchedAt))
                    {
                        datingProfile.MatchedAt = matchedAt;
                    }
                }

                return matches;
            }
        }

        // Stores mutual matches in a shared hash table for quick lookups.
        private static readonly MutualMatchHashTable mutualMatchHashTable = new MutualMatchHashTable();

        // Counts mutual matches with an existing conversation.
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

                // Retrieves the user IDs of all mutual matches.
                List<int> matchedUserIDs = matches
                    .Select(datingProfile => datingProfile.UserID)
                    .ToList();

                // Counts each matched user with at least one sent or received message.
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

        // Adds a mutual match to the shared hash table.
        public static void AddToHashTable(int profile1ID, int profile2ID)
        {
            mutualMatchHashTable.Insert(profile1ID, profile2ID);
        }

        // Converts stored image data into a profile picture.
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

        // Removes a mutual match and the associated like or dislike decisions.
        public void Unmatch(int currentProfileID, int matchedProfileID)
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                using (var transaction = databaseContext.Database.BeginTransaction())
                {
                    try
                    {
                        // Retrieves both profiles and verifies that they exist.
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

                        // Finds the mutual match regardless of the profile ID order.
                        List<Match> matchesToDelete = databaseContext.Matches
                            .Where(match =>
                                (match.Profile1ID == currentProfileID &&
                                 match.Profile2ID == matchedProfileID)
                                ||
                                (match.Profile1ID == matchedProfileID &&
                                 match.Profile2ID == currentProfileID))
                            .ToList();

                        // Retrieves the decisions made by both users towards each other.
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

                        // Removes the match from the hash table after committing the changes.
                        mutualMatchHashTable.Remove(currentProfileID, matchedProfileID);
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
