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
            labelTitle = new Label();
            roundedPanelSearchBox = new RoundedPanel();
            labelSearchIcon = new Label();
            txtSearch = new TextBox();
            buttonSearch = new RoundedButton();
            buttonFilters = new RoundedButton();
            labelResultsTitle = new Label();
            labelResultCount = new Label();
            panelFilters = new Panel();
            labelAge = new Label();
            txtAge = new TextBox();
            labelGender = new Label();
            cmbGender = new ComboBox();
            labelLocation = new Label();
            txtLocation = new TextBox();
            labelInterest = new Label();
            txtInterest = new TextBox();
            flpSearchResults = new BufferedFlowPanel();
            panelTop.SuspendLayout();
            roundedPanelSearchBox.SuspendLayout();
            panelFilters.SuspendLayout();
            SuspendLayout();
            //
            // panelTop
            //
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
            // labelTitle
            //
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.Location = new Point(20, 12);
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
            buttonFilters.Size = new Size(130, 42);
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
            panelFilters.Controls.Add(labelAge);
            panelFilters.Controls.Add(txtAge);
            panelFilters.Controls.Add(labelGender);
            panelFilters.Controls.Add(cmbGender);
            panelFilters.Controls.Add(labelLocation);
            panelFilters.Controls.Add(txtLocation);
            panelFilters.Controls.Add(labelInterest);
            panelFilters.Controls.Add(txtInterest);
            panelFilters.Dock = DockStyle.Top;
            panelFilters.Location = new Point(0, 172);
            panelFilters.Name = "panelFilters";
            panelFilters.Size = new Size(900, 75);
            panelFilters.TabIndex = 4;
            panelFilters.Visible = false;
            //
            // labelAge
            //
            labelAge.AutoSize = true;
            labelAge.Location = new Point(24, 8);
            labelAge.Name = "labelAge";
            labelAge.Text = "Age";
            //
            // txtAge
            //
            txtAge.Location = new Point(24, 32);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(70, 27);
            txtAge.TabIndex = 5;
            txtAge.TextChanged += Filter_Changed;
            //
            // labelGender
            //
            labelGender.AutoSize = true;
            labelGender.Location = new Point(109, 8);
            labelGender.Name = "labelGender";
            labelGender.Text = "Gender";
            //
            // cmbGender
            //
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.Items.AddRange(new object[] { "Any", "Male", "Female", "Other", "Prefer not to say" });
            cmbGender.Location = new Point(109, 31);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(150, 28);
            cmbGender.TabIndex = 6;
            cmbGender.SelectedIndexChanged += Filter_Changed;
            //
            // labelLocation
            //
            labelLocation.AutoSize = true;
            labelLocation.Location = new Point(274, 8);
            labelLocation.Name = "labelLocation";
            labelLocation.Text = "Location";
            //
            // txtLocation
            //
            txtLocation.Location = new Point(274, 32);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(170, 27);
            txtLocation.TabIndex = 7;
            txtLocation.TextChanged += Filter_Changed;
            //
            // labelInterest
            //
            labelInterest.AutoSize = true;
            labelInterest.Location = new Point(459, 8);
            labelInterest.Name = "labelInterest";
            labelInterest.Text = "Interest";
            //
            // txtInterest
            //
            txtInterest.Location = new Point(459, 32);
            txtInterest.Name = "txtInterest";
            txtInterest.Size = new Size(170, 27);
            txtInterest.TabIndex = 8;
            txtInterest.TextChanged += Filter_Changed;
            //
            // flpSearchResults
            //
            flpSearchResults.AutoScroll = true;
            flpSearchResults.Dock = DockStyle.Fill;
            flpSearchResults.Name = "flpSearchResults";
            flpSearchResults.Padding = new Padding(16, 8, 0, 16);
            flpSearchResults.TabIndex = 9;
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
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Label labelTitle;
        private RoundedPanel roundedPanelSearchBox;
        private Label labelSearchIcon;
        private TextBox txtSearch;
        private RoundedButton buttonSearch;
        private RoundedButton buttonFilters;
        private Label labelResultsTitle;
        private Label labelResultCount;
        private Panel panelFilters;
        private Label labelAge;
        private TextBox txtAge;
        private Label labelGender;
        private ComboBox cmbGender;
        private Label labelLocation;
        private TextBox txtLocation;
        private Label labelInterest;
        private TextBox txtInterest;
        private BufferedFlowPanel flpSearchResults;
    }
}
