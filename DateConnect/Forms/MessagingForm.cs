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
using System.IO;
using System.Threading.Tasks;
using DateConnect.DataStructures;
using Message = DateConnect.Models.Message;

namespace DateConnect
{
    // Manages conversations, message sending, searching and unread message counts
    public partial class MessagingForm : Form
    {
        private int userID;
        private int selectedUserID;
        private DateTime? lastDisplayedMessageDate = null;
        private bool isSendingMessage = false;
        private bool isLoadingConversation = false;
        private int chatListRequestID = 0;
        private bool isFormClosing = false;
        private List<Message> currentConversation = new List<Message>();
        private ToolStripDropDown? emojiMenu;
        private DateTime emojiMenuClosedAt = DateTime.MinValue;

        private readonly Color burgundy = Color.FromArgb(128, 0, 32);
        private readonly Color mutedText = Color.FromArgb(110, 100, 105);
        private readonly Color darkText = Color.FromArgb(40, 30, 35);
        private readonly Color cardBorder = Color.FromArgb(232, 205, 213);
        private readonly Color paleRose = Color.FromArgb(250, 228, 234);

        // Delays searching until the user stops typing
        private readonly System.Windows.Forms.Timer searchTimer =
            new System.Windows.Forms.Timer();

        // Initialises the messaging form and configures its controls
        public MessagingForm(int userID)
        {
            InitializeComponent();
            this.userID = userID;

            ShowEmptyChat(true);

            // Configure the search delay
            searchTimer.Interval = 350;
            searchTimer.Tick += searchTimer_Tick;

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

            this.Load += async (sender, e) => await LoadChatList();

            foreach (Control headerControl in new Control[] { labelChatName, roundedPanelChatAvatar, pictureBoxChatAvatar, labelChatAvatarLetter })
            {
                headerControl.Cursor = Cursors.Hand;
                headerControl.Click += ChatHeader_Click;
            }

            // Refresh the conversation layout when the window is resized
            FormWindowState lastState = this.WindowState;

            this.ResizeEnd += (sender, ev) =>
                RefreshLayoutOnResize();

            this.SizeChanged += (sender, ev) =>
            {
                if (this.WindowState != lastState &&
                    this.WindowState != FormWindowState.Minimized)
                {
                    lastState = this.WindowState;

                    RefreshLayoutOnResize();
                }

                lastState = this.WindowState;
            };
        }

        // Opens the messaging form directly with the selected contact's conversation
        public MessagingForm(int userID, int otherUserID, string contactName) : this(userID)
        {
            this.Shown += async (sender, e) => await OpenConversation(otherUserID, contactName);
        }

        // Opens the selected contact's profile when the chat header is clicked
        private void ChatHeader_Click(object? sender, EventArgs e)
        {
            if (selectedUserID == 0)
            {
                return;
            }

            DatingProfile? viewedProfile;

            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                viewedProfile = databaseContext.Profiles
                    .FirstOrDefault(profile => profile.UserID == selectedUserID);
            }

            if (viewedProfile == null)
            {
                return;
            }

            ViewProfileForm.ShowForUser(this, userID, viewedProfile.ProfileID);
        }

        // Closes the messaging form
        private void buttonGoBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Builds a hash table containing conversation details
        private ConversationHashTable BuildConversationHashTable(
            List<Message> userMessages,
            List<DatingProfile> chatContacts)
        {
            ConversationHashTable conversationHashTable =
                new ConversationHashTable();

            // Process each message only once
            foreach (Message message in userMessages)
            {
                // Identify the other person in the conversation
                int otherUserID = message.SenderID == userID
                    ? message.ReceiverID
                    : message.SenderID;

                // Search for the existing conversation
                ConversationData? conversation =
                    conversationHashTable.Search(otherUserID);

                // Create a new conversation if one does not exist
                if (conversation == null)
                {
                    conversation = new ConversationData(
                        otherUserID, message);

                    conversationHashTable.Insert(
                        otherUserID, conversation);
                }

                // Update the latest message
                if (message.SentAt > conversation.LatestMessage.SentAt ||
                    (message.SentAt == conversation.LatestMessage.SentAt &&
                     message.MessageID > conversation.LatestMessage.MessageID))
                {
                    conversation.LatestMessage = message;
                }

                // Count unread incoming messages
                if (message.ReceiverID == userID && !message.IsRead)
                {
                    conversation.UnreadCount++;
                }
            }

            // Associate each conversation with its contact profile
            foreach (DatingProfile contact in chatContacts)
            {
                ConversationData? conversation =
                    conversationHashTable.Search(contact.UserID);

                if (conversation != null)
                {
                    conversation.Contact = contact;
                }
            }

            return conversationHashTable;
        }

