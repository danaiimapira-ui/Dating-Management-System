namespace DateConnect.Forms
{
    partial class GamePlayForm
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
            panelHeader = new Panel();
            buttonQuit = new RoundedButton();
            labelHeaderTitle = new Label();
            labelProgress = new Label();
            labelHidden = new Label();
            panelProgressTrack = new Panel();
            panelProgressFill = new Panel();
            labelQuestion = new Label();
            panelOptions = new Panel();
            labelError = new Label();
            buttonBack = new RoundedButton();
            buttonNext = new RoundedButton();
            panelHeader.SuspendLayout();
            panelProgressTrack.SuspendLayout();
            SuspendLayout();
            panelHeader.BackColor = Color.FromArgb(128, 0, 32);
            panelHeader.Controls.Add(buttonQuit);
            panelHeader.Controls.Add(labelHeaderTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(760, 64);
            panelHeader.TabIndex = 0;
            buttonQuit.BackColor = Color.FromArgb(128, 0, 32);
            buttonQuit.BorderColor = Color.FromArgb(196, 120, 140);
            buttonQuit.CornerRadius = 10;
            buttonQuit.Cursor = Cursors.Hand;
            buttonQuit.FlatStyle = FlatStyle.Flat;
            buttonQuit.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonQuit.ForeColor = Color.White;
            buttonQuit.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonQuit.IconText = "";
            buttonQuit.Location = new Point(24, 12);
            buttonQuit.Name = "buttonQuit";
            buttonQuit.Size = new Size(110, 40);
            buttonQuit.TabIndex = 0;
            buttonQuit.Text = "Quit";
            buttonQuit.UseVisualStyleBackColor = false;
            buttonQuit.Click += buttonQuit_Click;
            labelHeaderTitle.Dock = DockStyle.Fill;
            labelHeaderTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelHeaderTitle.ForeColor = Color.White;
            labelHeaderTitle.Location = new Point(0, 0);
            labelHeaderTitle.Name = "labelHeaderTitle";
            labelHeaderTitle.Size = new Size(760, 64);
            labelHeaderTitle.TabIndex = 1;
            labelHeaderTitle.Text = "Game";
            labelHeaderTitle.TextAlign = ContentAlignment.MiddleCenter;
            labelHeaderTitle.UseMnemonic = false;
            labelProgress.AutoSize = true;
            labelProgress.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelProgress.ForeColor = Color.FromArgb(139, 30, 63);
            labelProgress.Location = new Point(36, 86);
            labelProgress.Name = "labelProgress";
            labelProgress.TabIndex = 1;
            labelProgress.Text = "Question 1 of 10";
            labelHidden.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelHidden.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelHidden.ForeColor = Color.FromArgb(130, 100, 112);
            labelHidden.Location = new Point(364, 84);
            labelHidden.Name = "labelHidden";
            labelHidden.Size = new Size(360, 24);
            labelHidden.TabIndex = 2;
            labelHidden.TextAlign = ContentAlignment.MiddleRight;
            labelHidden.UseMnemonic = false;
            panelProgressTrack.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelProgressTrack.BackColor = Color.FromArgb(240, 225, 230);
            panelProgressTrack.Controls.Add(panelProgressFill);
            panelProgressTrack.Location = new Point(36, 116);
            panelProgressTrack.Name = "panelProgressTrack";
            panelProgressTrack.Size = new Size(688, 8);
            panelProgressTrack.TabIndex = 3;
            panelProgressFill.BackColor = Color.FromArgb(139, 30, 63);
            panelProgressFill.Location = new Point(0, 0);
            panelProgressFill.Name = "panelProgressFill";
            panelProgressFill.Size = new Size(69, 8);
            panelProgressFill.TabIndex = 0;
            labelQuestion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelQuestion.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelQuestion.ForeColor = Color.FromArgb(40, 30, 35);
            labelQuestion.Location = new Point(36, 138);
            labelQuestion.Name = "labelQuestion";
            labelQuestion.Size = new Size(688, 76);
            labelQuestion.TabIndex = 4;
            labelQuestion.TextAlign = ContentAlignment.MiddleCenter;
            labelQuestion.UseMnemonic = false;
            panelOptions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelOptions.BackColor = Color.FromArgb(255, 248, 245);
            panelOptions.Location = new Point(36, 222);
            panelOptions.Name = "panelOptions";
            panelOptions.Size = new Size(688, 286);
            panelOptions.TabIndex = 5;
            labelError.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelError.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelError.ForeColor = Color.Firebrick;
            labelError.Location = new Point(36, 516);
            labelError.Name = "labelError";
            labelError.Size = new Size(688, 24);
            labelError.TabIndex = 6;
            labelError.TextAlign = ContentAlignment.MiddleCenter;
            buttonBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonBack.BackColor = Color.White;
            buttonBack.BorderColor = Color.FromArgb(223, 197, 204);
            buttonBack.CornerRadius = 10;
            buttonBack.Cursor = Cursors.Hand;
            buttonBack.FlatStyle = FlatStyle.Flat;
            buttonBack.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonBack.ForeColor = Color.FromArgb(139, 30, 63);
            buttonBack.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonBack.Location = new Point(36, 552);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(120, 44);
            buttonBack.TabIndex = 7;
            buttonBack.Text = "Back";
            buttonBack.UseVisualStyleBackColor = false;
            buttonBack.Click += buttonBack_Click;
            buttonNext.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonNext.BackColor = Color.FromArgb(139, 30, 63);
            buttonNext.BorderColor = Color.FromArgb(139, 30, 63);
            buttonNext.CornerRadius = 10;
            buttonNext.Cursor = Cursors.Hand;
            buttonNext.FlatStyle = FlatStyle.Flat;
            buttonNext.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonNext.ForeColor = Color.White;
            buttonNext.HoverBackColor = Color.FromArgb(112, 22, 50);
            buttonNext.Location = new Point(544, 552);
            buttonNext.Name = "buttonNext";
            buttonNext.Size = new Size(180, 44);
            buttonNext.TabIndex = 8;
            buttonNext.Text = "Next";
            buttonNext.UseVisualStyleBackColor = false;
            buttonNext.Click += buttonNext_Click;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            ClientSize = new Size(760, 620);
            Controls.Add(labelProgress);
            Controls.Add(labelHidden);
            Controls.Add(panelProgressTrack);
            Controls.Add(labelQuestion);
            Controls.Add(panelOptions);
            Controls.Add(labelError);
            Controls.Add(buttonBack);
            Controls.Add(buttonNext);
            Controls.Add(panelHeader);
            MinimumSize = new Size(640, 580);
            Name = "GamePlayForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Game - DateConnect";
            panelHeader.ResumeLayout(false);
            panelProgressTrack.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelHeader;
        private RoundedButton buttonQuit;
        private Label labelHeaderTitle;
        private Label labelProgress;
        private Label labelHidden;
        private Panel panelProgressTrack;
        private Panel panelProgressFill;
        private Label labelQuestion;
        private Panel panelOptions;
        private Label labelError;
        private RoundedButton buttonBack;
        private RoundedButton buttonNext;
    }
}
