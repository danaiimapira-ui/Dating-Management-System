using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DateConnect
{
    // Admin insights page that displays user groups, churn predictions, platform trends and safety statistics
    public partial class AdminInsightsForm : Form
    {
        private readonly Color[] groupColours =
        {
            Color.FromArgb(139, 30, 63),
            Color.FromArgb(196, 130, 153),
            Color.FromArgb(196, 160, 120),
            Color.FromArgb(110, 80, 95),
            Color.FromArgb(232, 180, 195)
        };

        private readonly string[] comparisonNames = { "Likes", "Messages", "Photos", "Age" };

        private List<UserGroup> userGroups = new List<UserGroup>();
        private string userGroupsMessage = "Finding user groups...";

        private readonly List<Rectangle> tileAreas = new List<Rectangle>();
        private readonly List<PointF> scatterPoints = new List<PointF>();
        private readonly List<UserFeatures> scatterUsers = new List<UserFeatures>();
        private readonly List<int> scatterGroupIndexes = new List<int>();
        private readonly List<RectangleF> comparisonBars = new List<RectangleF>();
        private readonly List<string> comparisonBarTexts = new List<string>();
        private string currentToolTipText = "";
        private int selectedGroupCount = 3;

        private readonly Color[] riskColours =
        {
            Color.FromArgb(139, 30, 63),
            Color.FromArgb(196, 130, 153),
            Color.FromArgb(196, 160, 120)
        };

        private ChurnPredictor? churnPredictor;
        private string churnMessage = "Training the model...";
        private bool churnLoaded = false;

        private readonly string[] statusNames = { "Active", "Reactivated", "Deactivated", "Banned", "Deleted" };

        private readonly Color[] statusColours =
        {
            Color.FromArgb(139, 30, 63),
            Color.FromArgb(212, 83, 126),
            Color.FromArgb(237, 147, 177),
            Color.FromArgb(110, 80, 95),
            Color.FromArgb(211, 196, 201)
        };

        private readonly Color[] heatColours =
        {
            Color.FromArgb(251, 234, 240),
            Color.FromArgb(240, 194, 209),
            Color.FromArgb(216, 138, 163),
            Color.FromArgb(176, 74, 108),
            Color.FromArgb(122, 27, 56)
        };

        private readonly string[] dayNames = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

        private TrendStatistics? trendStatistics;
        private string trendsMessage = "Loading trends...";
        private bool trendsLoaded = false;
        private SafetyStatistics? safetyStatistics;
        private string safetyMessage = "Loading safety data...";
        private readonly string[] outcomeNames = { "Banned", "Dismissed", "Pending" };
        private readonly Color[] outcomeColours =
        {
            Color.FromArgb(139, 30, 63),
            Color.FromArgb(180, 169, 173),
            Color.FromArgb(232, 180, 195)
        };
        private int selectedOutcomeIndex = -1;
        private Point outcomeCentre;
        private int outcomeOuterRadius = 0;
        private int outcomeInnerRadius = 0;
        private readonly List<RectangleF> outcomeLegendAreas = new List<RectangleF>();
        private string registrationRange = "3 months";
        private int selectedStatusIndex = -1;
        private Point donutCentre;
        private int donutOuterRadius = 0;
        private int donutInnerRadius = 0;
        private readonly List<RectangleF> statusLegendAreas = new List<RectangleF>();
        private readonly Dictionary<Control, List<KeyValuePair<RectangleF, string>>> hoverAreas =
            new Dictionary<Control, List<KeyValuePair<RectangleF, string>>>();

        // Initialises the form and sets up the group selection menu and registration range buttons
        public AdminInsightsForm()
        {
            InitializeComponent();
            BuildGroupCountMenu();
            HighlightRangeButton();
            roundedPanelRegistrationsCard.Resize += RoundedPanelRegistrationsCard_Resize;
            this.Load += AdminInsightsForm_Load;
        }

        // Adjusts the layout and loads the user groups
        private async void AdminInsightsForm_Load(object? sender, EventArgs e)
        {
            FitToText();
            await LoadUserGroups();
        }

        // Adjusts the panels and tables to prevent text from being cut off
        private void FitToText()
        {
            using (Graphics graphics = CreateGraphics())
            using (Font nameFont = new Font("Segoe UI", 10.2F, FontStyle.Bold))
            using (Font countFont = new Font("Segoe UI", 18F, FontStyle.Bold))
            using (Font detailFont = new Font("Segoe UI", 9F))
            {
                int nameHeight = GetTextHeight(graphics, nameFont);
                int countHeight = GetTextHeight(graphics, countFont);
                int detailHeight = GetTextHeight(graphics, detailFont);

                int groupTileHeight = 10 + nameHeight + 2 + countHeight + 4 + detailHeight + 4 + detailHeight + 12;
                int groupsExtra = 26 + groupTileHeight + 2 - panelGroupsChart.Height;

                if (groupsExtra > 0)
                {
                    panelGroupsChart.Height += groupsExtra;
                    panelGroupsArea.Height += groupsExtra;
                }

                int riskTileHeight = 10 + nameHeight + 2 + countHeight + 4 + detailHeight + 12;
                int riskExtra = riskTileHeight + 12 - panelRiskLevels.Height;

                if (riskExtra > 0)
                {
                    panelRiskLevels.Height += riskExtra;
                    panelChurnArea.Height += riskExtra;
                }
            }

            FitGridToText(dataGridViewMembers);
            FitGridToText(dataGridViewRisk);
        }

        // Adjusts the table row and header heights based on the font size
        private static void FitGridToText(DataGridView grid)
        {
            Font rowFont = grid.DefaultCellStyle.Font ?? grid.Font;
            Font headerFont = grid.ColumnHeadersDefaultCellStyle.Font ?? grid.Font;

            int rowHeight = TextRenderer.MeasureText("Ag", rowFont).Height + 22;
            int headerHeight = TextRenderer.MeasureText("Ag", headerFont).Height + 20;

            grid.RowTemplate.Height = Math.Max(grid.RowTemplate.Height, rowHeight);
            grid.ColumnHeadersHeight = Math.Max(grid.ColumnHeadersHeight, headerHeight);
        }

        // Calculates the text height using the specified font
        private static int GetTextHeight(Graphics graphics, Font font)
        {
            return (int)Math.Ceiling(graphics.MeasureString("Ag", font).Height);
        }

        // Runs K-Means clustering in the background and displays the user groups and results
        private async Task LoadUserGroups()
        {
            buttonRerunGroups.Enabled = false;
            userGroups = new List<UserGroup>();
            userGroupsMessage = "Finding user groups...";
            HideMembers();
            InvalidateGroupCharts();

            int groupCount = selectedGroupCount;
            UserGroupClustering clustering = new UserGroupClustering();
            userGroups = await Task.Run(() => clustering.FindGroups(groupCount));
            userGroupsMessage = clustering.Message;

            labelGroupsSubtitle.Text = "Grouped by engagement over the last " + UserGroupClustering.RecentDays +
                                       " days using K-Means clustering  ·  " + clustering.UserCount +
                                       " profiles  ·  Select a group to view its members";

            if (userGroups.Count > 0)
            {
                labelDaviesBouldin.Text = "Davies-Bouldin index " + clustering.DaviesBouldinIndex.ToString("0.00") + "  ·  lower is better";
                labelAverageDistance.Text = "Average distance to centre " + clustering.AverageDistance.ToString("0.000");
                labelLastRun.Text = "Last run " + clustering.LastRun.ToString("dd MMM, HH:mm");
            }
            else
            {
                labelDaviesBouldin.Text = "Davies-Bouldin index –";
                labelAverageDistance.Text = "Average distance to centre –";
                labelLastRun.Text = "Last run –";
            }

            InvalidateGroupCharts();
            buttonRerunGroups.Enabled = true;
        }

        // Runs the user group clustering again
        private async void ButtonRerunGroups_Click(object sender, EventArgs e)
        {
            await LoadUserGroups();
        }

        // Creates a dropdown menu for selecting between 2 and 5 user groups
        private void BuildGroupCountMenu()
        {
            contextMenuGroupCount.Renderer = new ToolStripProfessionalRenderer(new GroupMenuColourTable());

            for (int groupCount = 2; groupCount <= 5; groupCount++)
            {
                ToolStripMenuItem menuItem = new ToolStripMenuItem(groupCount + " groups");
                menuItem.Tag = groupCount;
                menuItem.ForeColor = Color.FromArgb(139, 30, 63);
                menuItem.Padding = new Padding(8, 6, 8, 6);
                menuItem.Click += GroupCountMenuItem_Click;
                contextMenuGroupCount.Items.Add(menuItem);
            }

            UpdateGroupCountMenu();
        }

        // Opens the group count dropdown menu
        private void GroupCountBox_Click(object? sender, EventArgs e)
        {
            if (!buttonRerunGroups.Enabled)
            {
                return;
            }

            contextMenuGroupCount.MinimumSize = new Size(roundedPanelGroupCount.Width, 0);
            contextMenuGroupCount.Show(roundedPanelGroupCount, new Point(0, roundedPanelGroupCount.Height + 4));
        }

        // Updates the selected group count and runs the clustering again
        private async void GroupCountMenuItem_Click(object? sender, EventArgs e)
        {
            if (sender is not ToolStripMenuItem menuItem || menuItem.Tag is not int groupCount)
            {
                return;
            }

            if (groupCount == selectedGroupCount || !buttonRerunGroups.Enabled)
            {
                return;
            }

            selectedGroupCount = groupCount;
            UpdateGroupCountMenu();
            await LoadUserGroups();
        }

        // Displays the selected group count and highlights the selected menu option
        private void UpdateGroupCountMenu()
        {
            labelGroupCountValue.Text = selectedGroupCount.ToString();

            foreach (ToolStripMenuItem menuItem in contextMenuGroupCount.Items)
            {
                bool isSelected = (int)menuItem.Tag! == selectedGroupCount;
                menuItem.BackColor = isSelected ? Color.FromArgb(253, 240, 244) : Color.White;
                menuItem.Font = new Font("Segoe UI", 9.6F, isSelected ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        // Displays the user groups tab
        private void LabelTabGroups_Click(object? sender, EventArgs e)
        {
            ShowTab(labelTabGroups);
        }

        // Displays the churn prediction tab and loads the predictions if needed
        private async void LabelTabChurn_Click(object? sender, EventArgs e)
        {
            ShowTab(labelTabChurn);

            if (!churnLoaded)
            {
                await LoadChurn();
            }
        }

        // Displays the trends tab and loads the statistics if needed
        private async void LabelTabTrends_Click(object? sender, EventArgs e)
        {
            ShowTab(labelTabTrends);

            if (!trendsLoaded)
            {
                await LoadTrends();
            }
        }

        // Displays the safety tab and loads the safety statistics
        private async void LabelTabSafety_Click(object? sender, EventArgs e)
        {
            ShowTab(labelTabSafety);
            await LoadSafety();
        }

        // Displays the selected tab, hides the other tabs and updates the tab highlight
        private void ShowTab(Label activeTab)
        {
            if (activeTab != labelTabGroups)
            {
                HideMembers();
            }

            panelGroupsArea.Visible = activeTab == labelTabGroups;
            panelChurnArea.Visible = activeTab == labelTabChurn;
            panelTrendsArea.Visible = activeTab == labelTabTrends;
            panelSafetyArea.Visible = activeTab == labelTabSafety;

            labelTabGroups.ForeColor = Color.FromArgb(130, 100, 112);
            labelTabChurn.ForeColor = Color.FromArgb(130, 100, 112);
            labelTabTrends.ForeColor = Color.FromArgb(130, 100, 112);
            labelTabSafety.ForeColor = Color.FromArgb(130, 100, 112);
            activeTab.ForeColor = Color.FromArgb(139, 30, 63);
            panelTabUnderline.Left = activeTab.Left;
            panelTabUnderline.Width = activeTab.Width;
            panelMain.AutoScrollPosition = new Point(0, 0);
        }

        // Trains the logistic regression model in the background and displays users at risk and model performance metrics
        private async Task LoadChurn()
        {
            churnLoaded = true;
            buttonRetrainChurn.Enabled = false;
            churnPredictor = null;
            churnMessage = "Training the model...";
            dataGridViewRisk.Rows.Clear();
            panelRiskLevels.Invalidate();
            panelWarningSigns.Invalidate();

            ChurnPredictor predictor = new ChurnPredictor();
            bool succeeded = await Task.Run(() => predictor.Run());

            labelChurnSubtitle.Text = "Predicted by logistic regression (ML.NET)  ·  trained on " + predictor.TrainingCount +
                                      " users with activity  ·  " + ChurnPredictor.FoldCount +
                                      "-fold cross-validation with balanced classes  ·  " + predictor.LeftOutCount +
                                      " users with no activity left out";

            if (succeeded)
            {
                churnPredictor = predictor;

                foreach (UserRisk risk in predictor.UsersAtRisk)
                {
                    dataGridViewRisk.Rows.Add(risk.Username, risk.Probability,
                        GetLastActiveText(risk.DaysSinceLastActivity), risk.Reason);
                }

                dataGridViewRisk.ClearSelection();
                labelAccuracy.Text = "Accuracy " + FormatMetric(predictor.Accuracy * 100, "0") + "%";
                labelAreaUnderCurve.Text = "AUC " + FormatMetric(predictor.AreaUnderCurve, "0.00") + "  ·  1.0 is perfect";
                labelF1Score.Text = "F1 score " + FormatMetric(predictor.F1Score, "0.00");
                labelChurnLastRun.Text = "Last trained " + predictor.LastRun.ToString("dd MMM, HH:mm");
            }
            else
            {
                churnMessage = predictor.Message;
                labelAccuracy.Text = "Accuracy –";
                labelAreaUnderCurve.Text = "AUC –";
                labelF1Score.Text = "F1 score –";
                labelChurnLastRun.Text = "Last trained –";
            }

            panelRiskLevels.Invalidate();
            panelWarningSigns.Invalidate();
            buttonRetrainChurn.Enabled = true;
        }

        // Retrains the churn prediction model
        private async void ButtonRetrainChurn_Click(object? sender, EventArgs e)
        {
            await LoadChurn();
        }

        // Formats the metric value or returns a dash if the value is unavailable
        private static string FormatMetric(double value, string format)
        {
            return double.IsNaN(value) ? "–" : value.ToString(format);
        }

        // Returns text showing how many days ago the user was last active
        private static string GetLastActiveText(int days)
        {
            if (days <= 0)
            {
                return "Today";
            }

            if (days == 1)
            {
                return "1 day ago";
            }

            return days + " days ago";
        }

        // Draws cards showing the number of users in each churn risk category
        private void PanelRiskLevels_Paint(object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (churnPredictor == null)
            {
                using (Font messageFont = new Font("Segoe UI", 10F))
                using (SolidBrush messageBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
                {
                    graphics.DrawString(churnMessage, messageFont, messageBrush, 2, 10);
                }

                return;
            }

            string[] names = { "High risk", "Medium risk", "Low risk" };
            string[] ranges = { "70% chance or more", "40% to 70%", "Under 40%" };
            int[] counts = { churnPredictor.HighRiskCount, churnPredictor.MediumRiskCount, churnPredictor.LowRiskCount };

            int gap = 12;
            int tileWidth = (panelRiskLevels.Width - gap * 2) / 3;
            int tileHeight = panelRiskLevels.Height - 12;

            using (Font nameFont = new Font("Segoe UI", 10.2F, FontStyle.Bold))
            using (Font countFont = new Font("Segoe UI", 18F, FontStyle.Bold))
            using (Font detailFont = new Font("Segoe UI", 9F))
            using (SolidBrush tileBrush = new SolidBrush(Color.FromArgb(253, 240, 244)))
            using (SolidBrush nameBrush = new SolidBrush(Color.FromArgb(40, 30, 35)))
            using (SolidBrush countBrush = new SolidBrush(Color.FromArgb(139, 30, 63)))
            using (SolidBrush detailBrush = new SolidBrush(Color.FromArgb(100, 80, 88)))
            {
                for (int index = 0; index < names.Length; index++)
                {
                    Rectangle tile = new Rectangle(index * (tileWidth + gap), 0, tileWidth, tileHeight);

                    using (GraphicsPath tilePath = RoundedPanel.CreateRoundedPath(tile, 10))
                    {
                        graphics.FillPath(tileBrush, tilePath);
                    }

                    int nameHeight = GetTextHeight(graphics, nameFont);
                    int countTop = 10 + nameHeight + 2;
                    int rangeTop = countTop + GetTextHeight(graphics, countFont) + 4;

                    using (SolidBrush dotBrush = new SolidBrush(riskColours[index]))
                    {
                        graphics.FillEllipse(dotBrush, tile.X + 14, tile.Y + 10 + (nameHeight - 10) / 2, 10, 10);
                    }

                    graphics.DrawString(names[index], nameFont, nameBrush, tile.X + 30, tile.Y + 10);

                    string countText = counts[index] + (counts[index] == 1 ? " user" : " users");
                    graphics.DrawString(countText, countFont, countBrush, tile.X + 12, tile.Y + countTop);
                    graphics.DrawString(ranges[index], detailFont, detailBrush, tile.X + 14, tile.Y + rangeTop);
                }
            }
        }

        // Draws horizontal bars showing the warning signs of churn and their strengths
        private void PanelWarningSigns_Paint(object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int titleBottom = DrawChartFrame(graphics, panelWarningSigns, "Top warning signs");

            if (churnPredictor == null)
            {
                return;
            }

            int left = 14;
            int barWidth = panelWarningSigns.Width - 28;
            int rowTop = titleBottom + 10;

            using (Font textFont = new Font("Segoe UI", 9.6F))
            using (Font strengthFont = new Font("Segoe UI", 8.4F))
            using (Font noteFont = new Font("Segoe UI", 8.4F, FontStyle.Italic))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(40, 30, 35)))
            using (SolidBrush mutedBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            using (SolidBrush trackBrush = new SolidBrush(Color.FromArgb(245, 235, 239)))
            {
                int textHeight = GetTextHeight(graphics, textFont);

                foreach (WarningSign sign in churnPredictor.WarningSigns)
                {
                    graphics.DrawString(sign.Text, textFont, textBrush, left, rowTop);

                    SizeF strengthSize = graphics.MeasureString(sign.StrengthText, strengthFont);
                    graphics.DrawString(sign.StrengthText, strengthFont, mutedBrush,
                        left + barWidth - strengthSize.Width, rowTop + 2);

                    Rectangle track = new Rectangle(left, rowTop + textHeight + 4, barWidth, 8);

                    using (GraphicsPath trackPath = RoundedPanel.CreateRoundedPath(track, 4))
                    {
                        graphics.FillPath(trackBrush, trackPath);
                    }

                    int fillWidth = Math.Max(8, (int)(barWidth * sign.Strength));
                    Rectangle fill = new Rectangle(left, rowTop + textHeight + 4, fillWidth, 8);
                    Color fillColour = sign.Strength >= 0.66 ? riskColours[0] : riskColours[1];

                    using (GraphicsPath fillPath = RoundedPanel.CreateRoundedPath(fill, 4))
                    using (SolidBrush fillBrush = new SolidBrush(fillColour))
                    {
                        graphics.FillPath(fillBrush, fillPath);
                    }

                    rowTop += textHeight + 4 + 8 + 14;
                }

                graphics.DrawString("Based on the weights the model learned", noteFont, mutedBrush,
                    left, panelWarningSigns.Height - GetTextHeight(graphics, noteFont) - 8);
            }
        }

        // Draws a coloured risk bar and percentage based on the user's predicted churn probability
        private void DataGridViewRisk_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != columnRiskLevel.Index || e.Graphics == null || e.Value is not double probability)
            {
                return;
            }

            e.PaintBackground(e.CellBounds, true);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Color barColour = probability >= ChurnPredictor.HighRiskLevel ? riskColours[0]
                            : probability >= ChurnPredictor.MediumRiskLevel ? riskColours[1]
                            : riskColours[2];

            Rectangle track = new Rectangle(e.CellBounds.X + 10, e.CellBounds.Y + (e.CellBounds.Height - 8) / 2,
                                            Math.Max(10, e.CellBounds.Width - 74), 8);

            using (GraphicsPath trackPath = RoundedPanel.CreateRoundedPath(track, 4))
            using (SolidBrush trackBrush = new SolidBrush(Color.FromArgb(245, 235, 239)))
            {
                e.Graphics.FillPath(trackBrush, trackPath);
            }

            Rectangle fill = new Rectangle(track.X, track.Y, Math.Max(8, (int)(track.Width * probability)), 8);

            using (GraphicsPath fillPath = RoundedPanel.CreateRoundedPath(fill, 4))
            using (SolidBrush fillBrush = new SolidBrush(barColour))
            {
                e.Graphics.FillPath(fillBrush, fillPath);
            }

            using (Font percentFont = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold))
            {
                Rectangle textArea = new Rectangle(track.Right + 8, e.CellBounds.Y, 56, e.CellBounds.Height);
                TextRenderer.DrawText(e.Graphics, Math.Round(probability * 100) + "%", percentFont, textArea,
                    Color.FromArgb(40, 30, 35), TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }

            e.Handled = true;
        }

        // Redraws all user group charts
        private void InvalidateGroupCharts()
        {
            panelGroupsChart.Invalidate();
            panelScatterChart.Invalidate();
            panelComparisonChart.Invalidate();
        }

        // Returns the colour assigned to each user group
        private Color GetGroupColour(int index)
        {
            return groupColours[index % groupColours.Length];
        }

        // Draws a segmented bar and cards showing the details of each user group
        private void PanelGroupsChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            tileAreas.Clear();

            if (userGroups.Count == 0)
            {
                using (Font messageFont = new Font("Segoe UI", 10F))
                using (SolidBrush messageBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
                {
                    graphics.DrawString(userGroupsMessage, messageFont, messageBrush, 2, 10);
                }

                return;
            }

            int width = panelGroupsChart.Width;
            int total = userGroups.Sum(group => group.Count);
            float barX = 0;

            for (int index = 0; index < userGroups.Count; index++)
            {
                float segmentWidth = userGroups[index].Count * (float)width / total;

                using (SolidBrush barBrush = new SolidBrush(GetGroupColour(index)))
                {
                    graphics.FillRectangle(barBrush, barX, 0, segmentWidth, 12);
                }

                barX += segmentWidth;
            }

            int gap = 12;
            int tileTop = 26;
            int tileWidth = (width - gap * (userGroups.Count - 1)) / userGroups.Count;
            int tileHeight = panelGroupsChart.Height - tileTop - 2;

            using (StringFormat oneLine = new StringFormat())
            using (Font nameFont = new Font("Segoe UI", 10.2F, FontStyle.Bold))
            using (Font countFont = new Font("Segoe UI", 18F, FontStyle.Bold))
            using (Font descriptionFont = new Font("Segoe UI", 9F, FontStyle.Italic))
            using (Font detailFont = new Font("Segoe UI", 9F))
            using (SolidBrush tileBrush = new SolidBrush(Color.FromArgb(253, 240, 244)))
            using (SolidBrush nameBrush = new SolidBrush(Color.FromArgb(40, 30, 35)))
            using (SolidBrush countBrush = new SolidBrush(Color.FromArgb(139, 30, 63)))
            using (SolidBrush detailBrush = new SolidBrush(Color.FromArgb(100, 80, 88)))
            {
                oneLine.Trimming = StringTrimming.EllipsisCharacter;
                oneLine.FormatFlags = StringFormatFlags.NoWrap;

                int nameHeight = GetTextHeight(graphics, nameFont);
                int detailHeight = GetTextHeight(graphics, detailFont);
                int countTop = 10 + nameHeight + 2;
                int descriptionTop = countTop + GetTextHeight(graphics, countFont) + 4;
                int detailTop = descriptionTop + detailHeight + 4;

                for (int index = 0; index < userGroups.Count; index++)
                {
                    UserGroup group = userGroups[index];
                    Rectangle tile = new Rectangle(index * (tileWidth + gap), tileTop, tileWidth, tileHeight);
                    tileAreas.Add(tile);

                    using (GraphicsPath tilePath = RoundedPanel.CreateRoundedPath(tile, 10))
                    {
                        graphics.FillPath(tileBrush, tilePath);
                    }

                    using (SolidBrush dotBrush = new SolidBrush(GetGroupColour(index)))
                    {
                        graphics.FillEllipse(dotBrush, tile.X + 14, tile.Y + 10 + (nameHeight - 10) / 2, 10, 10);
                    }

                    RectangleF nameArea = new RectangleF(tile.X + 30, tile.Y + 10, tile.Width - 40, nameHeight);
                    graphics.DrawString(group.Name, nameFont, nameBrush, nameArea, oneLine);

                    string countText = group.Count + (group.Count == 1 ? " user" : " users");
                    graphics.DrawString(countText, countFont, countBrush, tile.X + 12, tile.Y + countTop);

                    RectangleF descriptionArea = new RectangleF(tile.X + 14, tile.Y + descriptionTop, tile.Width - 24, detailHeight);
                    graphics.DrawString(group.Description, descriptionFont, detailBrush, descriptionArea, oneLine);

                    string detailText = Math.Round(group.AverageLikesSent, 1) + " likes  ·  " +
                                        Math.Round(group.AverageMessagesSent, 1) + " messages  ·  age " +
                                        Math.Round(group.AverageAge);
                    RectangleF detailArea = new RectangleF(tile.X + 14, tile.Y + detailTop, tile.Width - 24, detailHeight);
                    graphics.DrawString(detailText, detailFont, detailBrush, detailArea, oneLine);
                }
            }
        }


        private void PanelGroupsChart_MouseMove(object sender, MouseEventArgs e)
        {
            panelGroupsChart.Cursor = FindTileIndex(e.Location) == -1 ? Cursors.Default : Cursors.Hand;
        }

        // Displays the members of the selected user group
        private void PanelGroupsChart_MouseClick(object sender, MouseEventArgs e)
        {
            int tileIndex = FindTileIndex(e.Location);

            if (tileIndex != -1)
            {
                ShowMembers(tileIndex);
            }
        }

        private int FindTileIndex(Point location)
        {
            for (int index = 0; index < tileAreas.Count; index++)
            {
                if (tileAreas[index].Contains(location))
                {
                    return index;
                }
            }

            return -1;
        }

        // Displays the group members sorted by their total messages and likes sent
        private void ShowMembers(int groupIndex)
        {
            UserGroup group = userGroups[groupIndex];
            labelMembersTitle.Text = group.Name + "  ·  " + group.Count + (group.Count == 1 ? " user" : " users");

            dataGridViewMembers.Rows.Clear();

            foreach (UserFeatures member in group.Members.OrderByDescending(user => user.MessagesSent + user.LikesSent))
            {
                dataGridViewMembers.Rows.Add(member.Username, member.Age, member.LikesSent,
                    member.MessagesSent, member.Photos, member.AccountStatus);
            }

            dataGridViewMembers.ClearSelection();
            panelMembersArea.Visible = true;
            panelMain.ScrollControlIntoView(panelMembersArea);
        }

        // Draws a rounded account status label
        private void DataGridViewMembers_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != columnStatus.Index || e.Graphics == null)
            {
                return;
            }

            e.PaintBackground(e.CellBounds, true);

            string status = e.Value?.ToString() ?? "";
            bool isActive = status == "Active";
            Color pillBackColour = isActive ? Color.FromArgb(250, 228, 234) : Color.FromArgb(238, 234, 236);
            Color pillTextColour = isActive ? Color.FromArgb(139, 30, 63) : Color.FromArgb(100, 80, 88);

            using (Font pillFont = new Font("Segoe UI Semibold", 9F, FontStyle.Bold))
            {
                Size textSize = TextRenderer.MeasureText(status, pillFont);
                int pillHeight = textSize.Height + 8;
                Rectangle pill = new Rectangle(e.CellBounds.X + 10, e.CellBounds.Y + (e.CellBounds.Height - pillHeight) / 2,
                                               textSize.Width + 14, pillHeight);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (GraphicsPath pillPath = RoundedPanel.CreateRoundedPath(pill, pillHeight / 2))
                using (SolidBrush pillBrush = new SolidBrush(pillBackColour))
                {
                    e.Graphics.FillPath(pillBrush, pillPath);
                }

                TextRenderer.DrawText(e.Graphics, status, pillFont, pill, pillTextColour,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            e.Handled = true;
        }

        private void HideMembers()
        {
            panelMembersArea.Visible = false;
        }

        private void ButtonCloseMembers_Click(object sender, EventArgs e)
        {
            HideMembers();
        }

        // Draws a rounded chart border and its title
        private int DrawChartFrame(Graphics graphics, Panel chartPanel, string title)
        {
            Rectangle frame = new Rectangle(0, 0, chartPanel.Width - 1, chartPanel.Height - 1);

            using (GraphicsPath framePath = RoundedPanel.CreateRoundedPath(frame, 10))
            using (Pen framePen = new Pen(Color.FromArgb(232, 205, 213)))
            {
                graphics.DrawPath(framePen, framePath);
            }

            using (Font titleFont = new Font("Segoe UI", 10.2F, FontStyle.Bold))
            using (SolidBrush titleBrush = new SolidBrush(Color.FromArgb(40, 30, 35)))
            {
                graphics.DrawString(title, titleFont, titleBrush, 12, 10);
                return 10 + GetTextHeight(graphics, titleFont);
            }
        }

        // Displays a message when there are no user groups to draw
        private void DrawNoDataMessage(Graphics graphics, int top)
        {
            using (Font messageFont = new Font("Segoe UI", 9.6F))
            using (SolidBrush messageBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            {
                graphics.DrawString(userGroupsMessage, messageFont, messageBrush, 12, top + 8);
            }
        }

        // Draws a scatter chart of likes and messages sent by each user on a logarithmic scale, coloured by group
        private void PanelScatterChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            scatterPoints.Clear();
            scatterUsers.Clear();
            scatterGroupIndexes.Clear();

            int titleBottom = DrawChartFrame(graphics, panelScatterChart, "How users spread across groups");

            if (userGroups.Count == 0)
            {
                DrawNoDataMessage(graphics, titleBottom);
                return;
            }

            int axisHeight;
            int tickWidth;

            using (Font measureFont = new Font("Segoe UI", 8.4F))
            {
                axisHeight = GetTextHeight(graphics, measureFont);
                tickWidth = (int)Math.Ceiling(graphics.MeasureString("200", measureFont).Width);
            }

            int left = 12 + tickWidth + 8;
            int top = titleBottom + 4 + axisHeight + 10;
            int right = panelScatterChart.Width - 20;
            int bottom = panelScatterChart.Height - axisHeight * 2 - 16;

            if (right <= left || bottom <= top)
            {
                return;
            }

            float biggestMessages = 1;
            float biggestLikes = 1;

            foreach (UserGroup group in userGroups)
            {
                foreach (UserFeatures member in group.Members)
                {
                    biggestMessages = Math.Max(biggestMessages, member.ScaledMessagesSent);
                    biggestLikes = Math.Max(biggestLikes, member.ScaledLikesSent);
                }
            }

            int[] tickValues = { 0, 1, 5, 20, 50, 100, 200 };

            using (Pen axisPen = new Pen(Color.FromArgb(236, 220, 226), 2))
            using (Font axisFont = new Font("Segoe UI", 8.4F))
            using (SolidBrush axisBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            {
                graphics.DrawLine(axisPen, left, bottom, right, bottom);
                graphics.DrawLine(axisPen, left, top, left, bottom);

                foreach (int tickValue in tickValues)
                {
                    float scaledValue = (float)Math.Log(1 + tickValue);

                    if (scaledValue <= biggestMessages * 1.02f)
                    {
                        float tickX = left + scaledValue / biggestMessages * (right - left);
                        string tickText = tickValue.ToString();
                        SizeF tickSize = graphics.MeasureString(tickText, axisFont);
                        graphics.DrawString(tickText, axisFont, axisBrush, tickX - tickSize.Width / 2, bottom + 4);
                    }

                    if (scaledValue <= biggestLikes * 1.02f)
                    {
                        float tickY = bottom - scaledValue / biggestLikes * (bottom - top);
                        string tickText = tickValue.ToString();
                        SizeF tickSize = graphics.MeasureString(tickText, axisFont);
                        graphics.DrawString(tickText, axisFont, axisBrush, left - tickSize.Width - 6, tickY - tickSize.Height / 2);
                    }
                }

                string bottomTitle = "Messages sent (last " + UserGroupClustering.RecentDays + " days, log scale)";
                SizeF bottomTitleSize = graphics.MeasureString(bottomTitle, axisFont);
                graphics.DrawString(bottomTitle, axisFont, axisBrush, left + (right - left - bottomTitleSize.Width) / 2, bottom + axisHeight + 8);
                graphics.DrawString("Likes sent", axisFont, axisBrush, 12, titleBottom + 4);
            }

            for (int groupIndex = 0; groupIndex < userGroups.Count; groupIndex++)
            {
                using (SolidBrush dotBrush = new SolidBrush(Color.FromArgb(210, GetGroupColour(groupIndex))))
                {
                    foreach (UserFeatures member in userGroups[groupIndex].Members)
                    {
                        float spreadX = member.UserID * 37 % 9 - 4;
                        float spreadY = member.UserID * 53 % 9 - 4;
                        float pointX = left + member.ScaledMessagesSent / biggestMessages * (right - left) + spreadX;
                        float pointY = bottom - member.ScaledLikesSent / biggestLikes * (bottom - top) + spreadY;

                        graphics.FillEllipse(dotBrush, pointX - 4, pointY - 4, 8, 8);

                        scatterPoints.Add(new PointF(pointX, pointY));
                        scatterUsers.Add(member);
                        scatterGroupIndexes.Add(groupIndex);
                    }
                }
            }
        }

        // Displays the user's details in a tooltip when hovering over the scatter chart
        private void PanelScatterChart_MouseMove(object sender, MouseEventArgs e)
        {
            int nearestIndex = -1;
            double nearestDistance = 7;

            for (int index = 0; index < scatterPoints.Count; index++)
            {
                double distanceX = scatterPoints[index].X - e.X;
                double distanceY = scatterPoints[index].Y - e.Y;
                double distance = Math.Sqrt(distanceX * distanceX + distanceY * distanceY);

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestIndex = index;
                }
            }

            if (nearestIndex == -1)
            {
                HideChartToolTip(panelScatterChart);
                return;
            }

            UserFeatures user = scatterUsers[nearestIndex];
            string groupName = userGroups[scatterGroupIndexes[nearestIndex]].Name;
            string text = user.Username + "  ·  " + groupName + Environment.NewLine +
                          user.LikesSent + " likes  ·  " + user.MessagesSent + " messages  ·  age " + user.Age;

            ShowChartToolTip(text, panelScatterChart, e.Location);
        }

        // Draws a grouped bar chart comparing the average likes, messages, photos and age of each group
        private void PanelComparisonChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            comparisonBars.Clear();
            comparisonBarTexts.Clear();

            int titleBottom = DrawChartFrame(graphics, panelComparisonChart, "Group comparison (averages)");

            if (userGroups.Count == 0)
            {
                DrawNoDataMessage(graphics, titleBottom);
                return;
            }

            int nameHeight;

            using (Font measureFont = new Font("Segoe UI", 9F))
            {
                nameHeight = GetTextHeight(graphics, measureFont);
            }

            int left = 20;
            int top = titleBottom + 14;
            int right = panelComparisonChart.Width - 20;
            int bottom = panelComparisonChart.Height - nameHeight - 16;

            if (right <= left || bottom <= top)
            {
                return;
            }

            float slotWidth = (right - left) / (float)comparisonNames.Length;
            float barGap = 4;
            float barWidth = Math.Min(24, (slotWidth * 0.75f - barGap * (userGroups.Count - 1)) / userGroups.Count);
            float groupWidth = barWidth * userGroups.Count + barGap * (userGroups.Count - 1);

            using (Pen axisPen = new Pen(Color.FromArgb(236, 220, 226), 2))
            using (Font nameFont = new Font("Segoe UI", 9F))
            using (SolidBrush nameBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            {
                graphics.DrawLine(axisPen, left, bottom, right, bottom);

                for (int metricIndex = 0; metricIndex < comparisonNames.Length; metricIndex++)
                {
                    double biggestValue = 0;

                    foreach (UserGroup group in userGroups)
                    {
                        biggestValue = Math.Max(biggestValue, GetComparisonValue(group, metricIndex));
                    }

                    if (biggestValue == 0)
                    {
                        biggestValue = 1;
                    }

                    float slotLeft = left + metricIndex * slotWidth;
                    float barX = slotLeft + (slotWidth - groupWidth) / 2;

                    for (int groupIndex = 0; groupIndex < userGroups.Count; groupIndex++)
                    {
                        UserGroup group = userGroups[groupIndex];
                        double value = GetComparisonValue(group, metricIndex);
                        float barHeight = (float)(value / biggestValue * (bottom - top));

                        using (SolidBrush barBrush = new SolidBrush(GetGroupColour(groupIndex)))
                        {
                            graphics.FillRectangle(barBrush, barX, bottom - barHeight, barWidth, barHeight);
                        }

                        float hoverHeight = Math.Max(barHeight, 6);
                        comparisonBars.Add(new RectangleF(barX, bottom - hoverHeight, barWidth, hoverHeight));
                        comparisonBarTexts.Add(group.Name + "  ·  " + GetComparisonText(value, metricIndex));

                        barX += barWidth + barGap;
                    }

                    SizeF nameSize = graphics.MeasureString(comparisonNames[metricIndex], nameFont);
                    graphics.DrawString(comparisonNames[metricIndex], nameFont, nameBrush,
                        slotLeft + (slotWidth - nameSize.Width) / 2, bottom + 6);
                }
            }
        }

        // Returns the average value for the selected group metric
        private static double GetComparisonValue(UserGroup group, int metricIndex)
        {
            if (metricIndex == 0)
            {
                return group.AverageLikesSent;
            }

            if (metricIndex == 1)
            {
                return group.AverageMessagesSent;
            }

            if (metricIndex == 2)
            {
                return group.AveragePhotos;
            }

            return group.AverageAge;
        }

        // Returns the tooltip text for a comparison chart
        private string GetComparisonText(double value, int metricIndex)
        {
            if (metricIndex == 3)
            {
                return "average age " + Math.Round(value);
            }

            return "average " + value.ToString("0.0") + " " + comparisonNames[metricIndex].ToLower();
        }

        // Displays the group comparison details when hovering over a comparison bar
        private void PanelComparisonChart_MouseMove(object sender, MouseEventArgs e)
        {
            for (int index = 0; index < comparisonBars.Count; index++)
            {
                if (comparisonBars[index].Contains(e.Location))
                {
                    ShowChartToolTip(comparisonBarTexts[index], panelComparisonChart, e.Location);
                    return;
                }
            }

            HideChartToolTip(panelComparisonChart);
        }

        // Displays a tooltip near the mouse position
        private void ShowChartToolTip(string text, Control chartPanel, Point location)
        {
            if (text == currentToolTipText)
            {
                return;
            }

            currentToolTipText = text;
            toolTipCharts.Show(text, chartPanel, location.X + 14, location.Y + 14);
        }

        private void HideChartToolTip(Control chartPanel)
        {
            if (currentToolTipText == "")
            {
                return;
            }

            currentToolTipText = "";
            toolTipCharts.Hide(chartPanel);
        }

        private void ChartPanel_MouseLeave(object sender, EventArgs e)
        {
            HideChartToolTip((Control)sender);
        }

        private void ChartPanel_Resize(object sender, EventArgs e)
        {
            ((Control)sender).Invalidate();
        }

        // Loads the trend statistics in the background and redraws the trend charts
        private async Task LoadTrends()
        {
            trendsLoaded = true;
            trendStatistics = null;
            trendsMessage = "Loading trends...";
            selectedStatusIndex = -1;
            InvalidateTrendCharts();

            TrendStatistics statistics = new TrendStatistics();
            bool succeeded = await Task.Run(() => statistics.Load());

            if (succeeded)
            {
                trendStatistics = statistics;
            }
            else
            {
                trendsMessage = statistics.Message;
            }

            InvalidateTrendCharts();
        }

        // Redraws all trend charts
        private void InvalidateTrendCharts()
        {
            panelRegistrationsChart.Invalidate();
            panelStatusChart.Invalidate();
            panelHeatmapChart.Invalidate();
            panelMatchTrendChart.Invalidate();
            panelSwipeTrendChart.Invalidate();
            panelInterestsChart.Invalidate();
        }

        // Updates the selected registration period and redraws the chart
        private void RegistrationRangeButton_Click(object? sender, EventArgs e)
        {
            if (sender is not RoundedButton clickedButton)
            {
                return;
            }

            registrationRange = clickedButton.Text;
            HighlightRangeButton();
            panelRegistrationsChart.Invalidate();
        }

        // Keeps the registration range buttons in the top right of the card
        private void RoundedPanelRegistrationsCard_Resize(object? sender, EventArgs e)
        {
            flowLayoutPanelRegistrationRange.Left = roundedPanelRegistrationsCard.ClientSize.Width -
                                                    roundedPanelRegistrationsCard.Padding.Right -
                                                    flowLayoutPanelRegistrationRange.Width;
            flowLayoutPanelRegistrationRange.Top = roundedPanelRegistrationsCard.Padding.Top;
            flowLayoutPanelRegistrationRange.BringToFront();
        }

        // Highlights the selected range button
        private void HighlightRangeButton()
        {
            RoundedButton[] rangeButtons = { buttonRangeWeek, buttonRangeMonth, buttonRangeThreeMonths, buttonRangeAllTime };

            foreach (RoundedButton button in rangeButtons)
            {
                bool isSelected = button.Text == registrationRange;
                button.BackColor = isSelected ? Color.FromArgb(139, 30, 63) : Color.White;
                button.ForeColor = isSelected ? Color.White : Color.FromArgb(139, 30, 63);
                button.BorderColor = isSelected ? Color.FromArgb(139, 30, 63) : Color.FromArgb(223, 197, 204);
                button.HoverBackColor = isSelected ? Color.FromArgb(112, 22, 50) : Color.FromArgb(250, 228, 234);
            }
        }

        // Draws the card title and subtitle
        private int DrawCardTitle(Graphics graphics, string title, string subtitle)
        {
            using (Font titleFont = new Font("Segoe UI", 11F, FontStyle.Bold))
            using (Font subtitleFont = new Font("Segoe UI", 8.4F))
            using (SolidBrush titleBrush = new SolidBrush(Color.FromArgb(40, 30, 35)))
            using (SolidBrush subtitleBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            {
                graphics.DrawString(title, titleFont, titleBrush, 0, 0);

                int subtitleTop = GetTextHeight(graphics, titleFont) + 2;
                graphics.DrawString(subtitle, subtitleFont, subtitleBrush, 1, subtitleTop);

                return subtitleTop + GetTextHeight(graphics, subtitleFont);
            }
        }

        // Displays a message when trend statistics are not loaded
        private bool DrawTrendsMessage(Graphics graphics, int top)
        {
            if (trendStatistics != null)
            {
                return false;
            }

            using (Font messageFont = new Font("Segoe UI", 9.6F))
            using (SolidBrush messageBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            {
                graphics.DrawString(trendsMessage, messageFont, messageBrush, 1, top + 12);
            }

            return true;
        }

        // Sets up the chart's hover areas
        private List<KeyValuePair<RectangleF, string>> StartHoverAreas(Control chartPanel)
        {
            List<KeyValuePair<RectangleF, string>> areas = new List<KeyValuePair<RectangleF, string>>();
            hoverAreas[chartPanel] = areas;
            return areas;
        }

        // Shows a tooltip when the mouse hovers over the chart
        private void TrendChart_MouseMove(object? sender, MouseEventArgs e)
        {
            if (sender is not Control chartPanel)
            {
                return;
            }

            if (hoverAreas.TryGetValue(chartPanel, out List<KeyValuePair<RectangleF, string>>? areas))
            {
                foreach (KeyValuePair<RectangleF, string> area in areas)
                {
                    if (area.Key.Contains(e.Location))
                    {
                        ShowChartToolTip(area.Value, chartPanel, e.Location);
                        return;
                    }
                }
            }

            HideChartToolTip(chartPanel);
        }

        // Calculates the interval between values on the chart axis
        private static int GetAxisStep(int biggestValue)
        {
            return Math.Max(1, (int)Math.Ceiling(biggestValue / 4.0));
        }

        // Draws a line chart with axis labels, data points and tooltips
        private void DrawLineChart(Graphics graphics, Panel chartPanel, int top, List<string> labels, List<int> values,
                                   string singularName, string pluralName, bool showChange)
        {
            List<KeyValuePair<RectangleF, string>> areas = StartHoverAreas(chartPanel);

            if (values.Count == 0)
            {
                return;
            }

            int step = GetAxisStep(values.Max());
            int axisMaximum = step * 4;

            using (Font axisFont = new Font("Segoe UI", 8.4F))
            using (Pen gridPen = new Pen(Color.FromArgb(243, 228, 233)))
            using (Pen linePen = new Pen(Color.FromArgb(139, 30, 63), 2.5F))
            using (Pen pointPen = new Pen(Color.FromArgb(139, 30, 63), 2F))
            using (SolidBrush areaBrush = new SolidBrush(Color.FromArgb(251, 234, 240)))
            using (SolidBrush axisBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            {
                int labelHeight = GetTextHeight(graphics, axisFont);
                int left = (int)Math.Ceiling(graphics.MeasureString(axisMaximum.ToString(), axisFont).Width) + 10;
                int right = chartPanel.Width - 14;
                int chartTop = top + 16;
                int bottom = chartPanel.Height - labelHeight - 10;

                if (right <= left || bottom <= chartTop)
                {
                    return;
                }

                for (int gridIndex = 0; gridIndex <= 4; gridIndex++)
                {
                    int gridValue = step * gridIndex;
                    float gridY = bottom - gridValue * (bottom - chartTop) / (float)axisMaximum;
                    string gridText = gridValue.ToString();
                    SizeF gridTextSize = graphics.MeasureString(gridText, axisFont);

                    graphics.DrawLine(gridPen, left, gridY, right, gridY);
                    graphics.DrawString(gridText, axisFont, axisBrush, left - 6 - gridTextSize.Width, gridY - gridTextSize.Height / 2);
                }

                float slotWidth = values.Count > 1 ? (right - left) / (float)(values.Count - 1) : 0;
                PointF[] points = new PointF[values.Count];

                for (int index = 0; index < values.Count; index++)
                {
                    float pointX = values.Count > 1 ? left + index * slotWidth : (left + right) / 2f;
                    float pointY = bottom - values[index] * (bottom - chartTop) / (float)axisMaximum;
                    points[index] = new PointF(pointX, pointY);
                }

                if (points.Length > 1)
                {
                    List<PointF> areaPoints = new List<PointF>(points);
                    areaPoints.Add(new PointF(points[points.Length - 1].X, bottom));
                    areaPoints.Add(new PointF(points[0].X, bottom));

                    graphics.FillPolygon(areaBrush, areaPoints.ToArray());
                    graphics.DrawLines(linePen, points);
                }

                int labelStep = (int)Math.Ceiling(values.Count / 8.0);
                float hoverWidth = Math.Max(slotWidth, 16);

                for (int index = 0; index < values.Count; index++)
                {
                    PointF point = points[index];
                    graphics.FillEllipse(Brushes.White, point.X - 4, point.Y - 4, 8, 8);
                    graphics.DrawEllipse(pointPen, point.X - 4, point.Y - 4, 8, 8);

                    if (index % labelStep == 0)
                    {
                        SizeF labelSize = graphics.MeasureString(labels[index], axisFont);
                        float labelX = Math.Max(0, Math.Min(chartPanel.Width - labelSize.Width, point.X - labelSize.Width / 2));
                        graphics.DrawString(labels[index], axisFont, axisBrush, labelX, bottom + 4);
                    }

                    string hoverText = labels[index] + ":  " + values[index] + " " + (values[index] == 1 ? singularName : pluralName);

                    if (showChange && index > 0)
                    {
                        int change = values[index] - values[index - 1];
                        hoverText += Environment.NewLine + (change >= 0 ? "+" : "") + change + " on " + labels[index - 1];
                    }

                    areas.Add(new KeyValuePair<RectangleF, string>(
                        new RectangleF(point.X - hoverWidth / 2, chartTop, hoverWidth, bottom - chartTop), hoverText));
                }
            }
        }

        // Draws a line chart of new registrations over the selected period
        private void PanelRegistrationsChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            string subtitle = "Sign-ups per month, all time";

            if (registrationRange == "7 days")
            {
                subtitle = "Sign-ups per day, last 7 days";
            }
            else if (registrationRange == "30 days")
            {
                subtitle = "Sign-ups per day, last 30 days";
            }
            else if (registrationRange == "3 months")
            {
                subtitle = "Sign-ups per week, last 3 months";
            }

            List<string> labels = new List<string>();
            List<int> counts = new List<int>();

            if (trendStatistics != null)
            {
                trendStatistics.GetRegistrations(registrationRange, labels, counts);
                subtitle += "  ·  " + counts.Sum() + " in total";
            }

            int top = DrawCardTitle(graphics, "New registrations", subtitle);

            if (DrawTrendsMessage(graphics, top))
            {
                StartHoverAreas(panelRegistrationsChart);
                return;
            }

            DrawLineChart(graphics, panelRegistrationsChart, top, labels, counts, "sign-up", "sign-ups", false);
        }

        // Returns the number of accounts by status
        private int[] GetStatusCounts()
        {
            if (trendStatistics == null)
            {
                return new int[5];
            }

            return new int[]
            {
                trendStatistics.ActiveCount,
                trendStatistics.ReactivatedCount,
                trendStatistics.DeactivatedCount,
                trendStatistics.BannedCount,
                trendStatistics.DeletedCount
            };
        }

        // Draws a doughnut chart showing the distribution of account statuses
        private void PanelStatusChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            statusLegendAreas.Clear();
            donutOuterRadius = 0;

            int top = DrawCardTitle(graphics, "Account status", "All user accounts by their current status");

            if (DrawTrendsMessage(graphics, top))
            {
                return;
            }

            int[] counts = GetStatusCounts();
            int total = counts.Sum();

            using (Font legendFont = new Font("Segoe UI", 9.6F))
            using (Font countFont = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold))
            using (Font totalFont = new Font("Segoe UI", 18F, FontStyle.Bold))
            using (Font smallFont = new Font("Segoe UI", 8.4F))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(40, 30, 35)))
            using (SolidBrush mutedBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            using (SolidBrush fadedBrush = new SolidBrush(Color.FromArgb(200, 185, 191)))
            {
                if (total == 0)
                {
                    graphics.DrawString("No accounts yet", legendFont, mutedBrush, 1, top + 12);
                    return;
                }

                int available = panelStatusChart.Height - top - 20;
                int diameter = Math.Min(available, panelStatusChart.Width * 45 / 100);

                if (diameter < 40)
                {
                    return;
                }

                donutOuterRadius = diameter / 2;
                donutInnerRadius = diameter * 31 / 100;
                donutCentre = new Point(10 + donutOuterRadius, top + 12 + available / 2);

                float startAngle = -90;

                for (int index = 0; index < counts.Length; index++)
                {
                    float sweepAngle = counts[index] * 360f / total;

                    if (sweepAngle <= 0)
                    {
                        continue;
                    }

                    Color sliceColour = selectedStatusIndex == -1 || selectedStatusIndex == index
                        ? statusColours[index]
                        : Color.FromArgb(90, statusColours[index]);

                    double middleAngle = (startAngle + sweepAngle / 2) * Math.PI / 180;
                    int offset = selectedStatusIndex == index ? 6 : 0;
                    float moveX = (float)(Math.Cos(middleAngle) * offset);
                    float moveY = (float)(Math.Sin(middleAngle) * offset);

                    using (SolidBrush sliceBrush = new SolidBrush(sliceColour))
                    {
                        graphics.FillPie(sliceBrush, donutCentre.X - donutOuterRadius + moveX, donutCentre.Y - donutOuterRadius + moveY,
                            diameter, diameter, startAngle, sweepAngle);
                    }

                    startAngle += sweepAngle;
                }

                graphics.FillEllipse(Brushes.White, donutCentre.X - donutInnerRadius, donutCentre.Y - donutInnerRadius,
                    donutInnerRadius * 2, donutInnerRadius * 2);

                string centreNumber = selectedStatusIndex == -1 ? total.ToString() : counts[selectedStatusIndex].ToString();
                string centreText = selectedStatusIndex == -1 ? "accounts" : statusNames[selectedStatusIndex].ToLower();
                SizeF numberSize = graphics.MeasureString(centreNumber, totalFont);
                SizeF textSize = graphics.MeasureString(centreText, smallFont);

                graphics.DrawString(centreNumber, totalFont, textBrush, donutCentre.X - numberSize.Width / 2, donutCentre.Y - numberSize.Height + 6);
                graphics.DrawString(centreText, smallFont, mutedBrush, donutCentre.X - textSize.Width / 2, donutCentre.Y + 4);

                int rowHeight = GetTextHeight(graphics, legendFont) + 12;
                int legendLeft = donutCentre.X + donutOuterRadius + 28;
                int nameWidth = 0;
                int countWidth = 0;

                for (int index = 0; index < counts.Length; index++)
                {
                    nameWidth = Math.Max(nameWidth, (int)Math.Ceiling(graphics.MeasureString(statusNames[index], countFont).Width));
                    countWidth = Math.Max(countWidth, (int)Math.Ceiling(graphics.MeasureString(counts[index].ToString(), countFont).Width));
                }

                int legendRight = Math.Min(panelStatusChart.Width - 10, legendLeft + 20 + nameWidth + 40 + countWidth);
                int legendTop = donutCentre.Y - counts.Length * rowHeight / 2;

                for (int index = 0; index < counts.Length; index++)
                {
                    int rowY = legendTop + index * rowHeight;
                    bool isFaded = selectedStatusIndex != -1 && selectedStatusIndex != index;
                    int textHeight = GetTextHeight(graphics, legendFont);

                    using (SolidBrush squareBrush = new SolidBrush(isFaded ? Color.FromArgb(90, statusColours[index]) : statusColours[index]))
                    {
                        graphics.FillRectangle(squareBrush, legendLeft, rowY + (rowHeight - 12) / 2, 12, 12);
                    }

                    graphics.DrawString(statusNames[index], countFont, isFaded ? fadedBrush : textBrush,
                        legendLeft + 20, rowY + (rowHeight - textHeight) / 2);

                    string countText = counts[index].ToString();
                    SizeF countSize = graphics.MeasureString(countText, countFont);
                    graphics.DrawString(countText, countFont, isFaded ? fadedBrush : textBrush,
                        legendRight - countSize.Width, rowY + (rowHeight - textHeight) / 2);

                    statusLegendAreas.Add(new RectangleF(legendLeft, rowY, legendRight - legendLeft, rowHeight));
                }
            }
        }

        // Identifies the account status at the given mouse position
        private int FindStatusIndex(Point location)
        {
            for (int index = 0; index < statusLegendAreas.Count; index++)
            {
                if (statusLegendAreas[index].Contains(location))
                {
                    return index;
                }
            }

            if (donutOuterRadius == 0)
            {
                return -1;
            }

            double distanceX = location.X - donutCentre.X;
            double distanceY = location.Y - donutCentre.Y;
            double distance = Math.Sqrt(distanceX * distanceX + distanceY * distanceY);

            if (distance < donutInnerRadius || distance > donutOuterRadius + 6)
            {
                return -1;
            }

            double angle = Math.Atan2(distanceY, distanceX) * 180 / Math.PI + 90;

            if (angle < 0)
            {
                angle += 360;
            }

            int[] counts = GetStatusCounts();
            int total = counts.Sum();
            double sliceStart = 0;

            for (int index = 0; index < counts.Length; index++)
            {
                double sweepAngle = counts[index] * 360.0 / total;

                if (counts[index] > 0 && angle < sliceStart + sweepAngle)
                {
                    return index;
                }

                sliceStart += sweepAngle;
            }

            return -1;
        }

        // Displays the account status count and percentage when hovering over the chart
        private void PanelStatusChart_MouseMove(object? sender, MouseEventArgs e)
        {
            int statusIndex = FindStatusIndex(e.Location);
            panelStatusChart.Cursor = statusIndex == -1 ? Cursors.Default : Cursors.Hand;

            if (statusIndex == -1)
            {
                HideChartToolTip(panelStatusChart);
                return;
            }

            int[] counts = GetStatusCounts();
            int percent = (int)Math.Round(counts[statusIndex] * 100.0 / Math.Max(1, counts.Sum()));
            ShowChartToolTip(statusNames[statusIndex] + ":  " + counts[statusIndex] + " accounts (" + percent + "%)",
                panelStatusChart, e.Location);
        }

        // Selects or unselects the clicked account status
        private void PanelStatusChart_MouseClick(object? sender, MouseEventArgs e)
        {
            int statusIndex = FindStatusIndex(e.Location);

            if (statusIndex == -1 || selectedStatusIndex == statusIndex)
            {
                selectedStatusIndex = -1;
            }
            else
            {
                selectedStatusIndex = statusIndex;
            }

            panelStatusChart.Invalidate();
        }

        // Draws a heatmap of activity by day of the week and time of the day
        private void PanelHeatmapChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int top = DrawCardTitle(graphics, "Peak activity heatmap", "All likes, dislikes and messages by day of the week and time of day");
            List<KeyValuePair<RectangleF, string>> areas = StartHoverAreas(panelHeatmapChart);

            if (trendStatistics == null)
            {
                DrawTrendsMessage(graphics, top);
                return;
            }

            int[,] totals = new int[TrendStatistics.TimeSlotCount, TrendStatistics.DayCount];
            int biggestTotal = 0;

            for (int slot = 0; slot < TrendStatistics.TimeSlotCount; slot++)
            {
                for (int day = 0; day < TrendStatistics.DayCount; day++)
                {
                    totals[slot, day] = trendStatistics.MessageCounts[slot, day] +
                                        trendStatistics.LikeCounts[slot, day] +
                                        trendStatistics.DislikeCounts[slot, day];
                    biggestTotal = Math.Max(biggestTotal, totals[slot, day]);
                }
            }

            using (Font labelFont = new Font("Segoe UI", 9F))
            using (Font legendFont = new Font("Segoe UI", 8.4F))
            using (SolidBrush labelBrush = new SolidBrush(Color.FromArgb(40, 30, 35)))
            using (SolidBrush mutedBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            {
                int labelHeight = GetTextHeight(graphics, labelFont);
                int legendHeight = GetTextHeight(graphics, legendFont);
                int left = (int)Math.Ceiling(graphics.MeasureString("00:00", labelFont).Width) + 10;
                int headerTop = top + 12;
                int gridTop = headerTop + labelHeight + 4;
                int gridBottom = panelHeatmapChart.Height - legendHeight - 16;
                int gap = 4;

                float cellWidth = (panelHeatmapChart.Width - left - 2 - gap * (TrendStatistics.DayCount - 1)) / (float)TrendStatistics.DayCount;
                float cellHeight = (gridBottom - gridTop - gap * (TrendStatistics.TimeSlotCount - 1)) / (float)TrendStatistics.TimeSlotCount;

                if (cellWidth < 6 || cellHeight < 6)
                {
                    return;
                }

                for (int day = 0; day < TrendStatistics.DayCount; day++)
                {
                    float cellX = left + day * (cellWidth + gap);
                    SizeF daySize = graphics.MeasureString(dayNames[day], labelFont);
                    graphics.DrawString(dayNames[day], labelFont, labelBrush, cellX + (cellWidth - daySize.Width) / 2, headerTop);
                }

                for (int slot = 0; slot < TrendStatistics.TimeSlotCount; slot++)
                {
                    float cellY = gridTop + slot * (cellHeight + gap);
                    string startTime = (slot * 4).ToString("00") + ":00";
                    string endTime = (slot * 4 + 4).ToString("00") + ":00";
                    SizeF timeSize = graphics.MeasureString(startTime, labelFont);

                    graphics.DrawString(startTime, labelFont, labelBrush, left - 8 - timeSize.Width, cellY + (cellHeight - timeSize.Height) / 2);

                    for (int day = 0; day < TrendStatistics.DayCount; day++)
                    {
                        float cellX = left + day * (cellWidth + gap);
                        int total = totals[slot, day];
                        int level = total == 0 || biggestTotal == 0 ? 0 : Math.Min(4, Math.Max(1, (int)Math.Ceiling(total * 4.0 / biggestTotal)));

                        Rectangle cell = new Rectangle((int)cellX, (int)cellY, (int)cellWidth, (int)cellHeight);

                        using (GraphicsPath cellPath = RoundedPanel.CreateRoundedPath(cell, Math.Min(5, cell.Height / 2)))
                        using (SolidBrush cellBrush = new SolidBrush(heatColours[level]))
                        {
                            graphics.FillPath(cellBrush, cellPath);
                        }

                        string hoverText = dayNames[day] + " " + startTime + "–" + endTime + "  ·  " + total + " actions" + Environment.NewLine +
                                           trendStatistics.MessageCounts[slot, day] + " messages, " +
                                           trendStatistics.LikeCounts[slot, day] + " likes, " +
                                           trendStatistics.DislikeCounts[slot, day] + " dislikes";

                        areas.Add(new KeyValuePair<RectangleF, string>(new RectangleF(cellX, cellY, cellWidth, cellHeight), hoverText));
                    }
                }

                SizeF lowSize = graphics.MeasureString("Low", legendFont);
                SizeF highSize = graphics.MeasureString("High", legendFont);
                int squareSize = Math.Max(10, legendHeight - 4);
                float legendWidth = lowSize.Width + 6 + heatColours.Length * (squareSize + 4) + 2 + highSize.Width;
                float legendX = left + (panelHeatmapChart.Width - left - legendWidth) / 2;
                float legendY = panelHeatmapChart.Height - legendHeight - 4;

                graphics.DrawString("Low", legendFont, mutedBrush, legendX, legendY);
                legendX += lowSize.Width + 6;

                foreach (Color heatColour in heatColours)
                {
                    using (SolidBrush squareBrush = new SolidBrush(heatColour))
                    {
                        graphics.FillRectangle(squareBrush, legendX, legendY + (legendHeight - squareSize) / 2f, squareSize, squareSize);
                    }

                    legendX += squareSize + 4;
                }

                graphics.DrawString("High", legendFont, mutedBrush, legendX + 2, legendY);
            }
        }

        // Draws a line chart showing the number of mutual matches per month
        private void PanelMatchTrendChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int top = DrawCardTitle(graphics, "Mutual match trend", "New matches per month, last " + TrendStatistics.MatchMonthCount + " months");

            if (DrawTrendsMessage(graphics, top) || trendStatistics == null)
            {
                StartHoverAreas(panelMatchTrendChart);
                return;
            }

            DrawLineChart(graphics, panelMatchTrendChart, top, trendStatistics.MatchMonthNames, trendStatistics.MatchMonthCounts,
                "new match", "new matches", true);
        }

        // Draws a chart showing likes and dislikes per month
        private void PanelSwipeTrendChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int top = DrawCardTitle(graphics, "Like vs dislike trend", "Likes and dislikes per month, last " + TrendStatistics.SwipeMonthCount + " months");
            List<KeyValuePair<RectangleF, string>> areas = StartHoverAreas(panelSwipeTrendChart);

            if (trendStatistics == null)
            {
                DrawTrendsMessage(graphics, top);
                return;
            }

            List<string> months = trendStatistics.SwipeMonthNames;
            List<int> likes = trendStatistics.LikeMonthCounts;
            List<int> dislikes = trendStatistics.DislikeMonthCounts;
            Color likeColour = Color.FromArgb(139, 30, 63);
            Color dislikeColour = Color.FromArgb(237, 147, 177);

            int step = GetAxisStep(Math.Max(likes.DefaultIfEmpty(0).Max(), dislikes.DefaultIfEmpty(0).Max()));
            int axisMaximum = step * 4;

            using (Font axisFont = new Font("Segoe UI", 8.4F))
            using (Font legendFont = new Font("Segoe UI", 9F))
            using (Pen gridPen = new Pen(Color.FromArgb(243, 228, 233)))
            using (SolidBrush axisBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            using (SolidBrush legendBrush = new SolidBrush(Color.FromArgb(40, 30, 35)))
            using (SolidBrush likeBrush = new SolidBrush(likeColour))
            using (SolidBrush dislikeBrush = new SolidBrush(dislikeColour))
            {
                int labelHeight = GetTextHeight(graphics, axisFont);
                int legendHeight = GetTextHeight(graphics, legendFont);
                int left = (int)Math.Ceiling(graphics.MeasureString(axisMaximum.ToString(), axisFont).Width) + 10;
                int right = panelSwipeTrendChart.Width - 14;
                int chartTop = top + 16;
                int bottom = panelSwipeTrendChart.Height - labelHeight - legendHeight - 20;

                if (right <= left || bottom <= chartTop || months.Count == 0)
                {
                    return;
                }

                for (int gridIndex = 0; gridIndex <= 4; gridIndex++)
                {
                    int gridValue = step * gridIndex;
                    float gridY = bottom - gridValue * (bottom - chartTop) / (float)axisMaximum;
                    string gridText = gridValue.ToString();
                    SizeF gridTextSize = graphics.MeasureString(gridText, axisFont);

                    graphics.DrawLine(gridPen, left, gridY, right, gridY);
                    graphics.DrawString(gridText, axisFont, axisBrush, left - 6 - gridTextSize.Width, gridY - gridTextSize.Height / 2);
                }

                float slotWidth = (right - left) / (float)months.Count;
                float barWidth = Math.Min(30, slotWidth * 0.3f);
                float barGap = 4;

                for (int index = 0; index < months.Count; index++)
                {
                    float centreX = left + slotWidth * index + slotWidth / 2;
                    float likeHeight = likes[index] * (bottom - chartTop) / (float)axisMaximum;
                    float dislikeHeight = dislikes[index] * (bottom - chartTop) / (float)axisMaximum;

                    graphics.FillRectangle(likeBrush, centreX - barGap / 2 - barWidth, bottom - likeHeight, barWidth, likeHeight);
                    graphics.FillRectangle(dislikeBrush, centreX + barGap / 2, bottom - dislikeHeight, barWidth, dislikeHeight);

                    SizeF monthSize = graphics.MeasureString(months[index], axisFont);
                    graphics.DrawString(months[index], axisFont, axisBrush, centreX - monthSize.Width / 2, bottom + 4);

                    int swipeTotal = likes[index] + dislikes[index];
                    string likeRate = swipeTotal == 0 ? "–" : Math.Round(likes[index] * 100.0 / swipeTotal) + "%";
                    string hoverText = months[index] + Environment.NewLine +
                                       "Likes: " + likes[index] + Environment.NewLine +
                                       "Dislikes: " + dislikes[index] + Environment.NewLine +
                                       "Like rate: " + likeRate;

                    areas.Add(new KeyValuePair<RectangleF, string>(
                        new RectangleF(left + slotWidth * index, chartTop, slotWidth, bottom - chartTop), hoverText));
                }

                SizeF likeTextSize = graphics.MeasureString("Likes", legendFont);
                SizeF dislikeTextSize = graphics.MeasureString("Dislikes", legendFont);
                float legendWidth = 14 + likeTextSize.Width + 20 + 14 + dislikeTextSize.Width;
                float legendX = left + (right - left - legendWidth) / 2;
                float legendY = panelSwipeTrendChart.Height - legendHeight - 4;
                float dotY = legendY + (legendHeight - 10) / 2f;

                graphics.FillEllipse(likeBrush, legendX, dotY, 10, 10);
                graphics.DrawString("Likes", legendFont, legendBrush, legendX + 14, legendY);
                legendX += 14 + likeTextSize.Width + 20;
                graphics.FillEllipse(dislikeBrush, legendX, dotY, 10, 10);
                graphics.DrawString("Dislikes", legendFont, legendBrush, legendX + 14, legendY);
            }
        }

        // Draws a chart showing the most common interests among user profiles
        private void PanelInterestsChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            string subtitle = "Most common interests on profiles";

            if (trendStatistics != null)
            {
                subtitle += "  ·  " + trendStatistics.ProfileCount + " profiles";
            }

            int top = DrawCardTitle(graphics, "Top " + TrendStatistics.InterestCount + " interests", subtitle);
            List<KeyValuePair<RectangleF, string>> areas = StartHoverAreas(panelInterestsChart);

            if (trendStatistics == null)
            {
                DrawTrendsMessage(graphics, top);
                return;
            }

            List<KeyValuePair<string, int>> interests = trendStatistics.TopInterests;

            using (Font nameFont = new Font("Segoe UI", 9.6F))
            using (Font numberFont = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (SolidBrush nameBrush = new SolidBrush(Color.FromArgb(40, 30, 35)))
            using (SolidBrush numberBrush = new SolidBrush(Color.FromArgb(100, 80, 88)))
            using (SolidBrush topBrush = new SolidBrush(Color.FromArgb(139, 30, 63)))
            using (SolidBrush otherBrush = new SolidBrush(Color.FromArgb(216, 138, 163)))
            {
                if (interests.Count == 0)
                {
                    graphics.DrawString("No interests added yet", nameFont, numberBrush, 1, top + 12);
                    return;
                }

                int nameWidth = 0;

                foreach (KeyValuePair<string, int> interest in interests)
                {
                    nameWidth = Math.Max(nameWidth, (int)Math.Ceiling(graphics.MeasureString(interest.Key, nameFont).Width));
                }

                int barLeft = nameWidth + 16;
                int numberWidth = (int)Math.Ceiling(graphics.MeasureString(interests[0].Value.ToString(), numberFont).Width) + 12;
                int barSpace = panelInterestsChart.Width - barLeft - numberWidth;
                int chartTop = top + 12;
                float rowHeight = (panelInterestsChart.Height - chartTop - 4) / (float)interests.Count;
                int biggestCount = Math.Max(1, interests[0].Value);

                if (barSpace <= 0 || rowHeight <= 4)
                {
                    return;
                }

                for (int index = 0; index < interests.Count; index++)
                {
                    float rowY = chartTop + index * rowHeight;
                    float barHeight = rowHeight * 0.62f;
                    float barY = rowY + (rowHeight - barHeight) / 2;
                    int barWidth = Math.Max(4, interests[index].Value * barSpace / biggestCount);

                    SizeF nameSize = graphics.MeasureString(interests[index].Key, nameFont);
                    graphics.DrawString(interests[index].Key, nameFont, nameBrush,
                        barLeft - 10 - nameSize.Width, rowY + (rowHeight - nameSize.Height) / 2);

                    Rectangle bar = new Rectangle(barLeft, (int)barY, barWidth, Math.Max(2, (int)barHeight));

                    using (GraphicsPath barPath = RoundedPanel.CreateRoundedPath(bar, Math.Max(1, Math.Min(4, bar.Height / 2))))
                    {
                        graphics.FillPath(index < 3 ? topBrush : otherBrush, barPath);
                    }

                    string countText = interests[index].Value.ToString();
                    SizeF countSize = graphics.MeasureString(countText, numberFont);
                    graphics.DrawString(countText, numberFont, numberBrush, barLeft + barWidth + 6, rowY + (rowHeight - countSize.Height) / 2);

                    int percent = (int)Math.Round(interests[index].Value * 100.0 / Math.Max(1, trendStatistics.ProfileCount));
                    string hoverText = interests[index].Key + ":  " + interests[index].Value +
                                       (interests[index].Value == 1 ? " user" : " users") + Environment.NewLine +
                                       percent + "% of all profiles";

                    areas.Add(new KeyValuePair<RectangleF, string>(
                        new RectangleF(0, rowY, panelInterestsChart.Width, rowHeight), hoverText));
                }
            }
        }

        // Loads the safety statistics in the background and redraws the safety charts
        private async Task LoadSafety()
        {
            if (safetyStatistics == null)
            {
                safetyMessage = "Loading safety data...";
                InvalidateSafetyCharts();
            }

            selectedOutcomeIndex = -1;

            SafetyStatistics statistics = new SafetyStatistics();
            bool succeeded = await Task.Run(() => statistics.Load());

            if (succeeded)
            {
                safetyStatistics = statistics;
            }
            else
            {
                safetyStatistics = null;
                safetyMessage = statistics.Message;
            }

            InvalidateSafetyCharts();
        }

        // Redraws all safety charts
        private void InvalidateSafetyCharts()
        {
            panelSafetyStats.Invalidate();
            panelSafetyWeeksChart.Invalidate();
            panelReasonsChart.Invalidate();
            panelOutcomesChart.Invalidate();
        }

        // Displays a message if the safety data is not loaded 
        private bool DrawSafetyMessage(Graphics graphics, int top)
        {
            if (safetyStatistics != null)
            {
                return false;
            }

            using (Font messageFont = new Font("Segoe UI", 9.6F))
            using (SolidBrush messageBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            {
                graphics.DrawString(safetyMessage, messageFont, messageBrush, 1, top + 12);
            }

            return true;
        }

        // Draws cards for reports, banned accounts and blocks
        private void PanelSafetyStats_Paint(object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (DrawSafetyMessage(graphics, -6))
            {
                return;
            }

            SafetyStatistics statistics = safetyStatistics!;
            string[] names = { "Pending reports", "Reports", "Banned accounts", "Blocks" };
            string[] details = { "Waiting for review", "In the last 30 days", "Can't log in", "In the last 30 days" };
            int[] counts = { statistics.PendingReports, statistics.ReportsLastMonth, statistics.BannedAccounts, statistics.BlocksLastMonth };

            int gap = 12;
            int tileWidth = (panelSafetyStats.Width - gap * 3) / 4;
            int tileHeight = panelSafetyStats.Height - 2;

            using (Font nameFont = new Font("Segoe UI", 10.2F, FontStyle.Bold))
            using (Font countFont = new Font("Segoe UI", 18F, FontStyle.Bold))
            using (Font detailFont = new Font("Segoe UI", 9F))
            using (SolidBrush tileBrush = new SolidBrush(Color.White))
            using (Pen tilePen = new Pen(Color.FromArgb(232, 205, 213)))
            using (SolidBrush nameBrush = new SolidBrush(Color.FromArgb(40, 30, 35)))
            using (SolidBrush countBrush = new SolidBrush(Color.FromArgb(139, 30, 63)))
            using (SolidBrush detailBrush = new SolidBrush(Color.FromArgb(100, 80, 88)))
            {
                for (int index = 0; index < names.Length; index++)
                {
                    Rectangle tile = new Rectangle(index * (tileWidth + gap), 0, tileWidth, tileHeight);

                    using (GraphicsPath tilePath = RoundedPanel.CreateRoundedPath(tile, 12))
                    {
                        graphics.FillPath(tileBrush, tilePath);
                        graphics.DrawPath(tilePen, tilePath);
                    }

                    int countTop = 12 + GetTextHeight(graphics, nameFont) + 2;
                    int detailTop = countTop + GetTextHeight(graphics, countFont) + 2;

                    graphics.DrawString(names[index], nameFont, nameBrush, tile.X + 14, tile.Y + 12);
                    graphics.DrawString(counts[index].ToString(), countFont, countBrush, tile.X + 12, tile.Y + countTop);
                    graphics.DrawString(details[index], detailFont, detailBrush, tile.X + 14, tile.Y + detailTop);
                }
            }
        }

        // Draws a bar chart showing the number of reports and blocks per week
        private void PanelSafetyWeeksChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int top = DrawCardTitle(graphics, "Reports and blocks per week", "Last " + SafetyStatistics.WeekCount + " weeks");
            List<KeyValuePair<RectangleF, string>> areas = StartHoverAreas(panelSafetyWeeksChart);

            if (DrawSafetyMessage(graphics, top))
            {
                return;
            }

            SafetyStatistics statistics = safetyStatistics!;
            Color reportColour = Color.FromArgb(139, 30, 63);
            Color blockColour = Color.FromArgb(232, 180, 195);

            using (Font legendFont = new Font("Segoe UI", 9F))
            using (Font axisFont = new Font("Segoe UI", 8.4F))
            using (Font numberFont = new Font("Segoe UI", 8.4F, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(40, 30, 35)))
            using (SolidBrush axisBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            using (SolidBrush reportBrush = new SolidBrush(reportColour))
            using (SolidBrush blockBrush = new SolidBrush(blockColour))
            using (Pen gridPen = new Pen(Color.FromArgb(240, 225, 230)))
            {
                string[] legendNames = { "Reports", "Blocks" };
                SolidBrush[] legendBrushes = { reportBrush, blockBrush };
                float legendRight = panelSafetyWeeksChart.Width - 4;

                for (int index = legendNames.Length - 1; index >= 0; index--)
                {
                    SizeF legendSize = graphics.MeasureString(legendNames[index], legendFont);
                    legendRight -= legendSize.Width;
                    graphics.DrawString(legendNames[index], legendFont, textBrush, legendRight, 2);
                    legendRight -= 16;
                    graphics.FillRectangle(legendBrushes[index], legendRight, 2 + (legendSize.Height - 11) / 2, 11, 11);
                    legendRight -= 18;
                }

                int biggest = Math.Max(1, Math.Max(statistics.ReportsPerWeek.Max(), statistics.BlocksPerWeek.Max()));
                int step = GetAxisStep(biggest);
                int axisTop = step * 4;

                int axisWidth = (int)Math.Ceiling(graphics.MeasureString(axisTop.ToString(), axisFont).Width) + 8;
                int labelHeight = GetTextHeight(graphics, axisFont);
                int chartLeft = axisWidth;
                int chartRight = panelSafetyWeeksChart.Width - 4;
                int chartTop = top + 24;
                int chartBottom = panelSafetyWeeksChart.Height - labelHeight - 10;

                if (chartBottom - chartTop < 40 || chartRight - chartLeft < 80)
                {
                    return;
                }

                for (int line = 0; line <= 4; line++)
                {
                    float lineY = chartBottom - line * (chartBottom - chartTop) / 4f;
                    graphics.DrawLine(gridPen, chartLeft, lineY, chartRight, lineY);

                    string lineText = (line * step).ToString();
                    SizeF lineSize = graphics.MeasureString(lineText, axisFont);
                    graphics.DrawString(lineText, axisFont, axisBrush, chartLeft - lineSize.Width - 4, lineY - lineSize.Height / 2);
                }

                int weekCount = statistics.WeekNames.Count;
                float groupWidth = (chartRight - chartLeft) / (float)weekCount;
                float barWidth = Math.Min(48, groupWidth * 0.26f);

                for (int week = 0; week < weekCount; week++)
                {
                    float groupCentre = chartLeft + groupWidth * week + groupWidth / 2;
                    int[] values = { statistics.ReportsPerWeek[week], statistics.BlocksPerWeek[week] };
                    SolidBrush[] brushes = { reportBrush, blockBrush };

                    for (int series = 0; series < 2; series++)
                    {
                        float barLeft = groupCentre - barWidth - 3 + series * (barWidth + 6);
                        float barHeight = values[series] * (chartBottom - chartTop) / (float)axisTop;

                        if (values[series] > 0)
                        {
                            Rectangle bar = new Rectangle((int)barLeft, (int)(chartBottom - barHeight), (int)barWidth, Math.Max(2, (int)barHeight));

                            using (GraphicsPath barPath = RoundedPanel.CreateRoundedPath(bar, Math.Max(1, Math.Min(5, bar.Height / 2))))
                            {
                                graphics.FillPath(brushes[series], barPath);
                            }

                            string valueText = values[series].ToString();
                            SizeF valueSize = graphics.MeasureString(valueText, numberFont);
                            graphics.DrawString(valueText, numberFont, textBrush,
                                barLeft + (barWidth - valueSize.Width) / 2, chartBottom - barHeight - valueSize.Height - 1);
                        }
                    }

                    SizeF weekSize = graphics.MeasureString(statistics.WeekNames[week], axisFont);
                    graphics.DrawString(statistics.WeekNames[week], axisFont, axisBrush, groupCentre - weekSize.Width / 2, chartBottom + 6);

                    string hoverText = statistics.WeekNames[week] + Environment.NewLine +
                                       values[0] + (values[0] == 1 ? " report" : " reports") + ",  " +
                                       values[1] + (values[1] == 1 ? " block" : " blocks");

                    areas.Add(new KeyValuePair<RectangleF, string>(
                        new RectangleF(chartLeft + groupWidth * week, chartTop, groupWidth, chartBottom - chartTop + labelHeight + 6), hoverText));
                }
            }
        }

        // Draws a chart showing the number of reports for each reason
        private void PanelReasonsChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            string subtitle = "Why users report accounts";

            if (safetyStatistics != null)
            {
                subtitle += "  ·  " + safetyStatistics.TotalReports + (safetyStatistics.TotalReports == 1 ? " report" : " reports");
            }

            int top = DrawCardTitle(graphics, "Reports by reason", subtitle);
            List<KeyValuePair<RectangleF, string>> areas = StartHoverAreas(panelReasonsChart);

            if (DrawSafetyMessage(graphics, top))
            {
                return;
            }

            List<KeyValuePair<string, int>> reasons = safetyStatistics!.ReasonCounts;
            int totalReports = safetyStatistics.TotalReports;

            using (Font nameFont = new Font("Segoe UI", 9.6F))
            using (Font numberFont = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (SolidBrush nameBrush = new SolidBrush(Color.FromArgb(40, 30, 35)))
            using (SolidBrush numberBrush = new SolidBrush(Color.FromArgb(100, 80, 88)))
            using (SolidBrush topBrush = new SolidBrush(Color.FromArgb(139, 30, 63)))
            using (SolidBrush otherBrush = new SolidBrush(Color.FromArgb(216, 138, 163)))
            {
                if (totalReports == 0)
                {
                    graphics.DrawString("No reports yet", nameFont, numberBrush, 1, top + 12);
                    return;
                }

                int nameWidth = 0;

                foreach (KeyValuePair<string, int> reason in reasons)
                {
                    nameWidth = Math.Max(nameWidth, (int)Math.Ceiling(graphics.MeasureString(reason.Key, nameFont).Width));
                }

                int barLeft = nameWidth + 16;
                int numberWidth = (int)Math.Ceiling(graphics.MeasureString(reasons[0].Value.ToString(), numberFont).Width) + 12;
                int barSpace = panelReasonsChart.Width - barLeft - numberWidth;
                int chartTop = top + 12;
                float rowHeight = Math.Min(52, (panelReasonsChart.Height - chartTop - 4) / (float)reasons.Count);
                int biggestCount = Math.Max(1, reasons[0].Value);

                if (barSpace <= 0 || rowHeight <= 4)
                {
                    return;
                }

                for (int index = 0; index < reasons.Count; index++)
                {
                    float rowY = chartTop + index * rowHeight;
                    float barHeight = rowHeight * 0.55f;
                    float barY = rowY + (rowHeight - barHeight) / 2;
                    int barWidth = reasons[index].Value == 0 ? 0 : Math.Max(4, reasons[index].Value * barSpace / biggestCount);

                    SizeF nameSize = graphics.MeasureString(reasons[index].Key, nameFont);
                    graphics.DrawString(reasons[index].Key, nameFont, nameBrush,
                        barLeft - 10 - nameSize.Width, rowY + (rowHeight - nameSize.Height) / 2);

                    if (barWidth > 0)
                    {
                        Rectangle bar = new Rectangle(barLeft, (int)barY, barWidth, Math.Max(2, (int)barHeight));

                        using (GraphicsPath barPath = RoundedPanel.CreateRoundedPath(bar, Math.Max(1, Math.Min(4, bar.Height / 2))))
                        {
                            graphics.FillPath(index == 0 ? topBrush : otherBrush, barPath);
                        }
                    }

                    string countText = reasons[index].Value.ToString();
                    SizeF countSize = graphics.MeasureString(countText, numberFont);
                    graphics.DrawString(countText, numberFont, numberBrush, barLeft + barWidth + 6, rowY + (rowHeight - countSize.Height) / 2);

                    int percent = (int)Math.Round(reasons[index].Value * 100.0 / totalReports);
                    string hoverText = reasons[index].Key + ":  " + reasons[index].Value +
                                       (reasons[index].Value == 1 ? " report" : " reports") + Environment.NewLine +
                                       percent + "% of all reports";

                    areas.Add(new KeyValuePair<RectangleF, string>(
                        new RectangleF(0, rowY, panelReasonsChart.Width, rowHeight), hoverText));
                }
            }
        }

        // Returns the number of reports that were banned, dismissed or are still pending
        private int[] GetOutcomeCounts()
        {
            if (safetyStatistics == null)
            {
                return new int[3];
            }

            return new int[]
            {
                safetyStatistics.BannedReports,
                safetyStatistics.DismissedReports,
                safetyStatistics.PendingReports
            };
        }

        // Draws a doughnut chart showing the distribution of report outcomes
        private void PanelOutcomesChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            outcomeLegendAreas.Clear();
            outcomeOuterRadius = 0;

            int top = DrawCardTitle(graphics, "Report outcomes", "Action taken after each report");

            if (DrawSafetyMessage(graphics, top))
            {
                return;
            }

            int[] counts = GetOutcomeCounts();
            int total = counts.Sum();

            using (Font legendFont = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold))
            using (Font totalFont = new Font("Segoe UI", 18F, FontStyle.Bold))
            using (Font smallFont = new Font("Segoe UI", 8.4F))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(40, 30, 35)))
            using (SolidBrush mutedBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            using (SolidBrush fadedBrush = new SolidBrush(Color.FromArgb(200, 185, 191)))
            {
                if (total == 0)
                {
                    graphics.DrawString("No reports yet", smallFont, mutedBrush, 1, top + 12);
                    return;
                }

                int textHeight = GetTextHeight(graphics, legendFont);
                int rowHeight = textHeight + 10;
                int legendHeight = rowHeight * outcomeNames.Length;
                int available = panelOutcomesChart.Height - top - legendHeight - 30;
                int diameter = Math.Min(available, panelOutcomesChart.Width * 60 / 100);

                if (diameter < 40)
                {
                    return;
                }

                outcomeOuterRadius = diameter / 2;
                outcomeInnerRadius = diameter * 31 / 100;
                outcomeCentre = new Point(panelOutcomesChart.Width / 2, top + 14 + outcomeOuterRadius);
                float startAngle = -90;

                for (int index = 0; index < counts.Length; index++)
                {
                    float sweepAngle = counts[index] * 360f / total;

                    if (sweepAngle <= 0)
                    {
                        continue;
                    }

                    Color sliceColour = selectedOutcomeIndex == -1 || selectedOutcomeIndex == index
                        ? outcomeColours[index]
                        : Color.FromArgb(90, outcomeColours[index]);

                    double middleAngle = (startAngle + sweepAngle / 2) * Math.PI / 180;
                    int offset = selectedOutcomeIndex == index ? 6 : 0;
                    float moveX = (float)(Math.Cos(middleAngle) * offset);
                    float moveY = (float)(Math.Sin(middleAngle) * offset);

                    using (SolidBrush sliceBrush = new SolidBrush(sliceColour))
                    {
                        graphics.FillPie(sliceBrush, outcomeCentre.X - outcomeOuterRadius + moveX,
                            outcomeCentre.Y - outcomeOuterRadius + moveY, diameter, diameter, startAngle, sweepAngle);
                    }

                    startAngle += sweepAngle;
                }

                graphics.FillEllipse(Brushes.White, outcomeCentre.X - outcomeInnerRadius, outcomeCentre.Y - outcomeInnerRadius,
                    outcomeInnerRadius * 2, outcomeInnerRadius * 2);

                string centreNumber = selectedOutcomeIndex == -1 ? total.ToString() : counts[selectedOutcomeIndex].ToString();
                string centreText = selectedOutcomeIndex == -1 ? "reports" : outcomeNames[selectedOutcomeIndex].ToLower();
                SizeF numberSize = graphics.MeasureString(centreNumber, totalFont);
                SizeF centreTextSize = graphics.MeasureString(centreText, smallFont);
                graphics.DrawString(centreNumber, totalFont, textBrush, outcomeCentre.X - numberSize.Width / 2, outcomeCentre.Y - numberSize.Height + 6);
                graphics.DrawString(centreText, smallFont, mutedBrush, outcomeCentre.X - centreTextSize.Width / 2, outcomeCentre.Y + 4);

                int countWidth = 0;

                foreach (int count in counts)
                {
                    countWidth = Math.Max(countWidth, (int)Math.Ceiling(graphics.MeasureString(count.ToString(), legendFont).Width));
                }

                int percentWidth = (int)Math.Ceiling(graphics.MeasureString("(100%)", legendFont).Width);
                int nameWidth = 0;

                foreach (string name in outcomeNames)
                {
                    nameWidth = Math.Max(nameWidth,
                        (int)Math.Ceiling(graphics.MeasureString(name, legendFont).Width));
                }

                int requiredWidth = 20 + nameWidth + 30 + countWidth + 6 + percentWidth;

                int legendWidth = Math.Min(panelOutcomesChart.Width - 20,
                    Math.Max(260, requiredWidth));
                int legendLeft = (panelOutcomesChart.Width - legendWidth) / 2;
                int legendRight = legendLeft + legendWidth;
                int countRight = legendRight - percentWidth - 6;
                int legendTop = outcomeCentre.Y + outcomeOuterRadius + 16;

                for (int index = 0; index < outcomeNames.Length; index++)
                {
                    int rowY = legendTop + index * rowHeight;
                    int textTop = rowY + (rowHeight - textHeight) / 2;
                    bool isFaded = selectedOutcomeIndex != -1 && selectedOutcomeIndex != index;
                    SolidBrush rowBrush = isFaded ? fadedBrush : textBrush;

                    using (SolidBrush squareBrush = new SolidBrush(isFaded ? Color.FromArgb(90, outcomeColours[index]) : outcomeColours[index]))
                    {
                        graphics.FillRectangle(squareBrush, legendLeft, rowY + (rowHeight - 12) / 2, 12, 12);
                    }

                    graphics.DrawString(outcomeNames[index], legendFont, rowBrush, legendLeft + 20, textTop);

                    string countText = counts[index].ToString();
                    SizeF countSize = graphics.MeasureString(countText, legendFont);
                    graphics.DrawString(countText, legendFont, rowBrush, countRight - countSize.Width, textTop);

                    int percent = (int)Math.Round(counts[index] * 100.0 / total);
                    string percentText = "(" + percent + "%)";
                    SizeF percentSize = graphics.MeasureString(percentText, legendFont);
                    graphics.DrawString(percentText, legendFont, isFaded ? fadedBrush : mutedBrush, legendRight - percentSize.Width, textTop);

                    outcomeLegendAreas.Add(new RectangleF(legendLeft, rowY, legendWidth, rowHeight));
                }
            }
        }

        // Returns the outcome under the mouse
        private int FindOutcomeIndex(Point location)
        {
            for (int index = 0; index < outcomeLegendAreas.Count; index++)
            {
                if (outcomeLegendAreas[index].Contains(location))
                {
                    return index;
                }
            }

            if (outcomeOuterRadius == 0)
            {
                return -1;
            }

            double distanceX = location.X - outcomeCentre.X;
            double distanceY = location.Y - outcomeCentre.Y;
            double distance = Math.Sqrt(distanceX * distanceX + distanceY * distanceY);

            if (distance < outcomeInnerRadius || distance > outcomeOuterRadius + 6)
            {
                return -1;
            }

            double angle = Math.Atan2(distanceY, distanceX) * 180 / Math.PI + 90;

            if (angle < 0)
            {
                angle += 360;
            }

            int[] counts = GetOutcomeCounts();
            int total = counts.Sum();
            double sliceStart = 0;

            for (int index = 0; index < counts.Length; index++)
            {
                double sweepAngle = counts[index] * 360.0 / Math.Max(1, total);

                if (counts[index] > 0 && angle < sliceStart + sweepAngle)
                {
                    return index;
                }

                sliceStart += sweepAngle;
            }

            return -1;
        }

        // Shows a tooltip with the count and percentage of the outcome under the mouse
        private void PanelOutcomesChart_MouseMove(object? sender, MouseEventArgs e)
        {
            int outcomeIndex = FindOutcomeIndex(e.Location);
            panelOutcomesChart.Cursor = outcomeIndex == -1 ? Cursors.Default : Cursors.Hand;

            if (outcomeIndex == -1)
            {
                HideChartToolTip(panelOutcomesChart);
                return;
            }

            int[] counts = GetOutcomeCounts();
            int percent = (int)Math.Round(counts[outcomeIndex] * 100.0 / Math.Max(1, counts.Sum()));
            string reportWord = counts[outcomeIndex] == 1 ? " report" : " reports";
            ShowChartToolTip(outcomeNames[outcomeIndex] + ":  " + counts[outcomeIndex] + reportWord + " (" + percent + "%)",
                panelOutcomesChart, e.Location);
        }

        // Selects or unselects the clicked outcome
        private void PanelOutcomesChart_MouseClick(object? sender, MouseEventArgs e)
        {
            int outcomeIndex = FindOutcomeIndex(e.Location);

            if (outcomeIndex == -1 || selectedOutcomeIndex == outcomeIndex)
            {
                selectedOutcomeIndex = -1;
            }
            else
            {
                selectedOutcomeIndex = outcomeIndex;
            }

            panelOutcomesChart.Invalidate();
        }
    }

    // Defines the colours used for the group selection dropdown menu
    public class GroupMenuColourTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected => Color.FromArgb(250, 228, 234);
        public override Color MenuItemBorder => Color.FromArgb(250, 228, 234);
        public override Color MenuBorder => Color.FromArgb(214, 160, 178);
        public override Color ToolStripDropDownBackground => Color.White;
        public override Color ImageMarginGradientBegin => Color.White;
        public override Color ImageMarginGradientMiddle => Color.White;
        public override Color ImageMarginGradientEnd => Color.White;
    }
}