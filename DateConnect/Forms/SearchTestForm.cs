// TEMPORARY TEST HARNESS - this is NOT the real main page.
// It only exists on the demo/search-test-form branch, to try out NavSearchBar
// and SearchNavigator. Never merge it into main.

using DateConnect.Controls;
using System;
using System.Linq;
using System.Windows.Forms;

namespace DateConnect.Forms
{
    // MY test form: a copy of the new main page layout (top bar, sidebar,
    // content panel) to test NavSearchBar and SearchNavigator without
    // changing MainForm. Only the search box, Search History and Home work.
    // Opened from Search history with Ctrl+Shift+T (DEBUG builds only).
    public partial class SearchTestForm : Form
    {
        private readonly int userID;

        public SearchTestForm(int userID)
        {
            InitializeComponent();
            this.userID = userID;
            ApplyTheme();

            // The two lines the real main page will need:
            SearchNavigator.Connect(navSearchBar, panelContent, userID);
            // (and SearchNavigator.ShowHistory in its Search History button, below)

            // Keep the sidebar highlight in step with what the content panel shows
            SearchNavigator.PageChanged += Navigator_PageChanged;

            // A static event keeps a reference to this form: unsubscribe when
            // the form closes, so the form can be freed
            FormClosed += (sender, e) => SearchNavigator.PageChanged -= Navigator_PageChanged;

            foreach (RoundedButton notReady in new[] { buttonMenu, buttonMyProfile, buttonStartMatching,
                                                      buttonMutualMatches, buttonMessages, buttonAskCupid, buttonLogout })
            {
                notReady.Click += ComingSoon_Click;
            }

            SetActive(buttonHome);
        }

        // Only existing SearchTheme colours; the real main page sets its own
        private void ApplyTheme()
        {
            BackColor = SearchTheme.PageBackground;
            panelTopBar.BackColor = SearchTheme.Burgundy;
            panelSidebar.BackColor = SearchTheme.Burgundy;
            panelContent.BackColor = SearchTheme.PageBackground;
            panelHome.BackColor = SearchTheme.PageBackground;

            labelLogo.ForeColor = SearchTheme.OnBurgundy;
            labelHomeTitle.ForeColor = SearchTheme.Text;
            labelHomeSubtitle.ForeColor = SearchTheme.MutedText;

            foreach (RoundedButton button in new[] { buttonMenu, buttonMyProfile })
            {
                StyleBarButton(button);
            }
        }

        private RoundedButton[] SidebarButtons => new[]
        {
            buttonHome, buttonStartMatching, buttonMutualMatches, buttonMessages,
            buttonAskCupid, buttonSearchHistory, buttonLogout
        };

        private static void StyleBarButton(RoundedButton button)
        {
            button.BackColor = SearchTheme.Burgundy;
            button.ForeColor = SearchTheme.OnBurgundy;
            button.HoverBackColor = SearchTheme.BurgundyHover;
            button.BorderColor = System.Drawing.Color.Transparent;
        }

        // The active item is pale with burgundy text; the others blend into the bar
        private void SetActive(RoundedButton? active)
        {
            foreach (RoundedButton button in SidebarButtons)
            {
                if (button == active)
                {
                    button.BackColor = SearchTheme.ChipBackground;
                    button.ForeColor = SearchTheme.Burgundy;
                    button.HoverBackColor = SearchTheme.PaleHover;
                }
                else
                {
                    StyleBarButton(button);
                }
            }
        }

        private void Navigator_PageChanged(object? sender, Panel content)
        {
            if (content != panelContent) return;

            Control? showing = panelContent.Controls.Cast<Control>().FirstOrDefault(c => c.Visible);

            if (showing is SearchHistoryControl) SetActive(buttonSearchHistory);
            else if (showing is SearchUsersControl) SetActive(null);   // results: not in the sidebar
            else SetActive(buttonHome);
        }

        private void buttonHome_Click(object? sender, EventArgs e)
        {
            SearchNavigator.Reset(panelContent);   // back to the Home placeholder
        }

        private void buttonSearchHistory_Click(object? sender, EventArgs e)
        {
            SearchNavigator.ShowHistory(panelContent, userID);
        }

        private void ComingSoon_Click(object? sender, EventArgs e)
        {
            string name = sender is Control control && control.Text.Trim().Length > 0
                ? control.Text.Replace("▾", "").Trim()
                : "This";

            MessageBox.Show(this, name + " - coming soon.", "Search test form");
        }
    }
}
