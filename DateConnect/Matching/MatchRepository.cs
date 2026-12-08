using System;
using System.Collections.Generic;
using System.Linq;
using DateConnect.Data;
using DateConnect.DataStructures;
using DateConnect.Models;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DateConnect.MachineLearning;

namespace DateConnect.Matching
{
    public class MatchAction
    {
        public int TargetUserId;
        public bool Liked;
    }

    // Represents a historical decision made by any DateConnect user.
    public class MatchTrainingAction
    {
        public int UserId;
        public int TargetUserId;
        public bool Liked;
    }

    // Reads and writes profiles and like/pass actions in SQL Server for the matching engine.
    public class MatchRepository
    {
        // Converts a database profile into a MatchProfile for the matching engine.
        private static MatchProfile CreateMatchProfile(DatingProfile profile, Location? location, bool isActive, List<ProfileGenderPreference> preferredGenders)
        {
            MatchProfile matchProfile = new MatchProfile();

            matchProfile.UserId = profile.UserID;
            matchProfile.Name = profile.Name;
            matchProfile.Age = profile.Age;
            matchProfile.Gender = profile.Gender ?? "";

            foreach (ProfileGenderPreference preference in preferredGenders)
            {
                matchProfile.PreferredGenders.Add(preference.PreferredGender);
            }

            matchProfile.Interests = profile.Interests ?? "";
            matchProfile.Bio = profile.Bio ?? "";
            matchProfile.MinAgePref = profile.MinPreferredAge;
            matchProfile.MaxAgePref = profile.MaxPreferredAge;

            matchProfile.IsActive = isActive;

            matchProfile.LastActive = DateTime.MinValue;
            matchProfile.LocationName = location?.Name ?? profile.Location ?? "";

            if (location != null)
            {
                matchProfile.Latitude = Convert.ToDouble(location.Latitude);
                matchProfile.Longitude = Convert.ToDouble(location.Longitude);
            }

            return matchProfile;
        }

        // Returns the logged-in user's profile asynchronously, or null if they have not created one.
        public async Task<MatchProfile?> LoadProfileAsync(int userId)
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                // Finds the user's dating profile.
                DatingProfile? profile = await databaseContext.Profiles
                    .FirstOrDefaultAsync(profile => profile.UserID == userId);

                if (profile == null)
                {
                    return null;
                }

                // Finds the user's location.
                Location? location = await databaseContext.Locations
                    .FirstOrDefaultAsync(savedLocation =>
                        savedLocation.LocationID == profile.LocationID);

                // Finds the user's account.
                UserAccount? userAccount = await databaseContext.UserAccounts
                    .FirstOrDefaultAsync(account => account.UserID == userId);

                // Checks whether the account is active.
                bool isActive = userAccount != null &&
                    !string.Equals(
                        userAccount.AccountStatus,
                        "Deactivated",
                        StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(
                        userAccount.AccountStatus,
                        "Banned",
                        StringComparison.OrdinalIgnoreCase);

                // Loads the user's preferred genders.
                // Loads the user's preferred genders.
                List<ProfileGenderPreference> preferredGenders =
                    await databaseContext.ProfileGenderPreferences
                        .Where(preference => preference.UserID == profile.UserID)
                        .ToListAsync();

                // Creates the matching profile.
                return CreateMatchProfile(profile, location, isActive, preferredGenders);
            }
        }

        // Returns every profile asynchronously. The matching engine removes the viewer and already-seen users.
        public async Task<DynamicArray<MatchProfile>> LoadAllProfilesAsync()
        {
            DynamicArray<MatchProfile> allProfiles =
                new DynamicArray<MatchProfile>();

            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                // Loads all dating profiles.
                List<DatingProfile> profiles =
                    await databaseContext.Profiles.ToListAsync();

                // Loads all locations.
                List<Location> allLocations =
                    await databaseContext.Locations.ToListAsync();

                // Loads all user accounts.
                List<UserAccount> allAccounts =
                    await databaseContext.UserAccounts.ToListAsync();

                // Loads all gender preferences.
                List<ProfileGenderPreference> allPreferences =
                    await databaseContext.ProfileGenderPreferences.ToListAsync();

                foreach (DatingProfile profile in profiles)
                {
                    Location? location = allLocations.FirstOrDefault(
                        savedLocation => savedLocation.LocationID == profile.LocationID);

                    // Finds the account associated with this profile.
                    UserAccount? userAccount = allAccounts.FirstOrDefault(
                        account => account.UserID == profile.UserID);

                    // Checks whether the account is deactivated.
                    bool isActive = userAccount != null &&
                        !string.Equals(
                            userAccount.AccountStatus,
                            "Deactivated",
                            StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(
                            userAccount.AccountStatus,
                            "Banned",
                            StringComparison.OrdinalIgnoreCase);

                    // Gets all gender preferences belonging to this profile.
                    List<ProfileGenderPreference> preferredGenders =
                        allPreferences
                            .Where(preference => preference.UserID == profile.UserID)
                            .ToList();

                    // Adds the profile with its gender preferences.
                    allProfiles.Add(
                        CreateMatchProfile(profile, location, isActive, preferredGenders));
                }
            }

            return allProfiles;
        }

