using System;
using System.Drawing;
using System.Windows.Forms;

namespace DateConnect.Controls
{
    // The ONE place the search screens get their colours from.
    // Values copied from the app's existing burgundy style
    // (AdminDashboardForm, ManageUsersForm, ChatbotForm) so Search matches it.
    //
    // "static" means there is only one shared copy: use it directly,
    // e.g. SearchTheme.Burgundy, without writing "new SearchTheme()".
    public static class SearchTheme
    {
        // Page titles, primary buttons, chip text (labelAdminTitle, buttonSearch)
        public static readonly Color Burgundy = Color.FromArgb(139, 30, 63);        // #8B1E3F

        // Primary button hover (buttonSearch.HoverBackColor in ManageUsersForm)
        public static readonly Color BurgundyHover = Color.FromArgb(112, 22, 50);   // #701632

        // Blush off-white page background (AdminDashboardForm, ManageUsersForm)
        public static readonly Color PageBackground = Color.FromArgb(255, 248, 245); // #FFF8F5

        // Cards: white with a thin soft border (dashboard stat cards)
        public static readonly Color CardBackground = Color.White;
        public static readonly Color CardBorder = Color.FromArgb(232, 205, 213);    // #E8CDD5

        // Search box and secondary-button border (roundedPanelSearchBox, buttonShowAllUsers)
        public static readonly Color InputBorder = Color.FromArgb(223, 197, 204);   // #DFC5CC

        // Pale chips and avatar circle (Cupid quick replies, admin avatar)
        public static readonly Color ChipBackground = Color.FromArgb(248, 222, 230); // #F8DEE6

        // Secondary button hover (buttonShowAllUsers.HoverBackColor)
        public static readonly Color PaleHover = Color.FromArgb(250, 228, 234);     // #FAE4EA

        // Normal and muted text (stat-card titles / subtitles)
        public static readonly Color Text = Color.FromArgb(40, 30, 35);             // #281E23
        public static readonly Color MutedText = Color.FromArgb(130, 100, 112);     // #826470

        public static readonly Color OnBurgundy = Color.White;

        public const int CardCornerRadius = 14;
        public const int ButtonCornerRadius = 10;
        public const int PillCornerRadius = 18;   // tab buttons (36 px high = fully round ends)

        // Shared fonts: one of each for the whole app, instead of a new one for
        // every card and heading. Never Dispose these.
        public static readonly Font CardNameFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        public static readonly Font CardTextFont = new Font("Segoe UI", 9.6F);
        public static readonly Font SmallFont = new Font("Segoe UI", 9F);
        public static readonly Font CardButtonFont = new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold);
        public static readonly Font TagFont = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        public static readonly Font BodyFont = new Font("Segoe UI", 10.2F);
        public static readonly Font ButtonFont = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
        public static readonly Font SectionFont = new Font("Segoe UI", 13.2F, FontStyle.Bold);
        public static readonly Font GroupFont = new Font("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font DropdownHeadingFont = new Font("Segoe UI", 8.4F, FontStyle.Bold);
        public static readonly Font SeeAllFont = new Font("Segoe UI", 10.2F, FontStyle.Bold);

        // The search screens were designed at 125% display scaling, where the
        // default font is 20 pixels high. Windows enlarges fonts and designer
        // layouts by itself, but NOT pixel sizes written in code, so those must
        // go through Scale(): 100 stays 100 at 125%, and becomes 205 at 250%.
        private const float DesignFontHeight = 20F;

        public static int Scale(int designPixels)
        {
            return (int)Math.Round(designPixels * Control.DefaultFont.Height / DesignFontHeight);
        }

        // A scaled window size that never exceeds the screen the mouse is on
        // (WorkingArea = the screen without the taskbar)
        public static Size ScaleWindow(int designWidth, int designHeight)
        {
            Rectangle screen = Screen.FromPoint(Cursor.Position).WorkingArea;

            return new Size(Math.Min(Scale(designWidth), screen.Width),
                            Math.Min(Scale(designHeight), screen.Height));
        }

        // Filled burgundy with white text, like Search / View profile in User management
        public static void StylePrimaryButton(RoundedButton button)
        {
            button.BackColor = Burgundy;
            button.ForeColor = OnBurgundy;
            button.HoverBackColor = BurgundyHover;
            button.BorderColor = Color.Transparent;
            button.CornerRadius = ButtonCornerRadius;
        }

        // White with a pale border and dark text, like "Show all users"
        public static void StyleSecondaryButton(RoundedButton button)
        {
            button.BackColor = CardBackground;
            button.ForeColor = Text;
            button.HoverBackColor = PaleHover;
            button.BorderColor = InputBorder;
            button.CornerRadius = ButtonCornerRadius;
        }
    }
}
