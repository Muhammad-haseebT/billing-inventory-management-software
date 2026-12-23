using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinFormsApp2.UI.Controls
{
    /// <summary>
    /// White rounded card with a 1px border and an optional title header.
    /// Add content to <see cref="Body"/>. Add header buttons with <see cref="AddHeaderControl"/>.
    /// </summary>
    public class CardPanel : Panel
    {
        private readonly Label _titleLabel;

        public Panel Header { get; }
        public Panel Body { get; }
        public int CornerRadius { get; set; } = Theme.CardRadius;

        public CardPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Theme.CardBg;
            Padding = new Padding(16);
            SetStyle(ControlStyles.AllPaintingInWmPaint
                     | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw
                     | ControlStyles.UserPaint, true);

            Body = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.CardBg,
                Margin = Padding.Empty
            };

            Header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = Theme.CardBg,
                Visible = false,
                Margin = Padding.Empty
            };

            _titleLabel = new Label
            {
                UseMnemonic = false,
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = Theme.SectionTitleFont,
                ForeColor = Theme.TextPrimary,
                BackColor = Theme.CardBg,
                Margin = Padding.Empty
            };

            Header.Controls.Add(_titleLabel);

            // Body (Fill) is added first so it sits in front and takes the space
            // left after the docked header.
            Controls.Add(Body);
            Controls.Add(Header);
        }

        public string Title
        {
            get => _titleLabel.Text;
            set
            {
                _titleLabel.Text = value ?? string.Empty;
                Header.Visible = !string.IsNullOrEmpty(_titleLabel.Text);
            }
        }

        public void AddHeaderControl(Control control)
        {
            control.Dock = DockStyle.Right;
            Header.Controls.Add(control);
            control.BringToFront();
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            Theme.ApplyRoundedRegion(this, CornerRadius);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Theme.CardBorder, 1f);
            var rect = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
            using var path = Theme.RoundedRect(rect, CornerRadius);
            e.Graphics.DrawPath(pen, path);
        }
    }
}
