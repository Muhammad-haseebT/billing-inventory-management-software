using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace WinFormsApp2.UI
{
    /// <summary>
    /// Design system for PC Emporium: light SaaS dashboard style.
    /// Colors, fonts, spacing and shared styling helpers.
    /// </summary>
    public static class Theme
    {
        public const string CurrencyPrefix = "Rs ";
        public const string FontFamily = "Segoe UI";

        // ── Sidebar ────────────────────────────────────────────────────────
        public static readonly Color SidebarBg = Color.FromArgb(0x0F, 0x17, 0x2A);
        public static readonly Color SidebarText = Color.FromArgb(0xCB, 0xD5, 0xE1);
        public static readonly Color SidebarHover = Color.FromArgb(0x1E, 0x29, 0x3B);
        public static readonly Color SidebarActive = Color.FromArgb(0x4F, 0x46, 0xE5);

        // ── Surfaces ───────────────────────────────────────────────────────
        public static readonly Color PageBg = Color.FromArgb(0xF1, 0xF5, 0xF9);
        public static readonly Color CardBg = Color.FromArgb(0xFF, 0xFF, 0xFF);
        public static readonly Color CardBorder = Color.FromArgb(0xE2, 0xE8, 0xF0);

        // ── Text ───────────────────────────────────────────────────────────
        public static readonly Color TextPrimary = Color.FromArgb(0x0F, 0x17, 0x2A);
        public static readonly Color TextSecondary = Color.FromArgb(0x64, 0x74, 0x8B);
        public static readonly Color TextOnAccent = Color.FromArgb(0xFF, 0xFF, 0xFF);

        // ── Accent and status ──────────────────────────────────────────────
        public static readonly Color Accent = Color.FromArgb(0x4F, 0x46, 0xE5);
        public static readonly Color AccentHover = Color.FromArgb(0x43, 0x38, 0xCA);
        public static readonly Color Success = Color.FromArgb(0x16, 0xA3, 0x4A);
        public static readonly Color Warning = Color.FromArgb(0xD9, 0x77, 0x06);
        public static readonly Color Danger = Color.FromArgb(0xDC, 0x26, 0x26);
        public static readonly Color Info = Color.FromArgb(0x02, 0x84, 0xC7);

        // ── Soft tints for badges and inline banners ───────────────────────
        public static readonly Color AccentSoft = Color.FromArgb(0xE0, 0xE7, 0xFF);
        public static readonly Color SuccessSoft = Color.FromArgb(0xDC, 0xFC, 0xE7);
        public static readonly Color WarningSoft = Color.FromArgb(0xFE, 0xF3, 0xC7);
        public static readonly Color DangerSoft = Color.FromArgb(0xFE, 0xE2, 0xE2);
        public static readonly Color InfoSoft = Color.FromArgb(0xE0, 0xF2, 0xFE);
        public static readonly Color SubtleBg = Color.FromArgb(0xF8, 0xFA, 0xFC);

        // ── Inputs ─────────────────────────────────────────────────────────
        public static readonly Color InputBg = Color.FromArgb(0xFF, 0xFF, 0xFF);
        public static readonly Color InputBorder = Color.FromArgb(0xCB, 0xD5, 0xE1);

        // ── Grid ───────────────────────────────────────────────────────────
        public static readonly Color GridHeaderBg = Color.FromArgb(0xF8, 0xFA, 0xFC);
        public static readonly Color GridAltRow = Color.FromArgb(0xF8, 0xFA, 0xFC);
        public static readonly Color GridSelection = Color.FromArgb(0xE0, 0xE7, 0xFF);

        // ── Spacing ────────────────────────────────────────────────────────
        public const int PagePadding = 24;
        public const int CardGap = 16;
        public const int RowHeight = 40;
        public const int InputHeight = 36;
        public const int ButtonHeight = 36;
        public const int PrimaryButtonHeight = 40;
        public const int CardRadius = 8;
        public const int ButtonRadius = 6;

        // ── Fonts ──────────────────────────────────────────────────────────
        public static readonly Font PageTitleFont = new Font(FontFamily, 20F, FontStyle.Bold);
        public static readonly Font SectionTitleFont = new Font(FontFamily, 12F, FontStyle.Bold);
        public static readonly Font BodyFont = new Font(FontFamily, 10F, FontStyle.Regular);
        public static readonly Font SmallFont = new Font(FontFamily, 9F, FontStyle.Regular);
        public static readonly Font KpiFont = new Font(FontFamily, 22F, FontStyle.Bold);
        public static readonly Font ButtonFont = new Font(FontFamily, 10F, FontStyle.Bold);
        public static readonly Font GridHeaderFont = new Font(FontFamily, 9F, FontStyle.Bold);
        public static readonly Font GridCellFont = new Font(FontFamily, 10F, FontStyle.Regular);
        public static readonly Font BrandFont = new Font(FontFamily, 16F, FontStyle.Bold);
        public static readonly Font LinkFont = new Font(FontFamily, 10F, FontStyle.Underline);
        public static readonly Font NavFont = new Font(FontFamily, 10F, FontStyle.Regular);

        /// <summary>
        /// Makes a single-line TextBox tall enough for its current font so the text
        /// is not clipped. Keeps the height correct when the font changes (DPI change).
        /// </summary>
        public static void FitHeightToFont(TextBox textBox)
        {
            void Fit()
            {
                if (textBox.IsDisposed) return;
                textBox.AutoSize = false;
                textBox.Height = textBox.Font.Height + 2;
            }
            Fit();
            textBox.FontChanged += (s, e) => Fit();
        }

        // ── Formatting ─────────────────────────────────────────────────────

        /// <summary>Money display: "Rs 1,234.50" (2 decimals, thousand separators).</summary>
        public static string Money(decimal value) =>
            CurrencyPrefix + value.ToString("#,##0.00", CultureInfo.InvariantCulture);

        /// <summary>Plain number with 2 decimals and thousand separators.</summary>
        public static string Number(decimal value) =>
            value.ToString("#,##0.00", CultureInfo.InvariantCulture);

        // ── Geometry helpers ───────────────────────────────────────────────

        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            int d = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            if (d <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            var arc = new Rectangle(bounds.Location, new Size(d, d));
            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - d;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - d;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void ApplyRoundedRegion(Control control, int radius)
        {
            if (control.Width <= 0 || control.Height <= 0) return;
            using var path = RoundedRect(new Rectangle(0, 0, control.Width, control.Height), radius);
            var newRegion = new Region(path);
            var old = control.Region;
            control.Region = newRegion;
            old?.Dispose();
        }

        // ── Page and grid styling ──────────────────────────────────────────

        /// <summary>Applies the page background, base font and 24px page padding to a screen.</summary>
        public static void ApplyPage(UserControl page)
        {
            page.BackColor = PageBg;
            page.Font = BodyFont;
            page.ForeColor = TextPrimary;
            page.Padding = new Padding(PagePadding);
            page.AutoScaleMode = AutoScaleMode.Dpi;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.SuspendLayout();
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = CardBg;
            grid.GridColor = CardBorder;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersDefaultCellStyle.BackColor = GridHeaderBg;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextSecondary;
            grid.ColumnHeadersDefaultCellStyle.Font = GridHeaderFont;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = GridHeaderBg;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextSecondary;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 36;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AllowUserToOrderColumns = false;
            grid.AllowUserToResizeColumns = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.ShowCellToolTips = true;

            grid.DefaultCellStyle.BackColor = CardBg;
            grid.DefaultCellStyle.ForeColor = TextPrimary;
            grid.DefaultCellStyle.Font = GridCellFont;
            grid.DefaultCellStyle.SelectionBackColor = GridSelection;
            grid.DefaultCellStyle.SelectionForeColor = TextPrimary;
            grid.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            grid.AlternatingRowsDefaultCellStyle.BackColor = GridAltRow;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = TextPrimary;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = GridSelection;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = TextPrimary;
            grid.AlternatingRowsDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            grid.RowsDefaultCellStyle.BackColor = CardBg;
            grid.RowsDefaultCellStyle.ForeColor = TextPrimary;

            // Double buffering without a subclass (reduces flicker on resize/scroll).
            var prop = typeof(DataGridView).GetProperty(
                "DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            prop?.SetValue(grid, true, null);

            grid.ResumeLayout();
        }

        /// <summary>Right-aligns the given columns (by name) in a grid.</summary>
        public static void AlignRight(DataGridView grid, params string[] columnNames)
        {
            foreach (var name in columnNames)
            {
                if (grid.Columns.Contains(name))
                    grid.Columns[name]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        /// <summary>Styles a DataGridViewButtonColumn as a small link-like text button.</summary>
        public static void StyleGridLinkButton(DataGridViewButtonColumn column, Color textColor)
        {
            column.FlatStyle = FlatStyle.Flat;
            column.DefaultCellStyle.BackColor = CardBg;
            column.DefaultCellStyle.ForeColor = textColor;
            column.DefaultCellStyle.SelectionBackColor = GridSelection;
            column.DefaultCellStyle.SelectionForeColor = textColor;
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            column.DefaultCellStyle.Font = new Font(FontFamily, 9F, FontStyle.Bold);
        }

        // ── Input styling ──────────────────────────────────────────────────

        /// <summary>Styles the real inner control (TextBox / ComboBox) for use inside an InputHost.</summary>
        public static void StyleInput(Control input)
        {
            input.Font = BodyFont;
            input.ForeColor = TextPrimary;

            if (input is TextBoxBase tb)
            {
                tb.AutoSize = false;
                tb.BorderStyle = BorderStyle.None;
                tb.BackColor = InputBg;
                if (tb.Height < 24) tb.Height = 24;
                tb.MinimumSize = new Size(tb.MinimumSize.Width, 24);
            }
            else if (input is ComboBox cb)
            {
                cb.FlatStyle = FlatStyle.Flat;
                cb.BackColor = InputBg;
                cb.ForeColor = TextPrimary;
            }
        }

        // ── Button styling ─────────────────────────────────────────────────

        private static void StyleButtonBase(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;
            button.Font = ButtonFont;
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseDownBackColor = button.BackColor;
            button.Resize += (s, e) => ApplyRoundedRegion(button, ButtonRadius);
            ApplyRoundedRegion(button, ButtonRadius);
        }

        private static void ApplyIcon(Button button, Color color, int size = 18)
        {
            if (button is IconButton ib)
            {
                if (ib.IconChar != IconChar.None) ib.IconSize = size;
                ib.IconColor = color;
            }
        }

        public static void StylePrimaryButton(Button button)
        {
            button.BackColor = Accent;
            button.ForeColor = TextOnAccent;
            StyleButtonBase(button);
            button.FlatAppearance.BorderColor = Accent;
            button.FlatAppearance.MouseOverBackColor = AccentHover;
            button.FlatAppearance.MouseDownBackColor = AccentHover;
            ApplyIcon(button, TextOnAccent, 18);
        }

        public static void StyleSecondaryButton(Button button)
        {
            button.BackColor = CardBg;
            button.ForeColor = TextPrimary;
            StyleButtonBase(button);
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = InputBorder;
            button.FlatAppearance.MouseOverBackColor = SubtleBg;
            button.FlatAppearance.MouseDownBackColor = SubtleBg;
            ApplyIcon(button, TextPrimary, 18);
        }

        public static void StyleDangerButton(Button button)
        {
            button.BackColor = Danger;
            button.ForeColor = TextOnAccent;
            StyleButtonBase(button);
            button.FlatAppearance.BorderColor = Danger;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(0xB9, 0x1C, 0x1C);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(0xB9, 0x1C, 0x1C);
            ApplyIcon(button, TextOnAccent, 18);
        }

        public static void StyleLinkButton(Button button)
        {
            button.BackColor = CardBg;
            button.ForeColor = Accent;
            StyleButtonBase(button);
            button.Font = LinkFont;
            button.FlatAppearance.MouseOverBackColor = AccentSoft;
            button.FlatAppearance.MouseDownBackColor = AccentSoft;
            if (button is IconButton ib && ib.IconChar != IconChar.None) ib.IconColor = Accent;
        }

        public static void StyleIconButton(Button button, Color foreColor, Color hoverBackColor)
        {
            button.BackColor = Color.Transparent;
            StyleButtonBase(button);
            button.FlatAppearance.MouseOverBackColor = hoverBackColor;
            button.FlatAppearance.MouseDownBackColor = hoverBackColor;
            ApplyIcon(button, foreColor, 18);
        }
    }
}
