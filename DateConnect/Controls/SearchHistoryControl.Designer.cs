namespace DateConnect.Controls
{
    partial class SearchHistoryControl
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

        // Layout only. Colours are set in ApplyTheme() (SearchHistoryControl.cs)
        // from SearchTheme, so the designer preview shows default colours.

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelTop = new Panel();
            labelTitle = new Label();
            labelSubtitle = new Label();
            buttonClearAll = new RoundedButton();
            flpHistory = new FlowLayoutPanel();
            panelTop.SuspendLayout();
            SuspendLayout();
            //
            // panelTop
            //
            panelTop.Controls.Add(labelTitle);
            panelTop.Controls.Add(labelSubtitle);
            panelTop.Controls.Add(buttonClearAll);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(900, 100);
            panelTop.TabIndex = 0;
            //
            // labelTitle
            //
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.Location = new Point(20, 12);
            labelTitle.Name = "labelTitle";
            labelTitle.Text = "Search history";
            //
            // labelSubtitle
            //
            labelSubtitle.AutoSize = true;
            labelSubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSubtitle.Location = new Point(24, 64);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Text = "Click a search to run it again.";
            //
            // buttonClearAll
            //
            buttonClearAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonClearAll.CornerRadius = 10;
            buttonClearAll.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonClearAll.Location = new Point(750, 28);
            buttonClearAll.Name = "buttonClearAll";
            buttonClearAll.Size = new Size(126, 42);
            buttonClearAll.TabIndex = 1;
            buttonClearAll.Text = "Clear all";
            buttonClearAll.Click += buttonClearAll_Click;
            //
            // flpHistory
            //
            flpHistory.AutoScroll = true;
            flpHistory.Dock = DockStyle.Fill;
            flpHistory.FlowDirection = FlowDirection.TopDown;
            flpHistory.Name = "flpHistory";
            flpHistory.Padding = new Padding(24, 0, 24, 20);
            flpHistory.TabIndex = 2;
            flpHistory.WrapContents = false;
            flpHistory.Resize += flpHistory_Resize;
            //
            // SearchHistoryControl
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(flpHistory);
            Controls.Add(panelTop);
            Name = "SearchHistoryControl";
            Size = new Size(900, 600);
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Label labelTitle;
        private Label labelSubtitle;
        private RoundedButton buttonClearAll;
        private FlowLayoutPanel flpHistory;
    }
}
