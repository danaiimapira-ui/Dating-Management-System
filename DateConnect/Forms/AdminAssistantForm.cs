using DateConnect.Data;
using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DateConnect
{
    // AI admin assistant that answers questions about the platform using Gemini and read-only tools
    public partial class AdminAssistantForm : Form
    {
        private const string GeminiModel = "gemini-3.5-flash-lite";
        private const int MemorySize = 10;
        private const int MaximumSteps = 7;
        private const int MaximumPlanSteps = 5;

        private static readonly HttpClient httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };

        private readonly AdminAssistantTools tools = new AdminAssistantTools();
        private readonly Queue<KeyValuePair<string, string>> conversationMemory = new Queue<KeyValuePair<string, string>>();

        private readonly Color adminBubbleColour = Color.FromArgb(139, 30, 63);
        private readonly Color assistantBubbleColour = Color.White;
        private readonly Color normalBorderColour = Color.FromArgb(223, 197, 204);
        private readonly Color focusBorderColour = Color.FromArgb(139, 30, 63);

        private const string AnswerLabel = "Answered by DateConnect Assistant";
        private const int HistorySize = 50;

        private readonly int adminUserID;
        private string apiKey = "";
        private Panel? chatBottomSpace;
        private string forcedToolName = "";

        // Sets up the form for the logged-in admin and loads the Gemini API key
        public AdminAssistantForm(int adminUserID)
        {
            InitializeComponent();
            this.adminUserID = adminUserID;
            LoadApiKey();
        }

        // Loads the chat history if the assistant is available
        private void AdminAssistantForm_Load(object sender, EventArgs e)
        {
            if (apiKey == "")
            {
                AddBubble("The assistant is offline. Add GEMINI_API_KEY to the .env file to use it.", false, "");
                return;
            }

            int messageCount = LoadChatHistory();

            if (messageCount == 0)
            {
                ShowWelcomeMessage();
            }
        }

        // Displays the welcome message and explains what the assistant can do
        private void ShowWelcomeMessage()
        {
            AddBubble("Welcome. I can answer questions about users, profiles, trends, reports, bans and platform activity. " +
                      "Access is read-only, so no account can be changed or deleted.", false, "");
        }

        // Loads the admin's saved chat messages from the database
        private int LoadChatHistory()
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    List<ChatbotMessage> previousMessages = databaseContext.ChatbotMessages
                        .Where(message => message.UserID == adminUserID)
                        .OrderByDescending(message => message.ChatbotMessageID)
                        .Take(HistorySize)
                        .OrderBy(message => message.ChatbotMessageID)
                        .ToList();

                    foreach (ChatbotMessage previousMessage in previousMessages)
                    {
                        if (previousMessage.MessageType == "plan")
                        {
                            AddPlanCard(previousMessage.MessageText
                                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                                .ToList(), true);
                            continue;
                        }

                        bool fromAdmin = previousMessage.MessageType == "admin";
                        AddBubble(previousMessage.MessageText, fromAdmin, previousMessage.AnswerSource);
                        RememberMessage(fromAdmin ? "user" : "model", previousMessage.MessageText);
                    }

                    return previousMessages.Count;
                }
            }
            catch (Exception)
            {
                return 0;
            }
        }

        // Saves a chat message to the database
        private void SaveChatMessage(string text, string messageType, string answerSource)
        {
            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    ChatbotMessage newMessage = new ChatbotMessage();
                    newMessage.MessageText = text;
                    newMessage.MessageType = messageType;
                    newMessage.AnswerSource = answerSource;
                    newMessage.UserID = adminUserID;

                    databaseContext.ChatbotMessages.Add(newMessage);
                    databaseContext.SaveChanges();
                }
            }
            catch (Exception)
            {
            }
        }

        // Clears the chat history after asking the admin to confirm
        private void ButtonClearChat_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                "Delete the whole assistant chat history?\n\nThis cannot be undone.",
                "Clear chat",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    List<ChatbotMessage> adminMessages = databaseContext.ChatbotMessages
                        .Where(message => message.UserID == adminUserID)
                        .ToList();

                    databaseContext.ChatbotMessages.RemoveRange(adminMessages);
                    databaseContext.SaveChanges();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Could not clear the chat. Please try again.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (Control row in flowLayoutPanelChat.Controls.Cast<Control>().ToList())
            {
                if (row != chatBottomSpace)
                {
                    flowLayoutPanelChat.Controls.Remove(row);
                    row.Dispose();
                }
            }

            conversationMemory.Clear();
            ShowWelcomeMessage();
        }

        // Loads the Gemini API key from the .env file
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

        // Sends the admin's question and displays the assistant's answer
        private async void ButtonSend_Click(object sender, EventArgs e)
        {
            string question = textBoxMessage.Text.Trim();

            if (question == "")
            {
                return;
            }

            textBoxMessage.Clear();
            AddBubble(question, true, "");
            SaveChatMessage(question, "admin", "");

            if (apiKey == "")
            {
                AddBubble("The assistant is offline. Add GEMINI_API_KEY to the .env file to use it.", false, "");
                return;
            }

            SetBusy(true);
            Control typingBubble = AddBubble("Thinking...", false, "");

            string toolToForce = forcedToolName;
            forcedToolName = "";

            List<PlanStep> plan = new List<PlanStep>();
            PlanCard? planCard = null;

            if (toolToForce == "")
            {
                plan = await MakePlan(question);

                if (CountToolSteps(plan) >= 2)
                {
                    flowLayoutPanelChat.Controls.Remove(typingBubble);
                    typingBubble.Dispose();

                    planCard = AddPlanCard(plan.Select(planStep => planStep.Description).ToList(), false);
                    typingBubble = AddBubble("Working through the plan...", false, "");
                }
            }

            List<string> toolsUsed = new List<string>();
            tools.ClearLastResults();
            string answer = await AskAssistant(question, toolsUsed, toolToForce, plan);

            flowLayoutPanelChat.Controls.Remove(typingBubble);
            typingBubble.Dispose();

            if (answer == "")
            {
                if (planCard != null)
                {
                    planCard.Subtitle.Text = planCard.StepCount + " steps · stopped before finishing";
                }

                AddBubble("Sorry, I couldn't reach the AI service. Please try again.", false, "");
            }
            else
            {
                if (planCard != null)
                {
                    MarkPlanDone(planCard);
                    SaveChatMessage(string.Join("\n", plan.Select(planStep => planStep.Description)), "plan", "");
                }

                AddBubble(answer, false, AnswerLabel);
                SaveChatMessage(answer, "assistant", AnswerLabel);

                foreach (string toolName in toolsUsed.Distinct())
                {
                    AddCardForTool(toolName);
                }

                RememberMessage("user", question);
                RememberMessage("model", answer);
            }

            SetBusy(false);
        }

        // Asks Gemini, runs the tools it requests and returns the final answer
        private async Task<string> AskAssistant(string question, List<string> toolsUsed, string toolToForce, List<PlanStep> plan)
        {
            List<object> contents = new List<object>();

            foreach (KeyValuePair<string, string> message in conversationMemory)
            {
                contents.Add(new { role = message.Key, parts = new[] { new { text = message.Value } } });
            }

            string questionText = question;
            List<PlanStep> toolSteps = plan.Where(planStep => planStep.Tool != "none").ToList();

            if (toolSteps.Count >= 2)
            {
                questionText += "\n\nPlan to follow: call these tools in this order, then answer every part of the question. " +
                                string.Join(" ", toolSteps.Select((planStep, position) => (position + 1) + ". " + planStep.Tool));
            }

            contents.Add(new { role = "user", parts = new[] { new { text = questionText } } });

            for (int step = 1; step <= MaximumSteps; step++)
            {
                JsonElement? modelContent = await SendToGemini(contents, step == 1 ? toolToForce : "");

                if (modelContent == null)
                {
                    return "";
                }

                List<JsonElement> functionCalls = new List<JsonElement>();
                string answer = "";

                if (modelContent.Value.TryGetProperty("parts", out JsonElement parts))
                {
                    foreach (JsonElement part in parts.EnumerateArray())
                    {
                        if (part.TryGetProperty("functionCall", out JsonElement functionCall))
                        {
                            functionCalls.Add(functionCall);
                        }
                        else if (part.TryGetProperty("text", out JsonElement textElement))
                        {
                            answer += textElement.GetString();
                        }
                    }
                }

                if (functionCalls.Count == 0)
                {
                    return answer.Replace("**", "").Trim();
                }

                contents.Add(modelContent.Value);

                List<object> toolResults = new List<object>();

                foreach (JsonElement functionCall in functionCalls)
                {
                    string toolName = functionCall.GetProperty("name").GetString() ?? "";
                    JsonElement arguments = default;

                    if (functionCall.TryGetProperty("args", out JsonElement argumentsElement))
                    {
                        arguments = argumentsElement;
                    }

                    string result = await Task.Run(() => tools.RunTool(toolName, arguments));

                    toolsUsed.Add(toolName);
                    toolResults.Add(new { functionResponse = new { name = toolName, response = new { result = result } } });
                }

                contents.Add(new { role = "user", parts = toolResults });
            }

            return "Sorry, that question needed too many steps. Please ask something simpler.";
        }

        // Sends the conversation, instructions and tool list to Gemini
        private async Task<JsonElement?> SendToGemini(List<object> contents, string toolToForce)
        {
            string instructions = "You are the DateConnect admin assistant. You help the admin understand users, profiles and activity. " +
                                  "Always use the tools to get real data. Never guess or invent numbers or users. " +
                                  "Call the tools for every question about data, even if the same question was answered earlier in this chat, " +
                                  "because the data may have changed and the admin needs the latest numbers. " +
                                  "You can only read data. If the admin asks you to delete, deactivate or change anything, " +
                                  "say they must do it themselves in User management. " +
                                  "Banned users cannot log in and are hidden from other users. Reports and blocks come from users. " +
                                  "When the admin asks for a percentage, use the percentages given by the tools. Do not work them out yourself. " +
                                  "For questions about ages or age groups, use get_age_distribution, not get_profile_statistics. " +
                                  "Answer with short bullet points starting with •, no more than 8. " +
                                  "Use plain text only, no markdown and no asterisks. " +
                                  "If the question is not about DateConnect users or activity, politely say you can only help with that. " +
                                  "Today's date is " + DateTime.Now.ToString("dd MMMM yyyy") + ".";

            object requestBody = new
            {
                system_instruction = new { parts = new[] { new { text = instructions } } },
                contents = contents,
                tools = tools.GetToolDeclarations()
            };

            if (toolToForce != "")
            {
                requestBody = new
                {
                    system_instruction = new { parts = new[] { new { text = instructions } } },
                    contents = contents,
                    tools = tools.GetToolDeclarations(),
                    tool_config = new
                    {
                        function_calling_config = new
                        {
                            mode = "ANY",
                            allowed_function_names = new[] { toolToForce }
                        }
                    }
                };
            }

            return await PostToGemini(requestBody);
        }

        // Sends the request to the Gemini API and reads the response
        private async Task<JsonElement?> PostToGemini(object requestBody)
        {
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
                            return null;
                        }

                        string responseText = await response.Content.ReadAsStringAsync();

                        using (JsonDocument document = JsonDocument.Parse(responseText))
                        {
                            return document.RootElement
                                .GetProperty("candidates")[0]
                                .GetProperty("content")
                                .Clone();
                        }
                    }
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        // Uses Gemini to plan which tools are needed to answer the question
        private async Task<List<PlanStep>> MakePlan(string question)
        {
            Dictionary<string, string> toolDescriptions = GetToolDescriptions();
            StringBuilder toolList = new StringBuilder();

            foreach (KeyValuePair<string, string> tool in toolDescriptions)
            {
                toolList.AppendLine("- " + tool.Key + ": " + tool.Value);
            }

            string instructions = "You plan the work for the DateConnect admin assistant before any tool is used. " +
                                  "Read the admin's question and choose the tools needed to answer it, in the order they should run. " +
                                  "These are the only tools:\n" + toolList +
                                  "Reply with JSON only, in this shape: " +
                                  "{\"steps\":[{\"tool\":\"tool_name\",\"step\":\"short description for the admin\"}]}. " +
                                  "Each step description must be under 8 words and start with a verb, for example \"Get the safety overview\". " +
                                  "Use at most " + MaximumPlanSteps + " tool steps and never use the same tool twice. " +
                                  "If the question needs two or more tools, add one last step with the tool \"none\" " +
                                  "that says what to compare or summarise. " +
                                  "If the question needs no tool, reply with {\"steps\":[]}.";

            List<object> contents = new List<object>();

            foreach (KeyValuePair<string, string> message in conversationMemory)
            {
                contents.Add(new { role = message.Key, parts = new[] { new { text = message.Value } } });
            }

            contents.Add(new { role = "user", parts = new[] { new { text = question } } });

            object requestBody = new
            {
                system_instruction = new { parts = new[] { new { text = instructions } } },
                contents = contents,
                generation_config = new { response_mime_type = "application/json" }
            };

            JsonElement? modelContent = await PostToGemini(requestBody);

            if (modelContent == null)
            {
                return new List<PlanStep>();
            }

            string planText = "";

            if (modelContent.Value.TryGetProperty("parts", out JsonElement parts))
            {
                foreach (JsonElement part in parts.EnumerateArray())
                {
                    if (part.TryGetProperty("text", out JsonElement textElement))
                    {
                        planText += textElement.GetString();
                    }
                }
            }

            return ReadPlan(planText, toolDescriptions);
        }

        // Reads the generated plan and checks that the selected tools are valid
        private List<PlanStep> ReadPlan(string planText, Dictionary<string, string> toolDescriptions)
        {
            List<PlanStep> plan = new List<PlanStep>();
            HashSet<string> usedTools = new HashSet<string>();
            string summaryStep = "";

            string cleanText = planText.Replace("```json", "").Replace("```", "").Trim();

            try
            {
                using (JsonDocument document = JsonDocument.Parse(cleanText))
                {
                    if (!document.RootElement.TryGetProperty("steps", out JsonElement steps) ||
                        steps.ValueKind != JsonValueKind.Array)
                    {
                        return plan;
                    }

                    foreach (JsonElement stepElement in steps.EnumerateArray())
                    {
                        string toolName = stepElement.TryGetProperty("tool", out JsonElement toolElement)
                            ? (toolElement.GetString() ?? "").Trim()
                            : "";

                        string description = stepElement.TryGetProperty("step", out JsonElement descriptionElement)
                            ? (descriptionElement.GetString() ?? "").Trim()
                            : "";

                        if (toolName == "none")
                        {
                            summaryStep = description == "" ? "Summarise the results" : description;
                            continue;
                        }

                        if (!toolDescriptions.ContainsKey(toolName) ||
                            !usedTools.Add(toolName) ||
                            CountToolSteps(plan) >= MaximumPlanSteps)
                        {
                            continue;
                        }

                        plan.Add(new PlanStep
                        {
                            Tool = toolName,
                            Description = description == "" ? "Use " + toolName.Replace("_", " ") : description
                        });
                    }
                }
            }
            catch (Exception)
            {
                return new List<PlanStep>();
            }

            if (CountToolSteps(plan) >= 2)
            {
                plan.Add(new PlanStep
                {
                    Tool = "none",
                    Description = summaryStep == "" ? "Summarise the results" : summaryStep
                });
            }

            return plan;
        }

        // Gets the names and descriptions of the available tools
        private Dictionary<string, string> GetToolDescriptions()
        {
            Dictionary<string, string> descriptions = new Dictionary<string, string>();
            string declarationsText = JsonSerializer.Serialize(tools.GetToolDeclarations());

            using (JsonDocument document = JsonDocument.Parse(declarationsText))
            {
                foreach (JsonElement toolGroup in document.RootElement.EnumerateArray())
                {
                    if (!toolGroup.TryGetProperty("function_declarations", out JsonElement declarations))
                    {
                        continue;
                    }

                    foreach (JsonElement declaration in declarations.EnumerateArray())
                    {
                        string toolName = declaration.GetProperty("name").GetString() ?? "";
                        string toolDescription = declaration.TryGetProperty("description", out JsonElement descriptionElement)
                            ? descriptionElement.GetString() ?? ""
                            : "";

                        descriptions[toolName] = toolDescription;
                    }
                }
            }

            return descriptions;
        }

        // Counts the steps in the plan that require a tool
        private static int CountToolSteps(List<PlanStep> plan)
        {
            return plan.Count(planStep => planStep.Tool != "none");
        }

        // Shows the plan steps as a card in the chat
        private PlanCard AddPlanCard(List<string> steps, bool isDone)
        {
            int rowHeight = 36;
            int top = 78;

            RoundedPanel card = CreateCard("Plan",
                steps.Count + " steps · " + (isDone ? "done" : "working on it"),
                top + steps.Count * rowHeight + 12);

            PlanCard planCard = new PlanCard();
            planCard.Subtitle = (Label)card.Controls[1];
            planCard.StepCount = steps.Count;

            foreach (string step in steps)
            {
                Panel line = new Panel();
                line.BackColor = Color.FromArgb(240, 225, 230);
                line.Location = new Point(20, top);
                line.Size = new Size(card.Width - 40, 1);
                card.Controls.Add(line);

                Panel marker = new Panel();
                marker.BackColor = Color.White;
                marker.Size = new Size(20, 20);
                marker.Location = new Point(20, top + (rowHeight - marker.Height) / 2);
                marker.Tag = isDone;
                marker.Paint += PlanMarker_Paint;
                card.Controls.Add(marker);
                planCard.Markers.Add(marker);

                Label stepLabel = CreateCardLabel(step, 10.2F, FontStyle.Regular, Color.FromArgb(40, 30, 35));
                stepLabel.Location = new Point(52, top + (rowHeight - stepLabel.PreferredHeight) / 2);
                card.Controls.Add(stepLabel);

                top += rowHeight;
            }

            card.Height = top + 12;
            AddCardRow(card);

            return planCard;
        }

        // Marks all steps in the plan as completed
        private void MarkPlanDone(PlanCard planCard)
        {
            foreach (Panel marker in planCard.Markers)
            {
                marker.Tag = true;
                marker.Invalidate();
            }

            planCard.Subtitle.Text = planCard.StepCount + " steps · done";
        }

        // Draws a circle for pending steps and a tick for completed steps
        private void PlanMarker_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel marker)
            {
                return;
            }

            Graphics graphics = e.Graphics;
            graphics.Clear(Color.White);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Rectangle circleArea = new Rectangle(1, 1, marker.Width - 3, marker.Height - 3);

            if (marker.Tag is true)
            {
                using (SolidBrush doneBrush = new SolidBrush(Color.FromArgb(59, 109, 17)))
                using (Pen tickPen = new Pen(Color.White, 2f))
                {
                    graphics.FillEllipse(doneBrush, circleArea);

                    tickPen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                    tickPen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                    tickPen.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;

                    PointF[] tick =
                    {
                        new PointF(marker.Width * 0.28f, marker.Height * 0.52f),
                        new PointF(marker.Width * 0.44f, marker.Height * 0.68f),
                        new PointF(marker.Width * 0.74f, marker.Height * 0.36f)
                    };

                    graphics.DrawLines(tickPen, tick);
                }

                return;
            }

            using (Pen waitingPen = new Pen(Color.FromArgb(214, 160, 178), 2f))
            {
                graphics.DrawEllipse(waitingPen, circleArea);
            }
        }

        // Stores the tool name and description of a plan step
        private class PlanStep
        {
            public string Tool { get; set; } = "";

            public string Description { get; set; } = "";
        }

        // Stores the details and completion markers of the plan card
        private class PlanCard
        {
            public Label Subtitle { get; set; } = null!;

            public int StepCount { get; set; }

            public List<Panel> Markers { get; } = new List<Panel>();
        }

        // Keeps the most recent messages so the assistant remembers the conversation
        private void RememberMessage(string role, string text)
        {
            conversationMemory.Enqueue(new KeyValuePair<string, string>(role, text));

            while (conversationMemory.Count > MemorySize)
            {
                conversationMemory.Dequeue();
            }
        }

        // Adds a chat bubble for the admin or the assistant
        private Control AddBubble(string text, bool fromAdmin, string toolText)
        {
            Panel row = new Panel();
            row.BackColor = flowLayoutPanelChat.BackColor;
            row.Width = GetRowWidth();
            row.Margin = new Padding(0, 0, 0, 12);

            int bubbleMaximumWidth = row.Width * 70 / 100;

            Label bubbleText = new Label();
            bubbleText.AutoSize = false;
            bubbleText.Font = new Font("Segoe UI", 11F);
            bubbleText.BackColor = Color.Transparent;
            bubbleText.Location = new Point(16, 11);
            bubbleText.Text = text;

            Size textSize = TextRenderer.MeasureText(text, bubbleText.Font,
                new Size(bubbleMaximumWidth - 32, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
            bubbleText.Size = new Size(textSize.Width + 6, textSize.Height + 6);

            RoundedPanel bubble = new RoundedPanel();
            bubble.CornerRadius = 14;
            bubble.Controls.Add(bubbleText);

            if (fromAdmin)
            {
                bubble.BackColor = adminBubbleColour;
                bubbleText.ForeColor = Color.White;
            }
            else
            {
                bubble.BackColor = assistantBubbleColour;
                bubble.BorderColor = Color.FromArgb(232, 205, 213);
                bubbleText.ForeColor = Color.FromArgb(40, 30, 35);
            }

            bubble.Size = new Size(bubbleText.Width + 32, bubbleText.Height + 22);

            if (fromAdmin)
            {
                bubble.Location = new Point(row.Width - bubble.Width, 0);
                bubble.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }
            else
            {
                bubble.Location = new Point(0, 0);
            }

            row.Controls.Add(bubble);
            row.Height = bubble.Height;

            if (toolText != "")
            {
                Label toolLabel = new Label();
                toolLabel.AutoSize = true;
                toolLabel.Font = new Font("Segoe UI", 8.4F);
                toolLabel.ForeColor = Color.FromArgb(150, 110, 125);
                toolLabel.Text = "\u2726  " + toolText;
                toolLabel.Location = new Point(6, bubble.Bottom + 4);

                row.Controls.Add(toolLabel);
                row.Height = toolLabel.Bottom;
            }

            flowLayoutPanelChat.Controls.Add(row);
            ScrollToBottom();

            return row;
        }

        // Draws the assistant icon on a rounded burgundy background
        private void PanelStarIcon_Paint(object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Rectangle area = new Rectangle(0, 0, panelStarIcon.Width - 1, panelStarIcon.Height - 1);

            using (System.Drawing.Drawing2D.GraphicsPath squarePath = RoundedPanel.CreateRoundedPath(area, 14))
            using (SolidBrush squareBrush = new SolidBrush(Color.FromArgb(139, 30, 63)))
            {
                graphics.FillPath(squareBrush, squarePath);
            }

            float centreX = panelStarIcon.Width / 2f;
            float centreY = panelStarIcon.Height / 2f;
            float size = panelStarIcon.Width * 0.28f;
            float pinch = size * 0.18f;

            PointF top = new PointF(centreX, centreY - size);
            PointF right = new PointF(centreX + size, centreY);
            PointF bottom = new PointF(centreX, centreY + size);
            PointF left = new PointF(centreX - size, centreY);

            using (System.Drawing.Drawing2D.GraphicsPath sparklePath = new System.Drawing.Drawing2D.GraphicsPath())
            using (Pen sparklePen = new Pen(Color.White, 2.4f))
            {
                sparklePath.AddBezier(top, new PointF(centreX, centreY - pinch), new PointF(centreX + pinch, centreY), right);
                sparklePath.AddBezier(right, new PointF(centreX + pinch, centreY), new PointF(centreX, centreY + pinch), bottom);
                sparklePath.AddBezier(bottom, new PointF(centreX, centreY + pinch), new PointF(centreX - pinch, centreY), left);
                sparklePath.AddBezier(left, new PointF(centreX - pinch, centreY), new PointF(centreX, centreY - pinch), top);
                sparklePath.CloseFigure();

                sparklePen.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;
                graphics.DrawPath(sparklePen, sparklePath);

                float circleSize = size * 0.45f;
                float circleX = centreX + size * 0.6f;
                float circleY = centreY - size * 0.6f - circleSize;

                using (Pen circlePen = new Pen(Color.White, 1.8f))
                {
                    graphics.DrawEllipse(circlePen, circleX, circleY, circleSize, circleSize);
                }
            }
        }

        // Scrolls the chat to the latest message
        private void ScrollToBottom()
        {
            if (chatBottomSpace == null || chatBottomSpace.IsDisposed)
            {
                chatBottomSpace = new Panel();
                chatBottomSpace.Size = new Size(10, 30);
                chatBottomSpace.Margin = new Padding(0);
                chatBottomSpace.BackColor = flowLayoutPanelChat.BackColor;
            }

            flowLayoutPanelChat.Controls.Add(chatBottomSpace);
            flowLayoutPanelChat.Controls.SetChildIndex(chatBottomSpace, flowLayoutPanelChat.Controls.Count - 1);
            flowLayoutPanelChat.PerformLayout();
            flowLayoutPanelChat.AutoScrollPosition = new Point(0, flowLayoutPanelChat.DisplayRectangle.Height);

            if (IsHandleCreated)
            {
                BeginInvoke(new Action(ScrollToBottomAgain));
            }
        }

        private void ScrollToBottomAgain()
        {
            flowLayoutPanelChat.AutoScrollPosition = new Point(0, flowLayoutPanelChat.DisplayRectangle.Height);
        }

        // Shows the matching chart card for the tool that was used
        private void AddCardForTool(string toolName)
        {
            if (toolName == "count_users" && tools.LastUserCounts != null)
            {
                AddUserCountsCard(tools.LastUserCounts);
            }
            else if (toolName == "get_profile_statistics" && tools.LastGenderCounts != null && tools.LastTopLocations != null)
            {
                AddProfileStatisticsCard(tools.LastGenderCounts, tools.LastTopLocations);
            }
            else if (toolName == "get_age_distribution" && tools.LastAgeCounts != null && tools.LastAgeLabels != null)
            {
                AddAgeDistributionCard(tools.LastAgeCounts, tools.LastAgeLabels);
            }
            else if (toolName == "get_gender_split" && tools.LastGenderCounts != null)
            {
                AddGenderCard(tools.LastGenderCounts);
            }
            else if (toolName == "get_top_locations" && tools.LastTopLocations != null)
            {
                AddLocationsCard(tools.LastTopLocations);
            }
            else if (toolName == "get_message_activity" && tools.LastMessageDayCounts != null)
            {
                AddMessagesCard(tools.LastMessageDayCounts);
            }
            else if (toolName == "get_registration_trend" && tools.LastTrendCounts != null && tools.LastTrendLabels != null)
            {
                AddRegistrationTrendCard(tools.LastTrendCounts, tools.LastTrendLabels, tools.LastTrendPeriod);
            }
            else if (toolName == "get_user_details" && tools.LastUserDetails != null)
            {
                AddUserDetailsCard(tools.LastUserDetails);
            }
            else if (toolName == "get_safety_overview" && tools.LastSafety != null)
            {
                AddSafetyCard(tools.LastSafety, tools.LastSafetyUserCount);
            }
            else if (toolName == "get_banned_users" && tools.LastBannedUsers != null)
            {
                AddBannedUsersCard(tools.LastBannedUsers);
            }
            else if (toolName == "get_match_trend" && tools.LastTrends != null)
            {
                AddMatchTrendCard(tools.LastTrends);
            }
            else if (toolName == "get_top_interests" && tools.LastTrends != null)
            {
                AddInterestsCard(tools.LastTrends);
            }
            else if (toolName == "get_busiest_times" && tools.LastTrends != null)
            {
                AddBusiestTimesCard(tools.LastTrends);
            }
        }

        // Displays the user's account details
        private void AddUserDetailsCard(AssistantUserDetails details)
        {
            RoundedPanel card = new RoundedPanel();
            card.BackColor = Color.White;
            card.BorderColor = Color.FromArgb(232, 205, 213);
            card.CornerRadius = 14;
            card.Width = Math.Min(620, GetRowWidth() * 70 / 100);

            string displayName = details.Name != "" ? details.Name : details.Username;
            string initial = displayName.Substring(0, 1).ToUpper();

            Panel avatar = new Panel();
            avatar.BackColor = Color.White;
            avatar.Location = new Point(20, 18);
            avatar.Size = new Size(56, 56);
            avatar.Paint += (sender, e) => DrawAvatar(e.Graphics, avatar.Size, initial);
            card.Controls.Add(avatar);

            Label nameLabel = CreateCardLabel(displayName, 13F, FontStyle.Bold, Color.FromArgb(40, 30, 35));
            nameLabel.Location = new Point(88, 18);
            card.Controls.Add(nameLabel);

            Label handleLabel = CreateCardLabel("@" + details.Username + "  ·  " + details.Email, 9.6F, FontStyle.Regular, Color.FromArgb(130, 100, 112));
            handleLabel.Location = new Point(90, 50);
            card.Controls.Add(handleLabel);

            AddStatusPill(card, details.Status);

            int top = 92;

            string[] values = { details.Matches.ToString(), (details.MessagesSent + details.MessagesReceived).ToString(), details.LikesReceived.ToString() };
            string[] captions = { "Matches", "Messages", "Likes received" };
            AddNumberTiles(card, top, values, captions);
            top += 98 + 18;

            top = AddSectionTitle(card, "Profile details", top);

            if (details.HasProfile)
            {
                top = AddDetailRow(card, "Age", details.Age.ToString(), top);
                top = AddDetailRow(card, "Gender", details.Gender, top);
                top = AddDetailRow(card, "Location", details.Location, top);
                top = AddDetailRow(card, "Looking for", "Ages " + details.MinPreferredAge + " to " + details.MaxPreferredAge, top);
                top = AddDetailRow(card, "Interests", details.Interests == "" ? "Not added" : details.Interests, top);
                top = AddDetailRow(card, "Bio", details.Bio == "" ? "Not added" : details.Bio, top);
            }
            else
            {
                top = AddDetailRow(card, "Profile", "Not created yet", top);
            }

            top = AddDetailRow(card, "Joined", details.RegisteredAt.ToString("dd MMM yyyy"), top);
            top = AddDetailRow(card, "Photos", details.Photos.ToString(), top);
            top = AddDetailRow(card, "Likes given", details.LikesGiven.ToString(), top);
            top = AddDetailRow(card, "Messages", details.MessagesSent + " sent  ·  " + details.MessagesReceived + " received", top);
            top = AddDetailRow(card, "Reports", details.ReportsReceived + " against them  ·  " + details.ReportsMade + " made by them", top);
            top = AddDetailRow(card, "Blocks", "Blocked " + details.BlockedCount + "  ·  Blocked by " + details.BlockedByCount, top);

            top += 10;
            top = AddSectionTitle(card, "Recent activity", top);

            if (details.RecentActivity.Count == 0)
            {
                top = AddDetailRow(card, "", "No recent activity", top);
            }

            foreach (ActivityLog log in details.RecentActivity)
            {
                top = AddDetailRow(card, log.ActionAt.ToString("dd MMM yyyy"), log.Action, top);
            }

            card.Height = top + 14;

            AddCardRow(card);
        }

        // Adds a rounded label showing the user's account status
        private void AddStatusPill(RoundedPanel card, string status)
        {
            Color pillColour = Color.FromArgb(253, 240, 244);
            Color textColour = Color.FromArgb(139, 30, 63);

            if (status != "Active")
            {
                pillColour = Color.FromArgb(240, 236, 238);
                textColour = Color.FromArgb(110, 100, 105);
            }

            Label statusLabel = CreateCardLabel(status, 9.6F, FontStyle.Bold, textColour);
            Size textSize = TextRenderer.MeasureText(status, statusLabel.Font);

            RoundedPanel pill = new RoundedPanel();
            pill.BackColor = pillColour;
            pill.CornerRadius = 12;
            pill.Size = new Size(textSize.Width + 24, 28);
            pill.Location = new Point(card.Width - pill.Width - 20, 22);

            statusLabel.Location = new Point(12, (28 - textSize.Height) / 2);
            pill.Controls.Add(statusLabel);
            card.Controls.Add(pill);
        }

        // Adds a section title and divider to the card
        private int AddSectionTitle(RoundedPanel card, string title, int top)
        {
            Label titleLabel = CreateCardLabel(title, 10.2F, FontStyle.Bold, Color.FromArgb(40, 30, 35));
            titleLabel.Location = new Point(20, top);
            card.Controls.Add(titleLabel);

            Panel line = new Panel();
            line.BackColor = Color.FromArgb(240, 225, 230);
            line.Location = new Point(20, top + 28);
            line.Size = new Size(card.Width - 40, 1);
            card.Controls.Add(line);

            return top + 38;
        }

        // Adds a row containing a label and its corresponding value
        private int AddDetailRow(RoundedPanel card, string name, string value, int top)
        {
            Label nameLabel = CreateCardLabel(name, 9.6F, FontStyle.Regular, Color.FromArgb(130, 100, 112));
            nameLabel.Location = new Point(20, top);
            card.Controls.Add(nameLabel);

            int valueWidth = card.Width - 170 - 20;

            Label valueLabel = CreateCardLabel(value, 10.2F, FontStyle.Regular, Color.FromArgb(40, 30, 35));
            valueLabel.AutoSize = false;

            Size valueSize = TextRenderer.MeasureText(value, valueLabel.Font, new Size(valueWidth, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);

            valueLabel.Size = new Size(valueWidth, valueSize.Height + 4);
            valueLabel.Location = new Point(170, top - 1);
            card.Controls.Add(valueLabel);

            return top + Math.Max(28, valueLabel.Height + 8);
        }

        // Draws a circular avatar with the user's initial
        private void DrawAvatar(Graphics graphics, Size size, string initial)
        {
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (SolidBrush circleBrush = new SolidBrush(Color.FromArgb(139, 30, 63)))
            {
                graphics.FillEllipse(circleBrush, 0, 0, size.Width - 1, size.Height - 1);
            }

            using (Font initialFont = new Font("Segoe UI", 18F, FontStyle.Bold))
            {
                TextRenderer.DrawText(graphics, initial, initialFont,
                    new Rectangle(0, 0, size.Width, size.Height), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        // Displays the gender distribution of user profiles
        private void AddGenderCard(Dictionary<string, int> genderCounts)
        {
            int total = genderCounts.Values.Sum();
            RoundedPanel card = CreateCard("Gender distribution", "Split of all " + total + " profiles", 160);

            Panel genderBar = new Panel();
            genderBar.BackColor = Color.White;
            genderBar.Location = new Point(20, 84);
            genderBar.Size = new Size(card.Width - 40, 56);
            genderBar.Paint += (sender, e) => DrawGenderBar(e.Graphics, genderBar.Width, genderCounts, true);
            card.Controls.Add(genderBar);

            AddCardRow(card);
        }

        // Displays the locations with the highest number of users
        private void AddLocationsCard(List<KeyValuePair<string, int>> topLocations)
        {
            int rowHeight = 36;
            RoundedPanel card = CreateCard("Top locations", "Where most users live", 84 + topLocations.Count * rowHeight + 16);

            Panel locationChart = new Panel();
            locationChart.BackColor = Color.White;
            locationChart.Location = new Point(20, 80);
            locationChart.Size = new Size(card.Width - 40, topLocations.Count * rowHeight);
            locationChart.Paint += (sender, e) => DrawLocationBars(e.Graphics, locationChart.Width, rowHeight, topLocations);
            card.Controls.Add(locationChart);

            AddCardRow(card);
        }

        // Displays the number of messages sent over the last 7 days
        private void AddMessagesCard(int[] messageDayCounts)
        {
            RoundedPanel card = CreateCard("Messaging activity",
                messageDayCounts.Sum() + " messages sent in the last 7 days", 270);

            Panel messagesChart = new Panel();
            messagesChart.BackColor = Color.White;
            messagesChart.Location = new Point(20, 80);
            messagesChart.Size = new Size(card.Width - 40, 170);
            string[] dayNames = new string[7];

            for (int index = 0; index < 7; index++)
            {
                dayNames[index] = DateTime.Today.AddDays(index - 6).ToString("ddd");
            }

            messagesChart.Paint += (sender, e) => DrawBarChart(e.Graphics, messagesChart.Width, messagesChart.Height, messageDayCounts, dayNames);
            card.Controls.Add(messagesChart);

            AddCardRow(card);
        }

        // Displays user registration trends for the selected period
        private void AddRegistrationTrendCard(int[] counts, string[] labels, string period)
        {
            string periodText = "the last 7 days";

            if (period == "month")
            {
                periodText = "the last 4 weeks";
            }
            else if (period == "year")
            {
                periodText = "the last 12 months";
            }

            RoundedPanel card = CreateCard("Registration trend",
                counts.Sum() + " new users in " + periodText, 270);

            Panel trendChart = new Panel();
            trendChart.BackColor = Color.White;
            trendChart.Location = new Point(20, 80);
            trendChart.Size = new Size(card.Width - 40, 170);
            trendChart.Paint += (sender, e) => DrawBarChart(e.Graphics, trendChart.Width, trendChart.Height, counts, labels);
            card.Controls.Add(trendChart);

            AddCardRow(card);
        }

        // Draws horizontal bars with labels and counts
        private void DrawLocationBars(Graphics graphics, int width, int rowHeight, List<KeyValuePair<string, int>> topLocations)
        {
            Color[] barColours =
            {
                Color.FromArgb(139, 30, 63),
                Color.FromArgb(168, 72, 102),
                Color.FromArgb(190, 112, 137),
                Color.FromArgb(210, 152, 171),
                Color.FromArgb(226, 190, 202)
            };

            using (Font nameFont = new Font("Segoe UI", 10F))
            using (Font numberFont = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (SolidBrush nameBrush = new SolidBrush(Color.FromArgb(100, 80, 88)))
            using (SolidBrush numberBrush = new SolidBrush(Color.FromArgb(90, 60, 72)))
            {
                int nameWidth = 0;

                foreach (KeyValuePair<string, int> location in topLocations)
                {
                    nameWidth = Math.Max(nameWidth, (int)graphics.MeasureString(location.Key, nameFont).Width);
                }

                int barLeft = nameWidth + 14;
                int barSpace = width - barLeft - 40;
                int biggestCount = Math.Max(1, topLocations.Max(location => location.Value));

                for (int index = 0; index < topLocations.Count; index++)
                {
                    int rowTop = index * rowHeight;
                    int barHeight = rowHeight * 55 / 100;
                    int barTop = rowTop + (rowHeight - barHeight) / 2;
                    int barWidth = Math.Max(4, topLocations[index].Value * barSpace / biggestCount);

                    SizeF nameSize = graphics.MeasureString(topLocations[index].Key, nameFont);
                    graphics.DrawString(topLocations[index].Key, nameFont, nameBrush,
                        barLeft - 10 - nameSize.Width, barTop + (barHeight - nameSize.Height) / 2);

                    using (SolidBrush barBrush = new SolidBrush(barColours[index % barColours.Length]))
                    {
                        graphics.FillRectangle(barBrush, barLeft, barTop, barWidth, barHeight);
                    }

                    string countText = topLocations[index].Value.ToString();
                    SizeF countSize = graphics.MeasureString(countText, numberFont);
                    graphics.DrawString(countText, numberFont, numberBrush,
                        barLeft + barWidth + 6, barTop + (barHeight - countSize.Height) / 2);
                }
            }
        }

        // Draws a vertical bar chart with values and labels
        private void DrawBarChart(Graphics graphics, int width, int height, int[] counts, string[] labels)
        {
            int bottom = height - 26;
            int top = 24;
            int chartHeight = bottom - top;
            int slotWidth = width / counts.Length;
            int barWidth = slotWidth * 55 / 100;
            int biggestCount = Math.Max(1, counts.Max());

            using (Font numberFont = new Font("Segoe UI", 9.6F, FontStyle.Bold))
            using (Font dayFont = new Font("Segoe UI", 9F))
            using (Pen axisPen = new Pen(Color.FromArgb(236, 220, 226), 2))
            using (SolidBrush barBrush = new SolidBrush(Color.FromArgb(139, 30, 63)))
            using (SolidBrush numberBrush = new SolidBrush(Color.FromArgb(90, 60, 72)))
            using (SolidBrush dayBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            {
                graphics.DrawLine(axisPen, 0, bottom, width, bottom);

                for (int index = 0; index < counts.Length; index++)
                {
                    int barHeight = counts[index] * chartHeight / biggestCount;
                    int barX = index * slotWidth + (slotWidth - barWidth) / 2;
                    int barY = bottom - barHeight;

                    graphics.FillRectangle(barBrush, barX, barY, barWidth, barHeight);

                    string countText = counts[index].ToString();
                    SizeF countSize = graphics.MeasureString(countText, numberFont);
                    graphics.DrawString(countText, numberFont, numberBrush,
                        barX + (barWidth - countSize.Width) / 2, barY - countSize.Height);

                    SizeF labelSize = graphics.MeasureString(labels[index], dayFont);
                    graphics.DrawString(labels[index], dayFont, dayBrush,
                        barX + (barWidth - labelSize.Width) / 2, bottom + 4);
                }
            }
        }

        // Displays the total, active, deactivated and banned user counts
        private void AddUserCountsCard(int[] userCounts)
        {
            RoundedPanel card = CreateCard("User account overview", "Current account breakdown", 270);

            string[] captions = { "Total users", "Active", "Deactivated", "Banned" };
            string[] values = userCounts.Select(count => count.ToString()).ToArray();
            AddNumberTiles(card, 78, values, captions);

            List<KeyValuePair<string, int>> shares = new List<KeyValuePair<string, int>>
            {
                new KeyValuePair<string, int>("Active", userCounts[1]),
                new KeyValuePair<string, int>("Deactivated", userCounts[2]),
                new KeyValuePair<string, int>("Banned", userCounts[3])
            };

            Color[] shareColours =
            {
                Color.FromArgb(139, 30, 63),
                Color.FromArgb(237, 147, 177),
                Color.FromArgb(110, 80, 95)
            };

            Panel shareBar = new Panel();
            shareBar.BackColor = Color.White;
            shareBar.Location = new Point(20, 196);
            shareBar.Size = new Size(card.Width - 40, 56);
            shareBar.Paint += (sender, e) => DrawShareBar(e.Graphics, shareBar.Width, shares, shareColours);
            card.Controls.Add(shareBar);

            AddCardRow(card);
        }

        // Draws a segmented bar showing counts and percentages
        private void DrawShareBar(Graphics graphics, int width, List<KeyValuePair<string, int>> shares, Color[] colours)
        {
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int total = shares.Sum(share => share.Value);

            if (total == 0)
            {
                return;
            }

            float barX = 0;
            int legendX = 0;

            using (Font legendFont = new Font("Segoe UI", 9.6F))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(100, 80, 88)))
            {
                for (int index = 0; index < shares.Count; index++)
                {
                    float segmentWidth = shares[index].Value * (float)width / total;

                    using (SolidBrush brush = new SolidBrush(colours[index % colours.Length]))
                    {
                        graphics.FillRectangle(brush, barX, 0, segmentWidth, 14);
                        graphics.FillEllipse(brush, legendX, 30, 10, 10);
                    }

                    string legendText = shares[index].Key + " " + shares[index].Value + " (" +
                                        Math.Round(shares[index].Value * 100.0 / total, 1) + "%)";
                    graphics.DrawString(legendText, legendFont, textBrush, legendX + 14, 25);

                    barX += segmentWidth;
                    legendX += 14 + (int)graphics.MeasureString(legendText, legendFont).Width + 16;
                }
            }
        }

        // Displays safety statistics including reports, blocks and banned accounts
        private void AddSafetyCard(SafetyStatistics safety, int userCount)
        {
            int reasonRowHeight = 30;
            int reasonsTop = 78 + 98 + 20 + 38 + 190 + 16 + 38;
            int outcomesTop = reasonsTop + safety.ReasonCounts.Count * reasonRowHeight + 14;
            int donutHeight = 170;

            RoundedPanel card = CreateCard("Safety overview",
                safety.TotalReports + " reports in total  ·  " + safety.BannedAccounts + " of " + userCount + " users banned",
                outcomesTop + 38 + donutHeight + 18);

            string[] values =
            {
                safety.PendingReports.ToString(),
                safety.ReportsLastMonth.ToString(),
                safety.BannedAccounts.ToString(),
                safety.BlocksLastMonth.ToString()
            };
            string[] captions = { "Pending reports", "Reports (30 days)", "Banned", "Blocks (30 days)" };
            AddNumberTiles(card, 78, values, captions);

            int top = AddSectionTitle(card, "Reports and blocks per week", 78 + 98 + 20);

            int[] reportCounts = safety.ReportsPerWeek.ToArray();
            int[] blockCounts = safety.BlocksPerWeek.ToArray();
            string[] weekNames = safety.WeekNames.ToArray();

            Panel weeksChart = new Panel();
            weeksChart.BackColor = Color.White;
            weeksChart.Location = new Point(20, top);
            weeksChart.Size = new Size(card.Width - 40, 190);
            weeksChart.Paint += (sender, e) => DrawGroupedBarChart(e.Graphics, weeksChart.Width, weeksChart.Height,
                reportCounts, blockCounts, weekNames, "Reports", "Blocks");
            card.Controls.Add(weeksChart);

            top = AddSectionTitle(card, "Reports by reason", top + 190 + 16);

            List<KeyValuePair<string, int>> reasons = safety.ReasonCounts;

            Panel reasonsChart = new Panel();
            reasonsChart.BackColor = Color.White;
            reasonsChart.Location = new Point(20, top);
            reasonsChart.Size = new Size(card.Width - 40, reasons.Count * reasonRowHeight);
            reasonsChart.Paint += (sender, e) => DrawLocationBars(e.Graphics, reasonsChart.Width, reasonRowHeight, reasons);
            card.Controls.Add(reasonsChart);

            top = AddSectionTitle(card, "Report outcomes", outcomesTop);

            List<KeyValuePair<string, int>> outcomes = new List<KeyValuePair<string, int>>
            {
                new KeyValuePair<string, int>("Banned", safety.BannedReports),
                new KeyValuePair<string, int>("Dismissed", safety.DismissedReports),
                new KeyValuePair<string, int>("Pending", safety.PendingReports)
            };

            Color[] outcomeColours =
            {
                Color.FromArgb(139, 30, 63),
                Color.FromArgb(237, 147, 177),
                Color.FromArgb(110, 80, 95)
            };

            string centreText = safety.TotalReports.ToString();

            Panel outcomesChart = new Panel();
            outcomesChart.BackColor = Color.White;
            outcomesChart.Location = new Point(20, top);
            outcomesChart.Size = new Size(card.Width - 40, donutHeight);
            outcomesChart.Paint += (sender, e) => DrawDonutChart(e.Graphics, outcomesChart.Width, outcomesChart.Height,
                outcomes, outcomeColours, centreText, "reports");
            card.Controls.Add(outcomesChart);

            AddCardRow(card);
        }

        // Displays age statistics and the number of profiles in each age group
        private void AddAgeDistributionCard(int[] ageCounts, string[] ageLabels)
        {
            RoundedPanel card = CreateCard("Age distribution",
                "Age groups of all " + ageCounts.Sum() + " profiles", 78 + 98 + 20 + 38 + 170 + 18);

            string[] values = { tools.LastAverageAge + " yrs", tools.LastYoungestAge.ToString(), tools.LastOldestAge.ToString() };
            string[] captions = { "Average age", "Youngest", "Oldest" };
            AddNumberTiles(card, 78, values, captions);

            int top = AddSectionTitle(card, "Profiles per age group", 78 + 98 + 20);

            Panel ageChart = new Panel();
            ageChart.BackColor = Color.White;
            ageChart.Location = new Point(20, top);
            ageChart.Size = new Size(card.Width - 40, 170);
            ageChart.Paint += (sender, e) => DrawBarChart(e.Graphics, ageChart.Width, ageChart.Height, ageCounts, ageLabels);
            card.Controls.Add(ageChart);

            AddCardRow(card);
        }

        // Draws a donut chart with counts and percentages
        private void DrawDonutChart(Graphics graphics, int width, int height, List<KeyValuePair<string, int>> parts,
                                    Color[] colours, string centreText, string centreCaption)
        {
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            float scale = graphics.DpiX / 96f;
            int total = parts.Sum(part => part.Value);
            float diameter = Math.Min(height - 8 * scale, width * 0.42f);
            float ringWidth = diameter * 0.2f;
            float ringTop = (height - diameter) / 2f;

            RectangleF ringArea = new RectangleF(
                4 * scale + ringWidth / 2f,
                ringTop + ringWidth / 2f,
                diameter - ringWidth,
                diameter - ringWidth);

            using (Pen emptyPen = new Pen(Color.FromArgb(240, 225, 230), ringWidth))
            {
                graphics.DrawEllipse(emptyPen, ringArea);
            }

            if (total > 0)
            {
                float startAngle = -90f;

                for (int index = 0; index < parts.Count; index++)
                {
                    float sweepAngle = parts[index].Value * 360f / total;

                    if (sweepAngle > 0)
                    {
                        using (Pen partPen = new Pen(colours[index % colours.Length], ringWidth))
                        {
                            graphics.DrawArc(partPen, ringArea, startAngle, sweepAngle);
                        }
                    }

                    startAngle += sweepAngle;
                }
            }

            using (Font numberFont = new Font("Segoe UI", 16F, FontStyle.Bold))
            using (Font captionFont = new Font("Segoe UI", 8.4F))
            using (Font legendFont = new Font("Segoe UI", 10F))
            using (SolidBrush numberBrush = new SolidBrush(Color.FromArgb(139, 30, 63)))
            using (SolidBrush captionBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            using (SolidBrush legendBrush = new SolidBrush(Color.FromArgb(90, 60, 72)))
            {
                string shownCaption = total > 0 ? centreCaption : "no " + centreCaption + " yet";
                SizeF numberSize = graphics.MeasureString(centreText, numberFont);
                SizeF captionSize = graphics.MeasureString(shownCaption, captionFont);
                float centreX = ringArea.X + ringArea.Width / 2f;
                float blockTop = ringArea.Y + (ringArea.Height - numberSize.Height - captionSize.Height) / 2f;

                graphics.DrawString(centreText, numberFont, numberBrush, centreX - numberSize.Width / 2f, blockTop);
                graphics.DrawString(shownCaption, captionFont, captionBrush, centreX - captionSize.Width / 2f, blockTop + numberSize.Height);

                float legendLeft = ringArea.Right + ringWidth / 2f + 28 * scale;
                float rowHeight = 30 * scale;
                float legendTop = (height - rowHeight * parts.Count) / 2f;
                float dotSize = 11 * scale;

                for (int index = 0; index < parts.Count; index++)
                {
                    float rowTop = legendTop + index * rowHeight;
                    string percentText = total > 0 ? Math.Round(parts[index].Value * 100.0 / total) + "%" : "0%";
                    string legendText = parts[index].Key + "   " + parts[index].Value + " (" + percentText + ")";
                    SizeF legendSize = graphics.MeasureString(legendText, legendFont);

                    using (SolidBrush dotBrush = new SolidBrush(colours[index % colours.Length]))
                    {
                        graphics.FillEllipse(dotBrush, legendLeft, rowTop + (rowHeight - dotSize) / 2f, dotSize, dotSize);
                    }

                    graphics.DrawString(legendText, legendFont, legendBrush,
                        legendLeft + dotSize + 8 * scale, rowTop + (rowHeight - legendSize.Height) / 2f);
                }
            }
        }

        // Displays banned users along with their ban dates and report reasons
        private void AddBannedUsersCard(List<AssistantBannedUser> bannedUsers)
        {
            RoundedPanel card = CreateCard("Banned accounts",
                bannedUsers.Count + (bannedUsers.Count == 1 ? " account is" : " accounts are") + " banned", 100);

            int top = 84;

            if (bannedUsers.Count == 0)
            {
                top = AddDetailRow(card, "", "No banned accounts", top);
            }

            foreach (AssistantBannedUser bannedUser in bannedUsers)
            {
                string bannedDate = bannedUser.BannedAt.HasValue
                    ? "Banned " + bannedUser.BannedAt.Value.ToString("dd MMM yyyy")
                    : "Ban date not recorded";

                string reasons = bannedUser.Reasons.Count == 0
                    ? "No reports"
                    : string.Join(", ", bannedUser.Reasons);

                top = AddDetailRow(card, bannedUser.Name,
                    "@" + bannedUser.Username + "  ·  " + bannedDate + Environment.NewLine + reasons, top);
            }

            card.Height = top + 14;

            AddCardRow(card);
        }

        // Displays monthly trends for matches, likes and dislikes
        private void AddMatchTrendCard(TrendStatistics trends)
        {
            RoundedPanel card = CreateCard("Matches and swipes",
                trends.MatchMonthCounts.Sum() + " matches in the last " + TrendStatistics.MatchMonthCount + " months", 520);

            int top = AddSectionTitle(card, "Matches per month", 78);

            int[] matchCounts = trends.MatchMonthCounts.ToArray();
            string[] matchMonths = trends.MatchMonthNames.ToArray();

            Panel matchChart = new Panel();
            matchChart.BackColor = Color.White;
            matchChart.Location = new Point(20, top);
            matchChart.Size = new Size(card.Width - 40, 170);
            matchChart.Paint += (sender, e) => DrawBarChart(e.Graphics, matchChart.Width, matchChart.Height, matchCounts, matchMonths);
            card.Controls.Add(matchChart);

            top = AddSectionTitle(card, "Likes and dislikes per month", top + 170 + 16);

            int[] likeCounts = trends.LikeMonthCounts.ToArray();
            int[] dislikeCounts = trends.DislikeMonthCounts.ToArray();
            string[] swipeMonths = trends.SwipeMonthNames.ToArray();

            Panel swipeChart = new Panel();
            swipeChart.BackColor = Color.White;
            swipeChart.Location = new Point(20, top);
            swipeChart.Size = new Size(card.Width - 40, 190);
            swipeChart.Paint += (sender, e) => DrawGroupedBarChart(e.Graphics, swipeChart.Width, swipeChart.Height,
                likeCounts, dislikeCounts, swipeMonths, "Likes", "Dislikes");
            card.Controls.Add(swipeChart);

            card.Height = top + 190 + 18;

            AddCardRow(card);
        }

        // Displays the most common interests among user profiles
        private void AddInterestsCard(TrendStatistics trends)
        {
            int rowHeight = 30;
            List<KeyValuePair<string, int>> interests = trends.TopInterests;

            RoundedPanel card = CreateCard("Top interests",
                "Most common interests across " + trends.ProfileCount + " profiles", 84 + interests.Count * rowHeight + 16);

            Panel interestsChart = new Panel();
            interestsChart.BackColor = Color.White;
            interestsChart.Location = new Point(20, 80);
            interestsChart.Size = new Size(card.Width - 40, interests.Count * rowHeight);
            interestsChart.Paint += (sender, e) => DrawLocationBars(e.Graphics, interestsChart.Width, rowHeight, interests);
            card.Controls.Add(interestsChart);

            AddCardRow(card);
        }

        // Displays messaging activity by day of the week and time of day
        private void AddBusiestTimesCard(TrendStatistics trends)
        {
            int[] dayTotals = AdminAssistantTools.GetMessagesByDay(trends);
            int[] slotTotals = AdminAssistantTools.GetMessagesByTimeSlot(trends);
            string[] dayNames = AdminAssistantTools.WeekDayNames.Select(day => day.Substring(0, 3)).ToArray();
            string[] slotNames = AdminAssistantTools.TimeSlotNames.Select(slot => slot.Substring(0, 5)).ToArray();

            RoundedPanel card = CreateCard("Busiest times", "All " + dayTotals.Sum() + " messages by day and time", 520);

            int top = AddSectionTitle(card, "Messages by day of the week", 78);

            Panel dayChart = new Panel();
            dayChart.BackColor = Color.White;
            dayChart.Location = new Point(20, top);
            dayChart.Size = new Size(card.Width - 40, 170);
            dayChart.Paint += (sender, e) => DrawBarChart(e.Graphics, dayChart.Width, dayChart.Height, dayTotals, dayNames);
            card.Controls.Add(dayChart);

            top = AddSectionTitle(card, "Messages by time of day (start of each 4 hours)", top + 170 + 16);

            Panel slotChart = new Panel();
            slotChart.BackColor = Color.White;
            slotChart.Location = new Point(20, top);
            slotChart.Size = new Size(card.Width - 40, 170);
            slotChart.Paint += (sender, e) => DrawBarChart(e.Graphics, slotChart.Width, slotChart.Height, slotTotals, slotNames);
            card.Controls.Add(slotChart);

            card.Height = top + 170 + 18;

            AddCardRow(card);
        }

        // Draws grouped bars to compare two sets of data
        private void DrawGroupedBarChart(Graphics graphics, int width, int height, int[] firstCounts, int[] secondCounts,
                                         string[] labels, string firstName, string secondName)
        {
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int legendHeight = 22;
            int bottom = height - 26;
            int top = legendHeight + 22;
            int chartHeight = bottom - top;
            int slotWidth = width / Math.Max(1, labels.Length);
            int barWidth = Math.Min(40, slotWidth * 28 / 100);
            int biggestCount = Math.Max(1, Math.Max(firstCounts.Max(), secondCounts.Max()));

            Color firstColour = Color.FromArgb(139, 30, 63);
            Color secondColour = Color.FromArgb(232, 180, 195);

            using (Font numberFont = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (Font labelFont = new Font("Segoe UI", 9F))
            using (Pen axisPen = new Pen(Color.FromArgb(236, 220, 226), 2))
            using (SolidBrush firstBrush = new SolidBrush(firstColour))
            using (SolidBrush secondBrush = new SolidBrush(secondColour))
            using (SolidBrush numberBrush = new SolidBrush(Color.FromArgb(90, 60, 72)))
            using (SolidBrush labelBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            {
                float legendX = width;
                string[] legendNames = { secondName, firstName };
                SolidBrush[] legendBrushes = { secondBrush, firstBrush };

                for (int index = 0; index < legendNames.Length; index++)
                {
                    SizeF legendSize = graphics.MeasureString(legendNames[index], labelFont);
                    legendX -= legendSize.Width;
                    graphics.DrawString(legendNames[index], labelFont, labelBrush, legendX, 0);
                    legendX -= 16;
                    graphics.FillRectangle(legendBrushes[index], legendX, (legendSize.Height - 11) / 2, 11, 11);
                    legendX -= 18;
                }

                graphics.DrawLine(axisPen, 0, bottom, width, bottom);

                for (int index = 0; index < labels.Length; index++)
                {
                    float groupCentre = index * slotWidth + slotWidth / 2f;
                    int[] values = { firstCounts[index], secondCounts[index] };
                    SolidBrush[] brushes = { firstBrush, secondBrush };

                    for (int series = 0; series < 2; series++)
                    {
                        float barX = groupCentre - barWidth - 3 + series * (barWidth + 6);
                        int barHeight = values[series] * chartHeight / biggestCount;

                        graphics.FillRectangle(brushes[series], barX, bottom - barHeight, barWidth, barHeight);

                        string countText = values[series].ToString();
                        SizeF countSize = graphics.MeasureString(countText, numberFont);
                        graphics.DrawString(countText, numberFont, numberBrush,
                            barX + (barWidth - countSize.Width) / 2, bottom - barHeight - countSize.Height);
                    }

                    SizeF labelSize = graphics.MeasureString(labels[index], labelFont);
                    graphics.DrawString(labels[index], labelFont, labelBrush, groupCentre - labelSize.Width / 2, bottom + 4);
                }
            }
        }

        // Displays profile statistics including average age, matches, gender and locations
        private void AddProfileStatisticsCard(Dictionary<string, int> genderCounts, List<KeyValuePair<string, int>> topLocations)
        {
            RoundedPanel card = CreateCard("Profile statistics", "Overview of all dating profiles", 350);

            string[] values = { tools.LastProfileCount.ToString(), tools.LastAverageAge + " yrs", tools.LastTotalMatches.ToString() };
            string[] captions = { "Total profiles", "Average age", "Total matches" };
            AddNumberTiles(card, 78, values, captions);

            Label genderTitle = CreateCardLabel("Gender distribution", 10.2F, FontStyle.Bold, Color.FromArgb(40, 30, 35));
            genderTitle.Location = new Point(20, 194);
            card.Controls.Add(genderTitle);

            Panel genderBar = new Panel();
            genderBar.BackColor = Color.White;
            genderBar.Location = new Point(20, 224);
            genderBar.Size = new Size(card.Width - 40, 52);
            genderBar.Paint += (sender, e) => DrawGenderBar(e.Graphics, genderBar.Width, genderCounts, false);
            card.Controls.Add(genderBar);

            string locationText = "Top locations: " + string.Join(",  ",
                topLocations.Select(location => location.Key + " (" + location.Value + ")"));

            Label locationLabel = CreateCardLabel(locationText, 10.2F, FontStyle.Regular, Color.FromArgb(100, 80, 88));
            locationLabel.MaximumSize = new Size(card.Width - 40, 0);
            locationLabel.Location = new Point(20, 292);
            card.Controls.Add(locationLabel);

            AddCardRow(card);
        }

        // Creates a rounded card with a title and subtitle
        private RoundedPanel CreateCard(string title, string subtitle, int height)
        {
            RoundedPanel card = new RoundedPanel();
            card.BackColor = Color.White;
            card.BorderColor = Color.FromArgb(232, 205, 213);
            card.CornerRadius = 14;
            card.Size = new Size(Math.Min(620, GetRowWidth() * 70 / 100), height);

            Label titleLabel = CreateCardLabel(title, 12F, FontStyle.Bold, Color.FromArgb(40, 30, 35));
            titleLabel.Location = new Point(20, 16);
            card.Controls.Add(titleLabel);

            Label subtitleLabel = CreateCardLabel(subtitle, 9.6F, FontStyle.Regular, Color.FromArgb(130, 100, 112));
            subtitleLabel.Location = new Point(20, 44);
            card.Controls.Add(subtitleLabel);

            return card;
        }

        // Adds statistic tiles with their values and captions
        private void AddNumberTiles(RoundedPanel card, int top, string[] values, string[] captions)
        {
            int gap = 10;
            int tileWidth = (card.Width - 40 - gap * (values.Length - 1)) / values.Length;

            for (int index = 0; index < values.Length; index++)
            {
                RoundedPanel tile = new RoundedPanel();
                tile.BackColor = Color.FromArgb(253, 240, 244);
                tile.CornerRadius = 10;
                tile.Location = new Point(20 + index * (tileWidth + gap), top);
                tile.Size = new Size(tileWidth, 98);

                Label valueLabel = CreateCardLabel(values[index], 19F, FontStyle.Bold, Color.FromArgb(139, 30, 63));
                valueLabel.Location = new Point(12, 6);
                tile.Controls.Add(valueLabel);

                Label captionLabel = CreateCardLabel(captions[index], 9.6F, FontStyle.Regular, Color.FromArgb(100, 80, 88));
                captionLabel.Location = new Point(14, 66);
                tile.Controls.Add(captionLabel);

                card.Controls.Add(tile);
            }
        }

        // Creates a label with the specified font and colour
        private Label CreateCardLabel(string text, float size, FontStyle style, Color colour)
        {
            Label label = new Label();
            label.AutoSize = true;
            label.BackColor = Color.Transparent;
            label.Font = new Font("Segoe UI", size, style);
            label.ForeColor = colour;
            label.Text = text;
            return label;
        }

        // Draws a segmented bar showing the gender distribution
        private void DrawGenderBar(Graphics graphics, int width, Dictionary<string, int> genderCounts, bool showPercent)
        {
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int total = genderCounts.Values.Sum();

            if (total == 0)
            {
                return;
            }

            float barX = 0;
            int legendX = 0;

            using (Font legendFont = new Font("Segoe UI", 9.6F))
            {
                foreach (KeyValuePair<string, int> gender in genderCounts.OrderByDescending(gender => gender.Value))
                {
                    Color colour = GetGenderColour(gender.Key);
                    float segmentWidth = gender.Value * (float)width / total;

                    using (SolidBrush brush = new SolidBrush(colour))
                    {
                        graphics.FillRectangle(brush, barX, 0, segmentWidth, 14);
                        graphics.FillEllipse(brush, legendX, 30, 10, 10);
                    }

                    string legendText = gender.Key + " " + gender.Value;

                    if (showPercent)
                    {
                        legendText += " (" + Math.Round(gender.Value * 100.0 / total) + "%)";
                    }

                    using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(100, 80, 88)))
                    {
                        graphics.DrawString(legendText, legendFont, textBrush, legendX + 14, 25);
                    }

                    barX += segmentWidth;
                    legendX += 14 + (int)graphics.MeasureString(legendText, legendFont).Width + 16;
                }
            }
        }

        // Returns the colour assigned to each gender
        private Color GetGenderColour(string gender)
        {
            if (gender == "Female")
            {
                return Color.FromArgb(139, 30, 63);
            }

            if (gender == "Male")
            {
                return Color.FromArgb(196, 130, 153);
            }

            if (gender == "Other")
            {
                return Color.FromArgb(232, 200, 210);
            }

            return Color.FromArgb(196, 160, 120);
        }

        // Adds a card to the chat panel
        private void AddCardRow(RoundedPanel card)
        {
            Panel row = new Panel();
            row.BackColor = flowLayoutPanelChat.BackColor;
            row.Width = GetRowWidth();
            row.Height = card.Height;
            row.Margin = new Padding(0, 0, 0, 12);
            row.Controls.Add(card);

            flowLayoutPanelChat.Controls.Add(row);
            ScrollToBottom();
        }

        // Calculates the available width for a chat row
        private int GetRowWidth()
        {
            return flowLayoutPanelChat.ClientSize.Width
                 - flowLayoutPanelChat.Padding.Horizontal
                 - SystemInformation.VerticalScrollBarWidth;
        }

        // Adjusts the width of chat rows when the panel is resized
        private void FlowLayoutPanelChat_Resize(object sender, EventArgs e)
        {
            int rowWidth = GetRowWidth();

            foreach (Control row in flowLayoutPanelChat.Controls)
            {
                row.Width = rowWidth;
            }
        }

        // Disables chat controls while the assistant is processing a question
        private void SetBusy(bool isBusy)
        {
            textBoxMessage.Enabled = !isBusy;
            buttonSend.Enabled = !isBusy;
            buttonSuggestionUsers.Enabled = !isBusy;
            buttonSuggestionDeactivated.Enabled = !isBusy;
            buttonSuggestionStatistics.Enabled = !isBusy;
            buttonClearChat.Enabled = !isBusy;

            if (!isBusy)
            {
                textBoxMessage.Focus();
            }
        }

        // Sends the selected suggested question using its assigned tool
        private void ButtonSuggestion_Click(object? sender, EventArgs e)
        {
            if (sender is Button suggestionButton)
            {
                if (suggestionButton == buttonSuggestionUsers)
                {
                    forcedToolName = "count_users";
                }
                else if (suggestionButton == buttonSuggestionDeactivated)
                {
                    forcedToolName = "get_recent_activity";
                }
                else if (suggestionButton == buttonSuggestionStatistics)
                {
                    forcedToolName = "get_profile_statistics";
                }

                textBoxMessage.Text = suggestionButton.Text;
                buttonSend.PerformClick();
            }
        }

        // Sends the message when the Enter key is pressed
        private void TextBoxMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                buttonSend.PerformClick();
            }
        }

        // Highlights the message box border when the admin clicks into it
        private void TextBoxMessage_Enter(object sender, EventArgs e)
        {
            roundedPanelMessage.BorderColor = focusBorderColour;
        }

        // Restores the normal border colour when focus is lost
        private void TextBoxMessage_Leave(object sender, EventArgs e)
        {
            roundedPanelMessage.BorderColor = normalBorderColour;
        }

        // Puts the cursor in the message box when the panel is clicked
        private void RoundedPanelMessage_Click(object sender, EventArgs e)
        {
            textBoxMessage.Focus();
        }

        private void labelAssistantSubtitle_Click(object sender, EventArgs e)
        {

        }
    }
}