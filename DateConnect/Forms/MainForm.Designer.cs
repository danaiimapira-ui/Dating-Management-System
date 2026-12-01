namespace DateConnect
{
    partial class MainForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelWelcome = new Label();
            buttonLogout = new Button();
            buttonMyProfile = new Button();
            buttonMutualMatches = new Button();
            buttonMessaging = new Button();
            buttonAskCupid = new Button();
            pnlSearchArea = new Panel();
            btnSearch = new Button();
            pnlFilters = new Panel();
            btnClearFilters = new Button();
            btnApplyFilters = new Button();
            cmbGender = new ComboBox();
            txtAge = new TextBox();
            txtLocation = new TextBox();
            txtInterest = new TextBox();
            lblGender = new Label();
            lblInterest = new Label();
            lblLocation = new Label();
            lblAge = new Label();
            txtSearch = new TextBox();
            btnFilters = new Button();
            flpSearchResults = new FlowLayoutPanel();
            buttonSearchHistory = new Button();
            pnlSearchArea.SuspendLayout();
            pnlFilters.SuspendLayout();
            SuspendLayout();
            // 
            // labelWelcome
            // 
            labelWelcome.AutoSize = true;
            labelWelcome.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelWelcome.Location = new Point(10, 13);
            labelWelcome.Margin = new Padding(1, 0, 1, 0);
            labelWelcome.Name = "labelWelcome";
            labelWelcome.Size = new Size(122, 25);
            labelWelcome.TabIndex = 0;
            labelWelcome.Text = "DateConnect";
            // 
            // buttonLogout
            // 
            buttonLogout.Location = new Point(860, 36);
            buttonLogout.Margin = new Padding(1);
            buttonLogout.Name = "buttonLogout";
            buttonLogout.Size = new Size(88, 28);
            buttonLogout.TabIndex = 1;
            buttonLogout.Text = "Logout";
            buttonLogout.UseVisualStyleBackColor = true;
            buttonLogout.Click += button1_Click;
            // 
            // buttonMyProfile
            // 
            buttonMyProfile.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonMyProfile.Location = new Point(852, 8);
            buttonMyProfile.Name = "buttonMyProfile";
            buttonMyProfile.Size = new Size(94, 29);
            buttonMyProfile.TabIndex = 2;
            buttonMyProfile.Text = "My Profile";
            buttonMyProfile.UseVisualStyleBackColor = true;
            buttonMyProfile.Click += buttonMyProfile_Click;
            // 
            // buttonMutualMatches
            // 
            buttonMutualMatches.Location = new Point(595, 8);
            buttonMutualMatches.Name = "buttonMutualMatches";
            buttonMutualMatches.Size = new Size(141, 28);
            buttonMutualMatches.TabIndex = 3;
            buttonMutualMatches.Text = "My mutual matches";
            buttonMutualMatches.UseVisualStyleBackColor = true;
            buttonMutualMatches.Click += buttonMutualMatches_Click;
            // 
            // buttonMessaging
            // 
            buttonMessaging.Location = new Point(740, 9);
            buttonMessaging.Margin = new Padding(1);
            buttonMessaging.Name = "buttonMessaging";
            buttonMessaging.Size = new Size(108, 28);
            buttonMessaging.TabIndex = 4;
            buttonMessaging.Text = "Messages";
            buttonMessaging.UseVisualStyleBackColor = true;
            buttonMessaging.Click += buttonMessaging_Click;
            // 
            // buttonAskCupid
            // 
            buttonAskCupid.Location = new Point(740, 36);
            buttonAskCupid.Margin = new Padding(1);
            buttonAskCupid.Name = "buttonAskCupid";
            buttonAskCupid.Size = new Size(108, 28);
            buttonAskCupid.TabIndex = 5;
            buttonAskCupid.Text = "Ask Cupid";
            buttonAskCupid.UseVisualStyleBackColor = true;
            buttonAskCupid.Click += buttonAskCupid_Click;
            // 
            // pnlSearchArea
            // 
            pnlSearchArea.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSearchArea.BackColor = SystemColors.Control;
            pnlSearchArea.BorderStyle = BorderStyle.FixedSingle;
            pnlSearchArea.Controls.Add(btnSearch);
            pnlSearchArea.Controls.Add(pnlFilters);
            pnlSearchArea.Controls.Add(txtSearch);
            pnlSearchArea.Controls.Add(btnFilters);
            pnlSearchArea.Location = new Point(10, 68);
            pnlSearchArea.Name = "pnlSearchArea";
            pnlSearchArea.Size = new Size(796, 250);
            pnlSearchArea.TabIndex = 6;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(584, 26);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(86, 27);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // pnlFilters
            // 
            pnlFilters.BackColor = Color.White;
            pnlFilters.Controls.Add(btnClearFilters);
            pnlFilters.Controls.Add(btnApplyFilters);
            pnlFilters.Controls.Add(cmbGender);
            pnlFilters.Controls.Add(txtAge);
            pnlFilters.Controls.Add(txtLocation);
            pnlFilters.Controls.Add(txtInterest);
            pnlFilters.Controls.Add(lblGender);
            pnlFilters.Controls.Add(lblInterest);
            pnlFilters.Controls.Add(lblLocation);
            pnlFilters.Controls.Add(lblAge);
            pnlFilters.Location = new Point(115, 71);
            pnlFilters.Name = "pnlFilters";
            pnlFilters.Size = new Size(660, 170);
            pnlFilters.TabIndex = 2;
            pnlFilters.Visible = false;
            pnlFilters.Paint += panel1_Paint;
            // 
            // btnClearFilters
            // 
            btnClearFilters.Location = new Point(566, 99);
            btnClearFilters.Name = "btnClearFilters";
            btnClearFilters.Size = new Size(91, 33);
            btnClearFilters.TabIndex = 9;
            btnClearFilters.Text = "Clear";
            btnClearFilters.UseVisualStyleBackColor = true;
            // 
            // btnApplyFilters
            // 
            btnApplyFilters.Location = new Point(566, 138);
            btnApplyFilters.Name = "btnApplyFilters";
            btnApplyFilters.Size = new Size(91, 29);
            btnApplyFilters.TabIndex = 8;
            btnApplyFilters.Text = "Apply Filters";
            btnApplyFilters.UseVisualStyleBackColor = true;
            btnApplyFilters.Click += button1_Click_1;
            // 
            // cmbGender
            // 
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Any", "Female", "Male", "Other" });
            cmbGender.Location = new Point(404, 41);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(151, 28);
            cmbGender.TabIndex = 7;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(53, 42);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(125, 27);
            txtAge.TabIndex = 6;
            // 
            // txtLocation
            // 
            txtLocation.Location = new Point(53, 114);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(125, 27);
            txtLocation.TabIndex = 5;
            // 
            // txtInterest
            // 
            txtInterest.Location = new Point(404, 114);
            txtInterest.Name = "txtInterest";
            txtInterest.Size = new Size(125, 27);
            txtInterest.TabIndex = 4;
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Location = new Point(404, 13);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(57, 20);
            lblGender.TabIndex = 3;
            lblGender.Text = "Gender";
            // 
            // lblInterest
            // 
            lblInterest.AutoSize = true;
            lblInterest.Location = new Point(404, 84);
            lblInterest.Name = "lblInterest";
            lblInterest.Size = new Size(58, 20);
            lblInterest.TabIndex = 2;
            lblInterest.Text = "Interest";
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Location = new Point(53, 84);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(66, 20);
            lblLocation.TabIndex = 1;
            lblLocation.Text = "Location";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(53, 13);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(36, 20);
            lblAge.TabIndex = 0;
            lblAge.Text = "Age";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(120, 26);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search people...";
            txtSearch.Size = new Size(550, 27);
            txtSearch.TabIndex = 1;
            // 
            // btnFilters
            // 
            btnFilters.Location = new Point(676, 26);
            btnFilters.Name = "btnFilters";
            btnFilters.Size = new Size(99, 27);
            btnFilters.TabIndex = 0;
            btnFilters.Text = "Filters";
            btnFilters.UseVisualStyleBackColor = true;
            btnFilters.Click += btnFilters_Click;
            // 
            // flpSearchResults
            // 
            flpSearchResults.AutoScroll = true;
            flpSearchResults.BackColor = Color.White;
            flpSearchResults.BorderStyle = BorderStyle.FixedSingle;
            flpSearchResults.Location = new Point(126, 324);
            flpSearchResults.Name = "flpSearchResults";
            flpSearchResults.Size = new Size(670, 217);
            flpSearchResults.TabIndex = 7;
            // 
            // buttonSearchHistory
            // 
            buttonSearchHistory.Location = new Point(595, 36);
            buttonSearchHistory.Name = "buttonSearchHistory";
            buttonSearchHistory.Size = new Size(141, 29);
            buttonSearchHistory.TabIndex = 8;
            buttonSearchHistory.Text = "Search History";
            buttonSearchHistory.UseVisualStyleBackColor = true;
            buttonSearchHistory.Click += buttonSearchHistory_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(958, 553);
            Controls.Add(buttonSearchHistory);
            Controls.Add(flpSearchResults);
            Controls.Add(pnlSearchArea);
            Controls.Add(buttonAskCupid);
            Controls.Add(buttonMessaging);
            Controls.Add(buttonMutualMatches);
            Controls.Add(buttonMyProfile);
            Controls.Add(buttonLogout);
            Controls.Add(labelWelcome);
            Margin = new Padding(1);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            pnlSearchArea.ResumeLayout(false);
            pnlSearchArea.PerformLayout();
            pnlFilters.ResumeLayout(false);
            pnlFilters.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelWelcome;
        private Button buttonLogout;
        private Button buttonMyProfile;
        private Button buttonMutualMatches;
        private Button buttonMessaging;
        private Button buttonAskCupid;
        private Panel pnlSearchArea;
        private TextBox txtSearch;
        private Button btnFilters;
        private Panel pnlFilters;
        private Button btnClearFilters;
        private Button btnApplyFilters;
        private ComboBox cmbGender;
        private TextBox txtAge;
        private TextBox txtLocation;
        private TextBox txtInterest;
        private Label lblGender;
        private Label lblInterest;
        private Label lblLocation;
        private Label lblAge;
        private FlowLayoutPanel flpSearchResults;
        private Button btnSearch;
        private Button buttonSearchHistory;
    }
}