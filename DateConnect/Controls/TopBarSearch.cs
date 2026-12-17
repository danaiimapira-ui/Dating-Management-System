using DateConnect.Models;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DateConnect.Controls
{
    public class TopBarSearch : UserControl
    {
        private const int Gap = 10;
        private const int SearchButtonWidth = 110;
        private const int FiltersButtonWidth = 150;

        private readonly int userID;
        private readonly Action<Form> showPage;

        private readonly NavSearchBar searchBar = new NavSearchBar();
        private readonly RoundedButton buttonSearch = new RoundedButton();
        private readonly RoundedButton buttonFilters = new RoundedButton();

        private SearchUsersControl? searchPage;

        public TopBarSearch(int userID, Action<Form> showPage)
        {
            this.userID = userID;
            this.showPage = showPage;

            Font = Control.DefaultFont;
            Height = SearchTheme.Scale(42);

            searchBar.UserID = userID;

            buttonSearch.Text = "Search";
            buttonSearch.Font = SearchTheme.ButtonFont;
            SearchTheme.StylePrimaryButton(buttonSearch);
            buttonSearch.BorderColor = Color.White;
            buttonSearch.BorderThickness = 1;

            buttonFilters.Font = SearchTheme.ButtonFont;
            buttonFilters.DrawSlidersIcon = true;
            ShowFiltersButtonClosed();

            Controls.Add(searchBar);
            Controls.Add(buttonSearch);
            Controls.Add(buttonFilters);

            searchBar.SearchSubmitted += SearchBar_SearchSubmitted;
            searchBar.SearchTextChanged += SearchBar_SearchTextChanged;
            searchBar.RecentSearchChosen += SearchBar_RecentSearchChosen;
            searchBar.ProfileChosen += SearchBar_ProfileChosen;
            buttonSearch.Click += ButtonSearch_Click;
            buttonFilters.Click += ButtonFilters_Click;

            LayoutParts();
        }

        public int SmallestWidth => SearchTheme.Scale(480);

        public int WidestWidth => SearchTheme.Scale(800);

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutParts();
        }

        private void LayoutParts()
        {
            int gap = SearchTheme.Scale(Gap);
            int filtersWidth = SearchTheme.Scale(FiltersButtonWidth);
            int searchWidth = SearchTheme.Scale(SearchButtonWidth);

            buttonFilters.SetBounds(Width - filtersWidth, 0, filtersWidth, Height);
            buttonSearch.SetBounds(buttonFilters.Left - gap - searchWidth, 0, searchWidth, Height);
            searchBar.SetBounds(0, 0, Math.Max(0, buttonSearch.Left - gap), Height);
        }

        public async Task RunSavedSearchAsync(SearchHistory savedSearch)
        {
            searchBar.SearchText = savedSearch.SearchText ?? "";

            SearchUsersControl page = OpenSearchPage();
            await page.RunSearchAsync(savedSearch.SearchText, savedSearch.Age, savedSearch.Gender,
                                      savedSearch.Location, savedSearch.Interests);
        }

        private async Task SearchAsync()
        {
            searchBar.CloseDropdown();

            string text = searchBar.SearchText.Trim();
            SearchUsersControl page = OpenSearchPage();

            if (text.Length == 0 && page.ActiveFilterCount == 0)
            {
                return;
            }

            await page.SearchForAsync(text);
        }

        private SearchUsersControl OpenSearchPage()
        {
            if (searchPage != null && !searchPage.IsDisposed && searchPage.Visible)
            {
                return searchPage;
            }

            SearchUsersControl page = new SearchUsersControl(userID)
            {
                ShowSearchBar = false,
                Dock = DockStyle.Fill
            };

            page.SearchText = searchBar.SearchText.Trim();
            page.UseFiltersButton(buttonFilters);

            Form host = new Form { BackColor = SearchTheme.PageBackground };
            host.Controls.Add(page);

            page.BackClicked += (sender, e) => host.Close();
            page.Disposed += (sender, e) => ShowFiltersButtonClosed();

            searchPage = page;
            showPage(host);

            return page;
        }

        private bool SearchPageIsShowing()
        {
            return searchPage != null && !searchPage.IsDisposed && searchPage.Visible;
        }

        private void ShowFiltersButtonClosed()
        {
            if (IsDisposed)
            {
                return;
            }

            buttonFilters.Text = "Filters";
            SearchTheme.StyleSecondaryButton(buttonFilters);
            buttonFilters.ForeColor = SearchTheme.Burgundy;
        }

        private async void SearchBar_SearchSubmitted(object? sender, string text)
        {
            await SearchAsync();
        }

        private async void ButtonSearch_Click(object? sender, EventArgs e)
        {
            await SearchAsync();
        }

        private void SearchBar_SearchTextChanged(object? sender, EventArgs e)
        {
            if (searchPage != null && !searchPage.IsDisposed)
            {
                searchPage.SearchText = searchBar.SearchText.Trim();
            }
        }

        private async void SearchBar_RecentSearchChosen(object? sender, SearchHistory savedSearch)
        {
            await RunSavedSearchAsync(savedSearch);
        }

        private async void SearchBar_ProfileChosen(object? sender, DatingProfile profile)
        {
            IWin32Window owner = FindForm() ?? (IWin32Window)this;
            await SearchUsersControl.ViewProfileAsync(owner, userID, profile, RefreshSearchPage);
        }

        private async void RefreshSearchPage()
        {
            if (searchPage != null && !searchPage.IsDisposed)
            {
                await searchPage.RefreshMatchStatesAsync();
            }
        }

        private void ButtonFilters_Click(object? sender, EventArgs e)
        {
            searchBar.CloseDropdown();

            bool isNewPage = !SearchPageIsShowing();
            SearchUsersControl page = OpenSearchPage();

            if (isNewPage)
            {
                BeginInvoke(page.ToggleFilters);
            }
            else
            {
                page.ToggleFilters();
            }
        }
    }
}
