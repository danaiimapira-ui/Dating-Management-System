namespace DateConnect.Controls
{
    partial class SearchUsersControl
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

        // Layout only. Colours are set in ApplyTheme() (SearchUsersControl.cs)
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
            roundedPanelSearchBox = new RoundedPanel();
            labelSearchIcon = new Label();
            txtSearch = new TextBox();
            buttonSearch = new RoundedButton();
            buttonFilters = new RoundedButton();
            labelResultsTitle = new Label();
            labelResultCount = new Label();
            panelFilters = new RoundedPanel();
            tableFilters = new TableLayoutPanel();
            boxAge = new RoundedPanel();
            boxLocation = new RoundedPanel();
            boxInterest = new RoundedPanel();
            flpFilterButtons = new FlowLayoutPanel();
            labelAge = new Label();
            txtAge = new TextBox();
            labelGender = new Label();
            flpGender = new FlowLayoutPanel();
            labelLocation = new Label();
            txtLocation = new TextBox();
            labelInterest = new Label();
            txtInterest = new TextBox();
            buttonClearFilters = new RoundedButton();
            buttonApplyFilters = new RoundedButton();
            flpSearchResults = new BufferedFlowPanel();
            panelTop.SuspendLayout();
            roundedPanelSearchBox.SuspendLayout();
            panelFilters.SuspendLayout();
            tableFilters.SuspendLayout();
            boxAge.SuspendLayout();
            boxLocation.SuspendLayout();
            boxInterest.SuspendLayout();
            flpFilterButtons.SuspendLayout();
            SuspendLayout();
            //
            // panelTop
            //
            panelTop.Controls.Add(buttonBack);
            panelTop.Controls.Add(labelTitle);
            panelTop.Controls.Add(roundedPanelSearchBox);
            panelTop.Controls.Add(buttonSearch);
            panelTop.Controls.Add(buttonFilters);
            panelTop.Controls.Add(labelResultsTitle);
            panelTop.Controls.Add(labelResultCount);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(900, 172);
            panelTop.TabIndex = 0;
            //
            // buttonBack
            //
            buttonBack.CornerRadius = 10;
            buttonBack.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonBack.IconText = "\uE72B";
            buttonBack.Location = new Point(22, 18);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(124, 42);
            buttonBack.TabIndex = 0;
            buttonBack.Text = "Go back";
            buttonBack.Click += buttonBack_Click;
            //
            // labelTitle
            //
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.Location = new Point(156, 12);
            labelTitle.Name = "labelTitle";
            labelTitle.Text = "Search Users";
            //
            // roundedPanelSearchBox
            //
            roundedPanelSearchBox.Controls.Add(labelSearchIcon);
            roundedPanelSearchBox.Controls.Add(txtSearch);
            roundedPanelSearchBox.CornerRadius = 10;
            roundedPanelSearchBox.Location = new Point(24, 72);
            roundedPanelSearchBox.Name = "roundedPanelSearchBox";
            roundedPanelSearchBox.Size = new Size(400, 42);
            roundedPanelSearchBox.TabIndex = 1;
            //
            // labelSearchIcon
            //
            labelSearchIcon.Font = new Font("Segoe MDL2 Assets", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSearchIcon.Location = new Point(10, 10);
            labelSearchIcon.Name = "labelSearchIcon";
            labelSearchIcon.Size = new Size(24, 22);
            labelSearchIcon.Text = "\uE721";
            labelSearchIcon.TextAlign = ContentAlignment.MiddleCenter;
            labelSearchIcon.Text = "";
            //
            // txtSearch
            //
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(40, 10);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search people by name";
            txtSearch.Size = new Size(345, 23);
            txtSearch.TabIndex = 1;
            //
            // buttonSearch
            //
            buttonSearch.CornerRadius = 10;
            buttonSearch.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSearch.Location = new Point(436, 72);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(110, 42);
            buttonSearch.TabIndex = 2;
            buttonSearch.Text = "Search";
            buttonSearch.Click += buttonSearch_Click;
            //
            // buttonFilters
            //
            buttonFilters.CornerRadius = 10;
            buttonFilters.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonFilters.Location = new Point(556, 72);
            buttonFilters.Name = "buttonFilters";
            buttonFilters.Size = new Size(150, 42);
            buttonFilters.TabIndex = 3;
            buttonFilters.Text = "Filters";
            buttonFilters.Click += buttonFilters_Click;
            //
            // labelResultsTitle
            //
            labelResultsTitle.AutoSize = true;
            labelResultsTitle.Font = new Font("Segoe UI", 13.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelResultsTitle.Location = new Point(20, 128);
            labelResultsTitle.Name = "labelResultsTitle";
            labelResultsTitle.Text = "";
            //
            // labelResultCount
            //
            labelResultCount.AutoSize = true;
            labelResultCount.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelResultCount.Location = new Point(200, 134);
            labelResultCount.Name = "labelResultCount";
            labelResultCount.Text = "";
            //
            // panelFilters
            //
            // The card that floats under the Filters button. Its height is set
            // in OpenFilters(), to fit tableFilters.
            panelFilters.Controls.Add(tableFilters);
            panelFilters.CornerRadius = 14;
            panelFilters.Location = new Point(206, 120);
            panelFilters.Name = "panelFilters";
            panelFilters.Padding = new Padding(16, 14, 16, 14);
            panelFilters.Size = new Size(510, 250);
            panelFilters.TabIndex = 4;
            panelFilters.Visible = false;
            //
            // tableFilters
            //
            // Rows: labels | Age, Location, Interest | "Gender" | chips | buttons
            tableFilters.AutoSize = true;
            tableFilters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableFilters.ColumnCount = 3;
            tableFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tableFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39F));
            tableFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39F));
            tableFilters.Controls.Add(labelAge, 0, 0);
            tableFilters.Controls.Add(labelLocation, 1, 0);
            tableFilters.Controls.Add(labelInterest, 2, 0);
            tableFilters.Controls.Add(boxAge, 0, 1);
            tableFilters.Controls.Add(boxLocation, 1, 1);
            tableFilters.Controls.Add(boxInterest, 2, 1);
            tableFilters.Controls.Add(labelGender, 0, 2);
            tableFilters.SetColumnSpan(labelGender, 3);
            tableFilters.Controls.Add(flpGender, 0, 3);
            tableFilters.SetColumnSpan(flpGender, 3);
            tableFilters.Controls.Add(flpFilterButtons, 0, 4);
            tableFilters.SetColumnSpan(flpFilterButtons, 3);
            tableFilters.Dock = DockStyle.Top;
            tableFilters.Name = "tableFilters";
            tableFilters.RowCount = 5;
            tableFilters.RowStyles.Add(new RowStyle());
            tableFilters.RowStyles.Add(new RowStyle());
            tableFilters.RowStyles.Add(new RowStyle());
            tableFilters.RowStyles.Add(new RowStyle());
            tableFilters.RowStyles.Add(new RowStyle());
            tableFilters.TabIndex = 0;
            //
            // labelAge
            //
            labelAge.AutoSize = true;
            labelAge.Margin = new Padding(0, 0, 0, 4);
            labelAge.Name = "labelAge";
            labelAge.Text = "Age";
            //
            // boxAge
            //
            boxAge.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            boxAge.Controls.Add(txtAge);
            boxAge.CornerRadius = 10;
            boxAge.Cursor = Cursors.IBeam;
            boxAge.Margin = new Padding(0, 0, 12, 12);
            boxAge.Name = "boxAge";
            boxAge.Size = new Size(94, 40);
            boxAge.TabIndex = 1;
            //
            // txtAge
            //
            txtAge.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAge.BorderStyle = BorderStyle.None;
            txtAge.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAge.Location = new Point(12, 9);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(70, 23);
            txtAge.TabIndex = 1;
            txtAge.TextChanged += Filter_Changed;
            //
            // labelLocation
            //
            labelLocation.AutoSize = true;
            labelLocation.Margin = new Padding(0, 0, 0, 4);
            labelLocation.Name = "labelLocation";
            labelLocation.Text = "Location";
            //
            // boxLocation
            //
            boxLocation.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            boxLocation.Controls.Add(txtLocation);
            boxLocation.CornerRadius = 10;
            boxLocation.Cursor = Cursors.IBeam;
            boxLocation.Margin = new Padding(0, 0, 12, 12);
            boxLocation.Name = "boxLocation";
            boxLocation.Size = new Size(174, 40);
            boxLocation.TabIndex = 2;
            //
            // txtLocation
            //
            txtLocation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtLocation.BorderStyle = BorderStyle.None;
            txtLocation.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLocation.Location = new Point(12, 9);
            txtLocation.Name = "txtLocation";
            txtLocation.PlaceholderText = "Port Louis";
            txtLocation.Size = new Size(150, 23);
            txtLocation.TabIndex = 2;
            txtLocation.TextChanged += Filter_Changed;
            //
            // labelInterest
            //
            labelInterest.AutoSize = true;
            labelInterest.Margin = new Padding(0, 0, 0, 4);
            labelInterest.Name = "labelInterest";
            labelInterest.Text = "Interest";
            //
            // boxInterest
            //
            boxInterest.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            boxInterest.Controls.Add(txtInterest);
            boxInterest.CornerRadius = 10;
            boxInterest.Cursor = Cursors.IBeam;
            boxInterest.Margin = new Padding(0, 0, 0, 12);
            boxInterest.Name = "boxInterest";
            boxInterest.Size = new Size(186, 40);
            boxInterest.TabIndex = 3;
            //
            // txtInterest
            //
            txtInterest.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtInterest.BorderStyle = BorderStyle.None;
            txtInterest.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtInterest.Location = new Point(12, 9);
            txtInterest.Name = "txtInterest";
            txtInterest.PlaceholderText = "Music";
            txtInterest.Size = new Size(162, 23);
            txtInterest.TabIndex = 3;
            txtInterest.TextChanged += Filter_Changed;
            //
            // labelGender
            //
            labelGender.AutoSize = true;
            labelGender.Margin = new Padding(0, 0, 0, 4);
            labelGender.Name = "labelGender";
            labelGender.Text = "Gender";
            //
            // flpGender
            //
            // The chips are added in code (AddGenderChip)
            flpGender.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            flpGender.AutoSize = true;
            flpGender.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpGender.Margin = new Padding(0, 0, 0, 10);
            flpGender.Name = "flpGender";
            flpGender.TabIndex = 4;
            //
            // flpFilterButtons
            //
            flpFilterButtons.Anchor = AnchorStyles.Right;
            flpFilterButtons.AutoSize = true;
            flpFilterButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpFilterButtons.Controls.Add(buttonClearFilters);
            flpFilterButtons.Controls.Add(buttonApplyFilters);
            flpFilterButtons.Margin = new Padding(0);
            flpFilterButtons.Name = "flpFilterButtons";
            flpFilterButtons.TabIndex = 5;
            flpFilterButtons.WrapContents = false;
            //
            // buttonClearFilters
            //
            buttonClearFilters.CornerRadius = 10;
            buttonClearFilters.Margin = new Padding(0, 0, 8, 0);
            buttonClearFilters.Name = "buttonClearFilters";
            buttonClearFilters.Size = new Size(120, 38);
            buttonClearFilters.TabIndex = 0;
            buttonClearFilters.Text = "Clear filters";
            buttonClearFilters.Click += buttonClearFilters_Click;
            //
            // buttonApplyFilters
            //
            buttonApplyFilters.CornerRadius = 10;
            buttonApplyFilters.Margin = new Padding(0);
            buttonApplyFilters.Name = "buttonApplyFilters";
            buttonApplyFilters.Size = new Size(96, 38);
            buttonApplyFilters.TabIndex = 1;
            buttonApplyFilters.Text = "Apply";
            buttonApplyFilters.Click += buttonApplyFilters_Click;
            //
            // flpSearchResults
            //
            flpSearchResults.AutoScroll = true;
            flpSearchResults.Dock = DockStyle.Fill;
            flpSearchResults.Name = "flpSearchResults";
            flpSearchResults.Padding = new Padding(16, 8, 0, 16);
            flpSearchResults.TabIndex = 11;
            //
            // SearchUsersControl
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(flpSearchResults);
            Controls.Add(panelFilters);
            Controls.Add(panelTop);
            Name = "SearchUsersControl";
            Size = new Size(900, 600);
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            roundedPanelSearchBox.ResumeLayout(false);
            roundedPanelSearchBox.PerformLayout();
            flpFilterButtons.ResumeLayout(false);
            flpFilterButtons.PerformLayout();
            boxInterest.ResumeLayout(false);
            boxInterest.PerformLayout();
            boxLocation.ResumeLayout(false);
            boxLocation.PerformLayout();
            boxAge.ResumeLayout(false);
            boxAge.PerformLayout();
            tableFilters.ResumeLayout(false);
            tableFilters.PerformLayout();
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private RoundedButton buttonBack;
        private Label labelTitle;
        private RoundedPanel roundedPanelSearchBox;
        private Label labelSearchIcon;
        private TextBox txtSearch;
        private RoundedButton buttonSearch;
        private RoundedButton buttonFilters;
        private Label labelResultsTitle;
        private Label labelResultCount;
        private RoundedPanel panelFilters;
        private TableLayoutPanel tableFilters;
        private RoundedPanel boxAge;
        private RoundedPanel boxLocation;
        private RoundedPanel boxInterest;
        private FlowLayoutPanel flpFilterButtons;
        private Label labelAge;
        private TextBox txtAge;
        private Label labelGender;
        private FlowLayoutPanel flpGender;
        private Label labelLocation;
        private TextBox txtLocation;
        private Label labelInterest;
        private TextBox txtInterest;
        private RoundedButton buttonClearFilters;
        private RoundedButton buttonApplyFilters;
        private BufferedFlowPanel flpSearchResults;
    }
}