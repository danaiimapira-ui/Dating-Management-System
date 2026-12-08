using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DateConnect.Data;
using DateConnect.Models;

namespace DateConnect
{
    public partial class ReportAccountForm : Form
    {
        private readonly int reporterUserID;
        private readonly int reportedUserID;
        private readonly string reportedPostText = "";
        private readonly Font reasonFont = new Font("Segoe UI", 10.8F);
        private readonly Font chosenReasonFont = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);

        public ReportAccountForm(int reporterUserID, int reportedUserID, string reportedName)
        {
            InitializeComponent();
            this.reporterUserID = reporterUserID;
            this.reportedUserID = reportedUserID;

            labelHeading.Text = "Report " + reportedName;
        }

        public ReportAccountForm(int reporterUserID, int reportedUserID, string reportedName, string reportedPostText)
            : this(reporterUserID, reportedUserID, reportedName)
        {
            this.reportedPostText = reportedPostText;

            labelHeading.Text = "Report post";
            labelSubtitle.Text = "Why are you reporting " + reportedName + "'s post? Your report is private.";
        }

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

        private void TextBoxDetails_TextChanged(object? sender, EventArgs e)
        {
            labelCharacterCount.Text = textBoxDetails.TextLength + " / 500";
        }

        private void TextBoxDetails_Enter(object? sender, EventArgs e)
        {
            roundedPanelDetails.BorderColor = Color.FromArgb(128, 0, 32);
        }

        private void TextBoxDetails_Leave(object? sender, EventArgs e)
        {
            roundedPanelDetails.BorderColor = Color.FromArgb(223, 197, 204);
        }

        private void RoundedPanelDetails_Click(object? sender, EventArgs e)
        {
            textBoxDetails.Focus();
        }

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