        // Retrieves users who must be excluded from the current user's suggestions.
        public async Task<DynamicArray<int>> LoadExcludedUsersAsync(int userId)
        {
            DynamicArray<int> excludedUsers = new DynamicArray<int>();

            using (DateConnectDbContext databaseContext =
                   new DateConnectDbContext())
            {
                // Find all pending and rejected requests involving this user.
                List<MatchRequest> requests =
                    await databaseContext.MatchRequests
                        .Where(request =>
                            (request.SenderUserID == userId ||
                             request.ReceiverUserID == userId)
                            &&
                            (request.Status == "PENDING" ||
                             request.Status == "REJECTED"))
                        .ToListAsync();

                // Add the other user from each request.
                foreach (MatchRequest request in requests)
                {
                    int otherUserID =
                        request.SenderUserID == userId
                            ? request.ReceiverUserID
                            : request.SenderUserID;

                    AddExcludedUser(excludedUsers, otherUserID);
                }

                List<BlockedUser> blocks =
                    await databaseContext.BlockedUsers
                        .Where(block =>
                            block.BlockerUserID == userId ||
                            block.BlockedUserID == userId)
                        .ToListAsync();

                foreach (BlockedUser block in blocks)
                {
                    int otherUserID =
                        block.BlockerUserID == userId
                            ? block.BlockedUserID
                            : block.BlockerUserID;

                    AddExcludedUser(excludedUsers, otherUserID);
                }

                // Find the current user's dating profile.
                DatingProfile? currentProfile =
                    await databaseContext.Profiles
                        .FirstOrDefaultAsync(profile =>
                            profile.UserID == userId);

                if (currentProfile == null)
                {
                    return excludedUsers;
                }

                // Find confirmed matches involving the current profile.
                List<Match> confirmedMatches =
                    await databaseContext.Matches
                        .Where(match =>
                            match.Profile1ID == currentProfile.ProfileID ||
                            match.Profile2ID == currentProfile.ProfileID)
                        .ToListAsync();

                foreach (Match match in confirmedMatches)
                {
                    int otherProfileID =
                        match.Profile1ID == currentProfile.ProfileID
                            ? match.Profile2ID
                            : match.Profile1ID;

                    // Convert the other profile ID into its account UserID.
                    DatingProfile? otherProfile =
                        await databaseContext.Profiles
                            .FirstOrDefaultAsync(profile =>
                                profile.ProfileID == otherProfileID);

                    if (otherProfile != null)
                    {
                        AddExcludedUser(excludedUsers, otherProfile.UserID);
                    }
                }
            }

            return excludedUsers;
        }

        // Adds a user only once to the exclusion collection.
        private void AddExcludedUser(
            DynamicArray<int> excludedUsers,
            int userID)
        {
            for (int i = 0; i < excludedUsers.Count; i++)
            {
                if (excludedUsers[i] == userID)
                {
                    return;
                }
            }

            excludedUsers.Add(userID);
        }

        // Returns the past likes/passes of this user asynchronously, oldest first.
        public async Task<DynamicArray<MatchAction>> LoadActionsAsync(int userId)
        {
            DynamicArray<MatchAction> actions = new DynamicArray<MatchAction>();

            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                List<LikeDislikeDecision> savedActions =
                    await databaseContext.MatchActions
                        .Where(action => action.UserID == userId)
                        .OrderBy(action => action.ActionAt)
                        .ThenBy(action => action.ActionID)
                        .ToListAsync();

                foreach (LikeDislikeDecision savedAction in savedActions)
                {
                    MatchAction matchAction = new MatchAction();

                    matchAction.TargetUserId = savedAction.TargetUserID;
                    matchAction.Liked = savedAction.Action == "LIKE";

                    actions.Add(matchAction);
                }
            }

