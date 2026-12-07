using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace DateConnect.Controls
{
    // Connects the top-bar search box to the main page's content panel, so the
    // main page needs only one line:
    //     SearchNavigator.Connect(navSearchBar, panelContent, userID);
    // and its "Search History" button one more:
    //     SearchNavigator.ShowHistory(panelContent, userID);
    //
    // How pages are shown: whatever is visible in the panel is HIDDEN (not
    // removed) and remembered; then my page is added on top. Back removes my
    // page and shows the remembered controls again.
    //
    // "static class" = only static members, used without "new", like SearchTheme.
    public static class SearchNavigator
    {
        // For each content panel: the controls that were visible before each
        // of my pages was shown. A Stack is "last in, first out", which is
        // exactly how Back works.
        private static readonly Dictionary<Panel, Stack<List<Control>>> previousPages =
            new Dictionary<Panel, Stack<List<Control>>>();

        // Raised after one of my pages is shown or closed, so the main page can
        // update its sidebar highlight. The Panel is the content panel.
        public static event EventHandler<Panel>? PageChanged;

        public static void Connect(NavSearchBar navSearchBar, Panel panelContent, int userID)
        {
            navSearchBar.UserID = userID;

            // Enter or "See all results": the full results page
            navSearchBar.SearchSubmitted += (sender, text) =>
                ShowResults(panelContent, userID, text, null);

            // A recent search: run it again with all its saved criteria
            navSearchBar.RecentSearchChosen += (sender, savedSearch) =>
            {
                navSearchBar.SearchText = savedSearch.SearchText ?? "";
                ShowResults(panelContent, userID, null, savedSearch);
            };

            // A person: view their profile (the same action as the View button)
            navSearchBar.ProfileChosen += async (sender, profile) =>
                await SearchUsersControl.ViewProfileAsync(GetOwner(panelContent), userID, profile);
        }

        // Shows the Search History page in the content panel
        public static void ShowHistory(Panel panelContent, int userID)
        {
            // Already showing: just refresh it
            if (GetCurrentPage(panelContent) is SearchHistoryControl current)
            {
                _ = current.LoadHistoryAsync();   // "_ =" means: start it, don't wait
                return;
            }

            SearchHistoryControl historyPage = new SearchHistoryControl(userID);

            historyPage.SearchSelected += (sender, savedSearch) =>
                ShowResults(panelContent, userID, null, savedSearch);

            historyPage.ProfileSelected += async (sender, profile) =>
            {
                await SearchUsersControl.ViewProfileAsync(GetOwner(panelContent), userID, profile);
                await historyPage.LoadHistoryAsync();   // the profile moves to the top
            };

            historyPage.BackClicked += (sender, e) => GoBack(panelContent);

            ShowPage(panelContent, historyPage);
        }

        // Removes all my pages from the panel and shows its original content
        // again (e.g. the Home page). The main page should call this before it
        // shows one of its own pages, so hidden search pages don't pile up.
        public static void Reset(Panel panelContent)
        {
            List<Control>? original = null;

            if (previousPages.TryGetValue(panelContent, out Stack<List<Control>>? stack) && stack.Count > 0)
            {
                original = stack.Last();   // the bottom of the stack = what was there first
            }

            foreach (Control page in panelContent.Controls.Cast<Control>().Where(IsSearchPage).ToList())
            {
                page.Dispose();
            }

            previousPages.Remove(panelContent);

            if (original != null)
            {
                ShowAgain(panelContent, original);
            }

            PageChanged?.Invoke(null, panelContent);
        }

        // Results page: reuses the one already showing, so repeated searches
        // don't stack up. Either text (a new search from the top bar) or
        // savedSearch (from history) is given.
        private static async void ShowResults(Panel panelContent, int userID,
                                        string? text, SearchHistory? savedSearch)
        {
            if (GetCurrentPage(panelContent) is not SearchUsersControl resultsPage)
            {
                // The top bar already has a search box, so hide the page's own
                resultsPage = new SearchUsersControl(userID) { ShowSearchBar = false };
                resultsPage.BackClicked += (sender, e) => GoBack(panelContent);
                ShowPage(panelContent, resultsPage);
            }

            if (savedSearch != null)
            {
                await resultsPage.RunSearchAsync(savedSearch.SearchText, savedSearch.Age, savedSearch.Gender,
                                                 savedSearch.Location, savedSearch.Interests);
            }
            else if (!string.IsNullOrWhiteSpace(text))
            {
                // A new search from the top bar starts without filters
                await resultsPage.RunSearchAsync(text, null, null, null, null);
            }
            // Empty text: just show the page, so the user can search by filters
        }

        private static void ShowPage(Panel panelContent, Control page)
        {
            if (!previousPages.TryGetValue(panelContent, out Stack<List<Control>>? stack))
            {
                stack = new Stack<List<Control>>();
                previousPages[panelContent] = stack;

                // Forget the panel when it is closed, so it can be freed
                panelContent.Disposed += (sender, e) => previousPages.Remove(panelContent);
            }

            // Remember and hide what is showing now
            List<Control> visibleNow = panelContent.Controls.Cast<Control>()
                .Where(control => control.Visible)
                .ToList();

            foreach (Control control in visibleNow)
            {
                control.Visible = false;
            }

            stack.Push(visibleNow);

            page.Dock = DockStyle.Fill;
            panelContent.Controls.Add(page);
            page.BringToFront();

            PageChanged?.Invoke(null, panelContent);
        }

        // Back: close the current page and show what was there before it
        private static void GoBack(Panel panelContent)
        {
            if (!previousPages.TryGetValue(panelContent, out Stack<List<Control>>? stack) || stack.Count == 0)
            {
                return;
            }

            GetCurrentPage(panelContent)?.Dispose();

            // Skip entries whose controls the main page has removed meanwhile
            while (stack.Count > 0)
            {
                if (ShowAgain(panelContent, stack.Pop()))
                {
                    break;
                }
            }

            PageChanged?.Invoke(null, panelContent);
        }

        // Shows remembered controls that are still in the panel.
        // Returns false if none of them are there any more.
        private static bool ShowAgain(Panel panelContent, List<Control> controls)
        {
            bool shownAny = false;

            foreach (Control control in controls)
            {
                if (control.Parent == panelContent && !control.IsDisposed)
                {
                    control.Visible = true;
                    shownAny = true;

                    // A history page that was hidden may be out of date
                    if (control is SearchHistoryControl historyPage)
                    {
                        _ = historyPage.LoadHistoryAsync();
                    }
                }
            }

            return shownAny;
        }

        // The page currently on top in the panel, if it is one of mine
        private static Control? GetCurrentPage(Panel panelContent)
        {
            return panelContent.Controls.Cast<Control>()
                .FirstOrDefault(control => control.Visible && IsSearchPage(control));
        }

        private static bool IsSearchPage(Control control)
        {
            return control is SearchUsersControl || control is SearchHistoryControl;
        }

        // The window that message boxes should belong to
        private static IWin32Window GetOwner(Panel panelContent)
        {
            return panelContent.FindForm() ?? (IWin32Window)panelContent;
        }
    }
}
