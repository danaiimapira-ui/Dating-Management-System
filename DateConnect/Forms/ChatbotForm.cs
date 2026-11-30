using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using DateConnect.Models;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace DateConnect
{
    public partial class ChatbotForm : Form
    {
        private int userID;
        private string userName = "";

        private Dictionary<string, string> keywordTopics = new Dictionary<string, string>();

        private Dictionary<string, string> topicAnswers = new Dictionary<string, string>();

        private Dictionary<string, List<string>> topicGroups = new Dictionary<string, List<string>>();

        private Dictionary<string, string> topicLabels = new Dictionary<string, string>();
        private Dictionary<string, string> interestDateIdeas = new Dictionary<string, string>();

        private string waitingForUsername = "";
        private string apiKey = "";
        private const string GeminiModel = "gemini-3.5-flash-lite";
        private static readonly HttpClient httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        private string aiError = "";
        private bool saveMessages = false;
        private Queue<KeyValuePair<string, string>> conversationMemory = new Queue<KeyValuePair<string, string>>();
        private const int MemorySize = 10;
        private Panel? chatBottomSpace;
        public ChatbotForm(int userID)
        {
            InitializeComponent();
            this.userID = userID;
            chatScrollBar.Attach(flowLayoutPanelChat);
            panelChatClip_Resize(null, EventArgs.Empty);
            LoadUserName();
            SetUpAnswers();
            SetUpInterestDateIdeas();
            SetUpQuickButtons();
            LoadApiKey();

            int loadedMessages = LoadChatHistory();

            if (loadedMessages > 0)
            {
                AddBubble("Welcome back, " + userName + "! ♥ What can I help you with today?", "cupid", "");
            }
            else
            {
                AddBubble("Hi " + userName + "! I'm Cupid ♥ How can I help you today? " +
                          "Pick a button above or type a question.", "cupid", "");
            }

            saveMessages = true;
            this.Shown += ChatbotForm_Shown;
        }

        private void LoadUserName()
        {
            try
            {
                DatabaseManager db = new DatabaseManager();
                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT Name FROM Profiles WHERE UserID = @UserID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userID);
                        object result = command.ExecuteScalar();

                        if (result != null)
                        {
                            userName = result.ToString() ?? "";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load your name: " + ex.Message);
            }
        }

        private void AddBubble(string text, string bubbleType, string answerSource)
        {
            Label bubble = new RoundedLabel();
            bubble.Text = text;
            bubble.Font = new Font("Segoe UI", 10.8F);
            bubble.AutoSize = true;
            bubble.Padding = new Padding(16, 10, 16, 10);
            bubble.Tag = bubbleType;

            if (bubbleType == "user")
            {
                bubble.BackColor = Color.FromArgb(139, 30, 63);
                bubble.ForeColor = Color.White;
            }
            else if (bubbleType == "error")
            {
                bubble.BackColor = Color.FromArgb(252, 235, 235);
                bubble.ForeColor = Color.FromArgb(163, 45, 45);
            }
            else
            {
                bubble.BackColor = Color.FromArgb(248, 226, 232);
                bubble.ForeColor = Color.FromArgb(60, 30, 40);
            }

            flowLayoutPanelChat.Controls.Add(bubble);
            PositionBubble(bubble);

            if (answerSource != "")
            {
                Label sourceLabel = new Label();
                sourceLabel.Text = answerSource;
                sourceLabel.Font = new Font("Segoe UI", 8.4F);
                sourceLabel.ForeColor = Color.FromArgb(150, 110, 125);
                sourceLabel.AutoSize = true;
                sourceLabel.Margin = new Padding(10, 2, 3, 8);
                sourceLabel.Tag = "source";
                flowLayoutPanelChat.Controls.Add(sourceLabel);
            }


            ScrollToBottom();

            if (saveMessages && (bubbleType == "user" || bubbleType == "cupid"))
            {
                SaveChatMessage(text, bubbleType, answerSource);
            }
        }

        private void SaveChatMessage(string text, string messageType, string answerSource)
        {
            try
            {
                DatabaseManager db = new DatabaseManager();
                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"INSERT INTO ChatbotMessages (MessageText, MessageType, AnswerSource, UserID)
                                     VALUES (@MessageText, @MessageType, @AnswerSource, @UserID)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@MessageText", text);
                        command.Parameters.AddWithValue("@MessageType", messageType);
                        command.Parameters.AddWithValue("@AnswerSource", answerSource);
                        command.Parameters.AddWithValue("@UserID", userID);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Could not save chat message: " + ex.Message);
            }
        }

        private int LoadChatHistory()
        {
            int messageCount = 0;

            try
            {
                DatabaseManager db = new DatabaseManager();
                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT MessageText, MessageType, AnswerSource
                                     FROM (SELECT TOP 50 ChatbotMessageID, MessageText, MessageType, AnswerSource
                                           FROM ChatbotMessages
                                           WHERE UserID = @UserID
                                           ORDER BY ChatbotMessageID DESC) AS LastMessages
                                     ORDER BY ChatbotMessageID ASC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string text = reader["MessageText"].ToString() ?? "";
                                string messageType = reader["MessageType"].ToString() ?? "";
                                string answerSource = reader["AnswerSource"].ToString() ?? "";

                                AddBubble(text, messageType, answerSource);
                                messageCount++;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Could not load chat history: " + ex.Message);
            }

            return messageCount;
        }

        private void ScrollToBottom()
        {
            KeepSpaceAtBottom();
            flowLayoutPanelChat.PerformLayout();
            flowLayoutPanelChat.AutoScrollPosition = new Point(0, flowLayoutPanelChat.DisplayRectangle.Height);

            if (IsHandleCreated)
            {
                BeginInvoke(new Action(ScrollToBottomAgain));
            }
        }

        private void KeepSpaceAtBottom()
        {
            if (chatBottomSpace == null || chatBottomSpace.IsDisposed)
            {
                chatBottomSpace = new Panel();
                chatBottomSpace.Size = new Size(10, 30);
                chatBottomSpace.Margin = new Padding(0);
                chatBottomSpace.BackColor = flowLayoutPanelChat.BackColor;
            }

            flowLayoutPanelChat.Controls.Add(chatBottomSpace);
        }

        private void ScrollToBottomAgain()
        {
            flowLayoutPanelChat.AutoScrollPosition = new Point(0, flowLayoutPanelChat.DisplayRectangle.Height);
            chatScrollBar.Invalidate();
        }

        private void panelChatClip_Resize(object? sender, EventArgs e)
        {
            flowLayoutPanelChat.Location = new Point(0, 0);
            flowLayoutPanelChat.Size = new Size(panelChatClip.ClientSize.Width + SystemInformation.VerticalScrollBarWidth,
                                                panelChatClip.ClientSize.Height);
        }

        private void ChatbotForm_Shown(object? sender, EventArgs e)
        {
            ScrollToBottom();
        }

        private void PositionBubble(Label bubble)
        {
            int maximumWidth = panelChatClip.ClientSize.Width * 65 / 100;
            bubble.MaximumSize = new Size(maximumWidth, 0);

            if (bubble.Tag != null && bubble.Tag.ToString() == "user")
            {
                int leftGap = panelChatClip.ClientSize.Width - bubble.Width - 40;
                bubble.Margin = new Padding(Math.Max(3, leftGap), 6, 3, 6);
            }
            else
            {
                bubble.Margin = new Padding(3, 6, 3, 2);
            }
        }

        private void buttonGoBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void roundedPanelMessage_Click(object sender, EventArgs e)
        {
            textBoxMessage.Focus();
        }

        private void textBoxMessage_Enter(object sender, EventArgs e)
        {
            roundedPanelMessage.BorderColor = Color.FromArgb(139, 30, 63);
        }

        private void textBoxMessage_Leave(object sender, EventArgs e)
        {
            roundedPanelMessage.BorderColor = Color.FromArgb(223, 197, 204);
        }

        private void LoadApiKey()
        {
            string envPath = Path.Combine(AppContext.BaseDirectory, ".env");

            if (!File.Exists(envPath))
            {
                return;
            }

            foreach (string line in File.ReadAllLines(envPath))
            {
                if (line.StartsWith("GEMINI_API_KEY="))
                {
                    apiKey = line.Substring("GEMINI_API_KEY=".Length).Trim();
                }
            }
        }

        private void SetStatus(bool isOnline)
        {
            if (isOnline)
            {
                labelStatus.Text = "● Online";
                labelStatus.ForeColor = Color.FromArgb(170, 235, 200);
            }
            else
            {
                labelStatus.Text = "● Offline Mode";
                labelStatus.ForeColor = Color.FromArgb(240, 200, 212);
            }
        }

        private async Task AnswerWithAi(string question)
        {
            textBoxMessage.Enabled = false;
            buttonSend.Enabled = false;

            AddBubble("Cupid is typing...", "typing", "");

            Control typingBubble = flowLayoutPanelChat.Controls[flowLayoutPanelChat.Controls.Count - 2];

            string answer = await AskGemini(question);

            if (answer == "")
            {
                answer = await AskGemini(question);
            }

            flowLayoutPanelChat.Controls.Remove(typingBubble);
            typingBubble.Dispose();

            if (answer != "")
            {
                SetStatus(true);
                AddBubble(answer, "cupid", "✨ Answered by Cupid");
                RememberMessage("user", question);
                RememberMessage("model", answer);
            }
            else
            {
                SetStatus(false);
                HandleTopic(FindTopic(question));
            }

            textBoxMessage.Enabled = true;
            buttonSend.Enabled = true;
            textBoxMessage.Focus();
        }

        private void RememberMessage(string role, string text)
        {
            conversationMemory.Enqueue(new KeyValuePair<string, string>(role, text));

            while (conversationMemory.Count > MemorySize)
            {
                conversationMemory.Dequeue();
            }
        }

        private async Task<string> AskGemini(string question)
        {
            string instructions = "You are Cupid, a friendly dating assistant inside the DateConnect dating app. " +
                                  "Answer with as many short bullet points starting with • as the question needs, but no more than 8. " +
                                  "Use plain text only, no markdown and no asterisks. " +
                                  "Keep advice kind, respectful and safe. " +
                                  "If the question is not about dating, relationships or using the app, " +
                                  "politely say you can only help with those topics.";

            List<object> contents = new List<object>();

            foreach (KeyValuePair<string, string> message in conversationMemory)
            {
                contents.Add(new { role = message.Key, parts = new[] { new { text = message.Value } } });
            }

            contents.Add(new { role = "user", parts = new[] { new { text = question } } });

            object requestBody = new
            {
                system_instruction = new { parts = new[] { new { text = instructions } } },
                contents = contents
            };

            string url = "https://generativelanguage.googleapis.com/v1beta/models/" + GeminiModel + ":generateContent";

            try
            {
                using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, url))
                {
                    request.Headers.Add("x-goog-api-key", apiKey);
                    request.Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

                    using (HttpResponseMessage response = await httpClient.SendAsync(request))
                    {
                        if (!response.IsSuccessStatusCode)
                        {
                            aiError = (int)response.StatusCode + " " + response.ReasonPhrase;
                            return "";
                        }

                        string responseText = await response.Content.ReadAsStringAsync();

                        using (JsonDocument document = JsonDocument.Parse(responseText))
                        {
                            JsonElement parts = document.RootElement
                                .GetProperty("candidates")[0]
                                .GetProperty("content")
                                .GetProperty("parts");

                            string answer = "";

                            foreach (JsonElement part in parts.EnumerateArray())
                            {
                                if (part.TryGetProperty("text", out JsonElement textElement))
                                {
                                    answer += textElement.GetString();
                                }
                            }

                            return answer.Replace("**", "").Trim();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                aiError = ex.Message;
                return "";
            }
        }

        private void flowLayoutPanelChat_Resize(object sender, EventArgs e)
        {
            foreach (Control control in flowLayoutPanelChat.Controls)
            {
                if (control is Label bubble && bubble.Tag != null && bubble.Tag.ToString() != "source")
                {
                    PositionBubble(bubble);
                }
                else if (control is FlowLayoutPanel choicePanel)
                {
                    choicePanel.MaximumSize = new Size(panelChatClip.ClientSize.Width * 80 / 100, 0);
                }
            }

            ScrollToBottom();
        }

        private async void buttonSend_Click(object sender, EventArgs e)
        {
            string question = textBoxMessage.Text.Trim();

            if (question == "")
            {
                return;
            }

            AddBubble(question, "user", "");
            textBoxMessage.Clear();

            if (waitingForUsername != "")
            {
                AnswerAboutOtherUser(question);
                return;
            }

            string topic = FindTopic(question);

            bool needsDatabase = topic == "match" || topic == "theirprofile" ||
                                 topic == "ideasforus" || topic == "profile";

            if (apiKey != "" && !needsDatabase)
            {
                await AnswerWithAi(question);
            }
            else
            {
                HandleTopic(topic);
            }
        }

        private void SetUpAnswers()
        {
            keywordTopics.Add("no match", "nomatches");
            keywordTopics.Add("not getting match", "nomatches");
            keywordTopics.Add("no one likes", "nomatches");
            keywordTopics.Add("nobody likes", "nomatches");

            keywordTopics.Add("first message", "firstmessages");
            keywordTopics.Add("icebreaker", "icebreakers");
            keywordTopics.Add("fun question", "funstarters");
            keywordTopics.Add("funny", "funstarters");
            keywordTopics.Add("romantic", "romantic");
            keywordTopics.Add("flirt", "flirty");
            keywordTopics.Add("deep question", "deepquestions");
            keywordTopics.Add("start a conversation", "starters");
            keywordTopics.Add("what to say", "starters");
            keywordTopics.Add("conversation", "starters");

            keywordTopics.Add("cheap", "cheapdates");
            keywordTopics.Add("free date", "cheapdates");
            keywordTopics.Add("outdoor", "outdoordates");
            keywordTopics.Add("indoor", "indoordates");
            keywordTopics.Add("rain", "indoordates");
            keywordTopics.Add("restaurant", "fooddates");
            keywordTopics.Add("dinner", "fooddates");
            keywordTopics.Add("food", "fooddates");
            keywordTopics.Add("creative", "creativedates");
            keywordTopics.Add("mauritius", "mauritiusdates");
            keywordTopics.Add("port louis", "mauritiusdates");
            keywordTopics.Add("date idea", "dateideas");
            keywordTopics.Add("where should", "dateideas");
            keywordTopics.Add("activity", "dateideas");

            keywordTopics.Add("first date", "firstdate");
            keywordTopics.Add("nervous", "firstdate");
            keywordTopics.Add("confiden", "confidence");
            keywordTopics.Add("shy", "confidence");
            keywordTopics.Add("communicat", "communication");
            keywordTopics.Add("etiquette", "etiquette");
            keywordTopics.Add("polite", "etiquette");
            keywordTopics.Add("ghost", "etiquette");
            keywordTopics.Add("compatib", "compatibility");
            keywordTopics.Add("green flag", "greenflags");
            keywordTopics.Add("long distance", "longdistance");
            keywordTopics.Add("long-distance", "longdistance");
            keywordTopics.Add("reject", "rejection");
            keywordTopics.Add("breaking up", "breakup");
            keywordTopics.Add("break up", "breakup");
            keywordTopics.Add("breakup", "breakup");
            keywordTopics.Add("broke up", "breakup");

            keywordTopics.Add("red flag", "redflags");
            keywordTopics.Add("privacy", "privacy");
            keywordTopics.Add("personal information", "privacy");
            keywordTopics.Add("address", "privacy");
            keywordTopics.Add("boundar", "boundaries");
            keywordTopics.Add("consent", "boundaries");
            keywordTopics.Add("pressure", "boundaries");
            keywordTopics.Add("safety", "safety");
            keywordTopics.Add("safe", "safetybasics");
            keywordTopics.Add("scam", "safetybasics");
            keywordTopics.Add("money", "safetybasics");
            keywordTopics.Add("meet", "safetybasics");

            keywordTopics.Add("match", "match");
            keywordTopics.Add("bio", "profile");
            keywordTopics.Add("profile", "profile");
            keywordTopics.Add("interest", "profile");
            keywordTopics.Add("advice", "advice");
            keywordTopics.Add("tip", "advice");
            keywordTopics.Add("relationship", "advice");
            keywordTopics.Add("password", "apphelp");
            keywordTopics.Add("delete", "apphelp");
            keywordTopics.Add("photo", "apphelp");
            keywordTopics.Add("picture", "apphelp");
            keywordTopics.Add("message", "apphelp");
            keywordTopics.Add("register", "apphelp");
            keywordTopics.Add("account", "apphelp");

            topicLabels.Add("firstdate", "First date tips");
            topicLabels.Add("confidence", "Confidence");
            topicLabels.Add("communication", "Communication");
            topicLabels.Add("etiquette", "Online etiquette");
            topicLabels.Add("compatibility", "Compatibility");
            topicLabels.Add("greenflags", "Green flags 💚");
            topicLabels.Add("longdistance", "Long-distance");
            topicLabels.Add("rejection", "Rejection");
            topicLabels.Add("breakup", "Breaking up");

            topicLabels.Add("safetybasics", "Safety basics");
            topicLabels.Add("redflags", "Red flags 🚩");
            topicLabels.Add("privacy", "Privacy");
            topicLabels.Add("boundaries", "Boundaries");

            topicLabels.Add("firstmessages", "First messages 👋");
            topicLabels.Add("icebreakers", "Icebreaker questions");
            topicLabels.Add("funstarters", "Fun & playful 😄");
            topicLabels.Add("romantic", "Romantic 🌹");
            topicLabels.Add("flirty", "Flirty 😉");
            topicLabels.Add("deepquestions", "Deep questions 💭");
            topicLabels.Add("theirprofile", "Based on their profile ♥");

            topicLabels.Add("cheapdates", "Cheap or free 💸");
            topicLabels.Add("outdoordates", "Outdoor 🌳");
            topicLabels.Add("indoordates", "Indoor / rainy day ☔");
            topicLabels.Add("fooddates", "Food & drinks 🍰");
            topicLabels.Add("creativedates", "Fun & creative 🎨");
            topicLabels.Add("mauritiusdates", "Ideas in Mauritius 🌴");
            topicLabels.Add("ideasforus", "Ideas for us ♥");

            topicGroups.Add("advice", new List<string> { "firstdate", "confidence", "communication",
                "etiquette", "compatibility", "greenflags", "longdistance", "rejection", "breakup" });

            topicGroups.Add("safety", new List<string> { "safetybasics", "redflags", "privacy", "boundaries" });

            topicGroups.Add("starters", new List<string> { "firstmessages", "icebreakers", "funstarters",
                "romantic", "flirty", "deepquestions", "theirprofile" });

            topicGroups.Add("dateideas", new List<string> { "cheapdates", "outdoordates", "indoordates",
                "fooddates", "creativedates", "mauritiusdates", "ideasforus" });

            topicAnswers.Add("advice", "What would you like advice about?");
            topicAnswers.Add("safety", "Which safety topic can I help with?");
            topicAnswers.Add("starters", "What kind of conversation starter would you like?");
            topicAnswers.Add("dateideas", "What kind of date are you thinking of?");

            // Dating advice
            topicAnswers.Add("firstdate",
                "First date tips:\n" +
                "• Pick a relaxed place like a café or a walk, not a long dinner.\n" +
                "• Plan how you will get there and home.\n" +
                "• Feeling nervous is normal, and they probably are too!\n" +
                "• Ask questions and listen, it takes the pressure off you.");

            topicAnswers.Add("confidence",
                "Feeling more confident:\n" +
                "• Remember you have things worth sharing.\n" +
                "• Focus on getting to know them, not on impressing them.\n" +
                "• Wear something comfortable that feels like you.\n" +
                "• A smile and eye contact go a long way.");

            topicAnswers.Add("communication",
                "Communication tips:\n" +
                "• Ask open questions that need more than a yes or no.\n" +
                "• Reply to what they actually said so they feel heard.\n" +
                "• Share a little about yourself too, so it's not an interview.\n" +
                "• Be honest about what you are looking for.");

            topicAnswers.Add("etiquette",
                "Online dating etiquette:\n" +
                "• Reply within a reasonable time, or let them know you're busy.\n" +
                "• If you're not interested, a kind short message is better than ghosting.\n" +
                "• Keep messages respectful and avoid pushy questions.\n" +
                "• Don't send the same copy-paste message to everyone.");

            topicAnswers.Add("compatibility",
                "Compatibility is more than shared hobbies:\n" +
                "• Do you want similar things in the future?\n" +
                "• Do you share important values like honesty and family?\n" +
                "• How do you both handle disagreements?\n" +
                "• Do you feel relaxed and yourself around them?");

            topicAnswers.Add("greenflags",
                "Green flags 💚 to look for:\n" +
                "• They respect your boundaries and your time.\n" +
                "• They are honest and consistent in what they say.\n" +
                "• They ask about you and remember what you told them.\n" +
                "• You feel safe and comfortable with them.");

            topicAnswers.Add("longdistance",
                "Making long-distance work:\n" +
                "• Agree on how often you will talk or call.\n" +
                "• Plan your next visit so you have something to look forward to.\n" +
                "• Try online dates like watching the same film together.\n" +
                "• Trust and honesty matter even more when you're apart.");

            topicAnswers.Add("rejection",
                "Handling rejection:\n" +
                "• It's not a judgement of your worth, just not the right match.\n" +
                "• Reply kindly, or simply let it go.\n" +
                "• Don't keep messaging someone who said no.\n" +
                "• Take a break if you need one, then try again.");

            topicAnswers.Add("breakup",
                "Breaking up respectfully:\n" +
                "• Be honest but kind, and explain briefly.\n" +
                "• Tell them directly instead of disappearing.\n" +
                "• Give each other space afterwards.\n" +
                "• Take time to look after yourself.");

            // Safety
            topicAnswers.Add("safetybasics",
                "Stay safe while dating:\n" +
                "• Meet in a busy public place for the first few dates.\n" +
                "• Tell a friend where you are going.\n" +
                "• Never send money to someone you have not met.\n" +
                "• If someone makes you feel uncomfortable, end the conversation or block them.");

            topicAnswers.Add("redflags",
                "Red flags 🚩 to watch out for:\n" +
                "• They ask for money or bank details.\n" +
                "• They pressure you to meet somewhere private.\n" +
                "• Their story keeps changing.\n" +
                "• They get angry or upset when you say no.");

            topicAnswers.Add("privacy",
                "Protecting your privacy on DateConnect:\n" +
                "• Don't share your home address, workplace or bank details.\n" +
                "• Use photos that don't show where you live.\n" +
                "• Keep chatting inside the app until you trust someone.\n" +
                "• Use a strong password and never share it.");

            topicAnswers.Add("boundaries",
                "Healthy boundaries:\n" +
                "• You can say no at any time, and so can they.\n" +
                "• Consent must be clear, and it can be changed.\n" +
                "• You never owe anyone a date, a photo or a reply.\n" +
                "• Someone who respects you will respect your limits.");

            // Conversation starters
            topicAnswers.Add("firstmessages",
                "First messages you could try:\n" +
                "• \"Hi! I saw you like travelling, where was your favourite trip?\"\n" +
                "• \"Your bio made me smile, what's the story behind it?\"\n" +
                "• \"Hi! What's the best thing that happened to you this week?\"");

            topicAnswers.Add("icebreakers",
                "Icebreaker questions:\n" +
                "• \"If you could live anywhere, where would it be?\"\n" +
                "• \"What's a hobby you'd love to try?\"\n" +
                "• \"What's your favourite way to spend a Sunday?\"");

            topicAnswers.Add("funstarters",
                "Fun and playful questions:\n" +
                "• \"Pineapple on pizza: yes or no?\"\n" +
                "• \"If you were a dessert, what would you be?\"\n" +
                "• \"What's the most random skill you have?\"");

            topicAnswers.Add("romantic",
                "Romantic conversation starters:\n" +
                "• \"What does your perfect day look like?\"\n" +
                "• \"What's the sweetest thing someone has done for you?\"\n" +
                "• \"Do you believe in love at first sight?\"");

            topicAnswers.Add("flirty",
                "Playful, respectful flirty lines:\n" +
                "• \"Your smile in your photo made my day.\"\n" +
                "• \"I was going to play it cool, but I really wanted to say hi.\"\n" +
                "• \"Are you always this interesting, or is it just your profile?\"");

            topicAnswers.Add("deepquestions",
                "Deep questions to know someone better:\n" +
                "• \"What's something you're really proud of?\"\n" +
                "• \"What matters most to you in a relationship?\"\n" +
                "• \"What's a dream you haven't told many people?\"");

            topicAnswers.Add("theirprofile",
                "Look at their interests and bio, then ask about one of them:\n" +
                "• \"I saw you like [interest], how did you get into it?\"\n" +
                "• \"Your bio mentions [something], tell me more!\"");

            // Date ideas
            topicAnswers.Add("cheapdates",
                "Cheap or free date ideas 💸:\n" +
                "• A sunset walk on the beach.\n" +
                "• A picnic in the park.\n" +
                "• Visiting a local market.\n" +
                "• A movie night at home.");

            topicAnswers.Add("outdoordates",
                "Outdoor date ideas 🌳:\n" +
                "• A nature hike or garden visit.\n" +
                "• Cycling together.\n" +
                "• A beach day with games.\n" +
                "• Stargazing on a clear night.");

            topicAnswers.Add("indoordates",
                "Indoor or rainy day ideas ☔:\n" +
                "• A board game café.\n" +
                "• Cooking a meal together.\n" +
                "• A museum or aquarium visit.\n" +
                "• A cosy film marathon.");

            topicAnswers.Add("fooddates",
                "Food and drink date ideas 🍰:\n" +
                "• Try a new restaurant or street food.\n" +
                "• A dessert or coffee tasting.\n" +
                "• A cooking or baking class.\n" +
                "• A brunch date.");

            topicAnswers.Add("creativedates",
                "Fun and creative ideas 🎨:\n" +
                "• A painting or pottery class.\n" +
                "• Karaoke night.\n" +
                "• Make a playlist for each other.\n" +
                "• A photography walk around town.");

            topicAnswers.Add("mauritiusdates",
                "Date ideas in Mauritius 🌴:\n" +
                "• A sunset walk at Le Caudan Waterfront.\n" +
                "• A beach picnic at Flic en Flac or Trou aux Biches.\n" +
                "• Visiting the Pamplemousses Botanical Garden.\n" +
                "• A trip to Chamarel and the Seven Coloured Earth.");

            topicAnswers.Add("ideasforus",
                "The best dates use what you both enjoy:\n" +
                "• Look for an interest you share and plan around it.\n" +
                "• If you both love food, try a new restaurant.\n" +
                "• If you both love music, go to a live show.");

            topicAnswers.Add("match",
                "A good match isn't just about having the same interests! ❤️\n" +
                "• Having hobbies in common can make conversations easier.\n" +
                "• Check whether your age preferences match.\n" +
                "• Living nearby can make meeting up more convenient.\n" +
                "• Most importantly, take time to get to know each other.");

            topicAnswers.Add("nomatches",
                "Not getting many matches? Here are a few things to try:\n" +
                "• Add a clear and recent profile picture.\n" +
                "• Write a friendly bio that shows your personality.\n" +
                "• Include interests that you genuinely enjoy.\n" +
                "• Review your preferred age range.\n" +
                "• Give it some time. Finding a good match can take patience.");

            topicAnswers.Add("apphelp",
                "Here is how to use DateConnect:\n" +
                "• Edit your profile: Go to My Profile, then Edit.\n" +
                "• Add a photo: Go to My Profile, then Upload Picture.\n" +
                "• Send a message: Go to Messages, then pick a chat.\n" +
                "• Change your password: Go to Account Settings, then Change Password.\n" +
                "• Delete your account: Go to Account Settings, then Delete Account.");
        }

        private void SetUpQuickButtons()
        {
            buttonDatingAdvice.Tag = "advice";
            buttonImproveProfile.Tag = "profile";
            buttonConversationStarters.Tag = "starters";
            buttonWhyWeMatch.Tag = "match";
            buttonSafetyTips.Tag = "safety";
            buttonAppHelp.Tag = "apphelp";
            buttonDateIdeas.Tag = "dateideas";

            buttonDatingAdvice.Click += QuickButton_Click;
            buttonImproveProfile.Click += QuickButton_Click;
            buttonConversationStarters.Click += QuickButton_Click;
            buttonWhyWeMatch.Click += QuickButton_Click;
            buttonSafetyTips.Click += QuickButton_Click;
            buttonAppHelp.Click += QuickButton_Click;
            buttonDateIdeas.Click += QuickButton_Click;
        }

        private void QuickButton_Click(object? sender, EventArgs e)
        {
            Button clickedButton = (Button)sender!;
            string topic = clickedButton.Tag?.ToString() ?? "";

            waitingForUsername = "";

            AddBubble(clickedButton.Text, "user", "");
            HandleTopic(topic);
        }

        private string FindTopic(string question)
        {
            string questionLower = question.ToLower();

            foreach (KeyValuePair<string, string> pair in keywordTopics)
            {
                if (questionLower.Contains(pair.Key))
                {
                    return pair.Value;
                }
            }

            return "";
        }

        private void HandleTopic(string topic)
        {
            if (topic == "match" || topic == "theirprofile" || topic == "ideasforus")
            {
                waitingForUsername = topic;
                AddBubble("Who are you thinking about? Type their username.", "cupid", "");
            }
            else if (topicGroups.ContainsKey(topic))
            {
                AddBubble(topicAnswers[topic], "cupid", "");
                AddChoiceButtons(topic);
            }
            else if (topic == "profile")
            {
                AddBubble(GetProfileTips(), "cupid", "");
            }
            else if (topicAnswers.ContainsKey(topic))
            {
                AddBubble(topicAnswers[topic], "cupid", "");
            }
            else
            {
                AddBubble("I'm not sure about that one. Try one of the buttons above, " +
                          "or ask me about dating tips, safety, your profile or the app.",
                          "cupid", "");
            }
        }

        private void AddChoiceButtons(string group)
        {
            FlowLayoutPanel choicePanel = new FlowLayoutPanel();
            choicePanel.AutoSize = true;
            choicePanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            choicePanel.WrapContents = true;
            choicePanel.MaximumSize = new Size(panelChatClip.ClientSize.Width * 80 / 100, 0);
            choicePanel.BackColor = flowLayoutPanelChat.BackColor;
            choicePanel.Margin = new Padding(3, 2, 3, 10);

            foreach (string topic in topicGroups[group])
            {
                RoundedButton choiceButton = new RoundedButton();
                choiceButton.Text = topicLabels[topic];
                choiceButton.Tag = topic;
                choiceButton.AutoSize = true;
                choiceButton.Padding = new Padding(10, 4, 10, 4);
                choiceButton.CornerRadius = 16;
                choiceButton.BackColor = Color.White;
                choiceButton.BorderColor = Color.FromArgb(223, 170, 185);
                choiceButton.HoverBackColor = Color.FromArgb(250, 228, 234);
                choiceButton.ForeColor = Color.FromArgb(139, 30, 63);
                choiceButton.Font = new Font("Segoe UI", 9.6F);
                choiceButton.Margin = new Padding(4);
                choiceButton.Click += QuickButton_Click;

                choicePanel.Controls.Add(choiceButton);
            }

            flowLayoutPanelChat.Controls.Add(choicePanel);
            ScrollToBottom();
        }

        private void SetUpInterestDateIdeas()
        {
            interestDateIdeas.Add("music", "Go to a live music night or a concert together.");
            interestDateIdeas.Add("food", "Try a new restaurant or a street food market.");
            interestDateIdeas.Add("cook", "Take a cooking class or cook a meal together.");
            interestDateIdeas.Add("travel", "Plan a day trip somewhere neither of you has been.");
            interestDateIdeas.Add("sport", "Play or watch a sports match together.");
            interestDateIdeas.Add("football", "Watch a football match together.");
            interestDateIdeas.Add("movie", "Have a cinema night and talk about the film after.");
            interestDateIdeas.Add("film", "Have a cinema night and talk about the film after.");
            interestDateIdeas.Add("read", "Visit a bookshop and pick a book for each other.");
            interestDateIdeas.Add("book", "Visit a bookshop and pick a book for each other.");
            interestDateIdeas.Add("art", "Visit an art gallery or try a painting class.");
            interestDateIdeas.Add("danc", "Take a dance class together.");
            interestDateIdeas.Add("hik", "Go on a nature hike.");
            interestDateIdeas.Add("beach", "Spend a relaxed day at the beach.");
            interestDateIdeas.Add("swim", "Go swimming or snorkelling together.");
            interestDateIdeas.Add("game", "Try a board game café.");
            interestDateIdeas.Add("photo", "Go on a photography walk around town.");
            interestDateIdeas.Add("coffee", "Do a coffee tasting at a nice café.");
        }

        private DatingProfile? LoadProfile(int searchUserID, string searchUsername)
        {
            try
            {
                DatabaseManager db = new DatabaseManager();
                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT Profiles.UserID, Profiles.Name, Profiles.Age, Profiles.Location,
                                            Profiles.Interests, Profiles.MinPreferredAge, Profiles.MaxPreferredAge,
                                            UserAccounts.Username
                                     FROM Profiles
                                     JOIN UserAccounts ON Profiles.UserID = UserAccounts.UserID
                                     WHERE UserAccounts.Role = 'User'
                                       AND (UserAccounts.UserID = @UserID OR UserAccounts.Username = @Username)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", searchUserID);
                        command.Parameters.AddWithValue("@Username", searchUsername);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                return null;
                            }

                            DatingProfile profile = new DatingProfile();
                            profile.UserID = (int)reader["UserID"];
                            profile.Name = reader["Name"].ToString() ?? "";
                            profile.Age = (int)reader["Age"];
                            profile.Location = reader["Location"].ToString() ?? "";
                            profile.Interests = reader["Interests"].ToString() ?? "";
                            profile.MinPreferredAge = (int)reader["MinPreferredAge"];
                            profile.MaxPreferredAge = (int)reader["MaxPreferredAge"];
                            profile.Username = reader["Username"].ToString() ?? "";
                            return profile;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AddBubble("Sorry, I couldn't load that profile: " + ex.Message, "error", "");
                return null;
            }
        }

        private List<string> ParseInterests(string interests)
        {
            List<string> interestList = new List<string>();

            foreach (string part in interests.Split(','))
            {
                string trimmed = part.Trim();
                if (trimmed != "")
                {
                    interestList.Add(trimmed);
                }
            }

            return interestList;
        }

        private HashSet<string> GetSharedInterests(DatingProfile me, DatingProfile other)
        {
            HashSet<string> sharedInterests = new HashSet<string>(ParseInterests(me.Interests),
                                                                  StringComparer.OrdinalIgnoreCase);
            sharedInterests.IntersectWith(ParseInterests(other.Interests));
            return sharedInterests;
        }

        private void AnswerAboutOtherUser(string username)
        {
            DatingProfile? me = LoadProfile(userID, "");
            DatingProfile? other = LoadProfile(0, username);

            if (other == null)
            {
                AddBubble("I couldn't find a user called \"" + username + "\". " +
                          "Check the spelling and try again.", "error", "");
                return;
            }

            if (me == null)
            {
                waitingForUsername = "";
                AddBubble("I couldn't find your profile. Try creating it in My Profile first.", "error", "");
                return;
            }

            if (other.UserID == userID)
            {
                AddBubble("That's you! Type the username of the person you're thinking about.", "error", "");
                return;
            }

            string topic = waitingForUsername;
            waitingForUsername = "";

            if (topic == "match")
            {
                AddBubble(ExplainMatch(me, other), "cupid", "");
            }
            else if (topic == "theirprofile")
            {
                AddBubble(GetPersonalStarters(me, other), "cupid", "");
            }
            else
            {
                AddBubble(GetPersonalDateIdeas(me, other), "cupid", "");
            }
        }

        private string ExplainMatch(DatingProfile me, DatingProfile other)
        {
            List<string> reasons = new List<string>();
            HashSet<string> sharedInterests = GetSharedInterests(me, other);

            if (sharedInterests.Count > 0)
            {
                reasons.Add("You both like " + string.Join(", ", sharedInterests) + ".");
            }

            bool otherFitsMe = other.Age >= me.MinPreferredAge && other.Age <= me.MaxPreferredAge;
            bool meFitsOther = me.Age >= other.MinPreferredAge && me.Age <= other.MaxPreferredAge;

            if (otherFitsMe && meFitsOther)
            {
                reasons.Add("Your ages fit each other's preferred range (you're " + me.Age +
                            ", " + other.Name + " is " + other.Age + ").");
            }
            else if (otherFitsMe)
            {
                reasons.Add(other.Name + " is inside your preferred age range.");
            }

            if (me.Location != "" && string.Equals(me.Location, other.Location, StringComparison.OrdinalIgnoreCase))
            {
                reasons.Add("You're both in " + me.Location + ", so meeting up is easy.");
            }

            if (reasons.Count == 0)
            {
                return "You and " + other.Name + " don't have much in common on paper yet, " +
                       "but that's okay! Ask about their interests to find out more.";
            }

            string answer = "Here's why you and " + other.Name + " could be a good match:\n";
            foreach (string reason in reasons)
            {
                answer += "• " + reason + "\n";
            }

            return answer.TrimEnd();
        }

        private string GetPersonalStarters(DatingProfile me, DatingProfile other)
        {
            List<string> starters = new List<string>();
            HashSet<string> sharedInterests = GetSharedInterests(me, other);

            foreach (string interest in sharedInterests)
            {
                if (starters.Count < 3)
                {
                    starters.Add("\"I saw you like " + interest + " too! What got you into it?\"");
                }
            }

            if (starters.Count == 0)
            {
                foreach (string interest in ParseInterests(other.Interests))
                {
                    if (starters.Count < 2)
                    {
                        starters.Add("\"I noticed you like " + interest + ", I'd love to hear more about it!\"");
                    }
                }
            }

            if (other.Location != "")
            {
                starters.Add("\"What's your favourite place in " + other.Location + "?\"");
            }

            if (starters.Count == 0)
            {
                return other.Name + " hasn't added much to their profile yet. Try: " +
                       "\"Hi! What do you love doing on weekends?\"";
            }

            string answer = "Some first messages for " + other.Name + ":\n";
            foreach (string starter in starters)
            {
                answer += "• " + starter + "\n";
            }

            return answer.TrimEnd();
        }

        private string GetPersonalDateIdeas(DatingProfile me, DatingProfile other)
        {
            List<string> ideas = new List<string>();

            List<string> interestsToUse = new List<string>(GetSharedInterests(me, other));
            if (interestsToUse.Count == 0)
            {
                interestsToUse = ParseInterests(other.Interests);
            }

            foreach (string interest in interestsToUse)
            {
                string interestLower = interest.ToLower();

                foreach (KeyValuePair<string, string> pair in interestDateIdeas)
                {
                    if (interestLower.Contains(pair.Key) && !ideas.Contains(pair.Value) && ideas.Count < 3)
                    {
                        ideas.Add(pair.Value);
                    }
                }
            }

            if (ideas.Count == 0)
            {
                ideas.Add("A relaxed coffee date to get to know each other.");
                ideas.Add("A sunset walk followed by ice cream.");
            }

            string answer = "Date ideas for you and " + other.Name + ":\n";
            foreach (string idea in ideas)
            {
                answer += "• " + idea + "\n";
            }

            if (me.Location != "" && string.Equals(me.Location, other.Location, StringComparison.OrdinalIgnoreCase))
            {
                answer += "Since you're both in " + me.Location + ", you won't have far to go!";
            }

            return answer.TrimEnd();
        }

        private string GetProfileTips()
        {
            try
            {
                DatabaseManager db = new DatabaseManager();
                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT Bio, Interests, Location, ProfilePicture
                                     FROM Profiles WHERE UserID = @UserID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                return "I couldn't find your profile. Try creating it in My Profile first.";
                            }

                            string bio = reader["Bio"].ToString() ?? "";
                            string interests = reader["Interests"].ToString() ?? "";
                            string location = reader["Location"].ToString() ?? "";
                            bool hasPicture = reader["ProfilePicture"] != DBNull.Value;

                            int interestCount = 0;
                            foreach (string interest in interests.Split(','))
                            {
                                if (interest.Trim() != "")
                                {
                                    interestCount++;
                                }
                            }

                            List<string> tips = new List<string>();
                            int completeParts = 0;

                            if (bio.Length >= 20) { completeParts++; }
                            else { tips.Add("Write a bio of 2 to 3 friendly sentences about yourself."); }

                            if (interestCount >= 3) { completeParts++; }
                            else { tips.Add("Add at least 3 interests (you have " + interestCount + ")."); }

                            if (hasPicture) { completeParts++; }
                            else { tips.Add("Upload a clear, smiling profile picture."); }

                            if (location != "") { completeParts++; }
                            else { tips.Add("Add your location so people nearby can find you."); }

                            string hint = "\n\nNot getting many matches? Ask me \"why no matches\".";

                            if (tips.Count == 0)
                            {
                                return "Your profile looks great, " + userName + "! All 4 parts are complete. " +
                                       "Keep your bio up to date with new hobbies or recent trips." + hint;
                            }

                            string answer = "Your profile is " + completeParts + " out of 4 complete. To improve it:\n";
                            foreach (string tip in tips)
                            {
                                answer += "• " + tip + "\n";
                            }

                            return answer.TrimEnd() + hint;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return "Sorry, I couldn't check your profile right now: " + ex.Message;
            }
        }

        private void buttonClearChat_Click(object sender, EventArgs e)
        {
            DialogResult choice = MessageBox.Show(
                "Are you sure you want to delete your chat history with Cupid? This cannot be undone.",
                "Clear chat", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (choice != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DatabaseManager db = new DatabaseManager();
                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = "DELETE FROM ChatbotMessages WHERE UserID = @UserID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userID);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not clear your chat: " + ex.Message);
                return;
            }

            flowLayoutPanelChat.SuspendLayout();

            List<Control> oldControls = new List<Control>();
            foreach (Control control in flowLayoutPanelChat.Controls)
            {
                oldControls.Add(control);
            }

            flowLayoutPanelChat.Controls.Clear();

            foreach (Control control in oldControls)
            {
                control.Dispose();
            }

            flowLayoutPanelChat.ResumeLayout();

            waitingForUsername = "";
            conversationMemory.Clear();

            saveMessages = false;
            AddBubble("Chat cleared! ♥ I'm Cupid, how can I help you today?", "cupid", "");
            saveMessages = true;
        }
    }
}