            return actions;
        }

        // Retrieves historical Like and Pass decisions from all users for shared ML.NET training.
        public async Task<List<MatchTrainingAction>> LoadAllTrainingActionsAsync()
        {
            List<MatchTrainingAction> trainingActions =
                new List<MatchTrainingAction>();

            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                // Loads the historical decisions made by all users.
                List<LikeDislikeDecision> savedActions =
                    await databaseContext.MatchActions
                        .OrderBy(action => action.ActionAt)
                        .ThenBy(action => action.ActionID)
                        .ToListAsync();

                // Converts each database decision into a training action.
                foreach (LikeDislikeDecision savedAction in savedActions)
                {
                    MatchTrainingAction trainingAction = new MatchTrainingAction();

                    trainingAction.UserId = savedAction.UserID;
                    trainingAction.TargetUserId = savedAction.TargetUserID;

                    trainingAction.Liked = string.Equals(
                        savedAction.Action,
                        "LIKE",
                        StringComparison.OrdinalIgnoreCase);

                    trainingActions.Add(trainingAction);
                }
            }

            return trainingActions;
        }

        // Converts historical Like and Pass decisions into ML.NET training data.
        public async Task<List<MatchTrainingData>> LoadTrainingDataAsync()
        {
            List<MatchTrainingData> trainingData =
                new List<MatchTrainingData>();

            List<MatchTrainingAction> trainingActions =
                await LoadAllTrainingActionsAsync();

            DynamicArray<MatchProfile> profiles =
                await LoadAllProfilesAsync();

            WeightedMatchingStrategy matchingStrategy =
                new WeightedMatchingStrategy();

            foreach (MatchTrainingAction action in trainingActions)
            {
                MatchProfile? viewer = null;
                MatchProfile? target = null;

                // Find the profile of the person who made the decision and the profile of the person they evaluated.
                for (int i = 0; i < profiles.Count; i++)
                {
                    if (profiles[i].UserId == action.UserId)
                    {
                        viewer = profiles[i];
                    }

                    if (profiles[i].UserId == action.TargetUserId)
                    {
                        target = profiles[i];
                    }

                    // Stop searching when both profiles are found.
                    if (viewer != null && target != null)
                    {
                        break;
                    }
                }

                // Skip the decision if either profile cannot be found.
                if (viewer == null || target == null)
                {
                    continue;
                }

                // Calculate the four compatibility features.
                CompatibilityResult result =
                    matchingStrategy.Calculate(viewer, target);

                MatchTrainingData trainingRecord = new MatchTrainingData();

                trainingRecord.InterestScore =
                    result.InterestScore.HasValue
                        ? (float)result.InterestScore.Value
                        : 0.2f;

                trainingRecord.AgeScore =
                    result.AgeScore.HasValue
                        ? (float)result.AgeScore.Value
                        : 0.2f;

                trainingRecord.BioScore =
                    result.BioScore.HasValue
                        ? (float)result.BioScore.Value
                        : 0.2f;

                trainingRecord.LocationScore =
                    result.LocationScore.HasValue
                        ? (float)result.LocationScore.Value
                        : 0.2f;
                trainingRecord.Liked = action.Liked;

                trainingData.Add(trainingRecord);
            }

            return trainingData;
        }

        // Saves a like or pass asynchronously. Updates the existing row if this user has already acted on the target.
        public async Task SaveActionAsync(int userId, int targetUserId, bool liked)
        {
            if (userId == targetUserId)
            {
                throw new ArgumentException("Cannot act on yourself.");
            }

            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                // Checks whether an action already exists.
                LikeDislikeDecision? existingAction =
                    await databaseContext.MatchActions
                        .FirstOrDefaultAsync(action =>
                            action.UserID == userId &&
                            action.TargetUserID == targetUserId);

                string actionName = liked ? "LIKE" : "DISLIKE";

                if (existingAction != null)
                {
                    existingAction.Action = actionName;
                    existingAction.ActionAt = DateTime.Now;
                }
                else
                {
                    LikeDislikeDecision newAction = new LikeDislikeDecision
                    {
                        UserID = userId,
                        TargetUserID = targetUserId,
                        Action = actionName,
                        ActionAt = DateTime.Now
                    };

                    databaseContext.MatchActions.Add(newAction);
                }

                // Saves the action without blocking the UI thread.
                await databaseContext.SaveChangesAsync();
            }
        }

        // Deletes all of this user's likes/passes; used by the Start / Reset button so the learning can be demoed again.
        public async Task ClearActionsAsync(int userId)
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                List<LikeDislikeDecision> savedActions =
                    await databaseContext.MatchActions
                        .Where(action => action.UserID == userId)
                        .ToListAsync();

                databaseContext.MatchActions.RemoveRange(savedActions);

                await databaseContext.SaveChangesAsync();
            }
        }

        public async Task<List<byte[]>> LoadFavouritePhotosAsync(int userId)
        {
            using (DateConnectDbContext db = new DateConnectDbContext())
            {
                return await db.ProfilePhotos
                    .Where(p => p.UserID == userId && p.IsFavourite)
                    .OrderBy(p => p.UploadedAt)
                    .Select(p => p.Photo)
                    .ToListAsync();
            }
        }
    }
}