        // Loads the user's conversations and displays unread message counts
        private async Task LoadChatList()
        {
            if (isFormClosing || IsDisposed)
                return;

            // Identify the latest chat list request
            int currentRequestID = ++chatListRequestID;

            bool isLayoutSuspended = false;

            try
            {
                using DateConnectDbContext databaseContext =
                    new DateConnectDbContext();

                // Retrieve all messages involving the current user
                List<Message> userMessages = await databaseContext.Messages
                .AsNoTracking()
                .Where(message => message.SenderID == userID ||
                                  message.ReceiverID == userID)
                .ToListAsync();

                // Find the IDs of all users who have exchanged messages with the current user
                List<int> otherUserIDs = userMessages
                    .Select(message => message.SenderID == userID
                        ? message.ReceiverID
                        : message.SenderID)
                    .Distinct()
                    .ToList();

                // Retrieve the profiles of those users
                List<DatingProfile> chatContacts = await databaseContext.Profiles
                    .AsNoTracking()
                    .Where(profile => otherUserIDs.Contains(profile.UserID))
                    .ToListAsync();

                // Ignore outdated requests or requests completed after closing
                if (isFormClosing || IsDisposed ||
                    currentRequestID != chatListRequestID)
                {
                    return;
                }

                flowLayoutChats.SuspendLayout();
                isLayoutSuspended = true;

                // Dispose of the previous conversation cards
                while (flowLayoutChats.Controls.Count > 0)
                {
                    flowLayoutChats.Controls[0].Dispose();
                }

                // Build the hash table for efficient conversation retrieval
                ConversationHashTable conversationHashTable =
                BuildConversationHashTable(userMessages, chatContacts);

                // Retrieve the text entered in the search bar
                string searchText = textBoxSearch.Text.Trim();

                // Display separate chat and message search results
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    DisplaySearchResults(
                        searchText,
                        chatContacts,
                        userMessages,
                        conversationHashTable);

                    return;
                }

                int panelWidth = Math.Max(1,
                    flowLayoutChats.Width
                    - SystemInformation.VerticalScrollBarWidth
                    - flowLayoutChats.Padding.Horizontal
                    - 10);

                int paddingSize = (int)(10 * DeviceDpi / 96f);

                // Display contacts in order of their latest message
                var chatDetails = chatContacts
                    .Select(contact => new
                    {
                        Contact = contact,
                        Conversation = conversationHashTable.Search(contact.UserID)
                    })
                    .Where(chatDetail => chatDetail.Conversation != null)
                    .Select(chatDetail => new
                    {
                        Contact = chatDetail.Contact,
                        LatestMessage = chatDetail.Conversation!.LatestMessage,
                        UnreadCount = chatDetail.Conversation!.UnreadCount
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
                    chatPanel.BorderStyle = BorderStyle.None;
                    chatPanel.Margin = new Padding(3);
                    chatPanel.Cursor = Cursors.Hand;

                    // Highlight the selected conversation
                    chatPanel.BackColor = selectedUserID == otherUserID
                        ? paleRose
                        : Color.White;

                    // Display the contact's initials
                    int avatarSize = (int)(40 * DeviceDpi / 96f);

                    Label labelInitials = new Label();
                    labelInitials.Text = GetInitials(contactName);
                    labelInitials.AutoSize = false;
                    labelInitials.Size = new Size(avatarSize, avatarSize);
                    labelInitials.TextAlign = ContentAlignment.MiddleCenter;
                    labelInitials.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    labelInitials.BackColor = Color.FromArgb(248, 214, 224);
                    labelInitials.ForeColor = Color.FromArgb(128, 0, 32);

                    chatPanel.Height = Math.Max(
                        chatPanel.Height, avatarSize + paddingSize * 2);

                    labelInitials.Location = new Point(
                        paddingSize, (chatPanel.Height - avatarSize) / 2);

                    MakeRoundedCorners(labelInitials, avatarSize);

                    // Display the profile picture if available
                    SetAvatarProfilePicture(
                        labelInitials,
                        chatDetail.Contact.ProfilePictureData);

                    // Round the conversation card
                    MakeRoundedCorners(chatPanel, 16);

                    // Calculate the space needed for the unread message badge
                    int badgeSize = messageFont.Height + 6;
                    int rightEdge = panelWidth - paddingSize - badgeSize;
                    int textStart = paddingSize + avatarSize + 10;

                    Label labelName = new Label();
                    labelName.Text = contactName;
                    labelName.Font = nameFont;
                    labelName.AutoSize = false;
                    labelName.AutoEllipsis = true;
                    labelName.BackColor = Color.Transparent;
                    labelName.ForeColor = darkText;
                    labelName.SetBounds(
                        textStart, paddingSize,
                        Math.Max(1, rightEdge - textStart), nameHeight);

                    Label labelMessage = new Label();
                    labelMessage.Text = chatDetail.LatestMessage.MessageText;
                    labelMessage.Font = messageFont;
                    labelMessage.AutoSize = false;
                    labelMessage.AutoEllipsis = true;
                    labelMessage.ForeColor = mutedText;
                    labelMessage.BackColor = Color.Transparent;
                    labelMessage.SetBounds(
                        textStart, paddingSize + nameHeight,
                        Math.Max(1, rightEdge - textStart), messageHeight);

                    Label labelUnreadCount = new Label();
                    labelUnreadCount.Text = unreadCount > 0
                        ? unreadCount.ToString() : "";
                    labelUnreadCount.AutoSize = false;
                    labelUnreadCount.Size = new Size(badgeSize, badgeSize);
                    labelUnreadCount.TextAlign = ContentAlignment.MiddleCenter;
                    labelUnreadCount.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    labelUnreadCount.ForeColor = Color.White;
                    labelUnreadCount.BackColor = Color.FromArgb(128, 0, 32);

                    labelUnreadCount.Location = new Point(
                        panelWidth - paddingSize - badgeSize,
                        (chatPanel.Height - badgeSize) / 2);

                    labelUnreadCount.Visible = unreadCount > 0;

                    // Make the unread message badge circular
                    MakeSmoothCircle(labelUnreadCount);

                    chatPanel.Controls.Add(labelInitials);
                    chatPanel.Controls.Add(labelName);
                    chatPanel.Controls.Add(labelMessage);
                    chatPanel.Controls.Add(labelUnreadCount);

                    // Open the conversation when any part of the contact panel is clicked
                    chatPanel.Click += async (sender, ev) =>
                        await OpenConversation(otherUserID, contactName);

                    labelName.Click += async (sender, ev) =>
                        await OpenConversation(otherUserID, contactName);

                    labelMessage.Click += async (sender, ev) =>
                        await OpenConversation(otherUserID, contactName);

                    labelUnreadCount.Click += async (sender, ev) =>
                        await OpenConversation(otherUserID, contactName);

                    labelInitials.Click += async (sender, ev) =>
                        await OpenConversation(otherUserID, contactName);

                    // Apply hover effects to the conversation card
                    ApplyChatHover(chatPanel, otherUserID);

                    flowLayoutChats.Controls.Add(chatPanel);
                }

                labelEmptySubtitle.Text = chatDetails.Count == 0
                    ? "No conversations yet. When you match with someone, you can message them here."
                    : "Choose a conversation on the left to start chatting with your matches.";

                CenterEmptyState();
            }
            catch (Exception exception)
            {
                if (!isFormClosing && !IsDisposed &&
                    currentRequestID == chatListRequestID)
                {
                    MessageBox.Show(
                        "Unable to load chats: " + exception.Message);
                }
            }
            finally
            {
                if (isLayoutSuspended &&
                   !flowLayoutChats.IsDisposed)
                {
                    flowLayoutChats.ResumeLayout(true);
                }
            }
        }

        // Applies hover and selection colours to a conversation card
        private void ApplyChatHover(Panel chatPanel, int otherUserID)
        {
            Color normalColor = Color.White;
            Color hoverColor = Color.FromArgb(250, 241, 244);
            Color selectedColor = paleRose;

            void ApplyHoverColor(object? sender, EventArgs e)
            {
                chatPanel.BackColor = selectedUserID == otherUserID
                    ? selectedColor
                    : hoverColor;
            }

            void RestoreColor(object? sender, EventArgs e)
            {
                Point mousePosition = chatPanel.PointToClient(
                    Cursor.Position);

                if (!chatPanel.ClientRectangle.Contains(mousePosition))
                {
                    chatPanel.BackColor = selectedUserID == otherUserID
                        ? selectedColor
                        : normalColor;
                }
            }

            chatPanel.MouseEnter += ApplyHoverColor;
            chatPanel.MouseLeave += RestoreColor;

            foreach (Control childControl in chatPanel.Controls)
            {
                childControl.MouseEnter += ApplyHoverColor;
                childControl.MouseLeave += RestoreColor;
            }
        }

