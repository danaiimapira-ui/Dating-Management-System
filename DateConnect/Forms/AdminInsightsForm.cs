using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DateConnect
{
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

        public AdminInsightsForm()
        {
            InitializeComponent();
            BuildGroupCountMenu();
            this.Load += AdminInsightsForm_Load;
        }

        private async void AdminInsightsForm_Load(object? sender, EventArgs e)
        {
            FitToText();
            await LoadUserGroups();
        }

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

        private static void FitGridToText(DataGridView grid)
        {
            Font rowFont = grid.DefaultCellStyle.Font ?? grid.Font;
            Font headerFont = grid.ColumnHeadersDefaultCellStyle.Font ?? grid.Font;

            int rowHeight = TextRenderer.MeasureText("Ag", rowFont).Height + 22;
            int headerHeight = TextRenderer.MeasureText("Ag", headerFont).Height + 20;

            grid.RowTemplate.Height = Math.Max(grid.RowTemplate.Height, rowHeight);
            grid.ColumnHeadersHeight = Math.Max(grid.ColumnHeadersHeight, headerHeight);
        }

        private static int GetTextHeight(Graphics graphics, Font font)
        {
            return (int)Math.Ceiling(graphics.MeasureString("Ag", font).Height);
        }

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

        private async void ButtonRerunGroups_Click(object sender, EventArgs e)
        {
            await LoadUserGroups();
        }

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

        private void GroupCountBox_Click(object? sender, EventArgs e)
        {
            if (!buttonRerunGroups.Enabled)
            {
                return;
            }

            contextMenuGroupCount.MinimumSize = new Size(roundedPanelGroupCount.Width, 0);
            contextMenuGroupCount.Show(roundedPanelGroupCount, new Point(0, roundedPanelGroupCount.Height + 4));
        }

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

        private void LabelTabGroups_Click(object? sender, EventArgs e)
        {
            ShowTab(true);
        }

        private async void LabelTabChurn_Click(object? sender, EventArgs e)
        {
            ShowTab(false);

            if (!churnLoaded)
            {
                await LoadChurn();
            }
        }

        private void ShowTab(bool showGroups)
        {
            Label activeTab = showGroups ? labelTabGroups : labelTabChurn;
            Label inactiveTab = showGroups ? labelTabChurn : labelTabGroups;

            if (!showGroups)
            {
                HideMembers();
            }

            panelGroupsArea.Visible = showGroups;
            panelChurnArea.Visible = !showGroups;

            activeTab.ForeColor = Color.FromArgb(139, 30, 63);
            inactiveTab.ForeColor = Color.FromArgb(130, 100, 112);
            panelTabUnderline.Left = activeTab.Left;
            panelTabUnderline.Width = activeTab.Width;
            panelMain.AutoScrollPosition = new Point(0, 0);
        }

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

        private async void ButtonRetrainChurn_Click(object? sender, EventArgs e)
        {
            await LoadChurn();
        }

        private static string FormatMetric(double value, string format)
        {
            return double.IsNaN(value) ? "–" : value.ToString(format);
        }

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

        private void InvalidateGroupCharts()
        {
            panelGroupsChart.Invalidate();
            panelScatterChart.Invalidate();
            panelComparisonChart.Invalidate();
        }

        private Color GetGroupColour(int index)
        {
            return groupColours[index % groupColours.Length];
        }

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

        private void DrawNoDataMessage(Graphics graphics, int top)
        {
            using (Font messageFont = new Font("Segoe UI", 9.6F))
            using (SolidBrush messageBrush = new SolidBrush(Color.FromArgb(130, 100, 112)))
            {
                graphics.DrawString(userGroupsMessage, messageFont, messageBrush, 12, top + 8);
            }
        }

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

        private string GetComparisonText(double value, int metricIndex)
        {
            if (metricIndex == 3)
            {
                return "average age " + Math.Round(value);
            }

            return "average " + value.ToString("0.0") + " " + comparisonNames[metricIndex].ToLower();
        }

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
    }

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