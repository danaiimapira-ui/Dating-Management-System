namespace DateConnect.Controls
{
    partial class SearchDropdownItemControl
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

        // Layout only. Colours are set in ApplyTheme() (SearchDropdownItemControl.cs)
        // from SearchTheme, so the designer preview shows default colours.

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            picAvatar = new PictureBox();
            labelIcon = new Label();
            labelTitle = new Label();
            labelSubtitle = new Label();
            ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
            SuspendLayout();
            //
            // picAvatar
            //
            picAvatar.Location = new Point(12, 10);
            picAvatar.Name = "picAvatar";
            picAvatar.Size = new Size(32, 32);
            picAvatar.TabIndex = 0;
            picAvatar.TabStop = false;
            //
            // labelIcon
            //
            labelIcon.Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelIcon.Location = new Point(12, 10);
            labelIcon.Name = "labelIcon";
            labelIcon.Size = new Size(32, 32);
            labelIcon.TabIndex = 1;
            labelIcon.Text = "";
            labelIcon.TextAlign = ContentAlignment.MiddleCenter;
            labelIcon.Visible = false;
            //
            // labelTitle
            //
            labelTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelTitle.AutoEllipsis = true;
            labelTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelTitle.Location = new Point(56, 6);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(330, 23);
            labelTitle.TabIndex = 2;
            labelTitle.Text = "Name, 25";
            //
            // labelSubtitle
            //
            labelSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelSubtitle.AutoEllipsis = true;
            labelSubtitle.Font = new Font("Segoe UI", 8.4F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSubtitle.Location = new Point(56, 28);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Size = new Size(330, 19);
            labelSubtitle.TabIndex = 3;
            labelSubtitle.Text = "Port Louis";
            //
            // SearchDropdownItemControl
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(picAvatar);
            Controls.Add(labelIcon);
            Controls.Add(labelTitle);
            Controls.Add(labelSubtitle);
            Cursor = Cursors.Hand;
            Margin = new Padding(0);
            Name = "SearchDropdownItemControl";
            Size = new Size(400, 52);
            ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picAvatar;
        private Label labelIcon;
        private Label labelTitle;
        private Label labelSubtitle;
    }
}
