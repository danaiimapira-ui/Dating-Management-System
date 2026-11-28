using DateConnect.DataStructures;
using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using DateConnect.Data;
using System.Linq;

namespace DateConnect
{
    public partial class Form1 : Form
    {
        private ProfileTree profileTree = new ProfileTree();
        private DataGridView dataGridView1 = new DataGridView();
        public Form1()
        {
            InitializeComponent();
            LoadProfiles();
        }

        private void LoadProfiles()
        {
            profileTree = new ProfileTree();

            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                List<DatingProfile> profiles = databaseContext.Profiles.ToList();

                foreach (DatingProfile profile in profiles)
                {
                    profileTree.Insert(profile);
                }
            }

            dataGridView1.DataSource = profileTree.GetAllProfiles();
        }

        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 102;
            dataGridView1.Size = new Size(932, 674);
            dataGridView1.TabIndex = 0;
            // 
            // Form1
            // 
            ClientSize = new Size(927, 673);
            Controls.Add(dataGridView1);
            Name = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);

        }
    }
}
