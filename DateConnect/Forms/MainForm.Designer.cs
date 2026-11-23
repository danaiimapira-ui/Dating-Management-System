namespace DateConnect
{
    partial class MainForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelWelcome = new Label();
            buttonLogout = new Button();
            buttonMyProfile = new Button();
            buttonMessage = new Button();
            buttonAskCupid = new Button();
            SuspendLayout();
            // 
            // labelWelcome
            // 
            labelWelcome.AutoSize = true;
            labelWelcome.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelWelcome.Location = new Point(222, 52);
            labelWelcome.Margin = new Padding(1, 0, 1, 0);
            labelWelcome.Name = "labelWelcome";
            labelWelcome.Size = new Size(122, 25);
            labelWelcome.TabIndex = 0;
            labelWelcome.Text = "DateConnect";
            // 
            // buttonLogout
            // 
            buttonLogout.Location = new Point(474, 10);
            buttonLogout.Margin = new Padding(1);
            buttonLogout.Name = "buttonLogout";
            buttonLogout.Size = new Size(88, 28);
            buttonLogout.TabIndex = 1;
            buttonLogout.Text = "Logout";
            buttonLogout.UseVisualStyleBackColor = true;
            buttonLogout.Click += button1_Click;
            // 
            // buttonMyProfile
            // 
            buttonMyProfile.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonMyProfile.Location = new Point(476, 47);
            buttonMyProfile.Name = "buttonMyProfile";
            buttonMyProfile.Size = new Size(94, 29);
            buttonMyProfile.TabIndex = 2;
            buttonMyProfile.Text = "My Profile";
            buttonMyProfile.UseVisualStyleBackColor = true;
            buttonMyProfile.Click += buttonMyProfile_Click;
            // 
            // buttonMessage
            // 
            buttonMessage.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonMessage.Location = new Point(468, 82);
            buttonMessage.Name = "buttonMessage";
            buttonMessage.Size = new Size(94, 29);
            buttonMessage.TabIndex = 3;
            buttonMessage.Text = "Messages";
            buttonMessage.UseVisualStyleBackColor = true;
            buttonMessage.Click += buttonMessage_Click;
            // 
            // buttonAskCupid
            // 
            buttonAskCupid.Location = new Point(472, 121);
            buttonAskCupid.Name = "buttonAskCupid";
            buttonAskCupid.Size = new Size(94, 29);
            buttonAskCupid.TabIndex = 4;
            buttonAskCupid.Text = "Ask Cupid";
            buttonAskCupid.UseVisualStyleBackColor = true;
            buttonAskCupid.Click += buttonAskCupid_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(572, 385);
            Controls.Add(buttonAskCupid);
            Controls.Add(buttonMessage);
            Controls.Add(buttonMyProfile);
            Controls.Add(buttonLogout);
            Controls.Add(labelWelcome);
            Margin = new Padding(1);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelWelcome;
        private Button buttonLogout;
        private Button buttonMyProfile;
        private Button buttonMessage;
        private Button buttonAskCupid;
    }
}