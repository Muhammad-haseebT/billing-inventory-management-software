using System.Drawing;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace WinFormsApp2.UI.Controls
{
    /// <summary>
    /// Small non-blocking success message at the bottom right. Hides after 3 seconds.
    /// Does not steal focus. Use MessageBox for errors and confirmations.
    /// </summary>
    public sealed class Toast : Form
    {
        private readonly Timer _timer;

        private Toast(string message, Color accent)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Theme.CardBg;
            DoubleBuffered = true;
            Size = new Size(380, 52);
            Padding = new Padding(16, 0, 16, 0);

            var bar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = accent
            };
            var label = new Label
            {
                Text = message,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = Theme.BodyFont,
                ForeColor = Theme.TextPrimary,
                BackColor = Theme.CardBg,
                AutoEllipsis = true
            };

            Controls.Add(label);
            Controls.Add(bar);

            Resize += (s, e) => Theme.ApplyRoundedRegion(this, Theme.CardRadius);
            Paint += (s, e) =>
            {
                using var pen = new Pen(Theme.CardBorder, 1f);
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            };

            _timer = new Timer { Interval = 3000 };
            _timer.Tick += (s, e) =>
            {
                _timer.Stop();
                Close();
            };
            Shown += (s, e) => _timer.Start();
            FormClosed += (s, e) => _timer.Dispose();
        }

        protected override bool ShowWithoutActivation => true;

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x08000000; // WS_EX_NOACTIVATE
                return cp;
            }
        }

        public static void Show(string message, Form? owner = null, Color? accent = null)
        {
            var toast = new Toast(message, accent ?? Theme.Success);

            Rectangle area;
            if (owner != null && !owner.IsDisposed && owner.Visible &&
                owner.WindowState != FormWindowState.Minimized)
            {
                area = owner.WindowState == FormWindowState.Maximized
                    ? Screen.FromControl(owner).WorkingArea
                    : owner.Bounds;
            }
            else
            {
                area = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1280, 720);
            }

            int x = area.Right - toast.Width - 24;
            int y = area.Bottom - toast.Height - 24;
            toast.Location = new Point(
                Math.Max(area.Left + 8, x),
                Math.Max(area.Top + 8, y));

            if (owner != null && !owner.IsDisposed && owner.IsHandleCreated)
                toast.Show(owner);
            else
                FormHost.Show(toast);
        }
    }
}
