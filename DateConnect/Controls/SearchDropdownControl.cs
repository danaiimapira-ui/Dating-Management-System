using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace DateConnect.Controls
{
    // The list that opens under NavSearchBar while typing:
    //   People (up to 3), Recent searches (up to 2), See all results for "..."
    // NavSearchBar creates it, positions it and passes on its events.
    public partial class SearchDropdownControl : UserControl
    {
        private const int Inset = 4;   // keeps rows inside the rounded border

        private readonly List<SearchDropdownItemControl> items = new List<SearchDropdownItemControl>();
        private int selectedIndex = -1;

        public event EventHandler<DatingProfile>? ProfileChosen;
        public event EventHandler<SearchHistory>? RecentSearchChosen;
        public event EventHandler? SeeAllChosen;

        public SearchDropdownControl()
        {
            InitializeComponent();

            // Clicking the dropdown must not take the focus from the search box
            SetStyle(ControlStyles.Selectable, false);

            // Shows around the rounded corners: the page usually under the dropdown
            BackColor = SearchTheme.PageBackground;
            panelBorder.BackColor = SearchTheme.CardBackground;
            panelBorder.BorderColor = SearchTheme.CardBorder;
        }

        public int ItemCount => items.Count;

        // Rebuilds the rows and sets the dropdown's height to fit them
        public void ShowResults(string text, List<DatingProfile> people, List<SearchHistory> recents)
        {
            panelBorder.SuspendLayout();
            RemoveRows();

            int y = 6;

            if (people.Count > 0)
            {
                y = AddHeading("People", y);

                foreach (DatingProfile profile in people)
                {
                    SearchDropdownItemControl item = CreateItem();
                    item.SetProfile(profile);
                    y = AddItem(item, y);
                }
            }

            if (recents.Count > 0)
            {
                y = AddHeading("Recent searches", y);

                foreach (SearchHistory search in recents)
                {
                    SearchDropdownItemControl item = CreateItem();
                    item.SetSearch(search);
                    y = AddItem(item, y);
                }
            }

            if (people.Count > 0 || recents.Count > 0)
            {
                // Thin line above "See all"
                panelBorder.Controls.Add(new Panel
                {
                    BackColor = SearchTheme.CardBorder,
                    Bounds = new Rectangle(Inset, y + 4, Width - 2 * Inset, 1),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                });
                y += 9;
            }

            SearchDropdownItemControl seeAll = CreateItem();
            seeAll.SetSeeAll(text.Trim());
            y = AddItem(seeAll, y);

            Height = y + 6;
            panelBorder.ResumeLayout();
        }

        public void ShowRecent(List<SearchHistory> recents, List<DatingProfile> viewed)
        {
            panelBorder.SuspendLayout();
            RemoveRows();

            int y = 6;

            if (recents.Count > 0)
            {
                y = AddHeading("Recent searches", y);

                foreach (SearchHistory search in recents)
                {
                    SearchDropdownItemControl item = CreateItem();
                    item.SetSearch(search);
                    y = AddItem(item, y);
                }
            }

            if (viewed.Count > 0)
            {
                y = AddHeading("Recently viewed", y);

                foreach (DatingProfile profile in viewed)
                {
                    SearchDropdownItemControl item = CreateItem();
                    item.SetProfile(profile);
                    y = AddItem(item, y);
                }
            }

            Height = y + 6;
            panelBorder.ResumeLayout();
        }

        private void RemoveRows()
        {
            while (panelBorder.Controls.Count > 0)
            {
                panelBorder.Controls[0].Dispose();
            }

            items.Clear();
            selectedIndex = -1;
        }

        private SearchDropdownItemControl CreateItem()
        {
            SearchDropdownItemControl item = new SearchDropdownItemControl();
            item.ItemClicked += (sender, e) => Choose(item);
            item.ItemHovered += (sender, e) => SetSelectedIndex(items.IndexOf(item));
            return item;
        }

        private int AddItem(SearchDropdownItemControl item, int y)
        {
            item.Bounds = new Rectangle(Inset, y, Width - 2 * Inset, item.Height);
            item.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelBorder.Controls.Add(item);
            items.Add(item);
            return y + item.Height;
        }

        private int AddHeading(string text, int y)
        {
            Label heading = new Label
            {
                Text = text,
                Font = SearchTheme.DropdownHeadingFont,
                ForeColor = SearchTheme.MutedText,
                BackColor = SearchTheme.CardBackground,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            // PreferredHeight = the height this text needs in its font, so
            // the heading isn't cut off at any display scaling
            heading.Bounds = new Rectangle(Inset + SearchTheme.Scale(12), y + SearchTheme.Scale(4),
                                           Width - 2 * (Inset + SearchTheme.Scale(12)),
                                           heading.PreferredHeight);
            panelBorder.Controls.Add(heading);

            return heading.Bottom + SearchTheme.Scale(2);
        }

        // Up/Down from the search box; wraps around at either end
        public void MoveSelection(int step)
        {
            if (items.Count == 0)
            {
                return;
            }

            int index = selectedIndex + step;

            if (index < 0) index = items.Count - 1;
            if (index >= items.Count) index = 0;

            SetSelectedIndex(index);
        }

        private void SetSelectedIndex(int index)
        {
            selectedIndex = index;

            for (int i = 0; i < items.Count; i++)
            {
                items[i].Selected = i == index;
            }
        }

        // Enter in the search box: choose the highlighted row.
        // Returns false if no row is highlighted.
        public bool ChooseSelected()
        {
            if (selectedIndex < 0 || selectedIndex >= items.Count)
            {
                return false;
            }

            Choose(items[selectedIndex]);
            return true;
        }

        private void Choose(SearchDropdownItemControl item)
        {
            if (item.Profile != null)
            {
                ProfileChosen?.Invoke(this, item.Profile);
            }
            else if (item.Search != null)
            {
                RecentSearchChosen?.Invoke(this, item.Search);
            }
            else if (item.IsSeeAll)
            {
                SeeAllChosen?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}
