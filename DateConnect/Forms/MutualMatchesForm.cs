using System;
using System.Windows.Forms;
using System.Drawing;
using DateConnect.Data;


namespace DateConnect.Forms
{
    public partial class MutualMatchesForm : Form
    {
        private readonly int currentProfileID;
        private DataGridView dataGridViewMatches = null!;
        private Button buttonRefresh = null!;
        private readonly MutualMatchManager mutualMatchManager = new MutualMatchManager();

        public MutualMatchesForm(int profileID)
        {
            InitializeComponent();
            currentProfileID = profileID;

            // Load the current user's matches when the form opens
            LoadMatches();
        }

        // Display the mutual matches in the DataGridView
        private void LoadMatches()
        {
            dataGridViewMatches.RowTemplate.Height = 100;
            dataGridViewMatches.DataSource = mutualMatchManager.GetMatches(currentProfileID);
           
            dataGridViewMatches.Columns["ProfileID"]?.Visible = false;    
            dataGridViewMatches.Columns["UserID"]?.Visible = false;
            dataGridViewMatches.Columns["MinPreferredAge"]?.Visible = false;
            dataGridViewMatches.Columns["MaxPreferredAge"]?.Visible = false;


            if (dataGridViewMatches.Columns["ProfilePicture"] is DataGridViewImageColumn imageColumn)
            {
                imageColumn.HeaderText = "Profile Picture";
                imageColumn.Width = 180;
                imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
            }      
        }

        private void InitializeComponent()
        {
            dataGridViewMatches = new DataGridView();
            buttonRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatches).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewMatches
            // 
            dataGridViewMatches.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatches.Location = new Point(252, 105);
            dataGridViewMatches.Name = "dataGridViewMatches";
            dataGridViewMatches.RowHeadersWidth = 102;
            dataGridViewMatches.Size = new Size(846, 567);
            dataGridViewMatches.TabIndex = 0;
            // 
            // buttonRefresh
            // 
            buttonRefresh.Location = new Point(1165, 105);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(270, 70);
            buttonRefresh.TabIndex = 1;
            buttonRefresh.Text = "Refresh";
            buttonRefresh.UseVisualStyleBackColor = true;
            buttonRefresh.Click += buttonRefresh_Click;
            // 
            // mutualMatchesForm
            // 
            ClientSize = new Size(1482, 932);
            Controls.Add(buttonRefresh);
            Controls.Add(dataGridViewMatches);
            Name = "MutualMatchesForm";
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatches).EndInit();
            ResumeLayout(false);
        }

        // Reload the matches when the refresh button is clicked
        private void buttonRefresh_Click(object? sender, EventArgs e)
        {
            LoadMatches();
        }
    }
}
