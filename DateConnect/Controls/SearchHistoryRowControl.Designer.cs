namespace DateConnect.Controls
{
    partial class SearchHistoryRowControl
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

        // Layout only. Colours are set in ApplyTheme() (SearchHistoryRowControl.cs)
        // from SearchTheme, so the designer preview shows default colours.

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelRow = new RoundedPanel();
            tableRow = new TableLayoutPanel();
            labelSearchText = new Label();
            labelFilters = new Label();
            labelTime = new Label();
            buttonDelete = new RoundedButton();
            panelRow.SuspendLayout();
            tableRow.SuspendLayout();
            SuspendLayout();
            //
            // panelRow
            //
            panelRow.Controls.Add(tableRow);
            panelRow.CornerRadius = 10;
            panelRow.Cursor = Cursors.Hand;
            panelRow.Dock = DockStyle.Fill;
            panelRow.Location = new Point(0, 0);
            panelRow.Name = "panelRow";
            panelRow.Padding = new Padding(14, 6, 14, 6);
            panelRow.Size = new Size(800, 64);
            panelRow.TabIndex = 0;
            //
            // tableRow
            //
            tableRow.ColumnCount = 3;
            tableRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableRow.ColumnStyles.Add(new ColumnStyle());
            tableRow.ColumnStyles.Add(new ColumnStyle());
            tableRow.Controls.Add(labelSearchText, 0, 0);
            tableRow.Controls.Add(labelFilters, 0, 1);
            tableRow.Controls.Add(labelTime, 1, 0);
            tableRow.SetRowSpan(labelTime, 2);
            tableRow.Controls.Add(buttonDelete, 2, 0);
            tableRow.SetRowSpan(buttonDelete, 2);
            tableRow.Cursor = Cursors.Hand;
            tableRow.Dock = DockStyle.Fill;
            tableRow.Name = "tableRow";
            tableRow.RowCount = 2;
            tableRow.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            tableRow.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            tableRow.TabIndex = 0;
            //
            // labelSearchText
            //
            labelSearchText.AutoEllipsis = true;
            labelSearchText.Cursor = Cursors.Hand;
            labelSearchText.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSearchText.Dock = DockStyle.Fill;
            labelSearchText.Margin = new Padding(0);
            labelSearchText.Name = "labelSearchText";
            labelSearchText.TabIndex = 0;
            labelSearchText.Text = "Search text";
            labelSearchText.TextAlign = ContentAlignment.BottomLeft;
            //
            // labelFilters
            //
            labelFilters.AutoEllipsis = true;
            labelFilters.Cursor = Cursors.Hand;
            labelFilters.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelFilters.Dock = DockStyle.Fill;
            labelFilters.Margin = new Padding(0);
            labelFilters.Name = "labelFilters";
            labelFilters.TabIndex = 1;
            labelFilters.Text = "Age 25 · Female · Port Louis";
            labelFilters.TextAlign = ContentAlignment.TopLeft;
            //
            // labelTime
            //
            labelTime.Anchor = AnchorStyles.Right;
            labelTime.AutoSize = true;
            labelTime.Cursor = Cursors.Hand;
            labelTime.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelTime.Margin = new Padding(12, 0, 10, 0);
            labelTime.Name = "labelTime";
            labelTime.TabIndex = 2;
            labelTime.Text = "14:32";
            labelTime.TextAlign = ContentAlignment.MiddleRight;
            //
            // buttonDelete
            //
            buttonDelete.Anchor = AnchorStyles.None;
            buttonDelete.CornerRadius = 10;
            buttonDelete.Font = new Font("Segoe MDL2 Assets", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonDelete.Margin = new Padding(0);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(32, 32);
            buttonDelete.TabIndex = 3;
            buttonDelete.Text = "";
            buttonDelete.Click += buttonDelete_Click;
            //
            // SearchHistoryRowControl
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelRow);
            Margin = new Padding(0, 0, 0, 8);
            Name = "SearchHistoryRowControl";
            Size = new Size(800, 64);
            tableRow.ResumeLayout(false);
            tableRow.PerformLayout();
            panelRow.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private RoundedPanel panelRow;
        private TableLayoutPanel tableRow;
        private Label labelSearchText;
        private Label labelFilters;
        private Label labelTime;
        private RoundedButton buttonDelete;
    }
}
