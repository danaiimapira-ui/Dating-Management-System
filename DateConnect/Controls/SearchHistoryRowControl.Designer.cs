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
            labelSearchText = new Label();
            labelFilters = new Label();
            labelTime = new Label();
            buttonDelete = new RoundedButton();
            panelRow.SuspendLayout();
            SuspendLayout();
            //
            // panelRow
            //
            panelRow.Controls.Add(labelSearchText);
            panelRow.Controls.Add(labelFilters);
            panelRow.Controls.Add(labelTime);
            panelRow.Controls.Add(buttonDelete);
            panelRow.CornerRadius = 10;
            panelRow.Cursor = Cursors.Hand;
            panelRow.Dock = DockStyle.Fill;
            panelRow.Location = new Point(0, 0);
            panelRow.Name = "panelRow";
            panelRow.Size = new Size(800, 64);
            panelRow.TabIndex = 0;
            //
            // labelSearchText
            //
            labelSearchText.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelSearchText.AutoEllipsis = true;
            labelSearchText.Cursor = Cursors.Hand;
            labelSearchText.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSearchText.Location = new Point(16, 9);
            labelSearchText.Name = "labelSearchText";
            labelSearchText.Size = new Size(620, 25);
            labelSearchText.TabIndex = 0;
            labelSearchText.Text = "Search text";
            //
            // labelFilters
            //
            labelFilters.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelFilters.AutoEllipsis = true;
            labelFilters.Cursor = Cursors.Hand;
            labelFilters.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelFilters.Location = new Point(16, 35);
            labelFilters.Name = "labelFilters";
            labelFilters.Size = new Size(620, 20);
            labelFilters.TabIndex = 1;
            labelFilters.Text = "Age 25 · Female · Port Louis";
            //
            // labelTime
            //
            labelTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelTime.Cursor = Cursors.Hand;
            labelTime.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelTime.Location = new Point(644, 22);
            labelTime.Name = "labelTime";
            labelTime.Size = new Size(100, 20);
            labelTime.TabIndex = 2;
            labelTime.Text = "14:32";
            labelTime.TextAlign = ContentAlignment.MiddleRight;
            //
            // buttonDelete
            //
            buttonDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonDelete.CornerRadius = 10;
            buttonDelete.Font = new Font("Segoe MDL2 Assets", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonDelete.Location = new Point(754, 16);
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
            panelRow.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private RoundedPanel panelRow;
        private Label labelSearchText;
        private Label labelFilters;
        private Label labelTime;
        private RoundedButton buttonDelete;
    }
}
