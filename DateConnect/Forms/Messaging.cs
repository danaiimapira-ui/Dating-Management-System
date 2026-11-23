using DateConnect.Database;
using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace DateConnect
{
    public partial class Messaging : Form
    {
        private int userID;
        private DatabaseManager db = new DatabaseManager();
        private int selectedUserID;

        // Initialises the messaging form and configures its controls
        public Messaging(int userID)
        {
            InitializeComponent();
            this.userID = userID;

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
            flowLayoutPanelMessages.HorizontalScroll.Visible = false;
            flowLayoutPanelMessages.HorizontalScroll.Enabled = false;
            flowLayoutPanelMessages.Padding = new Padding(0, 0, 0, 15);

            LoadChatList();

            // Refresh the conversation layout when the window is resized
            this.ResizeEnd += (sender, ev) => RefreshLayoutOnResize();
            this.SizeChanged += (sender, ev) =>
            {
                if (this.WindowState != FormWindowState.Minimized)
                    RefreshLayoutOnResize();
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

            DataTable chatList = db.GetChatList(userID);

            int panelWidth = flowLayoutChats.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 10;
            int pad = (int)(10 * DeviceDpi / 96f);

            foreach (DataRow row in chatList.Rows)
            {
                int unreadCount = Convert.ToInt32(row["UnreadCount"]);
                int otherUserID = Convert.ToInt32(row["UserID"]);
                string contactName = Convert.ToString(row["Name"]) ?? "Unknown";

                Font nameFont = new Font("Segoe UI", 11, FontStyle.Bold);
                Font msgFont = new Font("Segoe UI", 9);

                int nameH = nameFont.Height + 4;
                int msgH = msgFont.Height + 4;

                Panel chatPanel = new Panel();
                chatPanel.Width = panelWidth;
                chatPanel.Height = pad + nameH + msgH + pad;
                chatPanel.BorderStyle = BorderStyle.FixedSingle;
                chatPanel.Margin = new Padding(3);
                chatPanel.Cursor = Cursors.Hand;

                // Calculate the space needed for the unread message badge
                int badge = msgFont.Height + 6;
                int rightEdge = panelWidth - pad - badge;

                Label labelName = new Label();
                labelName.Text = contactName;
                labelName.Font = nameFont;
                labelName.AutoSize = false;
                labelName.AutoEllipsis = true;
                labelName.SetBounds(pad, pad, rightEdge - pad, nameH);

                Label labelMessage = new Label();
                labelMessage.Text = Convert.ToString(row["MessageText"]) ?? "";
                labelMessage.Font = msgFont;
                labelMessage.AutoSize = false;
                labelMessage.AutoEllipsis = true;
                labelMessage.SetBounds(pad, pad + nameH, rightEdge - pad, msgH);

                Label labelUnreadCount = new Label();
                labelUnreadCount.Text = unreadCount > 0 ? unreadCount.ToString() : "";
                labelUnreadCount.AutoSize = false;
                labelUnreadCount.Size = new Size(badge, badge);
                labelUnreadCount.TextAlign = ContentAlignment.MiddleCenter;
                labelUnreadCount.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                labelUnreadCount.ForeColor = Color.White;
                labelUnreadCount.BackColor = Color.DeepPink;
                labelUnreadCount.Location = new Point(panelWidth - pad - badge, (chatPanel.Height - badge) / 2);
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
            db.MarkMessagesAsRead(userID, otherUserID);

            DataTable conversation = db.GetConversation(userID, otherUserID);

            flowLayoutPanelMessages.SuspendLayout();
            flowLayoutPanelMessages.Controls.Clear();

            // Refresh the chat list to update unread message counts
            LoadChatList(); 

            int panelWidth = flowLayoutPanelMessages.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 10;
            DateTime? lastDate = null;

            foreach (DataRow row in conversation.Rows)
            {
                int senderID = Convert.ToInt32(row["SenderID"]);
                bool isRead = Convert.ToBoolean(row["IsRead"]);

                string timeText = Convert.ToDateTime(row["SentAt"]).ToString("hh:mm tt");

                DateTime sent = DateTime.Now;
                bool hasTime = row.Table.Columns.Contains("SentAt") && row["SentAt"] != DBNull.Value;
                if (hasTime)
                    sent = Convert.ToDateTime(row["SentAt"]);

                // Add a date separator when messages are from different days
                if (hasTime && (lastDate == null || lastDate.Value.Date != sent.Date))
                {
                    lastDate = sent.Date;
                    flowLayoutPanelMessages.Controls.Add(CreateDateSeparator(sent.Date, panelWidth));
                }

                Panel messagePanel = new Panel();
                messagePanel.Width = panelWidth;
                messagePanel.Margin = new Padding(0, 2, 0, 2);

                Label timeLabel = new Label();
                timeLabel.AutoSize = true;
                timeLabel.Font = new Font("Segoe UI", 7.5f);
                timeLabel.ForeColor = Color.DimGray;
                timeLabel.Text = hasTime ? sent.ToString("HH:mm") : "";

                // Display delivery and read indicators for the user's own messages
                if (senderID == userID)
                {
                    timeLabel.Text = timeText + (isRead ? "  ✓✓" : "  ✓");
                }
                else
                {
                    timeLabel.Text = timeText;
                }

                timeLabel.ForeColor = senderID == userID && isRead
                    ? Color.DeepSkyBlue
                    : Color.DimGray;

                Size timeSize = timeLabel.PreferredSize;

                int pad = (int)(10 * DeviceDpi / 96f);
                int timeGap = (int)(4 * DeviceDpi / 96f);

                Label messageLabel = new Label();
                messageLabel.AutoSize = false;
                messageLabel.Font = new Font("Segoe UI", 10);
                messageLabel.Padding = new Padding(pad, pad, pad, timeSize.Height + timeGap + 2);
                messageLabel.Text = Convert.ToString(row["MessageText"]) ?? "";

                int maxWidth = Math.Min((int)(300 * DeviceDpi / 96f), panelWidth - 20);
                Size size = messageLabel.GetPreferredSize(new Size(maxWidth, 0));

                size.Width = Math.Max(size.Width, timeSize.Width + pad * 2);
                messageLabel.Size = size;

                // Use different bubble colours to distinguish sent and received messages
                Color bubbleColor = senderID == userID ? Color.LightPink : Color.LightGray;
                messageLabel.BackColor = bubbleColor;
                timeLabel.BackColor = bubbleColor;
                MakeRoundedCorners(messageLabel, 18);

                timeLabel.Location = new Point(
                    size.Width - timeSize.Width - (pad / 2),
                    size.Height - timeSize.Height - (pad / 2));
                messageLabel.Controls.Add(timeLabel);

                int bubbleTop = 5;
                messagePanel.Height = size.Height + 10;

                // Align the user's messages to the right and received messages to the left
                if (senderID == userID)
                    messageLabel.Location = new Point(panelWidth - size.Width - 10, bubbleTop);
                else
                    messageLabel.Location = new Point(10, bubbleTop);

                messagePanel.Controls.Add(messageLabel);
                flowLayoutPanelMessages.Controls.Add(messagePanel);
            }   

            flowLayoutPanelMessages.ResumeLayout(true);
            flowLayoutPanelMessages.PerformLayout();

            // Automatically scroll to the latest message
            if (flowLayoutPanelMessages.Controls.Count > 0)
            {
                flowLayoutPanelMessages.ScrollControlIntoView(
                    flowLayoutPanelMessages.Controls[flowLayoutPanelMessages.Controls.Count - 1]);
            }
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

            // Save the message to the database and refresh the conversation
            db.SendMessage(userID, selectedUserID, messageText);

            textBoxMessage.Clear();

            OpenConversation(selectedUserID, labelChatName.Text);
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
            var path = new System.Drawing.Drawing2D.GraphicsPath();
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
            var path = new System.Drawing.Drawing2D.GraphicsPath();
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
    }
}
