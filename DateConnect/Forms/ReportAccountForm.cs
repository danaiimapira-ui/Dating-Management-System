using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DateConnect.Data;
using DateConnect.Models;

namespace DateConnect
{
    // Form that lets a user report another account, or one of that account's posts
    public partial class ReportAccountForm : Form
    {
        private readonly int reporterUserID;
        private readonly int reportedUserID;
        private readonly string reportedPostText = "";
        private readonly Font reasonFont = new Font("Segoe UI", 10.8F);
        private readonly Font chosenReasonFont = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);

        // Constructor for reporting an account
        public ReportAccountForm(int reporterUserID, int reportedUserID, string reportedName)
        {
            InitializeComponent();
            this.reporterUserID = reporterUserID;
            this.reportedUserID = reportedUserID;

            labelHeading.Text = "Report " + reportedName;
        }

        // Constructor for reporting a post: reuses the one above, then changes the wording
        public ReportAccountForm(int reporterUserID, int reportedUserID, string reportedName, string reportedPostText)
            : this(reporterUserID, reportedUserID, reportedName)
        {
            this.reportedPostText = reportedPostText;

            labelHeading.Text = "Report post";
            labelSubtitle.Text = "Why are you reporting " + reportedName + "'s post? Your report is private.";
        }

        // Returns the text of the selected radio button, or "" if none is selected
        private string GetChosenReason()
        {
            foreach (Control control in roundedPanelReasons.Controls)
            {
                if (control is RadioButton reasonButton && reasonButton.Checked)
                {
                    return reasonButton.Text;
                }
            }

            return "";
        }

        // Highlights the selected reason and resets the style of deselected ones
        private void RadioButtonReason_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is not RadioButton reasonButton)
            {
                return;
            }

            reasonButton.Font = reasonButton.Checked ? chosenReasonFont : reasonFont;
            reasonButton.ForeColor = reasonButton.Checked ? Color.FromArgb(128, 0, 32) : Color.FromArgb(40, 30, 35);

            if (reasonButton.Checked)
            {
                labelError.Text = "";
            }
        }

        // Updates the character counter as the user types
        private void TextBoxDetails_TextChanged(object? sender, EventArgs e)
        {
            labelCharacterCount.Text = textBoxDetails.TextLength + " / 500";
        }

        // Darkens the border when the details box gains focus
        private void TextBoxDetails_Enter(object? sender, EventArgs e)
        {
            roundedPanelDetails.BorderColor = Color.FromArgb(128, 0, 32);
        }

        // Restores the lighter border when the details box loses focus
        private void TextBoxDetails_Leave(object? sender, EventArgs e)
        {
            roundedPanelDetails.BorderColor = Color.FromArgb(223, 197, 204);
        }

        // Clicking anywhere on the panel puts the cursor in the text box
        private void RoundedPanelDetails_Click(object? sender, EventArgs e)
        {
            textBoxDetails.Focus();
        }

        // Validates the input, then saves the report to the database
        private void ButtonCancel_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void ButtonSubmit_Click(object? sender, EventArgs e)
        {
            string reason = GetChosenReason();

            if (reason == "")
            {
                labelError.Text = "Please choose a reason.";
                return;
            }

            if (reason == "Other" && textBoxDetails.Text.Trim() == "")
            {
                labelError.Text = "Please add a few details.";
                textBoxDetails.Focus();
                return;
            }

            try
            {
                // The using block disposes of the database connection when finished
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    bool alreadyReported = databaseContext.Reports.Any(report =>
                        report.ReporterUserID == reporterUserID &&
                        report.ReportedUserID == reportedUserID &&
                        report.Status == "PENDING");

                    if (alreadyReported)
                    {
                        MessageBox.Show("You've already reported this account. The admin will review it soon.",
                            "Report account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Close();
                        return;
                    }

                    string details = textBoxDetails.Text.Trim();

                    if (reportedPostText != "")
                    {
                        string postPart = reportedPostText.Length > 120
                            ? reportedPostText.Substring(0, 120) + "..."
                            : reportedPostText;

                        details = ("Post: " + postPart + (details == "" ? "" : " | " + details));

                        if (details.Length > 500)
                        {
                            details = details.Substring(0, 500);
                        }
                    }

                    databaseContext.Reports.Add(new Report
                    {
                        ReporterUserID = reporterUserID,
                        ReportedUserID = reportedUserID,
                        Reason = reason,
                        Details = details == "" ? null : details,
                        Status = "PENDING",
                        CreatedAt = DateTime.Now
                    });

                    UserAccount? reporterAccount = databaseContext.UserAccounts
                        .FirstOrDefault(account => account.UserID == reporterUserID);

                    if (reporterAccount != null)
                    {
                        ActivityLog logEntry = new ActivityLog();
                        logEntry.Username = reporterAccount.Username;
                        logEntry.Action = "Reported user";
                        databaseContext.ActivityLogs.Add(logEntry);
                    }

                    databaseContext.SaveChanges();
                }

                MessageBox.Show("Thanks, your report has been sent to the admin.",
                    "Report account", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                labelError.Text = "Could not send the report. Please try again.";
                MessageBox.Show("Unable to send your report: " + (ex.InnerException ?? ex).Message, "Report Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}