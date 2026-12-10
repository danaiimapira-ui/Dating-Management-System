namespace DateConnect.Forms
{
    partial class PickMatchForm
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
            labelTitle = new Label();
            labelSubtitle = new Label();
            flowLayoutPanelMatches = new FlowLayoutPanel();
            buttonCancel = new RoundedButton();
            SuspendLayout();
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI Semibold", 13.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.FromArgb(40, 30, 35);
            labelTitle.Location = new Point(20, 18);
            labelTitle.Name = "labelTitle";
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Who do you want to play with?";
            labelSubtitle.AutoSize = true;
            labelSubtitle.Font = new Font("Segoe UI", 9.6F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSubtitle.ForeColor = Color.FromArgb(130, 100, 112);
            labelSubtitle.Location = new Point(22, 54);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.TabIndex = 1;
            labelSubtitle.Text = "Only your matches show here";
            flowLayoutPanelMatches.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanelMatches.AutoScroll = true;
            flowLayoutPanelMatches.BackColor = Color.White;
            flowLayoutPanelMatches.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelMatches.Location = new Point(12, 88);
            flowLayoutPanelMatches.Name = "flowLayoutPanelMatches";
            flowLayoutPanelMatches.Size = new Size(436, 400);
            flowLayoutPanelMatches.TabIndex = 2;
            flowLayoutPanelMatches.WrapContents = false;
            buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCancel.BackColor = Color.White;
            buttonCancel.BorderColor = Color.FromArgb(223, 197, 204);
            buttonCancel.CornerRadius = 10;
            buttonCancel.Cursor = Cursors.Hand;
            buttonCancel.FlatStyle = FlatStyle.Flat;
            buttonCancel.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCancel.ForeColor = Color.FromArgb(139, 30, 63);
            buttonCancel.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonCancel.Location = new Point(340, 504);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(100, 40);
            buttonCancel.TabIndex = 3;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = false;
            buttonCancel.Click += buttonCancel_Click;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = buttonCancel;
            ClientSize = new Size(460, 560);
            Controls.Add(labelTitle);
            Controls.Add(labelSubtitle);
            Controls.Add(flowLayoutPanelMatches);
            Controls.Add(buttonCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PickMatchForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Choose a match";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelSubtitle;
        private FlowLayoutPanel flowLayoutPanelMatches;
        private RoundedButton buttonCancel;
    }
}
