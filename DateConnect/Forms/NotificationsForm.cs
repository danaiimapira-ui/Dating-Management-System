
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DateConnect;
using DateConnect.Data;
using DateConnect.Models;
using DateConnect.Matching;

namespace DateConnect.Forms
{
    public class NotificationsForm : Form
    {
        private readonly int userID;
        private readonly DataGridView dgvNotifications;
        private readonly System.Windows.Forms.Timer notificationTimer;
        private readonly MatchRequestManager requestManager = new MatchRequestManager();

        public NotificationsForm(int userID)
        {
            this.userID = userID;

            Text = "Notifications";
            Size = new Size(850, 500);
            StartPosition = FormStartPosition.CenterParent;

            dgvNotifications = new DataGridView
            {
                Location = new Point(15, 15),
                Size = new Size(800, 370),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };

            // Handle a notification when the user clicks its row.
            dgvNotifications.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    HandleNotificationClick(e.RowIndex);
                }
            };

            Controls.Add(dgvNotifications);

            Load += (s, e) => LoadNotifications();

            // Automatically refresh notifications every 5 seconds
            notificationTimer = new System.Windows.Forms.Timer();

            notificationTimer.Interval = 5000;

            notificationTimer.Tick += (s, e) =>
            {
                LoadNotifications();
            };

            notificationTimer.Start();

            FormClosed += (s, e) =>
            {
                notificationTimer.Stop();
                notificationTimer.Dispose();
            };
        }

        private void LoadNotifications()
        {
            try
            {
                using (DateConnectDbContext context =
                    new DateConnectDbContext())
                {
                    var notifications = context.Notifications
                        .Where(notification =>
                            notification.UserID == userID)
                        .OrderByDescending(notification =>
                            notification.CreatedAt)
                        .Select(notification => new
                        {
                            notification.NotificationID,
                            notification.Title,
                            notification.Message,
                            Type = notification.NotificationType,
                            notification.RelatedUserID,
                            Status = notification.IsRead
                                ? "Read"
                                : "Unread",
                            notification.CreatedAt
                        })
                        .ToList();

                    dgvNotifications.DataSource = notifications;
                    dgvNotifications.Columns["RelatedUserID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load notifications: " + ex.Message,
                    "Notification Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Handles a notification when the user clicks it.
        private void HandleNotificationClick(int rowIndex)
        {
            try
            {
                DataGridViewRow row = dgvNotifications.Rows[rowIndex];

                int notificationID = Convert.ToInt32(
                    row.Cells["NotificationID"].Value);

                string notificationType = Convert.ToString(
                    row.Cells["Type"].Value) ?? "";

                object relatedUserValue =
                    row.Cells["RelatedUserID"].Value;

                int? relatedUserID = relatedUserValue == null
                    || relatedUserValue == DBNull.Value
                        ? null
                        : Convert.ToInt32(relatedUserValue);

                // Mark the notification as read.
                using (DateConnectDbContext context =
                    new DateConnectDbContext())
                {
                    Notification? notification =
                        context.Notifications.FirstOrDefault(item =>
                            item.NotificationID == notificationID &&
                            item.UserID == userID);

                    if (notification == null)
                    {
                        MessageBox.Show(
                            "Notification could not be found.");
                        return;
                    }

                    notification.IsRead = true;
                    context.SaveChanges();
                }

                LoadNotifications();

                // Only incoming Like notifications open a profile.
                if (notificationType != "LIKE")
                    return;

                if (!relatedUserID.HasValue)
                {
                    MessageBox.Show(
                        "The sender information is missing.",
                        "Incoming Like",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Find the pending request from this notification's sender.
                var incomingRequest = requestManager
                    .GetIncomingRequests(userID)
                    .FirstOrDefault(request =>
                        request.SenderUserID == relatedUserID.Value);

                if (incomingRequest == null)
                {
                    MessageBox.Show(
                        "This Like request is no longer pending. " +
                        "It may already have been accepted or rejected.",
                        "Incoming Like",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                // Open the sender's profile in incoming-request mode.
                using (MatchingSystemForm incomingForm =
                    new MatchingSystemForm(
                        userID,
                        incomingRequest.RequestID,
                        incomingRequest.SenderUserID,
                        new MatchRepository()))
                {
                    incomingForm.ShowDialog(this);
                }

                // Refresh after the user accepts or rejects the request.
                LoadNotifications();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not process the notification: " + ex.Message,
                    "Notification Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
