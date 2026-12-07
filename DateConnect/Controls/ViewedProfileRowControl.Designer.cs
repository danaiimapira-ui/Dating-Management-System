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
            picAvatar = new PictureBox();
            labelNameAge = new Label();
            labelLocation = new Label();
            labelTime = new Label();
            buttonDelete = new RoundedButton();
            panelRow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
            SuspendLayout();
            //
            // panelRow
            //
            panelRow.Controls.Add(picAvatar);
            panelRow.Controls.Add(labelNameAge);
            panelRow.Controls.Add(labelLocation);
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
            // picAvatar
            //
            picAvatar.Cursor = Cursors.Hand;
            picAvatar.Location = new Point(14, 12);
            picAvatar.Name = "picAvatar";
            picAvatar.Size = new Size(40, 40);
            picAvatar.TabIndex = 0;
            picAvatar.TabStop = false;
            //
            // labelNameAge
            //
            labelNameAge.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelNameAge.AutoEllipsis = true;
            labelNameAge.Cursor = Cursors.Hand;
            labelNameAge.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelNameAge.Location = new Point(66, 9);
            labelNameAge.Name = "labelNameAge";
            labelNameAge.Size = new Size(480, 25);
            labelNameAge.TabIndex = 1;
            labelNameAge.Text = "Name, 25";
            //
            // labelLocation
            //
            labelLocation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelLocation.AutoEllipsis = true;
            labelLocation.Cursor = Cursors.Hand;
            labelLocation.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelLocation.Location = new Point(66, 35);
            labelLocation.Name = "labelLocation";
            labelLocation.Size = new Size(480, 20);
            labelLocation.TabIndex = 2;
            labelLocation.Text = "Port Louis";
            //
            // labelTime
            //
            labelTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelTime.Cursor = Cursors.Hand;
            labelTime.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelTime.Location = new Point(554, 22);
            labelTime.Name = "labelTime";
            labelTime.Size = new Size(190, 20);
            labelTime.TabIndex = 3;
            labelTime.Text = "Viewed 14:32";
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
            panelRow.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private RoundedPanel panelRow;
        private PictureBox picAvatar;
        private Label labelNameAge;
        private Label labelLocation;
        private Label labelTime;
        private RoundedButton buttonDelete;
    }
}
