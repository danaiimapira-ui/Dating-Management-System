using System;
using System.Collections.Generic;
using System.Linq;
using DateConnect.Data;
using DateConnect.Models;

namespace DateConnect.Helpers
{
    public static class CommentHelper
    {
        private const int SnippetLength = 40;

        public static string GetFirstName(string name)
        {
            string[] parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length == 0 ? "Someone" : parts[0];
        }

        public static string BuildNotificationMessage(string firstName, string commentText, bool isReply)
        {
            string snippet = commentText.Length > SnippetLength
                ? commentText.Substring(0, SnippetLength).TrimEnd() + "..."
                : commentText;

            string action = isReply ? " replied to your comment: \"" : " commented on your post: \"";
            return firstName + action + snippet + "\"";
        }

        public static List<PostComment> GetCommentsWithReplies(List<PostComment> postComments, IEnumerable<int> startCommentIDs)
        {
            HashSet<int> threadIDs = new HashSet<int>(startCommentIDs);

            foreach (PostComment comment in postComments.OrderBy(item => item.CommentID))
            {
                if (comment.ParentCommentID.HasValue && threadIDs.Contains(comment.ParentCommentID.Value))
                {
                    threadIDs.Add(comment.CommentID);
                }
            }

            return postComments.Where(comment => threadIDs.Contains(comment.CommentID)).ToList();
        }

        public static void RemoveCommentAndReplies(DateConnectDbContext databaseContext, PostComment comment)
        {
            List<PostComment> postComments = databaseContext.PostComments
                .Where(savedComment => savedComment.PostID == comment.PostID)
                .ToList();

            List<PostComment> commentsToRemove = GetCommentsWithReplies(postComments, new[] { comment.CommentID });

            RemoveCommentNotifications(databaseContext, commentsToRemove);
            databaseContext.PostComments.RemoveRange(commentsToRemove);
        }

        public static void RemoveUserComments(DateConnectDbContext databaseContext, int userID)
        {
            List<int> postIDs = databaseContext.PostComments
                .Where(comment => comment.UserID == userID)
                .Select(comment => comment.PostID)
                .Distinct()
                .ToList();

            if (postIDs.Count == 0)
            {
                return;
            }

            List<PostComment> postComments = databaseContext.PostComments
                .Where(comment => postIDs.Contains(comment.PostID))
                .ToList();

            List<int> userCommentIDs = postComments
                .Where(comment => comment.UserID == userID)
                .Select(comment => comment.CommentID)
                .ToList();

            databaseContext.PostComments.RemoveRange(GetCommentsWithReplies(postComments, userCommentIDs));
        }

        private static void RemoveCommentNotifications(DateConnectDbContext databaseContext, List<PostComment> comments)
        {
            List<int> authorIDs = comments.Select(comment => comment.UserID).Distinct().ToList();

            Dictionary<int, string> names = databaseContext.Profiles
                .Where(profile => authorIDs.Contains(profile.UserID))
                .Select(profile => new { profile.UserID, profile.Name })
                .ToList()
                .ToDictionary(profile => profile.UserID, profile => profile.Name);

            foreach (PostComment comment in comments)
            {
                string firstName = GetFirstName(names.GetValueOrDefault(comment.UserID, ""));
                string commentMessage = BuildNotificationMessage(firstName, comment.CommentText, false);
                string replyMessage = BuildNotificationMessage(firstName, comment.CommentText, true);
                int authorID = comment.UserID;

                databaseContext.Notifications.RemoveRange(databaseContext.Notifications
                    .Where(notification => notification.RelatedUserID == authorID &&
                        (notification.NotificationType == "COMMENT" || notification.NotificationType == "REPLY") &&
                        (notification.Message == commentMessage || notification.Message == replyMessage)));
            }
        }
    }
}
