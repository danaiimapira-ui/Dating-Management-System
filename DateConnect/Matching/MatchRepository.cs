using System;
using System.Collections.Generic;
using System.Linq;
using DateConnect.Data;
using DateConnect.DataStructures;
using DateConnect.Models;

namespace DateConnect.Matching
{
    public class MatchAction
    {
        public int TargetUserId;
        public bool Liked;
    }

    // Reads and writes profiles and like/pass actions in SQL Server for the matching engine.
    public class MatchRepository
    {
        // Converts a database profile into a MatchProfile for the matching engine.
        private static MatchProfile CreateMatchProfile(DatingProfile profile, Location? location)
        {
            MatchProfile matchProfile = new MatchProfile();

            matchProfile.UserId = profile.UserID;
            matchProfile.Name = profile.Name;
            matchProfile.Age = profile.Age;
            matchProfile.Interests = profile.Interests ?? "";
            matchProfile.Bio = profile.Bio ?? "";
            matchProfile.MinAgePref = profile.MinPreferredAge;
            matchProfile.MaxAgePref = profile.MaxPreferredAge;
            matchProfile.IsActive = true;
            matchProfile.LastActive = DateTime.MinValue;

            matchProfile.LocationName = location?.Name ?? profile.Location ?? "";

            if (location != null)
            {
                matchProfile.Latitude = Convert.ToDouble(location.Latitude);
                matchProfile.Longitude = Convert.ToDouble(location.Longitude);
            }

            return matchProfile;
        }

        // Returns the logged-in user's profile, or null if they have not created one.
        public MatchProfile? LoadProfile(int userId)
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                DatingProfile? profile = databaseContext.Profiles
                    .FirstOrDefault(profile => profile.UserID == userId);

                if (profile == null)
                {
                    return null;
                }

                Location? location = databaseContext.Locations
                    .FirstOrDefault(savedLocation =>
                        savedLocation.LocationID == profile.LocationID);

                return CreateMatchProfile(profile, location);
            }
        }

        // Returns every profile; the engine itself removes the viewer and already-seen users.
        public DynamicArray<MatchProfile> LoadAllProfiles()
        {
            DynamicArray<MatchProfile> allProfiles = new DynamicArray<MatchProfile>();

            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                List<DatingProfile> profiles = databaseContext.Profiles.ToList();
                List<Location> allLocations = databaseContext.Locations.ToList();

                foreach (DatingProfile profile in profiles)
                {
                    Location? location = allLocations.FirstOrDefault(
                        savedLocation => savedLocation.LocationID == profile.LocationID);

                    allProfiles.Add(CreateMatchProfile(profile, location));
                }
            }

            return allProfiles;
        }

        // Returns the past likes/passes of this user, oldest first.
        public DynamicArray<MatchAction> LoadActions(int userId)
        {
            DynamicArray<MatchAction> actions = new DynamicArray<MatchAction>();

            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                List<LikeDislikeDecision> savedActions = databaseContext.MatchActions
                    .Where(action => action.UserID == userId)
                    .OrderBy(action => action.ActionAt)
                    .ThenBy(action => action.ActionID)
                    .ToList();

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

        // Saves a like or pass, updating the existing row if this user already acted on the target.
        public void SaveAction(int userId, int targetUserId, bool liked)
        {
            if (userId == targetUserId)
            {
                throw new ArgumentException("Cannot act on yourself.");
            }

            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                LikeDislikeDecision? existingAction = databaseContext.MatchActions
                    .FirstOrDefault(action =>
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

                databaseContext.SaveChanges();
            }
        }

        // Deletes all of this user's likes/passes; used by the Start / Reset button so the learning can be demoed again.
        public void ClearActions(int userId)
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                List<LikeDislikeDecision> savedActions = databaseContext.MatchActions
                    .Where(action => action.UserID == userId)
                    .ToList();

                databaseContext.MatchActions.RemoveRange(savedActions);
                databaseContext.SaveChanges();
            }
        }
    }
}