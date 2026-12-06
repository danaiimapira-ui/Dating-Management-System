namespace DateConnect.Controls
{
    partial class NavSearchBar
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

        // Layout only. Colours are set in ApplyTheme() (NavSearchBar.cs)
        // from SearchTheme, so the designer preview shows default colours.

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            roundedPanelBox = new RoundedPanel();
            labelSearchIcon = new Label();
            txtSearch = new TextBox();
            typingTimer = new System.Windows.Forms.Timer(components);
            roundedPanelBox.SuspendLayout();
            SuspendLayout();
            //
            // roundedPanelBox
            //
            roundedPanelBox.Controls.Add(labelSearchIcon);
            roundedPanelBox.Controls.Add(txtSearch);
            roundedPanelBox.CornerRadius = 10;
            roundedPanelBox.Cursor = Cursors.IBeam;
            roundedPanelBox.Dock = DockStyle.Fill;
            roundedPanelBox.Location = new Point(0, 0);
            roundedPanelBox.Name = "roundedPanelBox";
            roundedPanelBox.Size = new Size(500, 40);
            roundedPanelBox.TabIndex = 0;
            //
            // labelSearchIcon
            //
            labelSearchIcon.Font = new Font("Segoe MDL2 Assets", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSearchIcon.Location = new Point(10, 9);
            labelSearchIcon.Name = "labelSearchIcon";
            labelSearchIcon.Size = new Size(24, 22);
            labelSearchIcon.TabIndex = 0;
            labelSearchIcon.Text = "";
            labelSearchIcon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // txtSearch
            //
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(40, 9);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search users...";
            txtSearch.Size = new Size(446, 23);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            txtSearch.KeyDown += txtSearch_KeyDown;
            txtSearch.Leave += txtSearch_Leave;
            //
            // typingTimer
            //
            typingTimer.Interval = 250;
            typingTimer.Tick += typingTimer_Tick;
            //
            // NavSearchBar
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(roundedPanelBox);
            Name = "NavSearchBar";
            Size = new Size(500, 40);
            roundedPanelBox.ResumeLayout(false);
            roundedPanelBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private RoundedPanel roundedPanelBox;
        private Label labelSearchIcon;
        private TextBox txtSearch;
        private System.Windows.Forms.Timer typingTimer;
    }
}
