using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DateConnect
{
    public partial class Messaging : Form
    {
        private int userID;
        public Messaging(int userID)
        {
            InitializeComponent();
            this.userID = userID;
        }

        private void buttonGoBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
