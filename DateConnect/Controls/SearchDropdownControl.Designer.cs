namespace DateConnect.Controls
{
    partial class SearchDropdownControl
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

        // Layout only. Colours are set in the constructor (SearchDropdownControl.cs)
        // from SearchTheme. The rows are added in code by ShowResults().

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelBorder = new RoundedPanel();
            SuspendLayout();
            //
            // panelBorder
            //
            panelBorder.CornerRadius = 10;
            panelBorder.Dock = DockStyle.Fill;
            panelBorder.Location = new Point(0, 0);
            panelBorder.Name = "panelBorder";
            panelBorder.Size = new Size(400, 200);
            panelBorder.TabIndex = 0;
            //
            // SearchDropdownControl
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelBorder);
            Name = "SearchDropdownControl";
            Size = new Size(400, 200);
            ResumeLayout(false);
        }

        #endregion

        private RoundedPanel panelBorder;
    }
}
