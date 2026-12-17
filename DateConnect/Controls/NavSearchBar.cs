using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace DateConnect.Controls
{
    // Shows search suggestions and passes user selections to SearchNavigator.
    public partial class NavSearchBar : UserControl
    {
        private const int MaxPeople = 3;
        private const int MaxRecentSearches = 2;
        private const int MinDropdownWidth = 300;
        private const int WindowMargin = 8;

        private readonly UserSearchInfo searchInfo = new UserSearchInfo();
        private readonly SearchHistoryInfo historyInfo = new SearchHistoryInfo();
        private readonly ProfileViewInfo viewInfo = new ProfileViewInfo();

        private SearchDropdownControl? dropdown;
        private ClickOutsideFilter? clickFilter;
        private Form? hookedForm;

        // Tracks the latest lookup so outdated suggestions can be ignored.
        private int lookupNumber;

        public event EventHandler<string>? SearchSubmitted;
        public event EventHandler<DatingProfile>? ProfileChosen;
        public event EventHandler<SearchHistory>? RecentSearchChosen;
        public event EventHandler? SearchTextChanged;

        // Identifies the user whose search history is shown.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int UserID { get; set; }

        // Setting the search text also closes the dropdown.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SearchText
        {
            get { return txtSearch.Text; }
            set { txtSearch.Text = value; CloseDropdown(); }
        }

        // Initialises the search bar and lets users click anywhere in the box to type.
        public NavSearchBar()
        {
            InitializeComponent();
            ApplyTheme();

            roundedPanelBox.Click += (sender, e) => FocusAndOpen();
            labelSearchIcon.Click += (sender, e) => FocusAndOpen();
            txtSearch.Click += (sender, e) => FocusAndOpen();

            Disposed += NavSearchBar_Disposed;
        }

        // Applies the search theme colours to the box, icon and text.
        private void ApplyTheme()
        {
            roundedPanelBox.BackColor = SearchTheme.CardBackground;
            roundedPanelBox.BorderColor = SearchTheme.InputBorder;
            labelSearchIcon.BackColor = SearchTheme.CardBackground;
            labelSearchIcon.ForeColor = SearchTheme.MutedText;
            txtSearch.BackColor = SearchTheme.CardBackground;
            txtSearch.ForeColor = SearchTheme.Text;
        }

        // Centres the icon and text vertically and adjusts the text box width.
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            // Resizing can occur before the text box is ready.
            if (txtSearch == null) return;   

            labelSearchIcon.Top = (Height - labelSearchIcon.Height) / 2;
            txtSearch.Top = (Height - txtSearch.Height) / 2;
            txtSearch.Width = Math.Max(20, Width - txtSearch.Left - 14);
        }

        // Delays automatic lookups until the user pauses typing.
        private void FocusAndOpen()
        {
            txtSearch.Focus();

            if (!DropdownIsOpen)
            {
                OpenDropdown();
            }
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            SearchTextChanged?.Invoke(this, EventArgs.Empty);

            typingTimer.Stop();
            lookupNumber++;

            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                CloseDropdown();  
                return;
            }

            typingTimer.Start();
        }

        // Stops the timer after one tick and opens the dropdown.
        private void typingTimer_Tick(object? sender, EventArgs e)
        {
            typingTimer.Stop();
            OpenDropdown();
        }

        // Loads matching profiles and recent searches for the current text.
        private async void OpenDropdown()
        {
            string text = txtSearch.Text.Trim();
            Form? form = FindForm();

            if (form == null)
            {
                return;
            }

            int number = ++lookupNumber;
            List<DatingProfile> people = new List<DatingProfile>();
            List<SearchHistory> recents = new List<SearchHistory>();

            try
            {
                if (text.Length == 0)
                {
                    List<SearchHistory> allSearches = await historyInfo.GetDistinctSearchesAsync(UserID);
                    recents = allSearches.Take(MaxRecentSearches).ToList();

                    List<ViewedProfile> viewed = await viewInfo.GetRecentlyViewedAsync(UserID, MaxPeople);
                    people = viewed.Select(view => view.Profile).ToList();
                }
                else
                {
                    people = await searchInfo.SuggestProfilesAsync(text, MaxPeople, UserID);
                    recents = await historyInfo.GetMatchingSearchesAsync(UserID, text, MaxRecentSearches);
                }
            }
            catch (Exception)
            {
                // Keep "See all results" available if suggestions fail to load.
            }

            // Ignore outdated results and avoid updating disposed controls.
            if (number != lookupNumber || IsDisposed || form.IsDisposed)
            {
                return;
            }

            if (text.Length == 0 && people.Count == 0 && recents.Count == 0)
            {
                return;
            }

            if (dropdown == null)
            {
                CreateDropdown();
            }

            HookForm(form);

            // Attach the dropdown to the form so the top bar does not clip it.
            if (dropdown!.Parent != form)
            {
                form.Controls.Add(dropdown);
            }

            // Set the width before adding rows, then adjust the height to fit the window.
            PositionDropdown(form);         
            if (text.Length == 0)
            {
                dropdown.ShowRecent(recents, people);
            }
            else
            {
                dropdown.ShowResults(text, people, recents);
            }

            PositionDropdown(form);         

            dropdown.Visible = true;
            dropdown.BringToFront();        

            if (clickFilter == null)
            {
                clickFilter = new ClickOutsideFilter(CloseDropdown, () => new Control?[] { this, dropdown });
                Application.AddMessageFilter(clickFilter);
            }
        }

        // Creates the dropdown and connects its selection events to the search bar.
        private void CreateDropdown()
        {
            dropdown = new SearchDropdownControl { Visible = false };

            dropdown.ProfileChosen += (sender, profile) =>
            {
                CloseDropdown();
                ProfileChosen?.Invoke(this, profile);
            };

            dropdown.RecentSearchChosen += (sender, search) =>
            {
                CloseDropdown();
                RecentSearchChosen?.Invoke(this, search);
            };

            dropdown.SeeAllChosen += (sender, e) => Submit();
        }

        // Positions the dropdown below the search box using the available window space.
        private void PositionDropdown(Form form)
        {
            if (dropdown == null) return;
            
            Point below = form.PointToClient(PointToScreen(new Point(0, Height + 4)));

            int maxWidth = form.ClientSize.Width - 2 * WindowMargin;
            int width = Math.Min(Math.Max(Width, SearchTheme.Scale(MinDropdownWidth)), maxWidth);

            int left = below.X;
            left = Math.Min(left, form.ClientSize.Width - WindowMargin - width);
            left = Math.Max(left, WindowMargin);

            int maxHeight = form.ClientSize.Height - below.Y - WindowMargin;

            dropdown.Bounds = new Rectangle(left, below.Y, width,
                                            Math.Max(60, Math.Min(dropdown.Height, maxHeight)));
        }

        // Hides the dropdown and prevents pending lookups from reopening it.
        public void CloseDropdown()
        {
            typingTimer.Stop();
            lookupNumber++;   

            if (dropdown != null)
            {
                dropdown.Visible = false;
            }

            if (clickFilter != null)
            {
                Application.RemoveMessageFilter(clickFilter);
                clickFilter = null;
            }
        }

        private bool DropdownIsOpen => dropdown != null && dropdown.Visible;

        // Handles the arrow keys, Enter and Escape in the search box.
        private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Down:
                case Keys.Up:
                    e.Handled = true;   

                    if (!DropdownIsOpen)
                    {
                        OpenDropdown();
                    }
                    else
                    {
                        dropdown!.MoveSelection(e.KeyCode == Keys.Down ? 1 : -1);
                    }
                    break;

                case Keys.Enter:
                    e.SuppressKeyPress = true;   

                    // Enter submits the full search if no suggestion is selected.
                    if (!(DropdownIsOpen && dropdown!.ChooseSelected()))
                    {
                        Submit();
                    }
                    break;

                case Keys.Escape:
                    e.SuppressKeyPress = true;
                    CloseDropdown();
                    break;
            }
        }

        // Closes the dropdown and submits the trimmed search text.
        private void Submit()
        {
            CloseDropdown();
            SearchSubmitted?.Invoke(this, txtSearch.Text.Trim());
        }

        // Closes the dropdown when the search box loses focus.
        private void txtSearch_Leave(object? sender, EventArgs e)
        {
            CloseDropdown();
        }

        // Registers form events to close the dropdown when the window changes.
        private void HookForm(Form form)
        {
            if (hookedForm == form) return;

            UnhookForm();
            hookedForm = form;
            hookedForm.Deactivate += Form_Changed;   
            hookedForm.Move += Form_Changed;
            hookedForm.Resize += Form_Changed;
        }

        // Removes the event handlers from the previous form.
        private void UnhookForm()
        {
            if (hookedForm == null) return;

            hookedForm.Deactivate -= Form_Changed;
            hookedForm.Move -= Form_Changed;
            hookedForm.Resize -= Form_Changed;
            hookedForm = null;
        }

        // Closes the dropdown when the form moves, resizes or becomes inactive.
        private void Form_Changed(object? sender, EventArgs e)
        {
            CloseDropdown();
        }

        // Removes event handlers and disposes of the dropdown attached to the form.
        private void NavSearchBar_Disposed(object? sender, EventArgs e)
        {
            CloseDropdown();
            UnhookForm();
            dropdown?.Dispose();   
        }
    }
}
