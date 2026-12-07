using System;
using System.Collections.Generic;
using System.Linq;
using DateConnect.Models;
using Microsoft.EntityFrameworkCore;

namespace DateConnect.Data
{
    public class MatchRequestManager
    {
        // Sends a like request from one user to another.
        public bool SendRequest(
            int senderUserID,
            int receiverUserID,
            out string message)
        {
            if (senderUserID == receiverUserID)
            {
                message = "You cannot send a request to yourself.";
                return false;
            }

            using (DateConnectDbContext databaseContext =
                   new DateConnectDbContext())
            using (var transaction =
                   databaseContext.Database.BeginTransaction())
            {
                try
                {
                    DatingProfile? senderProfile =
                        databaseContext.Profiles.FirstOrDefault(
                            profile => profile.UserID == senderUserID);

                    DatingProfile? receiverProfile =
                        databaseContext.Profiles.FirstOrDefault(
                            profile => profile.UserID == receiverUserID);

                    if (senderProfile == null || receiverProfile == null)
                    {
                        message = "Unable to find one or both user profiles.";
                        return false;
                    }

                    int firstProfileID = Math.Min(
                        senderProfile.ProfileID,
                        receiverProfile.ProfileID);

                    int secondProfileID = Math.Max(
                        senderProfile.ProfileID,
                        receiverProfile.ProfileID);

                    bool alreadyMatched = databaseContext.Matches.Any(
                        match =>
                            match.Profile1ID == firstProfileID &&
                            match.Profile2ID == secondProfileID);

                    if (alreadyMatched)
                    {
                        message = "These users are already matched.";
                        return false;
                    }

                    // Check whether the sender has already sent a pending request.
                    MatchRequest? existingRequest =
                        databaseContext.MatchRequests.FirstOrDefault(
                            request =>
                                request.SenderUserID == senderUserID &&
                                request.ReceiverUserID == receiverUserID &&
                                request.Status == "PENDING");

                    if (existingRequest != null)
                    {
                        message = "A pending request already exists.";
                        return false;
                    }

                    // Check whether the other user has already sent a request.
                    MatchRequest? reverseRequest =
                        databaseContext.MatchRequests.FirstOrDefault(
                            request =>
                                request.SenderUserID == receiverUserID &&
                                request.ReceiverUserID == senderUserID &&
                                request.Status == "PENDING");

                    if (reverseRequest != null)
                    {
                        // Both users have liked each other.
                        reverseRequest.Status = "ACCEPTED";
                        reverseRequest.RespondedAt = DateTime.Now;

                        CreateMatchIfNotExists(
                            databaseContext,
                            firstProfileID,
                            secondProfileID);

                        AddMatchNotifications(
                            databaseContext,
                            senderUserID,
                            receiverUserID);

                        databaseContext.SaveChanges();
                        transaction.Commit();

                        MutualMatchManager.AddToHashTable(
                            firstProfileID,
                            secondProfileID);

                        message = "You both liked each other. You are now matched!";
                        return true;
                    }

                    // No reverse request exists, so create a new pending request.
                    MatchRequest newRequest = new MatchRequest
                    {
                        SenderUserID = senderUserID,
                        ReceiverUserID = receiverUserID,
                        Status = "PENDING",
                        CreatedAt = DateTime.Now
                    };

                    databaseContext.MatchRequests.Add(newRequest);

                    Notification notification = new Notification
                    {
                        UserID = receiverUserID,
                        Title = "New Like",
                        Message = senderProfile.Name +
                                  " liked your profile.",
                        NotificationType = "LIKE",
                        RelatedUserID = senderUserID,
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    };

                    databaseContext.Notifications.Add(notification);

                    databaseContext.SaveChanges();
                    transaction.Commit();

                    message = "Your like request was sent successfully.";
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        // Retrieves pending requests sent by the current user.
        // These will appear under Pending Requests in their Mutual Matches screen.
        public List<MatchRequest> GetSentRequests(int userID)
        {
            using (DateConnectDbContext databaseContext =
                   new DateConnectDbContext())
            {
                return databaseContext.MatchRequests
                    .AsNoTracking()
                    .Where(request =>
                        request.SenderUserID == userID &&
                        request.Status == "PENDING")
                    .OrderByDescending(request => request.CreatedAt)
                    .ToList();
            }
        }

        // Retrieves pending requests received by the current user.
        public List<MatchRequest> GetIncomingRequests(int userID)
        {
            using (DateConnectDbContext databaseContext =
                   new DateConnectDbContext())
            {
                return databaseContext.MatchRequests
                    .AsNoTracking()
                    .Where(request =>
                        request.ReceiverUserID == userID &&
                        request.Status == "PENDING")
                    .OrderByDescending(request => request.CreatedAt)
                    .ToList();
            }
        }

        // Accepts a request and creates a confirmed match.
        public bool AcceptRequest(
            int requestID,
            int receiverUserID,
            out string message)
        {
            using (DateConnectDbContext databaseContext =
                   new DateConnectDbContext())
            using (var transaction =
                   databaseContext.Database.BeginTransaction())
            {
                try
                {
                    MatchRequest? request =
                        databaseContext.MatchRequests.FirstOrDefault(
                            item =>
                                item.RequestID == requestID &&
                                item.ReceiverUserID == receiverUserID &&
                                item.Status == "PENDING");

                    if (request == null)
                    {
                        message = "The pending request could not be found.";
                        return false;
                    }

                    DatingProfile? senderProfile =
                        databaseContext.Profiles.FirstOrDefault(
                            profile => profile.UserID == request.SenderUserID);

                    DatingProfile? receiverProfile =
                        databaseContext.Profiles.FirstOrDefault(
                            profile => profile.UserID == request.ReceiverUserID);

                    if (senderProfile == null || receiverProfile == null)
                    {
                        message = "Unable to find one or both user profiles.";
                        return false;
                    }

                    int firstProfileID = Math.Min(
                        senderProfile.ProfileID,
                        receiverProfile.ProfileID);

                    int secondProfileID = Math.Max(
                        senderProfile.ProfileID,
                        receiverProfile.ProfileID);

                    request.Status = "ACCEPTED";
                    request.RespondedAt = DateTime.Now;

                    CreateMatchIfNotExists(
                        databaseContext,
                        firstProfileID,
                        secondProfileID);

                    AddMatchNotifications(
                        databaseContext,
                        request.SenderUserID,
                        request.ReceiverUserID);

                    databaseContext.SaveChanges();
                    transaction.Commit();

                    MutualMatchManager.AddToHashTable(
                        firstProfileID,
                        secondProfileID);

                    message = "Request accepted. You are now matched!";
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        // Rejects a request and notifies the original sender.
        public bool RejectRequest(
            int requestID,
            int receiverUserID,
            out string message)
        {
            using (DateConnectDbContext databaseContext =
                   new DateConnectDbContext())
            using (var transaction =
                   databaseContext.Database.BeginTransaction())
            {
                try
                {
                    MatchRequest? request =
                        databaseContext.MatchRequests.FirstOrDefault(
                            item =>
                                item.RequestID == requestID &&
                                item.ReceiverUserID == receiverUserID &&
                                item.Status == "PENDING");

                    if (request == null)
                    {
                        message = "The pending request could not be found.";
                        return false;
                    }

                    DatingProfile? receiverProfile =
                        databaseContext.Profiles.FirstOrDefault(
                            profile => profile.UserID == receiverUserID);

                    request.Status = "REJECTED";
                    request.RespondedAt = DateTime.Now;

                    Notification notification = new Notification
                    {
                        UserID = request.SenderUserID,
                        Title = "Request Not Accepted",
                        Message = receiverProfile != null
                            ? receiverProfile.Name +
                              " did not accept your like request."
                            : "Your like request was not accepted.",
                        NotificationType = "MATCH_FAILED",
                        RelatedUserID = receiverUserID,
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    };

                    databaseContext.Notifications.Add(notification);

                    databaseContext.SaveChanges();
                    transaction.Commit();

                    message = "Request rejected successfully.";
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        // Creates a match only if it does not already exist.
        private void CreateMatchIfNotExists(
            DateConnectDbContext databaseContext,
            int firstProfileID,
            int secondProfileID)
        {
            bool matchExists = databaseContext.Matches.Any(
                match =>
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

        // Sends a match notification to both users.
        private void AddMatchNotifications(
            DateConnectDbContext databaseContext,
            int firstUserID,
            int secondUserID)
        {
            Notification firstNotification = new Notification
            {
                UserID = firstUserID,
                Title = "It's a Match!",
                Message = "You have a new mutual match.",
                NotificationType = "MATCH",
                RelatedUserID = secondUserID,
                IsRead = false,
                CreatedAt = DateTime.Now
            };

            Notification secondNotification = new Notification
            {
                UserID = secondUserID,
                Title = "It's a Match!",
                Message = "You have a new mutual match.",
                NotificationType = "MATCH",
                RelatedUserID = firstUserID,
                IsRead = false,
                CreatedAt = DateTime.Now
            };

            databaseContext.Notifications.Add(firstNotification);
            databaseContext.Notifications.Add(secondNotification);
        }
    }
}