namespace DateConnect.Controls
{
    partial class ViewedProfileRowControl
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

        // Layout only. Colours are set in ApplyTheme() (ViewedProfileRowControl.cs)
        // from SearchTheme, so the designer preview shows default colours.

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelRow = new RoundedPanel();
            tableRow = new TableLayoutPanel();
            picAvatar = new PictureBox();
            labelNameAge = new Label();
            labelLocation = new Label();
            labelTime = new Label();
            buttonDelete = new RoundedButton();
            panelRow.SuspendLayout();
            tableRow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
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
            tableRow.ColumnCount = 4;
            tableRow.ColumnStyles.Add(new ColumnStyle());
            tableRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableRow.ColumnStyles.Add(new ColumnStyle());
            tableRow.ColumnStyles.Add(new ColumnStyle());
            tableRow.Controls.Add(picAvatar, 0, 0);
            tableRow.SetRowSpan(picAvatar, 2);
            tableRow.Controls.Add(labelNameAge, 1, 0);
            tableRow.Controls.Add(labelLocation, 1, 1);
            tableRow.Controls.Add(labelTime, 2, 0);
            tableRow.SetRowSpan(labelTime, 2);
            tableRow.Controls.Add(buttonDelete, 3, 0);
            tableRow.SetRowSpan(buttonDelete, 2);
            tableRow.Cursor = Cursors.Hand;
            tableRow.Dock = DockStyle.Fill;
            tableRow.Name = "tableRow";
            tableRow.RowCount = 2;
            tableRow.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            tableRow.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            tableRow.TabIndex = 0;
            //
            // picAvatar
            //
            picAvatar.Anchor = AnchorStyles.None;
            picAvatar.Cursor = Cursors.Hand;
            picAvatar.Margin = new Padding(0, 0, 12, 0);
            picAvatar.Name = "picAvatar";
            picAvatar.Size = new Size(40, 40);
            picAvatar.TabIndex = 0;
            picAvatar.TabStop = false;
            //
            // labelNameAge
            //
            labelNameAge.AutoEllipsis = true;
            labelNameAge.Cursor = Cursors.Hand;
            labelNameAge.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelNameAge.Dock = DockStyle.Fill;
            labelNameAge.Margin = new Padding(0);
            labelNameAge.Name = "labelNameAge";
            labelNameAge.TabIndex = 1;
            labelNameAge.Text = "Name, 25";
            labelNameAge.TextAlign = ContentAlignment.BottomLeft;
            //
            // labelLocation
            //
            labelLocation.AutoEllipsis = true;
            labelLocation.Cursor = Cursors.Hand;
            labelLocation.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelLocation.Dock = DockStyle.Fill;
            labelLocation.Margin = new Padding(0);
            labelLocation.Name = "labelLocation";
            labelLocation.TabIndex = 2;
            labelLocation.Text = "Port Louis";
            labelLocation.TextAlign = ContentAlignment.TopLeft;
            //
            // labelTime
            //
            labelTime.Anchor = AnchorStyles.Right;
            labelTime.AutoSize = true;
            labelTime.Cursor = Cursors.Hand;
            labelTime.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelTime.Margin = new Padding(12, 0, 10, 0);
            labelTime.Name = "labelTime";
            labelTime.TabIndex = 3;
            labelTime.Text = "Viewed 14:32";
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
            buttonDelete.TabIndex = 4;
            buttonDelete.Text = "";
            buttonDelete.Click += buttonDelete_Click;
            //
            // ViewedProfileRowControl
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelRow);
            Margin = new Padding(0, 0, 0, 8);
            Name = "ViewedProfileRowControl";
            Size = new Size(800, 64);
            tableRow.ResumeLayout(false);
            tableRow.PerformLayout();
            panelRow.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private RoundedPanel panelRow;
        private TableLayoutPanel tableRow;
        private PictureBox picAvatar;
        private Label labelNameAge;
        private Label labelLocation;
        private Label labelTime;
        private RoundedButton buttonDelete;
    }
}