        // Opens the selected conversation and displays its messages
        private async Task OpenConversation(
            int otherUserID,
            string contactName,
            int? targetMessageID = null)
        {
            if (isLoadingConversation ||
                isSendingMessage ||
                isFormClosing ||
                IsDisposed)
            {
                return;
            }

            isLoadingConversation = true;
            buttonChatSend.Enabled = false;

            try
            {
                using DateConnectDbContext databaseContext =
                    new DateConnectDbContext();

                // Retrieve the contact's profile picture
                byte[]? profilePicture = await databaseContext.Profiles
                    .Where(profile => profile.UserID == otherUserID)
                    .Select(profile => profile.ProfilePictureData)
                    .FirstOrDefaultAsync();

                if (isFormClosing || IsDisposed)
                    return;

                // Mark incoming messages as read when the conversation is opened
                List<Message> unreadMessages = await databaseContext.Messages
                    .Where(message =>
                        message.SenderID == otherUserID &&
                        message.ReceiverID == userID &&
                        !message.IsRead)
                    .ToListAsync();

                if (isFormClosing || IsDisposed)
                    return;

                foreach (Message message in unreadMessages)
                {
                    message.IsRead = true;
                }

                // Save changes only when there are unread messages
                if (unreadMessages.Count > 0)
                {
                    await databaseContext.SaveChangesAsync();
                }

                if (isFormClosing || IsDisposed)
                    return;

                // Retrieve all messages exchanged between the two users
                List<Message> conversation = await databaseContext.Messages
                    .AsNoTracking()
                    .Where(message =>
                        (message.SenderID == userID &&
                         message.ReceiverID == otherUserID) ||
                        (message.SenderID == otherUserID &&
                         message.ReceiverID == userID))
                    .OrderBy(message => message.SentAt)
                    .ThenBy(message => message.MessageID)
                    .ToListAsync();

                if (isFormClosing || IsDisposed)
                    return;

                // Update the selected conversation after loading
                selectedUserID = otherUserID;
                ShowEmptyChat(false);
                labelChatName.Text = contactName;

                // Display the profile picture or initials
                UpdateChatAvatar(contactName, profilePicture);

                labelChatSubtitle.Text = "Mutual match";
                labelChatSubtitle.ForeColor = mutedText;
                labelChatSubtitle.Visible = true;

                // Store the conversation for resizing
                currentConversation = conversation;

                flowLayoutPanelMessages.SuspendLayout();

                try
                {
                    // Dispose of the previous message controls
                    while (flowLayoutPanelMessages.Controls.Count > 0)
                    {
                        flowLayoutPanelMessages.Controls[0].Dispose();
                    }

                    bottomSpacer = null;

                    int panelWidth = GetMessagePanelWidth();

                    lastDisplayedMessageDate = null;

                    foreach (Message message in conversation)
                    {
                        AddMessageBubble(message, panelWidth);
                    }

                    AddBottomSpacer(panelWidth);
                }
                finally
                {
                    flowLayoutPanelMessages.ResumeLayout(true);
                }

                flowLayoutPanelMessages.PerformLayout();

                // Scroll to the matching message when opened from search
                if (targetMessageID.HasValue)
                {
                    ScrollToMessage(targetMessageID.Value);
                }
                else
                {
                    // Scroll to the latest message when opening a normal chat
                    flowLayoutPanelMessages.AutoScrollPosition =
                        new Point(0,
                            flowLayoutPanelMessages.DisplayRectangle.Height);
                }

                await LoadChatList();
            }
            catch (Exception exception)
            {
                if (!isFormClosing && !IsDisposed)
                {
                    MessageBox.Show(
                        "Unable to load conversation: " + exception.Message);
                }
            }
            finally
            {
                isLoadingConversation = false;

                if (!isFormClosing && !IsDisposed)
                {
                    buttonChatSend.Enabled = selectedUserID != 0;
                }
            }
        }

        // Scrolls to a specific message and temporarily highlights it
        private void ScrollToMessage(int messageID)
        {
            Panel? targetPanel = flowLayoutPanelMessages.Controls
                .OfType<Panel>()
                .FirstOrDefault(panel =>
                    panel.Tag is int storedMessageID &&
                    storedMessageID == messageID);

            if (targetPanel == null)
                return;

            // Scroll until the matching message is visible
            flowLayoutPanelMessages.ScrollControlIntoView(targetPanel);

            // Highlight the matching message temporarily
            Color originalColor = targetPanel.BackColor;

            targetPanel.BackColor =
                Color.FromArgb(246, 232, 237);

            System.Windows.Forms.Timer highlightTimer =
                new System.Windows.Forms.Timer();

            highlightTimer.Interval = 2000;

            highlightTimer.Tick += (sender, e) =>
            {
                highlightTimer.Stop();

                if (!targetPanel.IsDisposed)
                {
                    targetPanel.BackColor = originalColor;
                }

                highlightTimer.Dispose();
            };

            highlightTimer.Start();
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

            // Store the message ID to locate search results
            messagePanel.Tag = message.MessageID;

            Label timeLabel = new Label();
            timeLabel.AutoSize = true;
            timeLabel.Font = new Font("Segoe UI", 7.5f);
            timeLabel.ForeColor = mutedText;
            timeLabel.Text = timeText;

            // Display delivery and read indicators for the user's own messages
            if (senderID == userID)
            {
                timeLabel.Text = timeText + (isRead ? "  ✓✓" : "  ✓");
            }

            Size timeSize = timeLabel.PreferredSize;

            int paddingSize = (int)(10 * DeviceDpi / 96f);
            int timeGap = (int)(4 * DeviceDpi / 96f);

            Label messageLabel = new Label();
            messageLabel.AutoSize = false;
            messageLabel.Font = new Font("Segoe UI", 10);
            messageLabel.Padding = new Padding(
                paddingSize, paddingSize, paddingSize, timeSize.Height + timeGap + 2);
            messageLabel.Text = message.MessageText;

            int maxWidth = Math.Max(1,
                Math.Min(
                    (int)(300 * DeviceDpi / 96f),
                    panelWidth - 20));

            Size messageSize = messageLabel.GetPreferredSize(
                new Size(maxWidth, 0));

            messageSize.Width = Math.Max(
                messageSize.Width, timeSize.Width + paddingSize * 2);

            messageLabel.Size = messageSize;

            // Use different bubble colours to distinguish sent and received messages
            Color bubbleColor = senderID == userID
                ? Color.FromArgb(128, 0, 32)
                : Color.White;

            messageLabel.BackColor = bubbleColor;
            timeLabel.BackColor = bubbleColor;

            // Set the message text colour
            messageLabel.ForeColor = senderID == userID
                ? Color.White
                : darkText;

            // Set the timestamp and read indicator colour
            timeLabel.ForeColor = senderID == userID
                ? Color.FromArgb(234, 220, 225)
                : mutedText;


            MakeRoundedCorners(messageLabel, 18);

            if (senderID != userID)
            {
                messageLabel.Paint += IncomingBubble_Paint;
            }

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
            chip.ForeColor = burgundy;
            chip.BackColor = Color.FromArgb(248, 226, 233);
            chip.Padding = new Padding(8, 3, 8, 3);
            chip.Text = text;

            Size chipSize = chip.PreferredSize;
            chip.AutoSize = false;
            chip.Size = chipSize;
            MakeRoundedCorners(chip, chipSize.Height);

            Panel panel = new Panel();
            panel.Width = panelWidth;
            panel.Height = chipSize.Height + 14;
            panel.Margin = new Padding(0, 6, 0, 6);

            chip.Location = new Point((panelWidth - chipSize.Width) / 2, 7);
            panel.Controls.Add(chip);

            return panel;
        }

