using DateConnect.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DateConnect.Controls
{
    // The search box for the main page's top bar, with the dropdown from
    // wireframe 1. It never opens a page itself: it raises events, and
    // SearchNavigator decides what to show.
    //
    // To use it: drop it on the top bar (Anchor = Left, Right so it stretches),
    // then call SearchNavigator.Connect(navSearchBar, panelContent, userID).
    public partial class NavSearchBar : UserControl
    {
        private const int MaxPeople = 3;
        private const int MaxRecentSearches = 2;
        private const int MinDropdownWidth = 300;
        private const int WindowMargin = 8;

        private readonly UserSearchInfo searchInfo = new UserSearchInfo();
        private readonly SearchHistoryInfo historyInfo = new SearchHistoryInfo();

        private SearchDropdownControl? dropdown;
        private ClickOutsideFilter? clickFilter;
        private Form? hookedForm;

        // Goes up with every lookup, key press and close. If it changed during
        // an await, the suggestions are for old text, so they are ignored.
        private int lookupNumber;

        // Enter or "See all results": the text that was typed
        public event EventHandler<string>? SearchSubmitted;
        public event EventHandler<DatingProfile>? ProfileChosen;
        public event EventHandler<SearchHistory>? RecentSearchChosen;

        // Set by SearchNavigator.Connect. Hidden from the designer: it is not
        // a layout setting, so it must not be saved into a Designer.cs file.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int UserID { get; set; }

        // The text in the box (SearchNavigator sets it when a recent search is chosen)
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SearchText
        {
            get { return txtSearch.Text; }
            set { txtSearch.Text = value; CloseDropdown(); }
        }

        public NavSearchBar()
        {
            InitializeComponent();
            ApplyTheme();

            // BackColor is deliberately NOT set: a control without its own
            // BackColor uses its parent's, so the rounded corners always match
            // the top bar, whatever colour the main page gives it.

            roundedPanelBox.Click += (sender, e) => txtSearch.Focus();
            labelSearchIcon.Click += (sender, e) => txtSearch.Focus();

            Disposed += NavSearchBar_Disposed;
        }

        private void ApplyTheme()
        {
            roundedPanelBox.BackColor = SearchTheme.CardBackground;
            roundedPanelBox.BorderColor = SearchTheme.InputBorder;
            labelSearchIcon.BackColor = SearchTheme.CardBackground;
            labelSearchIcon.ForeColor = SearchTheme.MutedText;
            txtSearch.BackColor = SearchTheme.CardBackground;
            txtSearch.ForeColor = SearchTheme.Text;
        }

        // Keep the text box vertically centred and as wide as the box allows
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (txtSearch == null) return;   // called once before InitializeComponent finishes

            labelSearchIcon.Top = (Height - labelSearchIcon.Height) / 2;
            txtSearch.Top = (Height - txtSearch.Height) / 2;
            txtSearch.Width = Math.Max(20, Width - txtSearch.Left - 14);
        }

        // ---- Typing: wait 250 ms after the last key, then look things up ----

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            // Restarting the timer on every key means it only "ticks" once the
            // user has stopped typing for 250 ms, so we don't query the
            // database after every single letter
            typingTimer.Stop();
            lookupNumber++;   // suggestions still loading are for the old text

            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                CloseDropdown();   // empty box: the dropdown stays closed
                return;
            }

            typingTimer.Start();
        }

        private void typingTimer_Tick(object? sender, EventArgs e)
        {
            typingTimer.Stop();
            OpenDropdown();
        }

        private async void OpenDropdown()
        {
            string text = txtSearch.Text.Trim();
            Form? form = FindForm();

            if (text.Length == 0 || form == null)
            {
                return;
            }

            int number = ++lookupNumber;
            List<DatingProfile> people = new List<DatingProfile>();
            List<SearchHistory> recents = new List<SearchHistory>();

            try
            {
                people = await searchInfo.SuggestProfilesAsync(text, MaxPeople, UserID);
                recents = await historyInfo.GetMatchingSearchesAsync(UserID, text, MaxRecentSearches);
            }
            catch (Exception)
            {
                // Suggestions are optional: if the database fails, still show
                // "See all results" (the full search reports the error)
            }

            // Typed more, pressed Enter/Esc, clicked away or closed the window
            if (number != lookupNumber || IsDisposed || form.IsDisposed)
            {
                return;
            }

            if (dropdown == null)
            {
                CreateDropdown();
            }

            HookForm(form);

            // The dropdown is added to the FORM, not to the top bar, so it can
            // hang below the bar on top of the page instead of being cut off
            if (dropdown!.Parent != form)
            {
                form.Controls.Add(dropdown);
            }

            PositionDropdown(form);         // sets the width first...
            dropdown.ShowResults(text, people, recents);   // ...rows use it
            PositionDropdown(form);         // height may now need clamping

            dropdown.Visible = true;
            dropdown.BringToFront();        // in front of every other control

            if (clickFilter == null)
            {
                clickFilter = new ClickOutsideFilter(this);
                Application.AddMessageFilter(clickFilter);
            }
        }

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

        // Directly under the box, the same width, and kept inside the window
        private void PositionDropdown(Form form)
        {
            if (dropdown == null) return;

            // PointToScreen / PointToClient convert between this control's
            // coordinates and the form's (they differ: the bar is inside the form)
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

        public void CloseDropdown()
        {
            typingTimer.Stop();
            lookupNumber++;   // don't reopen when a lookup finishes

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

        // ---- Keyboard ----

        private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Down:
                case Keys.Up:
                    e.Handled = true;   // don't move the text cursor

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
                    e.SuppressKeyPress = true;   // no "ding"

                    // A highlighted row wins; otherwise Enter means "See all"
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

        private void Submit()
        {
            CloseDropdown();
            SearchSubmitted?.Invoke(this, txtSearch.Text.Trim());
        }

        // ---- Closing when the user does something else ----

        private void txtSearch_Leave(object? sender, EventArgs e)
        {
            CloseDropdown();
        }

        private void HookForm(Form form)
        {
            if (hookedForm == form) return;

            UnhookForm();
            hookedForm = form;
            hookedForm.Deactivate += Form_Changed;   // another window came in front
            hookedForm.Move += Form_Changed;
            hookedForm.Resize += Form_Changed;
        }

        private void UnhookForm()
        {
            if (hookedForm == null) return;

            hookedForm.Deactivate -= Form_Changed;
            hookedForm.Move -= Form_Changed;
            hookedForm.Resize -= Form_Changed;
            hookedForm = null;
        }

        private void Form_Changed(object? sender, EventArgs e)
        {
            CloseDropdown();
        }

        private void NavSearchBar_Disposed(object? sender, EventArgs e)
        {
            CloseDropdown();
            UnhookForm();
            dropdown?.Dispose();   // it lives in the form, so remove it too
        }

        // An IMessageFilter sees every mouse and keyboard message in the app
        // before any control does. This one only watches for mouse clicks and
        // closes the dropdown when the click is outside the box and the dropdown.
        // It never "eats" the click (PreFilterMessage returns false), so the
        // clicked control still gets it as normal.
        private class ClickOutsideFilter : IMessageFilter
        {
            private const int WM_LBUTTONDOWN = 0x0201;
            private const int WM_RBUTTONDOWN = 0x0204;
            private const int WM_MBUTTONDOWN = 0x0207;
            private const int WM_NCLBUTTONDOWN = 0x00A1;   // title bar / window border
            private const int WM_NCRBUTTONDOWN = 0x00A4;

            private readonly NavSearchBar owner;

            public ClickOutsideFilter(NavSearchBar owner)
            {
                this.owner = owner;
            }

            // System.Windows.Forms.Message in full: the app also has a Models.Message class
            public bool PreFilterMessage(ref System.Windows.Forms.Message m)
            {
                if (m.Msg == WM_LBUTTONDOWN || m.Msg == WM_RBUTTONDOWN || m.Msg == WM_MBUTTONDOWN ||
                    m.Msg == WM_NCLBUTTONDOWN || m.Msg == WM_NCRBUTTONDOWN)
                {
                    Point click = Cursor.Position;   // screen coordinates

                    bool inBox = owner.RectangleToScreen(owner.ClientRectangle).Contains(click);
                    bool inDropdown = owner.dropdown != null &&
                        owner.dropdown.RectangleToScreen(owner.dropdown.ClientRectangle).Contains(click);

                    if (!inBox && !inDropdown)
                    {
                        owner.CloseDropdown();
                    }
                }

                return false;
            }
        }
    }
}
