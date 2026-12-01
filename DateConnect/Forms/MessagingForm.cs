using DateConnect.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;
using DateConnect.Data;
using System.Linq;
using Message = DateConnect.Models.Message;

namespace DateConnect
{
    public partial class MessagingForm : Form
    {
        private int userID;
        private readonly DateConnectDbContext databaseContext = new DateConnectDbContext();
        private int selectedUserID;
        private DateTime? lastDisplayedMessageDate = null;

        // Initialises the messaging form and configures its controls
        public MessagingForm(int userID)
        {
            InitializeComponent();
            this.userID = userID;

            // Reduce flickering when controls are redrawn
            typeof(Control).GetProperty("DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(flowLayoutPanelMessages, true);

            typeof(Control).GetProperty("DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(flowLayoutChats, true);

            // Allow messages to be sent by pressing Enter
            textBoxMessage.KeyDown += textBoxMessage_KeyDown;

            FitChatList();
            this.SizeChanged += (s, ev) => FitChatList();

            SetupSendButton();
            MakeAvatarRound();

            // Configure the chat list to display contacts vertically
            flowLayoutChats.FlowDirection = FlowDirection.TopDown;
            flowLayoutChats.WrapContents = false;
            flowLayoutChats.AutoScroll = true;
            flowLayoutChats.HorizontalScroll.Visible = false;
            flowLayoutChats.HorizontalScroll.Enabled = false;

            // Configure the message area to display conversations vertically
            flowLayoutPanelMessages.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelMessages.WrapContents = false;
            flowLayoutPanelMessages.AutoScroll = true;

            LoadChatList();

            // Refresh the conversation layout when the window is resized
            FormWindowState lastState = this.WindowState;
            this.ResizeEnd += (sender, ev) => RefreshLayoutOnResize();
            this.SizeChanged += (sender, ev) =>
            {
                if (this.WindowState != lastState && this.WindowState != FormWindowState.Minimized)
                    RefreshLayoutOnResize();
                lastState = this.WindowState;
            };
        }

        // Closes the messaging form
        private void buttonGoBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Loads the user's conversations and displays unread message counts
        private void LoadChatList()
        {
            flowLayoutChats.SuspendLayout();
            flowLayoutChats.Controls.Clear();

            // Retrieve all messages involving the current user
            List<Message> userMessages = databaseContext.Messages
                .Where(message => message.SenderID == userID ||
                                  message.ReceiverID == userID)
                .ToList();

            // Find the IDs of all users who have exchanged messages with the current user
            List<int> otherUserIDs = userMessages
                .Select(message => message.SenderID == userID
                    ? message.ReceiverID
                    : message.SenderID)
                .Distinct()
                .ToList();

            // Retrieve the profiles of those users
            List<DatingProfile> chatContacts = databaseContext.Profiles
                .Where(profile => otherUserIDs.Contains(profile.UserID))
                .ToList();

            int panelWidth = flowLayoutChats.Width
                - SystemInformation.VerticalScrollBarWidth
                - flowLayoutChats.Padding.Horizontal
                - 10;

            int paddingSize = (int)(10 * DeviceDpi / 96f);

            // Display contacts in order of their latest message
            var chatDetails = chatContacts
                .Select(contact =>
                {
                    Message latestMessage = userMessages
                        .Where(message =>
                            (message.SenderID == userID && message.ReceiverID == contact.UserID) ||
                            (message.SenderID == contact.UserID && message.ReceiverID == userID))
                        .OrderByDescending(message => message.SentAt)
                        .ThenByDescending(message => message.MessageID)
                        .First();

                    int unreadCount = userMessages.Count(message =>
                        message.SenderID == contact.UserID &&
                        message.ReceiverID == userID &&
                        !message.IsRead);

                    return new
                    {
                        Contact = contact,
                        LatestMessage = latestMessage,
                        UnreadCount = unreadCount
                    };
                })
                .OrderByDescending(chatDetail => chatDetail.LatestMessage.SentAt)
                .ThenByDescending(chatDetail => chatDetail.LatestMessage.MessageID)
                .ToList();

            foreach (var chatDetail in chatDetails)
            {
                int unreadCount = chatDetail.UnreadCount;
                int otherUserID = chatDetail.Contact.UserID;
                string contactName = chatDetail.Contact.Name;

                Font nameFont = new Font("Segoe UI", 11, FontStyle.Bold);
                Font messageFont = new Font("Segoe UI", 9);

                int nameHeight = nameFont.Height + 4;
                int messageHeight = messageFont.Height + 4;

                Panel chatPanel = new Panel();
                chatPanel.Width = panelWidth;
                chatPanel.Height = paddingSize + nameHeight + messageHeight + paddingSize;
                chatPanel.BorderStyle = BorderStyle.FixedSingle;
                chatPanel.Margin = new Padding(3);
                chatPanel.Cursor = Cursors.Hand;

                // Calculate the space needed for the unread message badge
                int badgeSize = messageFont.Height + 6;
                int rightEdge = panelWidth - paddingSize - badgeSize;

                Label labelName = new Label();
                labelName.Text = contactName;
                labelName.Font = nameFont;
                labelName.AutoSize = false;
                labelName.AutoEllipsis = true;
                labelName.SetBounds(paddingSize, paddingSize, rightEdge - paddingSize, nameHeight);

                Label labelMessage = new Label();
                labelMessage.Text = chatDetail.LatestMessage.MessageText;
                labelMessage.Font = messageFont;
                labelMessage.AutoSize = false;
                labelMessage.AutoEllipsis = true;
                labelMessage.SetBounds(paddingSize, paddingSize + nameHeight, rightEdge - paddingSize, messageHeight);

                Label labelUnreadCount = new Label();
                labelUnreadCount.Text = unreadCount > 0 ? unreadCount.ToString() : "";
                labelUnreadCount.AutoSize = false;
                labelUnreadCount.Size = new Size(badgeSize, badgeSize);
                labelUnreadCount.TextAlign = ContentAlignment.MiddleCenter;
                labelUnreadCount.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                labelUnreadCount.ForeColor = Color.White;
                labelUnreadCount.BackColor = Color.DeepPink;
                labelUnreadCount.Location = new Point(
                    panelWidth - paddingSize - badgeSize,
                    (chatPanel.Height - badgeSize) / 2);
                labelUnreadCount.Visible = unreadCount > 0;

                chatPanel.Controls.Add(labelName);
                chatPanel.Controls.Add(labelMessage);
                chatPanel.Controls.Add(labelUnreadCount);

                // Open the conversation when any part of the contact panel is clicked
                chatPanel.Click += (sender, ev) => OpenConversation(otherUserID, contactName);
                labelName.Click += (sender, ev) => OpenConversation(otherUserID, contactName);
                labelMessage.Click += (sender, ev) => OpenConversation(otherUserID, contactName);
                labelUnreadCount.Click += (sender, ev) => OpenConversation(otherUserID, contactName);

                flowLayoutChats.Controls.Add(chatPanel);
            }

            flowLayoutChats.ResumeLayout();
        }

        // Opens the selected conversation and displays its messages
        private void OpenConversation(int otherUserID, string contactName)
        {
            selectedUserID = otherUserID;
            labelChatName.Text = contactName;
            labelChatSubtitle.Visible = false;

            // Mark incoming messages as read when the conversation is opened
            List<Message> unreadMessages = databaseContext.Messages
                .Where(message =>
                    message.SenderID == otherUserID &&
                    message.ReceiverID == userID &&
                    !message.IsRead)
                .ToList();

            foreach (Message message in unreadMessages)
            {
                message.IsRead = true;
            }

            databaseContext.SaveChanges();

            // Retrieve all messages exchanged between the two users
            List<Message> conversation = databaseContext.Messages
                .Where(message =>
                    (message.SenderID == userID && message.ReceiverID == otherUserID) ||
                    (message.SenderID == otherUserID && message.ReceiverID == userID))
                .OrderBy(message => message.SentAt)
                .ThenBy(message => message.MessageID)
                .ToList();

            flowLayoutPanelMessages.SuspendLayout();
            flowLayoutPanelMessages.Controls.Clear();

            int panelWidth = GetMessagePanelWidth();

            lastDisplayedMessageDate = null;

            foreach (Message message in conversation)
            {
                AddMessageBubble(message, panelWidth);
            }

            AddBottomSpacer(panelWidth);

            flowLayoutPanelMessages.ResumeLayout(true);
            flowLayoutPanelMessages.PerformLayout();

            flowLayoutPanelMessages.AutoScrollPosition =
                new Point(0, flowLayoutPanelMessages.DisplayRectangle.Height);

            LoadChatList();
        }

        // Creates and displays an individual message bubble
        private void AddMessageBubble(Message message, int panelWidth)
        {
            int senderID = message.SenderID;
            bool isRead = message.IsRead;

            DateTime sent = message.SentAt;
            string timeText = sent.ToString("hh:mm tt");

            // Add a date separator when messages are from different days
            if (lastDisplayedMessageDate == null ||
                lastDisplayedMessageDate.Value.Date != sent.Date)
            {
                lastDisplayedMessageDate = sent.Date;

                flowLayoutPanelMessages.Controls.Add(
                    CreateDateSeparator(sent.Date, panelWidth));
            }

            Panel messagePanel = new Panel();
            messagePanel.Width = panelWidth;
            messagePanel.Margin = new Padding(0, 2, 0, 10);

            Label timeLabel = new Label();
            timeLabel.AutoSize = true;
            timeLabel.Font = new Font("Segoe UI", 7.5f);
            timeLabel.ForeColor = Color.DimGray;
            timeLabel.Text = timeText;

            // Display delivery and read indicators for the user's own messages
            if (senderID == userID)
            {
                timeLabel.Text = timeText + (isRead ? "  ✓✓" : "  ✓");
            }

            timeLabel.ForeColor = senderID == userID && isRead
                ? Color.DeepSkyBlue
                : Color.DimGray;

            Size timeSize = timeLabel.PreferredSize;

            int paddingSize = (int)(10 * DeviceDpi / 96f);
            int timeGap = (int)(4 * DeviceDpi / 96f);

            Label messageLabel = new Label();
            messageLabel.AutoSize = false;
            messageLabel.Font = new Font("Segoe UI", 10);
            messageLabel.Padding = new Padding(
                paddingSize, paddingSize, paddingSize, timeSize.Height + timeGap + 2);
            messageLabel.Text = message.MessageText;

            int maxWidth = Math.Min(
                (int)(300 * DeviceDpi / 96f), panelWidth - 20);

            Size messageSize = messageLabel.GetPreferredSize(
                new Size(maxWidth, 0));

            messageSize.Width = Math.Max(
                messageSize.Width, timeSize.Width + paddingSize * 2);

            messageLabel.Size = messageSize;

            // Use different bubble colours to distinguish sent and received messages
            Color bubbleColor = senderID == userID
                ? Color.LightPink
                : Color.LightGray;

            messageLabel.BackColor = bubbleColor;
            timeLabel.BackColor = bubbleColor;
            MakeRoundedCorners(messageLabel, 18);

            timeLabel.Location = new Point(
                messageSize.Width - timeSize.Width - (paddingSize / 2),
                messageSize.Height - timeSize.Height - (paddingSize / 2));

            messageLabel.Controls.Add(timeLabel);

            int bubbleTop = 5;
            messagePanel.Height = messageSize.Height + 10;

            // Align the user's messages to the right and received messages to the left
            if (senderID == userID)
            {
                messageLabel.Location = new Point(
                    panelWidth - messageSize.Width - 20, bubbleTop);
            }
            else
            {
                messageLabel.Location = new Point(10, bubbleTop);
            }

            messagePanel.Controls.Add(messageLabel);
            flowLayoutPanelMessages.Controls.Add(messagePanel);
        }

        // Creates a date separator between messages from different days
        private Panel CreateDateSeparator(DateTime date, int panelWidth)
        {
            string text;

            if (date == DateTime.Today)
                text = "Today";
            else if (date == DateTime.Today.AddDays(-1))
                text = "Yesterday";
            else
                text = date.ToString("d MMMM yyyy");

            Label chip = new Label();
            chip.AutoSize = true;
            chip.Font = new Font("Segoe UI", 8.5f);
            chip.ForeColor = Color.DimGray;
            chip.BackColor = Color.FromArgb(255, 228, 235);
            chip.Padding = new Padding(8, 3, 8, 3);
            chip.Text = text;

            Size chipSize = chip.PreferredSize;

            Panel panel = new Panel();
            panel.Width = panelWidth;
            panel.Height = chipSize.Height + 14;
            panel.Margin = new Padding(0, 6, 0, 6);

            chip.Location = new Point((panelWidth - chipSize.Width) / 2, 7);
            panel.Controls.Add(chip);

            return panel;
        }

        // Applies rounded corners to a control
        private void MakeRoundedCorners(Control control, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(control.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(control.Width - radius, control.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, control.Height - radius, radius, radius, 90, 90);
            path.CloseFigure();

            control.Region = new Region(path);
        }

        // Validates and sends a message to the selected user
        private void buttonSend_Click(object sender, EventArgs e)
        {
            string messageText = textBoxMessage.Text.Trim();

            if (string.IsNullOrWhiteSpace(messageText))
            {
                return;
            }

            if (selectedUserID == 0)
            {
                MessageBox.Show("Please select a chat first.");
                return;
            }

            // Save the message to the database
            Message newMessage = new Message
            {
                SenderID = userID,
                ReceiverID = selectedUserID,
                MessageText = messageText,
                IsRead = false,
                SentAt = DateTime.Now
            };

            databaseContext.Messages.Add(newMessage);
            databaseContext.SaveChanges();

            textBoxMessage.Clear();

            // Display only the newly sent message
            int panelWidth = GetMessagePanelWidth();

            // Take the spacer off so the new bubble goes before it
            if (bottomSpacer != null)
                flowLayoutPanelMessages.Controls.Remove(bottomSpacer);

            AddMessageBubble(newMessage, panelWidth);
            AddBottomSpacer(panelWidth);

            flowLayoutPanelMessages.PerformLayout();

            flowLayoutPanelMessages.AutoScrollPosition =
                new Point(0, flowLayoutPanelMessages.DisplayRectangle.Height);

            // Refresh the chat list without reloading the conversation
            LoadChatList();
        }

        // Closes the database context when the messaging form is closed
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            databaseContext.Dispose();
            base.OnFormClosed(e);
        }

        private void flowLayoutChats_Paint(object sender, PaintEventArgs e)
        {

        }

        // Adjusts the chat list height to fit the form
        private void FitChatList()
        {
            flowLayoutChats.Height = this.ClientSize.Height - flowLayoutChats.Top;
        }

        private Rectangle sendNormalBounds;
        private bool sendHovered = false;

        // Configures the appearance and hover effects of the send button
        private void SetupSendButton()
        {
            buttonSend.FlatStyle = FlatStyle.Flat;
            buttonSend.FlatAppearance.BorderSize = 0;
            buttonSend.FlatAppearance.MouseDownBackColor = Color.Transparent;
            buttonSend.FlatAppearance.MouseOverBackColor = Color.Transparent;
            buttonSend.BackgroundImageLayout = ImageLayout.Zoom;
            buttonSend.Cursor = Cursors.Hand;

            MakeSendButtonRound();

            buttonSend.MouseEnter += buttonSend_MouseEnter;
            buttonSend.MouseLeave += buttonSend_MouseLeave;
        }

        // Gives the send button a circular shape
        private void MakeSendButtonRound()
        {
            var path = new GraphicsPath();
            path.AddEllipse(0, 0, buttonSend.Width, buttonSend.Height);
            buttonSend.Region = new Region(path);
        }

        // Slightly enlarge the button when the mouse hovers over it
        private void buttonSend_MouseEnter(object? sender, EventArgs e)
        {
            if (sendHovered) return;

            sendHovered = true;
            sendNormalBounds = buttonSend.Bounds;

            int grow = (int)(6 * DeviceDpi / 96f);

            buttonSend.SetBounds(
                sendNormalBounds.X - grow,
                sendNormalBounds.Y - grow,
                sendNormalBounds.Width + grow * 2,
                sendNormalBounds.Height + grow * 2);

            buttonSend.BringToFront();
            MakeSendButtonRound();
        }

        // Restores the send button to its original size
        private void buttonSend_MouseLeave(object? sender, EventArgs e)
        {
            if (!sendHovered) return;

            sendHovered = false;
            buttonSend.Bounds = sendNormalBounds;
            MakeSendButtonRound();
        }

        // Gives the chat avatar a circular shape
        private void MakeAvatarRound()
        {
            var path = new GraphicsPath();
            path.AddEllipse(0, 0, pictureBoxChatAvatar.Width, pictureBoxChatAvatar.Height);
            pictureBoxChatAvatar.Region = new Region(path);
        }

        // Allows the user to send a message using the Enter key
        private void textBoxMessage_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                buttonSend.PerformClick();
            }
        }

        // Refreshes the conversation layout when the form is resized
        private void RefreshLayoutOnResize()
        {
            if (selectedUserID != 0)
                OpenConversation(selectedUserID, labelChatName.Text);
        }

        private Panel bottomSpacer;

        // Adds an invisible gap after the last message so it doesn't touch the input area
        private void AddBottomSpacer(int panelWidth)
        {
            if (bottomSpacer != null && flowLayoutPanelMessages.Controls.Contains(bottomSpacer))
                flowLayoutPanelMessages.Controls.Remove(bottomSpacer);

            bottomSpacer = new Panel();
            bottomSpacer.Width = panelWidth;
            bottomSpacer.Height = (int)(24 * DeviceDpi / 96f);
            bottomSpacer.Margin = new Padding(0);

            flowLayoutPanelMessages.Controls.Add(bottomSpacer);
        }

        // Same width every time, whether or not the scrollbar is showing
        private int GetMessagePanelWidth()
        {
            return flowLayoutPanelMessages.Width
                - SystemInformation.VerticalScrollBarWidth
                - flowLayoutPanelMessages.Padding.Horizontal
                - 10;
        }
    }
}