        // Configures a label to display a smooth circular shape
        private void MakeSmoothCircle(Label circleLabel)
        {
            circleLabel.Region = null;
            circleLabel.Paint += CircleLabel_Paint;
            circleLabel.ParentChanged += (sender, e) =>
            {
                if (circleLabel.Parent != null)
                {
                    circleLabel.Parent.BackColorChanged += (parentSender, parentEvent) => circleLabel.Invalidate();
                }
            };
        }

        // Draws a circular image or a coloured circle with centred text
        private void CircleLabel_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Label circleLabel)
                return;

            Graphics graphics = e.Graphics;
            graphics.Clear(circleLabel.Parent?.BackColor ?? Color.White);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle circleArea = new Rectangle(0, 0, circleLabel.Width - 1, circleLabel.Height - 1);

            if (circleLabel.BackgroundImage != null)
            {
                using TextureBrush pictureBrush = new TextureBrush(circleLabel.BackgroundImage);
                graphics.FillEllipse(pictureBrush, circleArea);
                return;
            }

            using (SolidBrush circleBrush = new SolidBrush(circleLabel.BackColor))
            {
                graphics.FillEllipse(circleBrush, circleArea);
            }

            TextRenderer.DrawText(graphics, circleLabel.Text, circleLabel.Font, circleLabel.ClientRectangle,
                circleLabel.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }

        // Draws the contact's profile picture as a circular avatar
        private void ChatAvatar_Paint(object? sender, PaintEventArgs e)
        {
            if (pictureBoxChatAvatar.Image == null)
                return;

            Graphics graphics = e.Graphics;
            graphics.Clear(pictureBoxChatAvatar.Parent?.BackColor ?? Color.White);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using TextureBrush pictureBrush = new TextureBrush(pictureBoxChatAvatar.Image);
            graphics.FillEllipse(pictureBrush, 0, 0, pictureBoxChatAvatar.Width - 1, pictureBoxChatAvatar.Height - 1);
        }

        // Applies rounded corners to a control
        private void MakeRoundedCorners(Control control, int radius)
        {
            if (control.Width <= 0 || control.Height <= 0)
                return;

            radius = Math.Max(1,
                Math.Min(radius,
                    Math.Min(control.Width, control.Height)));

            using GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);

            path.AddArc(control.Width - radius,
                0, radius, radius, 270, 90);

            path.AddArc(control.Width - radius,
                control.Height - radius, radius, radius, 0, 90);

            path.AddArc(0, control.Height - radius,
                radius, radius, 90, 90);

            path.CloseFigure();

            control.Region = new Region(path);
        }

        // Validates and sends a message to the selected user
        private async void buttonSend_Click(object sender, EventArgs e)
        {
            if (isSendingMessage ||
                isLoadingConversation ||
                isFormClosing ||
                IsDisposed)
            {
                return;
            }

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

            // Prevent multiple messages from being sent simultaneously
            isSendingMessage = true;

            buttonChatSend.Enabled = false;
            textBoxMessage.Enabled = false;

            bool messageSaved = false;

            try
            {
                using DateConnectDbContext databaseContext =
                    new DateConnectDbContext();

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

                await databaseContext.SaveChangesAsync();

                messageSaved = true;

                if (isFormClosing || IsDisposed)
                    return;

                textBoxMessage.Clear();

                // Store the newly sent message
                currentConversation.Add(newMessage);

                // Display only the newly sent message
                int panelWidth = GetMessagePanelWidth();

                // Take the spacer off so the new bubble goes before it
                if (bottomSpacer != null)
                {
                    bottomSpacer.Dispose();
                    bottomSpacer = null;
                }

                AddMessageBubble(newMessage, panelWidth);
                AddBottomSpacer(panelWidth);

                flowLayoutPanelMessages.PerformLayout();

                flowLayoutPanelMessages.AutoScrollPosition =
                    new Point(0,
                        flowLayoutPanelMessages.DisplayRectangle.Height);

                // Refresh the chat list without reloading the conversation
                await LoadChatList();
            }
            catch (Exception exception)
            {
                if (!isFormClosing && !IsDisposed)
                {
                    if (messageSaved)
                    {
                        MessageBox.Show(
                            "The message was saved, but the conversation " +
                            "could not be updated: " + exception.Message);
                    }
                    else
                    {
                        MessageBox.Show(
                            "Unable to confirm message sending: " +
                            exception.Message);
                    }
                }
            }
            finally
            {
                isSendingMessage = false;

                if (!isFormClosing && !IsDisposed)
                {
                    buttonChatSend.Enabled = selectedUserID != 0;
                    textBoxMessage.Enabled = true;
                    textBoxMessage.Focus();
                }
            }
        }

        // Prevents interface updates when the form is closing
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (!e.Cancel)
            {
                isFormClosing = true;

                // Invalidate pending chat list requests
                chatListRequestID++;

                searchTimer.Stop();
            }
        }

        // Releases resources when the messaging form is closed
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            searchTimer.Stop();
            searchTimer.Dispose();

            // Release the emoji menu
            emojiMenu?.Dispose();
            emojiMenu = null;

            // Release the chat header profile picture
            pictureBoxChatAvatar.Image?.Dispose();
            pictureBoxChatAvatar.Image = null;

            // Release the stored conversation
            currentConversation.Clear();

            base.OnFormClosed(e);
        }

        private void flowLayoutChats_Paint(object sender, PaintEventArgs e)
        {

        }

        // Adjusts the chat list height to fit the form
        private void FitChatList()
        {
            if (isFormClosing || IsDisposed || Disposing ||
                flowLayoutChats.IsDisposed || flowLayoutChats.Disposing)
            {
                return;
            }

            flowLayoutChats.Height = Math.Max(
                0, flowLayoutPanelChatList.ClientSize.Height - flowLayoutChats.Top - 6);
        }

        // Configures the appearance and hover effects of the send button
        private void SetupSendButton()
        {
            buttonChatSend.BackColor = Color.FromArgb(128, 0, 32);
            buttonChatSend.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonChatSend.BorderThickness = 0;
            buttonChatSend.Cursor = Cursors.Hand;
        }

        // Gives the send button a circular shape
        private void MakeSendButtonRound()
        {
            if (buttonChatSend.Width <= 0 ||
                buttonChatSend.Height <= 0)
                return;

            using GraphicsPath path = new GraphicsPath();

            path.AddEllipse(
                0, 0,
                buttonChatSend.Width,
                buttonChatSend.Height);

            buttonChatSend.Region = new Region(path);
        }

        // Allows the user to send a message using the Enter key
        private void textBoxMessage_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                buttonChatSend.PerformClick();
            }
        }

        // Refreshes the conversation layout when the form is resized
        private void RefreshLayoutOnResize()
        {
            if (selectedUserID == 0 ||
                isLoadingConversation ||
                isSendingMessage ||
                isFormClosing ||
                IsDisposed)
            {
                return;
            }

            flowLayoutPanelMessages.SuspendLayout();

            try
            {
                // Dispose of the previous message controls
                while (flowLayoutPanelMessages.Controls.Count > 0)
                {
                    flowLayoutPanelMessages.Controls[0].Dispose();
                }

                bottomSpacer = null;

                int panelWidth = GetMessagePanelWidth();

                lastDisplayedMessageDate = null;

                // Redisplay the stored messages
                foreach (Message message in currentConversation)
                {
                    AddMessageBubble(message, panelWidth);
                }

                AddBottomSpacer(panelWidth);
            }
            finally
            {
                flowLayoutPanelMessages.ResumeLayout(true);
            }

            flowLayoutPanelMessages.PerformLayout();

            // Scroll to the latest message
            flowLayoutPanelMessages.AutoScrollPosition =
                new Point(0,
                    flowLayoutPanelMessages.DisplayRectangle.Height);
        }

        private Panel? bottomSpacer;

        // Adds an invisible gap after the last message so it doesn't touch the input area
        private void AddBottomSpacer(int panelWidth)
        {
            // Dispose of the previous spacer
            if (bottomSpacer != null)
            {
                bottomSpacer.Dispose();
                bottomSpacer = null;
            }

            bottomSpacer = new Panel();

            bottomSpacer.Width = panelWidth;
            bottomSpacer.Height = (int)(24 * DeviceDpi / 96f);
            bottomSpacer.Margin = new Padding(0);

            flowLayoutPanelMessages.Controls.Add(bottomSpacer);
        }

        // Same width every time, whether or not the scrollbar is showing
        private int GetMessagePanelWidth()
        {
            return Math.Max(40,
                flowLayoutPanelMessages.Width
                    - SystemInformation.VerticalScrollBarWidth
                    - flowLayoutPanelMessages.Padding.Horizontal
                    - 10);
        }

        private void textSearchMessages_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelYourChats_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panelSearch_Paint(object sender, PaintEventArgs e)
        {

        }

        private void labelSearchIcon_Click(object sender, EventArgs e)
        {

        }

        // Restarts the search timer whenever the search text changes
        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            if (isFormClosing || IsDisposed)
                return;

            // Invalidate previous chat list requests
            chatListRequestID++;

            // Restart the timer whenever the search text changes
            searchTimer.Stop();
            searchTimer.Start();
        }

        // Searches after the user stops typing
        private async void searchTimer_Tick(object? sender, EventArgs e)
        {
            searchTimer.Stop();
            await LoadChatList();
        }

        private void panelBanner_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBoxMessage_TextChanged(object sender, EventArgs e)
        {

        }

        // Closes the messaging form
        private void roundedButtonGoBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Generates initials from the contact's name
        private string GetInitials(string? contactName)
        {
            if (string.IsNullOrWhiteSpace(contactName))
                return "?";

            string[] nameParts = contactName.Split(
                ' ', StringSplitOptions.RemoveEmptyEntries);

            return string.Concat(nameParts
                .Take(2)
                .Select(namePart => char.ToUpper(namePart[0])));
        }

        private void labelMessage_Click(object sender, EventArgs e)
        {

        }

        // Creates a heading for a search results section
        private void AddSearchSection(string sectionName)
        {
            Label sectionLabel = new Label();

            sectionLabel.Text = sectionName;
            sectionLabel.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);

            sectionLabel.ForeColor = Color.FromArgb(128, 0, 32);
            sectionLabel.BackColor = Color.White;

            sectionLabel.AutoSize = false;

            sectionLabel.Width = Math.Max(1,
                flowLayoutChats.ClientSize.Width
                - SystemInformation.VerticalScrollBarWidth
                - flowLayoutChats.Padding.Horizontal - 10);

            sectionLabel.Height = sectionLabel.Font.Height + 12;
            sectionLabel.Padding = new Padding(8, 0, 0, 0);
            sectionLabel.TextAlign = ContentAlignment.MiddleLeft;

            sectionLabel.Margin = new Padding(3, 8, 3, 3);

            flowLayoutChats.Controls.Add(sectionLabel);
        }

        // Searches contact names and all exchanged messages
        private void DisplaySearchResults(
            string searchText,
            List<DatingProfile> chatContacts,
            List<Message> userMessages,
            ConversationHashTable conversationHashTable)
        {
            // Find contacts whose names match the search text
            List<DatingProfile> matchingContacts = chatContacts
                .Where(contact => contact.Name?.Contains(
                    searchText,
                    StringComparison.OrdinalIgnoreCase) == true)
                .OrderBy(contact => contact.Name)
                .ToList();

            // Find all sent and received messages matching the search text
            List<Message> matchingMessages = userMessages
                .Where(message => message.MessageText?.Contains(
                    searchText,
                    StringComparison.OrdinalIgnoreCase) == true)
                .OrderByDescending(message => message.SentAt)
                .ThenByDescending(message => message.MessageID)
                .ToList();

            // Display matching contacts
            AddSearchSection("Chats");

            if (matchingContacts.Count == 0)
            {
                AddNoSearchResults("No matching chats");
            }

            foreach (DatingProfile contact in matchingContacts)
            {
                // Retrieve the conversation directly from the hash table
                ConversationData? conversation =
                    conversationHashTable.Search(contact.UserID);

                if (conversation == null)
                    continue;

                Message latestMessage = conversation.LatestMessage;

                AddSearchResultCard(
                    contact.UserID,
                    contact.Name,
                    latestMessage.MessageText,
                    latestMessage.SentAt,
                    null,
                    contact.ProfilePictureData);
            }

            // Display matching messages
            AddSearchSection("Messages");

            if (matchingMessages.Count == 0)
            {
                AddNoSearchResults("No matching messages");
            }

            foreach (Message message in matchingMessages)
            {
                // Identify the other person in the conversation
                int otherUserID = message.SenderID == userID
                    ? message.ReceiverID
                    : message.SenderID;

                // Retrieve the contact profile using the hash table
                DatingProfile? contact = conversationHashTable
                    .Search(otherUserID)?.Contact;

                if (contact == null)
                    continue;

                AddSearchResultCard(
                    otherUserID,
                    contact.Name,
                    message.MessageText,
                    message.SentAt,
                    message.MessageID,
                    contact.ProfilePictureData);
            }
        }

        // Creates a clickable chat or message search result
        private void AddSearchResultCard(
            int otherUserID,
            string contactName,
            string messageText,
            DateTime sentAt,
            int? messageID,
            byte[]? profilePicture)
        {
            int panelWidth = Math.Max(1,
                flowLayoutChats.ClientSize.Width
                - SystemInformation.VerticalScrollBarWidth
                - flowLayoutChats.Padding.Horizontal - 10);

            Panel resultPanel = new Panel();

            resultPanel.Width = panelWidth;
            resultPanel.Height = (int)(75 * DeviceDpi / 96f);
            resultPanel.Margin = new Padding(3);
            resultPanel.BorderStyle = BorderStyle.None;
            resultPanel.BackColor = Color.White;
            resultPanel.Cursor = Cursors.Hand;

            MakeRoundedCorners(resultPanel, 16);

            // Display the contact's initials
            Label labelInitials = new Label();

            labelInitials.Text = GetInitials(contactName);

            int avatarSize = (int)(40 * DeviceDpi / 96f);

            labelInitials.AutoSize = false;
            labelInitials.Size = new Size(avatarSize, avatarSize);
            labelInitials.Location = new Point(10, (resultPanel.Height - avatarSize) / 2);

            labelInitials.TextAlign = ContentAlignment.MiddleCenter;
            labelInitials.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            labelInitials.BackColor = Color.FromArgb(248, 214, 224);
            labelInitials.ForeColor = Color.FromArgb(128, 0, 32);

            MakeRoundedCorners(labelInitials, avatarSize);

            // Display the profile picture if available
            SetAvatarProfilePicture(labelInitials, profilePicture);

            int textStart = avatarSize + 20;
            int textWidth = Math.Max(1, panelWidth - textStart - 10);

            // Display the contact's name
            Label labelName = new Label();

            labelName.Text = contactName;
            labelName.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            labelName.BackColor = Color.Transparent;
            labelName.ForeColor = darkText;
            labelName.AutoSize = false;
            labelName.AutoEllipsis = true;

            int nameHeight = labelName.Font.Height + 6;

            labelName.SetBounds(
                textStart, 10, textWidth, nameHeight);

            labelName.TextAlign = ContentAlignment.MiddleLeft;

            // Display the matching message
            Label labelMessage = new Label();

            labelMessage.Text = messageText;
            labelMessage.Font = new Font("Segoe UI", 9);
            labelMessage.ForeColor = mutedText;
            labelMessage.BackColor = Color.Transparent;
            labelMessage.AutoSize = false;
            labelMessage.AutoEllipsis = true;

            int messageHeight = labelMessage.Font.Height + 6;

            labelMessage.SetBounds(
                textStart, labelName.Bottom + 2,
                textWidth, messageHeight);

            labelMessage.TextAlign = ContentAlignment.MiddleLeft;

            // Display the date and time of the message
            Label labelTime = new Label();

            labelTime.Text = sentAt.Date == DateTime.Today
                ? sentAt.ToString("hh:mm tt")
                : sentAt.ToString("dd MMM, hh:mm tt");

            labelTime.Font = new Font("Segoe UI", 8);
            labelTime.ForeColor = mutedText;
            labelTime.BackColor = Color.Transparent;
            labelTime.AutoSize = false;

            int timeHeight = labelTime.Font.Height + 6;

            labelTime.SetBounds(
                textStart, labelMessage.Bottom + 2,
                textWidth, timeHeight);

            labelTime.TextAlign = ContentAlignment.MiddleLeft;

            // Ensure all search result information fits inside the card
            resultPanel.Height = Math.Max(
                resultPanel.Height, labelTime.Bottom + 10);

            labelInitials.Top = (labelName.Top + labelTime.Bottom - avatarSize) / 2;

            // Update the rounded corners after adjusting the card height
            MakeRoundedCorners(resultPanel, 16);

            resultPanel.Controls.Add(labelInitials);
            resultPanel.Controls.Add(labelName);
            resultPanel.Controls.Add(labelMessage);
            resultPanel.Controls.Add(labelTime);

            // Open the selected chat or jump to the matching message
            async void OpenSearchResult(object? sender, EventArgs e)
            {
                await OpenConversation(
                    otherUserID,
                    contactName,
                    messageID);
            }

            resultPanel.Click += OpenSearchResult;

            foreach (Control childControl in resultPanel.Controls)
            {
                childControl.Cursor = Cursors.Hand;
                childControl.Click += OpenSearchResult;
            }

            // Apply the hover effect to the search result
            ApplySearchResultHover(resultPanel);

            flowLayoutChats.Controls.Add(resultPanel);
        }

        // Applies hover colours to an individual search result
        private void ApplySearchResultHover(Panel resultPanel)
        {
            void ApplyHoverColor(object? sender, EventArgs e)
            {
                resultPanel.BackColor =
                    Color.FromArgb(250, 241, 244);
            }

            void RestoreColor(object? sender, EventArgs e)
            {
                Point mousePosition = resultPanel.PointToClient(
                    Cursor.Position);

                if (!resultPanel.ClientRectangle.Contains(mousePosition))
                {
                    resultPanel.BackColor = Color.White;
                }
            }

            resultPanel.MouseEnter += ApplyHoverColor;
            resultPanel.MouseLeave += RestoreColor;

            foreach (Control childControl in resultPanel.Controls)
            {
                childControl.MouseEnter += ApplyHoverColor;
                childControl.MouseLeave += RestoreColor;
            }
        }

        // Displays a message when no search results are found
        private void AddNoSearchResults(string messageText)
        {
            Label labelNoResults = new Label();

            labelNoResults.Text = messageText;
            labelNoResults.Font = new Font("Segoe UI", 9);
            labelNoResults.ForeColor = mutedText;
            labelNoResults.AutoSize = false;

            labelNoResults.Width = Math.Max(1,
                flowLayoutChats.ClientSize.Width
                - SystemInformation.VerticalScrollBarWidth
                - flowLayoutChats.Padding.Horizontal - 10);

            labelNoResults.Height = 35;
            labelNoResults.TextAlign = ContentAlignment.MiddleCenter;

            flowLayoutChats.Controls.Add(labelNoResults);
        }

        private void labelAssistantSubtitle_Click(object sender, EventArgs e)
        {

        }

        // Creates a resized square profile picture
        private Bitmap CreateAvatarImage(
            byte[] profilePicture, int avatarSize)
        {
            avatarSize = Math.Max(1, avatarSize);

            using MemoryStream imageStream =
                new MemoryStream(profilePicture);

            using Image profileImage =
                Image.FromStream(imageStream);

            // Crop the profile picture into a square
            int imageSize = Math.Min(
                profileImage.Width, profileImage.Height);

            Rectangle cropArea = new Rectangle(
                (profileImage.Width - imageSize) / 2,
                (profileImage.Height - imageSize) / 2,
                imageSize,
                imageSize);

            Bitmap resizedImage = new Bitmap(avatarSize, avatarSize);

            try
            {
                using Graphics graphics =
                    Graphics.FromImage(resizedImage);

                graphics.InterpolationMode =
                    InterpolationMode.HighQualityBicubic;

                graphics.DrawImage(
                    profileImage,
                    new Rectangle(0, 0, avatarSize, avatarSize),
                    cropArea,
                    GraphicsUnit.Pixel);

                return resizedImage;
            }
            catch
            {
                resizedImage.Dispose();
                throw;
            }
        }

        // Displays the profile picture or the user's initials
        private void UpdateChatAvatar(string name, byte[]? profilePicture)
        {
            pictureBoxChatAvatar.Image?.Dispose();
            pictureBoxChatAvatar.Image = null;

            if (profilePicture != null && profilePicture.Length > 0)
            {
                try
                {
                    // Create a resized profile picture for the chat header
                    pictureBoxChatAvatar.Image = CreateAvatarImage(
                        profilePicture,
                        Math.Max(
                            pictureBoxChatAvatar.Width,
                            pictureBoxChatAvatar.Height));

                    pictureBoxChatAvatar.SizeMode = PictureBoxSizeMode.StretchImage;

                    pictureBoxChatAvatar.Visible = true;
                    labelChatAvatarLetter.Visible = false;

                    pictureBoxChatAvatar.BringToFront();

                    using GraphicsPath path = new GraphicsPath();

                    path.AddEllipse(
                        0,
                        0,
                        pictureBoxChatAvatar.Width,
                        pictureBoxChatAvatar.Height);

                    pictureBoxChatAvatar.Region = new Region(path);

                    return;
                }
                catch (ArgumentException)
                {
                    // Use initials if the profile picture is invalid
                }
            }

            // Display initials if no profile picture is available
            labelChatAvatarLetter.Text = GetInitials(name);
            labelChatAvatarLetter.Visible = true;
            pictureBoxChatAvatar.Visible = false;

            labelChatAvatarLetter.BringToFront();
        }

        // Displays the profile picture instead of initials when available
        private void SetAvatarProfilePicture(
            Label avatarLabel, byte[]? profilePicture)
        {
            // Keep the initials if no profile picture is available
            if (profilePicture == null || profilePicture.Length == 0)
                return;

            try
            {
                // Create a resized profile picture for the conversation card
                avatarLabel.BackgroundImage = CreateAvatarImage(
                    profilePicture,
                    Math.Max(avatarLabel.Width, avatarLabel.Height));

                avatarLabel.BackgroundImageLayout = ImageLayout.Stretch;

                // Remove the initials when displaying a profile picture
                avatarLabel.Text = "";

                // Release the image when the avatar is disposed
                avatarLabel.Disposed += (sender, e) =>
                {
                    avatarLabel.BackgroundImage?.Dispose();
                };
            }
            catch (ArgumentException)
            {
                // Keep the initials if the profile picture is invalid
            }
        }

        // Opens the emoji picker above the emoji button
        private void roundedButtonEmoji_Click(object sender, EventArgs e)
        {
            if (isSendingMessage || isFormClosing || IsDisposed)
                return;

            // Prevents the emoji picker from reopening immediately after closing
            if ((DateTime.Now - emojiMenuClosedAt).TotalMilliseconds < 250)
                return;

            if (emojiMenu == null || emojiMenu.IsDisposed)
            {
                emojiMenu = CreateEmojiPicker();
            }

            emojiMenu.Show(
                roundedButtonEmoji,
                new Point(0, -(int)(6 * DeviceDpi / 96f)),
                ToolStripDropDownDirection.AboveRight);
        }

        // Creates a scrollable grid of selectable emojis
        private ToolStripDropDown CreateEmojiPicker()
        {
            string[] emojis =
            {
                "😀", "😁", "😂", "🤣", "😊", "😇", "🙂", "😉",
                "😍", "🥰", "😘", "😋", "😜", "🤗", "🤩", "😎",
                "🤔", "😏", "😅", "😳", "🥺", "😢", "😭", "😴",
                "😆", "😄", "😃", "🥳", "😌", "🙄", "😬", "🤭",
                "❤️", "💕", "💖", "💘", "💋", "🌹", "🔥", "✨",
                "🧡", "💛", "💚", "💙", "💜", "🖤", "💔", "💞",
                "👍", "👏", "🙏", "👋", "🙈", "🎉", "☕", "🍕",
                "🌟", "💫", "⚡", "🎆", "🎇", "🎈", "🎁", "🎊",
                "👫", "💑", "💏", "👭", "👬", "🤝", "💃", "🕺",
                "🌸", "🌺", "🌻", "🌷", "🌼", "🌳", "🌴", "🍀",
                "🌙", "⭐", "🌈", "☀️", "🌤️", "⛅", "☁️", "🌧️",
                "⛈️", "❄️", "☔", "🌊", "🎂", "🍰", "🧁", "🍫",
                "🐶", "🐱", "🐰", "🦊", "🐻", "🐼", "🦋", "🦄",
                "🐕", "🐈", "🐹", "🐨", "🐯", "🦁", "🐸", "🐧",
                "🐥", "🐠", "🐬", "🐳", "🐍", "🐢", "🐝", "🐞",
                "🍩", "🍪", "🍦", "🍨", "🍭", "🍬", "🍮", "🍯",
                "🍓", "🍒", "🍉", "🍑", "🍌", "🍇", "🍍", "🍎",
                "🍔", "🍟", "🌮", "🍣", "🍜", "🍝", "🥗", "🍿"
            };

            int columns = 8;
            int rows = (emojis.Length + columns - 1) / columns;
            int visibleRows = 6;

            int cellSize = (int)(40 * DeviceDpi / 96f);
            int gap = (int)(8 * DeviceDpi / 96f);

            RoundedPanel pickerPanel = new RoundedPanel();
            pickerPanel.BackColor = Color.White;
            pickerPanel.BorderColor = cardBorder;
            pickerPanel.CornerRadius = 12;
            pickerPanel.Size = new Size(
                cellSize * columns + SystemInformation.VerticalScrollBarWidth + gap * 2,
                cellSize * visibleRows + gap * 2);

            Panel emojiGrid = new Panel();
            emojiGrid.AutoScroll = true;
            emojiGrid.BackColor = Color.White;
            emojiGrid.Bounds = new Rectangle(gap, gap,
                cellSize * columns + SystemInformation.VerticalScrollBarWidth,
                cellSize * visibleRows);
            pickerPanel.Controls.Add(emojiGrid);

            // Creates a clickable label for each emoji
            for (int index = 0; index < emojis.Length; index++)
            {
                string emoji = emojis[index];

                Label emojiLabel = new Label();
                emojiLabel.AutoSize = false;
                emojiLabel.Size = new Size(cellSize, cellSize);
                emojiLabel.Location = new Point((index % columns) * cellSize, (index / columns) * cellSize);
                emojiLabel.Font = new Font("Segoe UI Emoji", 14F);
                emojiLabel.TextAlign = ContentAlignment.MiddleCenter;
                emojiLabel.BackColor = Color.White;
                emojiLabel.Cursor = Cursors.Hand;
                emojiLabel.Text = emoji;
                MakeRoundedCorners(emojiLabel, (int)(16 * DeviceDpi / 96f));

                emojiLabel.MouseEnter += (sender, e) => emojiLabel.BackColor = paleRose;
                emojiLabel.MouseLeave += (sender, e) => emojiLabel.BackColor = Color.White;
                emojiLabel.Click += (sender, e) =>
                {
                    if (isSendingMessage ||
                        isFormClosing ||
                        IsDisposed ||
                        textBoxMessage.IsDisposed)
                    {
                        return;
                    }
                    // Inserts the selected emoji into the message field
                    textBoxMessage.SelectedText = emoji;
                };

                emojiGrid.Controls.Add(emojiLabel);
            }

            ToolStripControlHost pickerHost = new ToolStripControlHost(pickerPanel);
            pickerHost.AutoSize = false;
            pickerHost.Margin = Padding.Empty;
            pickerHost.Padding = Padding.Empty;
            pickerHost.Size = pickerPanel.Size;

            ToolStripDropDown picker = new ToolStripDropDown();
            picker.Padding = Padding.Empty;
            picker.DropShadowEnabled = false;
            picker.BackColor = Color.White;
            picker.Items.Add(pickerHost);

            picker.Opened += (sender, e) =>
            {
                using (GraphicsPath pickerPath = RoundedPanel.CreateRoundedPath(
                    new Rectangle(0, 0, picker.Width, picker.Height), 12))
                {
                    picker.Region = new Region(pickerPath);
                }

                roundedButtonEmoji.BackColor = paleRose;
            };

            // Restores the emoji button colour and returns focus to the message field
            picker.Closed += (sender, e) =>
            {
                emojiMenuClosedAt = DateTime.Now;
                roundedButtonEmoji.BackColor = Color.White;

                if (!textBoxMessage.IsDisposed)
                {
                    textBoxMessage.Focus();
                }
            };

            return picker;
        }

        // Displays the empty chat panel when no conversation is selected
        private void ShowEmptyChat(bool isEmpty)
        {
            panelEmptyChat.Visible = isEmpty;
            panelChatHeader.Visible = !isEmpty;
            flowLayoutPanelMessages.Visible = !isEmpty;
            panelSend.Visible = !isEmpty;

            if (isEmpty)
            {
                panelEmptyChat.BringToFront();
                CenterEmptyState();
            }
        }

        // Centres the icon, title and subtitle within the empty chat panel
        private void CenterEmptyState()
        {
            int gap = (int)(10 * DeviceDpi / 96f);
            int centre = panelEmptyChat.ClientSize.Width / 2;

            using (GraphicsPath circlePath = new GraphicsPath())
            {
                circlePath.AddEllipse(0, 0, labelEmptyIcon.Width, labelEmptyIcon.Height);
                labelEmptyIcon.Region = new Region(circlePath);
            }

            labelEmptySubtitle.Width = Math.Min((int)(320 * DeviceDpi / 96f),
                Math.Max(1, panelEmptyChat.ClientSize.Width - gap * 4));
            labelEmptySubtitle.Height = labelEmptySubtitle.GetPreferredSize(
                new Size(labelEmptySubtitle.Width, 0)).Height;

            int totalHeight = labelEmptyIcon.Height + gap * 2 + labelEmptyTitle.Height + gap + labelEmptySubtitle.Height;
            int top = Math.Max(gap, (panelEmptyChat.ClientSize.Height - totalHeight) / 2);

            labelEmptyIcon.Location = new Point(centre - labelEmptyIcon.Width / 2, top);
            labelEmptyTitle.Location = new Point(centre - labelEmptyTitle.Width / 2, labelEmptyIcon.Bottom + gap * 2);
            labelEmptySubtitle.Location = new Point(centre - labelEmptySubtitle.Width / 2, labelEmptyTitle.Bottom + gap);
        }

        // Repositions the empty chat content when the panel is resized
        private void panelEmptyChat_Resize(object? sender, EventArgs e)
        {
            CenterEmptyState();
        }

        // Draws a rounded border around incoming message bubbles
        private void IncomingBubble_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Control bubble)
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int radius = Math.Min(18, Math.Min(bubble.Width, bubble.Height));

            using GraphicsPath borderPath = new GraphicsPath();
            borderPath.AddArc(0, 0, radius, radius, 180, 90);
            borderPath.AddArc(bubble.Width - radius - 1, 0, radius, radius, 270, 90);
            borderPath.AddArc(bubble.Width - radius - 1, bubble.Height - radius - 1, radius, radius, 0, 90);
            borderPath.AddArc(0, bubble.Height - radius - 1, radius, radius, 90, 90);
            borderPath.CloseFigure();

            using Pen borderPen = new Pen(Color.FromArgb(234, 220, 225));
            e.Graphics.DrawPath(borderPen, borderPath);
        }

        // Applies rounded corners to the specified card
        private void RoundCard(Control card)
        {
            if (card.Width <= 0 || card.Height <= 0)
                return;

            int radius = (int)(14 * DeviceDpi / 96f);

            using GraphicsPath cardPath = RoundedPanel.CreateRoundedPath(
                new Rectangle(0, 0, card.Width, card.Height), radius);

            card.Region = new Region(cardPath);
        }

        // Draws a rounded border around the specified card
        private void DrawCardBorder(Graphics graphics, Control card)
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int radius = (int)(14 * DeviceDpi / 96f);
            Rectangle borderArea = new Rectangle(card.Left - 1, card.Top - 1, card.Width + 1, card.Height + 1);

            using GraphicsPath borderPath = RoundedPanel.CreateRoundedPath(borderArea, radius);
            using Pen borderPen = new Pen(cardBorder);
            graphics.DrawPath(borderPen, borderPath);
        }

        // Updates the rounded corners of the chat list when resized
        private void flowLayoutPanelChatList_Resize(object? sender, EventArgs e)
        {
            RoundCard(flowLayoutPanelChatList);
            panelChatList.Invalidate();
        }

        // Updates the rounded corners of the conversation panel when resized
        private void panelChatCard_Resize(object? sender, EventArgs e)
        {
            RoundCard(panelChatCard);
            panelChat.Invalidate();
        }

        // Draws the border around the chat list
        private void panelChatList_Paint(object? sender, PaintEventArgs e)
        {
            DrawCardBorder(e.Graphics, flowLayoutPanelChatList);
        }

        // Draws the border around the conversation panel
        private void panelChat_Paint(object? sender, PaintEventArgs e)
        {
            DrawCardBorder(e.Graphics, panelChatCard);
        }
    }
}