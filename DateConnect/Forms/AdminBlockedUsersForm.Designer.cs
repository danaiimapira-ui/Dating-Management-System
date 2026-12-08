namespace DateConnect
{
    partial class AdminBlockedUsersForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panelHeader = new Panel();
            buttonBack = new RoundedButton();
            labelTitle = new Label();
            panelTable = new Panel();
            roundedPanelTableCard = new RoundedPanel();
            dataGridViewBlocked = new DataGridView();
            labelSummary = new Label();
            panelHeader.SuspendLayout();
            panelTable.SuspendLayout();
            roundedPanelTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBlocked).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(255, 248, 245);
            panelHeader.Controls.Add(labelTitle);
            panelHeader.Controls.Add(buttonBack);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1180, 96);
            panelHeader.TabIndex = 0;
            // 
            // buttonBack
            // 
            buttonBack.BackColor = Color.FromArgb(248, 222, 230);
            buttonBack.CornerRadius = 12;
            buttonBack.Cursor = Cursors.Hand;
            buttonBack.FlatStyle = FlatStyle.Flat;
            buttonBack.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonBack.ForeColor = Color.FromArgb(139, 30, 63);
            buttonBack.HoverBackColor = Color.FromArgb(242, 205, 216);
            buttonBack.IconText = "";
            buttonBack.Location = new Point(26, 26);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(46, 46);
            buttonBack.TabIndex = 0;
            buttonBack.UseVisualStyleBackColor = false;
            buttonBack.Click += ButtonBack_Click;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.FromArgb(139, 30, 63);
            labelTitle.Location = new Point(86, 22);
            labelTitle.Name = "labelTitle";
            labelTitle.TabIndex = 1;
            labelTitle.Text = "Blocked users";
            // 
            // panelTable
            // 
            panelTable.BackColor = Color.FromArgb(255, 248, 245);
            panelTable.Controls.Add(roundedPanelTableCard);
            panelTable.Dock = DockStyle.Fill;
            panelTable.Location = new Point(0, 96);
            panelTable.Name = "panelTable";
            panelTable.Padding = new Padding(20, 0, 20, 20);
            panelTable.Size = new Size(1180, 664);
            panelTable.TabIndex = 1;
            // 
            // roundedPanelTableCard
            // 
            roundedPanelTableCard.BackColor = Color.White;
            roundedPanelTableCard.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelTableCard.Controls.Add(dataGridViewBlocked);
            roundedPanelTableCard.Controls.Add(labelSummary);
            roundedPanelTableCard.CornerRadius = 14;
            roundedPanelTableCard.Dock = DockStyle.Fill;
            roundedPanelTableCard.Location = new Point(20, 0);
            roundedPanelTableCard.Name = "roundedPanelTableCard";
            roundedPanelTableCard.Padding = new Padding(16, 10, 16, 16);
            roundedPanelTableCard.Size = new Size(1140, 644);
            roundedPanelTableCard.TabIndex = 0;
            // 
            // labelSummary
            // 
            labelSummary.Dock = DockStyle.Top;
            labelSummary.Font = new Font("Segoe UI", 13.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSummary.ForeColor = Color.FromArgb(40, 30, 35);
            labelSummary.Location = new Point(16, 10);
            labelSummary.Name = "labelSummary";
            labelSummary.Size = new Size(1108, 46);
            labelSummary.TabIndex = 0;
            labelSummary.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dataGridViewBlocked
            // 
            dataGridViewBlocked.AllowUserToAddRows = false;
            dataGridViewBlocked.AllowUserToDeleteRows = false;
            dataGridViewBlocked.AllowUserToResizeColumns = false;
            dataGridViewBlocked.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(253, 249, 250);
            dataGridViewBlocked.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewBlocked.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewBlocked.BackgroundColor = Color.White;
            dataGridViewBlocked.BorderStyle = BorderStyle.None;
            dataGridViewBlocked.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewBlocked.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(246, 238, 241);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(40, 30, 35);
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(246, 238, 241);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(40, 30, 35);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridViewBlocked.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewBlocked.ColumnHeadersHeight = 42;
            dataGridViewBlocked.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.6F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(60, 45, 52);
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(250, 228, 234);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(139, 30, 63);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridViewBlocked.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewBlocked.Dock = DockStyle.Fill;
            dataGridViewBlocked.EnableHeadersVisualStyles = false;
            dataGridViewBlocked.GridColor = Color.FromArgb(240, 225, 230);
            dataGridViewBlocked.Location = new Point(16, 56);
            dataGridViewBlocked.MultiSelect = false;
            dataGridViewBlocked.Name = "dataGridViewBlocked";
            dataGridViewBlocked.ReadOnly = true;
            dataGridViewBlocked.RowHeadersVisible = false;
            dataGridViewBlocked.RowHeadersWidth = 51;
            dataGridViewBlocked.RowTemplate.Height = 48;
            dataGridViewBlocked.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewBlocked.Size = new Size(1108, 572);
            dataGridViewBlocked.TabIndex = 1;
            dataGridViewBlocked.CellFormatting += DataGridViewBlocked_CellFormatting;
            // 
            // AdminBlockedUsersForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(1180, 760);
            Controls.Add(panelTable);
            Controls.Add(panelHeader);
            Name = "AdminBlockedUsersForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Blocked users - DateConnect";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelTable.ResumeLayout(false);
            roundedPanelTableCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewBlocked).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private RoundedButton buttonBack;
        private Label labelTitle;
        private Panel panelTable;
        private RoundedPanel roundedPanelTableCard;
        private DataGridView dataGridViewBlocked;
        private Label labelSummary;
    }
}
