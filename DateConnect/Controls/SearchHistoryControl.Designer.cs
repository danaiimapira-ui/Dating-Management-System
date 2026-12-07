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
            panelTop = new Panel();
            buttonBack = new RoundedButton();
            labelTitle = new Label();
            labelSubtitle = new Label();
            buttonSettings = new RoundedButton();
            buttonClearAll = new RoundedButton();
            buttonTabAll = new RoundedButton();
            buttonTabSearches = new RoundedButton();
            buttonTabViewed = new RoundedButton();
            panelSettings = new Panel();
            checkSaveHistory = new CheckBox();
            checkAutoClear = new CheckBox();
            flpHistory = new FlowLayoutPanel();
            panelTop.SuspendLayout();
            panelSettings.SuspendLayout();
            SuspendLayout();
            //
            // panelTop
            //
            panelTop.Controls.Add(buttonBack);
            panelTop.Controls.Add(labelTitle);
            panelTop.Controls.Add(labelSubtitle);
            panelTop.Controls.Add(buttonSettings);
            panelTop.Controls.Add(buttonClearAll);
            panelTop.Controls.Add(buttonTabAll);
            panelTop.Controls.Add(buttonTabSearches);
            panelTop.Controls.Add(buttonTabViewed);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(900, 152);
            panelTop.TabIndex = 0;
            //
            // buttonBack
            //
            buttonBack.CornerRadius = 10;
            buttonBack.Font = new Font("Segoe MDL2 Assets", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonBack.Location = new Point(22, 18);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(42, 42);
            buttonBack.TabIndex = 0;
            buttonBack.Text = "";
            buttonBack.Click += buttonBack_Click;
            //
            // labelTitle
            //
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.Location = new Point(72, 12);
            labelTitle.Name = "labelTitle";
            labelTitle.Text = "Search history";
            //
            // labelSubtitle
            //
            labelSubtitle.AutoSize = true;
            labelSubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSubtitle.Location = new Point(76, 64);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Text = "Click a search to run it again.";
            //
            // buttonSettings
            //
            buttonSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSettings.CornerRadius = 10;
            buttonSettings.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSettings.Location = new Point(614, 18);
            buttonSettings.Name = "buttonSettings";
            buttonSettings.Size = new Size(126, 42);
            buttonSettings.TabIndex = 1;
            buttonSettings.Text = "Settings";
            buttonSettings.Click += buttonSettings_Click;
            //
            // buttonClearAll
            //
            buttonClearAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonClearAll.CornerRadius = 10;
            buttonClearAll.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonClearAll.Location = new Point(750, 18);
            buttonClearAll.Name = "buttonClearAll";
            buttonClearAll.Size = new Size(126, 42);
            buttonClearAll.TabIndex = 2;
            buttonClearAll.Text = "Clear all";
            buttonClearAll.Click += buttonClearAll_Click;
            //
            // buttonTabAll
            //
            buttonTabAll.CornerRadius = 18;
            buttonTabAll.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonTabAll.Location = new Point(24, 104);
            buttonTabAll.Name = "buttonTabAll";
            buttonTabAll.Size = new Size(72, 36);
            buttonTabAll.TabIndex = 3;
            buttonTabAll.Text = "All";
            buttonTabAll.Click += buttonTabAll_Click;
            //
            // buttonTabSearches
            //
            buttonTabSearches.CornerRadius = 18;
            buttonTabSearches.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonTabSearches.Location = new Point(104, 104);
            buttonTabSearches.Name = "buttonTabSearches";
            buttonTabSearches.Size = new Size(112, 36);
            buttonTabSearches.TabIndex = 4;
            buttonTabSearches.Text = "Searches";
            buttonTabSearches.Click += buttonTabSearches_Click;
            //
            // buttonTabViewed
            //
            buttonTabViewed.CornerRadius = 18;
            buttonTabViewed.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonTabViewed.Location = new Point(224, 104);
            buttonTabViewed.Name = "buttonTabViewed";
            buttonTabViewed.Size = new Size(156, 36);
            buttonTabViewed.TabIndex = 5;
            buttonTabViewed.Text = "Viewed profiles";
            buttonTabViewed.Click += buttonTabViewed_Click;
            //
            // panelSettings
            //
            panelSettings.Controls.Add(checkSaveHistory);
            panelSettings.Controls.Add(checkAutoClear);
            panelSettings.Dock = DockStyle.Top;
            panelSettings.Name = "panelSettings";
            panelSettings.Padding = new Padding(24, 0, 24, 0);
            panelSettings.Size = new Size(900, 80);
            panelSettings.TabIndex = 1;
            panelSettings.Visible = false;
            //
            // checkSaveHistory
            //
            checkSaveHistory.AutoSize = true;
            checkSaveHistory.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkSaveHistory.Location = new Point(26, 6);
            checkSaveHistory.Name = "checkSaveHistory";
            checkSaveHistory.TabIndex = 0;
            checkSaveHistory.Text = "Save my searches and viewed profiles";
            checkSaveHistory.CheckedChanged += Setting_CheckedChanged;
            //
            // checkAutoClear
            //
            checkAutoClear.AutoSize = true;
            checkAutoClear.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkAutoClear.Location = new Point(26, 40);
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
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelSettings.ResumeLayout(false);
            panelSettings.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private RoundedButton buttonBack;
        private Label labelTitle;
        private Label labelSubtitle;
        private RoundedButton buttonSettings;
        private RoundedButton buttonClearAll;
        private RoundedButton buttonTabAll;
        private RoundedButton buttonTabSearches;
        private RoundedButton buttonTabViewed;
        private Panel panelSettings;
        private CheckBox checkSaveHistory;
        private CheckBox checkAutoClear;
        private FlowLayoutPanel flpHistory;
    }
}
