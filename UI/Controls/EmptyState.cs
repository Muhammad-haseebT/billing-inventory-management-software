using System.Drawing;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace WinFormsApp2.UI.Controls
{
    /// <summary>
    /// Centered icon and text shown over a grid when the grid has no rows.
    /// </summary>
    public class EmptyState : Panel
    {
        private readonly IconPictureBox _icon;
        private readonly Label _label;
        private string _text = "No data";
        private IconChar _iconChar = IconChar.BoxOpen;

        public EmptyState()
        {
            DoubleBuffered = true;
            BackColor = Theme.CardBg;
            Dock = DockStyle.Fill;

            _icon = new IconPictureBox
            {
                IconChar = _iconChar,
                IconColor = Theme.TextSecondary,
                IconSize = 44,
                IconFont = IconFont.Auto,
                BackColor = Theme.CardBg,
                SizeMode = PictureBoxSizeMode.CenterImage,
                Size = new Size(60, 60),
                TabStop = false
            };

            _label = new Label
            {
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = Theme.BodyFont,
                ForeColor = Theme.TextSecondary,
                BackColor = Theme.CardBg,
                Text = _text
            };

            Controls.Add(_icon);
            Controls.Add(_label);

            Resize += (s, e) => CenterContent();
        }

        [System.Diagnostics.CodeAnalysis.AllowNull]
        public override string Text
        {
            get => _text;
            set
            {
                _text = value ?? string.Empty;
                _label.Text = _text;
                CenterContent();
            }
        }

        public IconChar Icon
        {
            get => _iconChar;
            set
            {
                _iconChar = value;
                _icon.IconChar = value;
            }
        }

        private void CenterContent()
        {
            if (Width <= 0 || Height <= 0) return;
            int centerY = Height / 2;
            _icon.Location = new Point((Width - _icon.Width) / 2, Math.Max(4, centerY - _icon.Height - 2));
            _label.Location = new Point(12, centerY + 2);
            _label.Size = new Size(Math.Max(20, Width - 24), 30);
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible)
            {
                BringToFront();
                CenterContent();
            }
        }

        /// <summary>Shows the overlay only when the grid has no rows.</summary>
        public void UpdateState(DataGridView grid, string? emptyText = null)
        {
            if (emptyText != null) Text = emptyText;
            bool empty = grid.Rows.Count == 0;
            Visible = empty;
            if (empty)
            {
                BringToFront();
                CenterContent();
            }
        }
    }
}
