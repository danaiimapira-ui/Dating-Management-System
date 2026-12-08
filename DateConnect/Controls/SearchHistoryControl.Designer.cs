namespace DateConnect.Controls
{
    partial class SearchHistoryControl
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        // Layout only. Colours are set in ApplyTheme() (SearchHistoryControl.cs)
        // from SearchTheme, so the designer preview shows default colours.

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelTop = new TableLayoutPanel();
            flpTabs = new FlowLayoutPanel();
            buttonBack = new RoundedButton();
            labelTitle = new Label();
            labelSubtitle = new Label();
            buttonSettings = new RoundedButton();
            buttonClearAll = new RoundedButton();
            buttonTabAll = new RoundedButton();
            buttonTabSearches = new RoundedButton();
            buttonTabViewed = new RoundedButton();
            panelSettings = new FlowLayoutPanel();
            checkSaveHistory = new CheckBox();
            checkAutoClear = new CheckBox();
            flpHistory = new BufferedFlowPanel();
            panelTop.SuspendLayout();
            flpTabs.SuspendLayout();
            panelSettings.SuspendLayout();
            SuspendLayout();
            //
            // panelTop
            //
            // Columns: Back | title (takes the space that is left) | Settings | Clear all
            // Rows:    title and buttons | subtitle | tabs
            // AutoSize: the rows are as high as their contents.
            panelTop.AutoSize = true;
            panelTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelTop.ColumnCount = 4;
            panelTop.ColumnStyles.Add(new ColumnStyle());
            panelTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelTop.ColumnStyles.Add(new ColumnStyle());
            panelTop.ColumnStyles.Add(new ColumnStyle());
            panelTop.Controls.Add(buttonBack, 0, 0);
            panelTop.Controls.Add(labelTitle, 1, 0);
            panelTop.Controls.Add(buttonSettings, 2, 0);
            panelTop.Controls.Add(buttonClearAll, 3, 0);
            panelTop.Controls.Add(labelSubtitle, 1, 1);
            panelTop.SetColumnSpan(labelSubtitle, 3);
            panelTop.Controls.Add(flpTabs, 0, 2);
            panelTop.SetColumnSpan(flpTabs, 4);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Padding = new Padding(22, 12, 24, 8);
            panelTop.RowCount = 3;
            panelTop.RowStyles.Add(new RowStyle());
            panelTop.RowStyles.Add(new RowStyle());
            panelTop.RowStyles.Add(new RowStyle());
            panelTop.TabIndex = 0;
            //
            // flpTabs
            //
            flpTabs.AutoSize = true;
            flpTabs.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpTabs.Controls.Add(buttonTabAll);
            flpTabs.Controls.Add(buttonTabSearches);
            flpTabs.Controls.Add(buttonTabViewed);
            flpTabs.Margin = new Padding(0, 12, 0, 0);
            flpTabs.Name = "flpTabs";
            flpTabs.TabIndex = 3;
            //
            // buttonBack
            //
            buttonBack.CornerRadius = 10;
            buttonBack.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonBack.IconText = "\uE72B";
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(124, 42);
            buttonBack.TabIndex = 0;
            buttonBack.Text = "Go back";
            buttonBack.Click += buttonBack_Click;
            buttonBack.Margin = new Padding(0, 4, 12, 0);
            //
            // labelTitle
            //
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Text = "Search history";
            labelTitle.Margin = new Padding(0);
            //
            // labelSubtitle
            //
            labelSubtitle.AutoSize = true;
            labelSubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Text = "Click a search to run it again.";
            labelSubtitle.Margin = new Padding(4, 0, 0, 0);
            //
            // buttonSettings
            //
            buttonSettings.CornerRadius = 10;
            buttonSettings.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSettings.Name = "buttonSettings";
            buttonSettings.Size = new Size(126, 42);
            buttonSettings.TabIndex = 1;
            buttonSettings.Text = "Settings";
            buttonSettings.Click += buttonSettings_Click;
            buttonSettings.Margin = new Padding(8, 4, 0, 0);
            //
            // buttonClearAll
            //
            buttonClearAll.CornerRadius = 10;
            buttonClearAll.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonClearAll.Name = "buttonClearAll";
            buttonClearAll.Size = new Size(126, 42);
            buttonClearAll.TabIndex = 2;
            buttonClearAll.Text = "Clear all";
            buttonClearAll.Click += buttonClearAll_Click;
            buttonClearAll.Margin = new Padding(10, 4, 0, 0);
            //
            // buttonTabAll
            //
            buttonTabAll.CornerRadius = 18;
            buttonTabAll.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonTabAll.Name = "buttonTabAll";
            buttonTabAll.Size = new Size(72, 36);
            buttonTabAll.TabIndex = 3;
            buttonTabAll.Text = "All";
            buttonTabAll.Click += buttonTabAll_Click;
            buttonTabAll.Margin = new Padding(0, 0, 8, 4);
            //
            // buttonTabSearches
            //
            buttonTabSearches.CornerRadius = 18;
            buttonTabSearches.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonTabSearches.Name = "buttonTabSearches";
            buttonTabSearches.Size = new Size(112, 36);
            buttonTabSearches.TabIndex = 4;
            buttonTabSearches.Text = "Searches";
            buttonTabSearches.Click += buttonTabSearches_Click;
            buttonTabSearches.Margin = new Padding(0, 0, 8, 4);
            //
            // buttonTabViewed
            //
            buttonTabViewed.CornerRadius = 18;
            buttonTabViewed.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonTabViewed.Name = "buttonTabViewed";
            buttonTabViewed.Size = new Size(156, 36);
            buttonTabViewed.TabIndex = 5;
            buttonTabViewed.Text = "Viewed profiles";
            buttonTabViewed.Click += buttonTabViewed_Click;
            buttonTabViewed.Margin = new Padding(0, 0, 8, 4);
            //
            // panelSettings
            //
            panelSettings.AutoSize = true;
            panelSettings.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelSettings.Controls.Add(checkSaveHistory);
            panelSettings.Controls.Add(checkAutoClear);
            panelSettings.Dock = DockStyle.Top;
            panelSettings.FlowDirection = FlowDirection.TopDown;
            panelSettings.Name = "panelSettings";
            panelSettings.Padding = new Padding(24, 0, 24, 8);
            panelSettings.TabIndex = 1;
            panelSettings.Visible = false;
            panelSettings.WrapContents = false;
            //
            // checkSaveHistory
            //
            checkSaveHistory.AutoSize = true;
            checkSaveHistory.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkSaveHistory.Name = "checkSaveHistory";
            checkSaveHistory.TabIndex = 0;
            checkSaveHistory.Text = "Save my searches and viewed profiles";
            checkSaveHistory.CheckedChanged += Setting_CheckedChanged;
            //
            // checkAutoClear
            //
            checkAutoClear.AutoSize = true;
            checkAutoClear.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkAutoClear.Name = "checkAutoClear";
            checkAutoClear.TabIndex = 1;
            checkAutoClear.Text = "Automatically delete history older than 30 days";
            checkAutoClear.CheckedChanged += Setting_CheckedChanged;
            //
            // flpHistory
            //
            flpHistory.AutoScroll = true;
            flpHistory.Dock = DockStyle.Fill;
            flpHistory.FlowDirection = FlowDirection.TopDown;
            flpHistory.Name = "flpHistory";
            flpHistory.Padding = new Padding(24, 0, 24, 20);
            flpHistory.TabIndex = 2;
            flpHistory.WrapContents = false;
            flpHistory.Resize += flpHistory_Resize;
            //
            // SearchHistoryControl
            //
            // Docking order: the control added LAST is docked first, so
            // panelTop sits at the very top, panelSettings below it,
            // and flpHistory fills the rest.
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(flpHistory);
            Controls.Add(panelSettings);
            Controls.Add(panelTop);
            Name = "SearchHistoryControl";
            Size = new Size(900, 600);
            flpTabs.ResumeLayout(false);
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelSettings.ResumeLayout(false);
            panelSettings.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel panelTop;
        private FlowLayoutPanel flpTabs;
        private RoundedButton buttonBack;
        private Label labelTitle;
        private Label labelSubtitle;
        private RoundedButton buttonSettings;
        private RoundedButton buttonClearAll;
        private RoundedButton buttonTabAll;
        private RoundedButton buttonTabSearches;
        private RoundedButton buttonTabViewed;
        private FlowLayoutPanel panelSettings;
        private CheckBox checkSaveHistory;
        private CheckBox checkAutoClear;
        private BufferedFlowPanel flpHistory;
    }
}
