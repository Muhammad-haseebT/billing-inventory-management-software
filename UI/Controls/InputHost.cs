using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinFormsApp2.UI.Controls
{
    /// <summary>
    /// Rounded host panel for a real TextBox or ComboBox. The inner control keeps
    /// its own name, events and behaviour. Shows a 2px accent focus ring.
    /// </summary>
    public class InputHost : Panel
    {
        private readonly Control _inner;
        private Control? _rightAccessory;
        private Control? _leftAccessory;
        private bool _focused;

        public Control Inner => _inner;
        public int CornerRadius { get; set; } = Theme.CardRadius;
        public bool ShowFocusRing { get; set; } = true;
        public bool Bordered { get; set; } = true;
        public Color BorderColor { get; set; } = Theme.InputBorder;
        public Color FocusColor { get; set; } = Theme.Accent;

        public Control? RightAccessory
        {
            get => _rightAccessory;
            set
            {
                _rightAccessory = value;
                if (value != null && !Controls.Contains(value))
                {
                    Controls.Add(value);
                    value.BringToFront();
                }
                PerformLayout();
                Invalidate();
            }
        }

        public Control? LeftAccessory
        {
            get => _leftAccessory;
            set
            {
                _leftAccessory = value;
                if (value != null && !Controls.Contains(value))
                {
                    Controls.Add(value);
                    value.BringToFront();
                }
                PerformLayout();
                Invalidate();
            }
        }

        public InputHost(Control inner)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Theme.InputBg;
            Padding = new Padding(10, 6, 10, 6);
            Height = Theme.InputHeight;
            TabStop = false;

            Theme.StyleInput(_inner);
            Controls.Add(_inner);

            _inner.Enter += (s, e) => { _focused = true; Invalidate(); };
            _inner.Leave += (s, e) => { _focused = false; Invalidate(); };
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            if (_inner == null) return;

            int left = Padding.Left;
            int right = Padding.Right;
            int accWidth = 0;
            int leftExtra = 0;

            if (_leftAccessory != null)
            {
                leftExtra = _leftAccessory.Width + 6;
                int accY = Math.Max(0, (ClientSize.Height - _leftAccessory.Height) / 2);
                _leftAccessory.Location = new Point(Padding.Left, accY);
            }

            if (_rightAccessory != null)
            {
                accWidth = _rightAccessory.Width;
                int accX = Math.Max(0, ClientSize.Width - Padding.Right - accWidth);
                int accY = Math.Max(0, (ClientSize.Height - _rightAccessory.Height) / 2);
                _rightAccessory.Location = new Point(accX, accY);
            }

            left += leftExtra;
            int width = Math.Max(10, ClientSize.Width - left - right - (accWidth > 0 ? accWidth + 4 : 0));

            if (_inner is TextBoxBase)
            {
                int h = _inner.Height;
                _inner.SetBounds(left, Math.Max(0, (ClientSize.Height - h) / 2), width, h);
            }
            else if (_inner is ComboBox cb)
            {
                int h = Math.Min(ClientSize.Height - 2, cb.PreferredHeight);
                if (h < 10) h = cb.Height;
                _inner.SetBounds(left, Math.Max(1, (ClientSize.Height - h) / 2), width, h);
            }
            else
            {
                int h = Math.Max(10, ClientSize.Height - Padding.Top - Padding.Bottom);
                _inner.SetBounds(left, Padding.Top, width, h);
            }
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            Theme.ApplyRoundedRegion(this, CornerRadius);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (!Bordered)
            {
                e.Graphics.Clear(BackColor);
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
            using var path = Theme.RoundedRect(rect, CornerRadius);
            using var fill = new SolidBrush(BackColor);
            e.Graphics.FillPath(fill, path);

            bool ring = _focused && ShowFocusRing;
            using var pen = new Pen(ring ? FocusColor : BorderColor, ring ? 2f : 1f);
            e.Graphics.DrawPath(pen, path);
        }
    }
}
