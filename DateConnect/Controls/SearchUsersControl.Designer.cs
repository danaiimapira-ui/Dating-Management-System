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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelFilters = new Panel();
            labelTitle = new Label();
            labelName = new Label();
            txtSearch = new TextBox();
            labelAge = new Label();
            txtAge = new TextBox();
            labelGender = new Label();
            cmbGender = new ComboBox();
            labelLocation = new Label();
            txtLocation = new TextBox();
            labelInterest = new Label();
            txtInterest = new TextBox();
            buttonSearch = new Button();
            labelResultCount = new Label();
            flpSearchResults = new FlowLayoutPanel();
            panelFilters.SuspendLayout();
            SuspendLayout();
            //
            // panelFilters
            //
            panelFilters.BackColor = Color.FromArgb(253, 244, 248);
            panelFilters.Controls.Add(labelTitle);
            panelFilters.Controls.Add(labelName);
            panelFilters.Controls.Add(txtSearch);
            panelFilters.Controls.Add(labelAge);
            panelFilters.Controls.Add(txtAge);
            panelFilters.Controls.Add(labelGender);
            panelFilters.Controls.Add(cmbGender);
            panelFilters.Controls.Add(labelLocation);
            panelFilters.Controls.Add(txtLocation);
            panelFilters.Controls.Add(labelInterest);
            panelFilters.Controls.Add(txtInterest);
            panelFilters.Controls.Add(buttonSearch);
            panelFilters.Controls.Add(labelResultCount);
            panelFilters.Dock = DockStyle.Top;
            panelFilters.Location = new Point(0, 0);
            panelFilters.Name = "panelFilters";
            panelFilters.Size = new Size(900, 150);
            panelFilters.TabIndex = 0;
            //
            // labelTitle
            //
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelTitle.ForeColor = Color.FromArgb(107, 13, 30);
            labelTitle.Location = new Point(15, 10);
            labelTitle.Name = "labelTitle";
            labelTitle.Text = "Search Users";
            //
            // labelName
            //
            labelName.AutoSize = true;
            labelName.Location = new Point(15, 55);
            labelName.Name = "labelName";
            labelName.Text = "Name";
            //
            // txtSearch
            //
            txtSearch.Location = new Point(15, 78);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 27);
            txtSearch.TabIndex = 1;
            //
            // labelAge
            //
            labelAge.AutoSize = true;
            labelAge.Location = new Point(230, 55);
            labelAge.Name = "labelAge";
            labelAge.Text = "Age";
            //
            // txtAge
            //
            txtAge.Location = new Point(230, 78);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(70, 27);
            txtAge.TabIndex = 2;
            //
            // labelGender
            //
            labelGender.AutoSize = true;
            labelGender.Location = new Point(315, 55);
            labelGender.Name = "labelGender";
            labelGender.Text = "Gender";
            //
            // cmbGender
            //
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.Items.AddRange(new object[] { "Any", "Male", "Female", "Other", "Prefer not to say" });
            cmbGender.Location = new Point(315, 78);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(120, 28);
            cmbGender.TabIndex = 3;
            //
            // labelLocation
            //
            labelLocation.AutoSize = true;
            labelLocation.Location = new Point(450, 55);
            labelLocation.Name = "labelLocation";
            labelLocation.Text = "Location";
            //
            // txtLocation
            //
            txtLocation.Location = new Point(450, 78);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(150, 27);
            txtLocation.TabIndex = 4;
            //
            // labelInterest
            //
            labelInterest.AutoSize = true;
            labelInterest.Location = new Point(615, 55);
            labelInterest.Name = "labelInterest";
            labelInterest.Text = "Interest";
            //
            // txtInterest
            //
            txtInterest.Location = new Point(615, 78);
            txtInterest.Name = "txtInterest";
            txtInterest.Size = new Size(150, 27);
            txtInterest.TabIndex = 5;
            //
            // buttonSearch
            //
            buttonSearch.BackColor = Color.FromArgb(227, 86, 111);
            buttonSearch.FlatStyle = FlatStyle.Flat;
            buttonSearch.ForeColor = Color.White;
            buttonSearch.Location = new Point(780, 74);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(100, 34);
            buttonSearch.TabIndex = 6;
            buttonSearch.Text = "Search";
            buttonSearch.UseVisualStyleBackColor = false;
            buttonSearch.Click += buttonSearch_Click;
            //
            // labelResultCount
            //
            labelResultCount.AutoSize = true;
            labelResultCount.ForeColor = Color.FromArgb(107, 13, 30);
            labelResultCount.Location = new Point(15, 118);
            labelResultCount.Name = "labelResultCount";
            labelResultCount.Text = "";
            //
            // flpSearchResults
            //
            flpSearchResults.AutoScroll = true;
            flpSearchResults.BackColor = Color.FromArgb(242, 228, 200);
            flpSearchResults.Dock = DockStyle.Fill;
            flpSearchResults.Name = "flpSearchResults";
            flpSearchResults.Padding = new Padding(10);
            flpSearchResults.TabIndex = 7;
            //
            // SearchUsersControl
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 228, 200);
            Controls.Add(flpSearchResults);
            Controls.Add(panelFilters);
            Name = "SearchUsersControl";
            Size = new Size(900, 600);
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelFilters;
        private Label labelTitle;
        private Label labelName;
        private TextBox txtSearch;
        private Label labelAge;
        private TextBox txtAge;
        private Label labelGender;
        private ComboBox cmbGender;
        private Label labelLocation;
        private TextBox txtLocation;
        private Label labelInterest;
        private TextBox txtInterest;
        private Button buttonSearch;
        private Label labelResultCount;
        private FlowLayoutPanel flpSearchResults;
    }
}
