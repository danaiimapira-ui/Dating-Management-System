namespace DateConnect
{
    partial class ReportAccountForm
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
            labelHeading = new Label();
            labelSubtitle = new Label();
            roundedPanelReasons = new RoundedPanel();
            radioButtonFakeProfile = new RadioButton();
            radioButtonInappropriatePhotos = new RadioButton();
            radioButtonHarassment = new RadioButton();
            radioButtonSpam = new RadioButton();
            radioButtonUnderAge = new RadioButton();
            radioButtonOther = new RadioButton();
            labelDetails = new Label();
            roundedPanelDetails = new RoundedPanel();
            textBoxDetails = new TextBox();
            labelCharacterCount = new Label();
            labelError = new Label();
            buttonCancel = new RoundedButton();
            buttonSubmit = new RoundedButton();
            roundedPanelReasons.SuspendLayout();
            roundedPanelDetails.SuspendLayout();
            SuspendLayout();
            // 
            // labelHeading
            // 
            labelHeading.AutoSize = true;
            labelHeading.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelHeading.ForeColor = Color.FromArgb(40, 30, 35);
            labelHeading.Location = new Point(26, 20);
            labelHeading.Name = "labelHeading";
            labelHeading.Size = new Size(190, 35);
            labelHeading.TabIndex = 0;
            labelHeading.Text = "Report account";
            // 
            // labelSubtitle
            // 
            labelSubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSubtitle.ForeColor = Color.FromArgb(110, 100, 105);
            labelSubtitle.Location = new Point(28, 60);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Size = new Size(420, 48);
            labelSubtitle.TabIndex = 1;
            labelSubtitle.Text = "Why are you reporting this account? Your report is private. They won't know it was you.";
            // 
            // roundedPanelReasons
            // 
            roundedPanelReasons.BackColor = Color.White;
            roundedPanelReasons.BorderColor = Color.FromArgb(232, 205, 213);
            roundedPanelReasons.CornerRadius = 12;
            roundedPanelReasons.Controls.Add(radioButtonOther);
            roundedPanelReasons.Controls.Add(radioButtonUnderAge);
            roundedPanelReasons.Controls.Add(radioButtonSpam);
            roundedPanelReasons.Controls.Add(radioButtonHarassment);
            roundedPanelReasons.Controls.Add(radioButtonInappropriatePhotos);
            roundedPanelReasons.Controls.Add(radioButtonFakeProfile);
            roundedPanelReasons.Location = new Point(28, 116);
            roundedPanelReasons.Name = "roundedPanelReasons";
            roundedPanelReasons.Size = new Size(420, 236);
            roundedPanelReasons.TabIndex = 2;
            // 
            // radioButtonFakeProfile
            // 
            radioButtonFakeProfile.AutoSize = true;
            radioButtonFakeProfile.BackColor = Color.White;
            radioButtonFakeProfile.Cursor = Cursors.Hand;
            radioButtonFakeProfile.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioButtonFakeProfile.ForeColor = Color.FromArgb(40, 30, 35);
            radioButtonFakeProfile.Location = new Point(18, 12);
            radioButtonFakeProfile.Name = "radioButtonFakeProfile";
            radioButtonFakeProfile.Size = new Size(300, 29);
            radioButtonFakeProfile.TabIndex = 0;
            radioButtonFakeProfile.Text = "Fake profile";
            radioButtonFakeProfile.UseVisualStyleBackColor = false;
            radioButtonFakeProfile.CheckedChanged += RadioButtonReason_CheckedChanged;
            // 
            // radioButtonInappropriatePhotos
            // 
            radioButtonInappropriatePhotos.AutoSize = true;
            radioButtonInappropriatePhotos.BackColor = Color.White;
            radioButtonInappropriatePhotos.Cursor = Cursors.Hand;
            radioButtonInappropriatePhotos.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioButtonInappropriatePhotos.ForeColor = Color.FromArgb(40, 30, 35);
            radioButtonInappropriatePhotos.Location = new Point(18, 48);
            radioButtonInappropriatePhotos.Name = "radioButtonInappropriatePhotos";
            radioButtonInappropriatePhotos.Size = new Size(300, 29);
            radioButtonInappropriatePhotos.TabIndex = 1;
            radioButtonInappropriatePhotos.Text = "Inappropriate photos";
            radioButtonInappropriatePhotos.UseVisualStyleBackColor = false;
            radioButtonInappropriatePhotos.CheckedChanged += RadioButtonReason_CheckedChanged;
            // 
            // radioButtonHarassment
            // 
            radioButtonHarassment.AutoSize = true;
            radioButtonHarassment.BackColor = Color.White;
            radioButtonHarassment.Cursor = Cursors.Hand;
            radioButtonHarassment.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioButtonHarassment.ForeColor = Color.FromArgb(40, 30, 35);
            radioButtonHarassment.Location = new Point(18, 84);
            radioButtonHarassment.Name = "radioButtonHarassment";
            radioButtonHarassment.Size = new Size(300, 29);
            radioButtonHarassment.TabIndex = 2;
            radioButtonHarassment.Text = "Harassment or abusive messages";
            radioButtonHarassment.UseVisualStyleBackColor = false;
            radioButtonHarassment.CheckedChanged += RadioButtonReason_CheckedChanged;
            // 
            // radioButtonSpam
            // 
            radioButtonSpam.AutoSize = true;
            radioButtonSpam.BackColor = Color.White;
            radioButtonSpam.Cursor = Cursors.Hand;
            radioButtonSpam.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioButtonSpam.ForeColor = Color.FromArgb(40, 30, 35);
            radioButtonSpam.Location = new Point(18, 120);
            radioButtonSpam.Name = "radioButtonSpam";
            radioButtonSpam.Size = new Size(300, 29);
            radioButtonSpam.TabIndex = 3;
            radioButtonSpam.Text = "Spam or scam";
            radioButtonSpam.UseVisualStyleBackColor = false;
            radioButtonSpam.CheckedChanged += RadioButtonReason_CheckedChanged;
            // 
            // radioButtonUnderAge
            // 
            radioButtonUnderAge.AutoSize = true;
            radioButtonUnderAge.BackColor = Color.White;
            radioButtonUnderAge.Cursor = Cursors.Hand;
            radioButtonUnderAge.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioButtonUnderAge.ForeColor = Color.FromArgb(40, 30, 35);
            radioButtonUnderAge.Location = new Point(18, 156);
            radioButtonUnderAge.Name = "radioButtonUnderAge";
            radioButtonUnderAge.Size = new Size(300, 29);
            radioButtonUnderAge.TabIndex = 4;
            radioButtonUnderAge.Text = "Under 18";
            radioButtonUnderAge.UseVisualStyleBackColor = false;
            radioButtonUnderAge.CheckedChanged += RadioButtonReason_CheckedChanged;
            // 
            // radioButtonOther
            // 
            radioButtonOther.AutoSize = true;
            radioButtonOther.BackColor = Color.White;
            radioButtonOther.Cursor = Cursors.Hand;
            radioButtonOther.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioButtonOther.ForeColor = Color.FromArgb(40, 30, 35);
            radioButtonOther.Location = new Point(18, 192);
            radioButtonOther.Name = "radioButtonOther";
            radioButtonOther.Size = new Size(300, 29);
            radioButtonOther.TabIndex = 5;
            radioButtonOther.Text = "Other";
            radioButtonOther.UseVisualStyleBackColor = false;
            radioButtonOther.CheckedChanged += RadioButtonReason_CheckedChanged;
            // 
            // labelDetails
            // 
            labelDetails.AutoSize = true;
            labelDetails.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDetails.ForeColor = Color.FromArgb(40, 30, 35);
            labelDetails.Location = new Point(26, 366);
            labelDetails.Name = "labelDetails";
            labelDetails.Size = new Size(200, 23);
            labelDetails.TabIndex = 3;
            labelDetails.Text = "More details (optional)";
            // 
            // roundedPanelDetails
            // 
            roundedPanelDetails.BackColor = Color.White;
            roundedPanelDetails.BorderColor = Color.FromArgb(223, 197, 204);
            roundedPanelDetails.Controls.Add(textBoxDetails);
            roundedPanelDetails.CornerRadius = 10;
            roundedPanelDetails.Location = new Point(28, 396);
            roundedPanelDetails.Name = "roundedPanelDetails";
            roundedPanelDetails.Size = new Size(420, 110);
            roundedPanelDetails.TabIndex = 4;
            roundedPanelDetails.Click += RoundedPanelDetails_Click;
            // 
            // textBoxDetails
            // 
            textBoxDetails.AcceptsReturn = true;
            textBoxDetails.BackColor = Color.White;
            textBoxDetails.BorderStyle = BorderStyle.None;
            textBoxDetails.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxDetails.ForeColor = Color.FromArgb(40, 30, 35);
            textBoxDetails.Location = new Point(12, 10);
            textBoxDetails.MaxLength = 500;
            textBoxDetails.Multiline = true;
            textBoxDetails.Name = "textBoxDetails";
            textBoxDetails.PlaceholderText = "Tell the admin what happened";
            textBoxDetails.ScrollBars = ScrollBars.Vertical;
            textBoxDetails.Size = new Size(396, 90);
            textBoxDetails.TabIndex = 0;
            textBoxDetails.TextChanged += TextBoxDetails_TextChanged;
            textBoxDetails.Enter += TextBoxDetails_Enter;
            textBoxDetails.Leave += TextBoxDetails_Leave;
            // 
            // labelCharacterCount
            // 
            labelCharacterCount.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelCharacterCount.ForeColor = Color.FromArgb(130, 100, 112);
            labelCharacterCount.Location = new Point(328, 510);
            labelCharacterCount.Name = "labelCharacterCount";
            labelCharacterCount.Size = new Size(120, 22);
            labelCharacterCount.TabIndex = 5;
            labelCharacterCount.Text = "0 / 500";
            labelCharacterCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelError
            // 
            labelError.Font = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelError.ForeColor = Color.Firebrick;
            labelError.Location = new Point(28, 510);
            labelError.Name = "labelError";
            labelError.Size = new Size(296, 22);
            labelError.TabIndex = 6;
            labelError.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // buttonCancel
            // 
            buttonCancel.BackColor = Color.White;
            buttonCancel.BorderColor = Color.FromArgb(223, 197, 204);
            buttonCancel.CornerRadius = 10;
            buttonCancel.Cursor = Cursors.Hand;
            buttonCancel.FlatStyle = FlatStyle.Flat;
            buttonCancel.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCancel.ForeColor = Color.FromArgb(40, 30, 35);
            buttonCancel.HoverBackColor = Color.FromArgb(250, 228, 234);
            buttonCancel.IconText = "";
            buttonCancel.Location = new Point(176, 548);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(120, 44);
            buttonCancel.TabIndex = 7;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = false;
            buttonCancel.Click += ButtonCancel_Click;
            // 
            // buttonSubmit
            // 
            buttonSubmit.BackColor = Color.FromArgb(128, 0, 32);
            buttonSubmit.BorderColor = Color.FromArgb(128, 0, 32);
            buttonSubmit.CornerRadius = 10;
            buttonSubmit.Cursor = Cursors.Hand;
            buttonSubmit.FlatStyle = FlatStyle.Flat;
            buttonSubmit.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSubmit.ForeColor = Color.White;
            buttonSubmit.HoverBackColor = Color.FromArgb(96, 0, 24);
            buttonSubmit.IconText = "";
            buttonSubmit.Location = new Point(308, 548);
            buttonSubmit.Name = "buttonSubmit";
            buttonSubmit.Size = new Size(140, 44);
            buttonSubmit.TabIndex = 8;
            buttonSubmit.Text = "Submit report";
            buttonSubmit.UseVisualStyleBackColor = false;
            buttonSubmit.Click += ButtonSubmit_Click;
            // 
            // ReportAccountForm
            // 
            AcceptButton = buttonSubmit;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 245);
            CancelButton = buttonCancel;
            ClientSize = new Size(476, 616);
            Controls.Add(buttonSubmit);
            Controls.Add(buttonCancel);
            Controls.Add(labelError);
            Controls.Add(labelCharacterCount);
            Controls.Add(roundedPanelDetails);
            Controls.Add(labelDetails);
            Controls.Add(roundedPanelReasons);
            Controls.Add(labelSubtitle);
            Controls.Add(labelHeading);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ReportAccountForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Report account - DateConnect";
            roundedPanelReasons.ResumeLayout(false);
            roundedPanelReasons.PerformLayout();
            roundedPanelDetails.ResumeLayout(false);
            roundedPanelDetails.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelHeading;
        private Label labelSubtitle;
        private RoundedPanel roundedPanelReasons;
        private RadioButton radioButtonFakeProfile;
        private RadioButton radioButtonInappropriatePhotos;
        private RadioButton radioButtonHarassment;
        private RadioButton radioButtonSpam;
        private RadioButton radioButtonUnderAge;
        private RadioButton radioButtonOther;
        private Label labelDetails;
        private RoundedPanel roundedPanelDetails;
        private TextBox textBoxDetails;
        private Label labelCharacterCount;
        private Label labelError;
        private RoundedButton buttonCancel;
        private RoundedButton buttonSubmit;
    }
}
