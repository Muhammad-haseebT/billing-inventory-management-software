using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace WinFormsApp2.UI.Controls
{
    /// <summary>Simple GDI+ bar chart for sales per day (no third-party chart library).</summary>
    public class BarChart : Control
    {
        private List<(string Label, decimal Value)> _data = new();

        public BarChart()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Theme.CardBg;
            Font = Theme.SmallFont;
        }

        public void SetData(IEnumerable<(string Label, decimal Value)> data)
        {
            _data = data?.ToList() ?? new List<(string, decimal)>();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            if (Width < 80 || Height < 60) return;

            int leftPad = 8, rightPad = 8;
            int topPad = Height < 120 ? 18 : 26;
            int bottomPad = Height < 120 ? 22 : 26;
            var plot = new Rectangle(
                leftPad, topPad,
                Math.Max(10, Width - leftPad - rightPad),
                Math.Max(10, Height - topPad - bottomPad));

            decimal max = _data.Count == 0 ? 0m : _data.Max(d => d.Value);

            using (var axisPen = new Pen(Theme.CardBorder, 1f))
                g.DrawLine(axisPen, plot.Left, plot.Bottom, plot.Right, plot.Bottom);

            if (_data.Count == 0 || max <= 0m)
            {
                using var msgBrush = new SolidBrush(Theme.TextSecondary);
                using var sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                g.DrawString("No sales in the last 7 days", Font, msgBrush,
                    new RectangleF(plot.Left, plot.Top, plot.Width, plot.Height), sf);
                return;
            }

            // Peak value caption
            using (var maxBrush = new SolidBrush(Theme.TextSecondary))
            using (var sfTop = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near })
            {
                g.DrawString(Theme.Number(max), Font, maxBrush,
                    new RectangleF(plot.Left, 2, plot.Width, 18), sfTop);
            }

            int n = _data.Count;
            float slot = plot.Width / (float)n;
            float barWidth = Math.Min(48f, slot * 0.52f);
            float innerHeight = Math.Max(6f, plot.Height - 2f);

            using var normalBrush = new SolidBrush(Color.FromArgb(0xA5, 0xB4, 0xFC));
            using var todayBrush = new SolidBrush(Theme.Accent);

            for (int i = 0; i < n; i++)
            {
                var (label, value) = _data[i];
                float ratio = max > 0m ? (float)(value / max) : 0f;
                float barHeight = value > 0m ? Math.Max(3f, ratio * innerHeight) : 0f;
                float x = plot.Left + i * slot + (slot - barWidth) / 2f;
                float y = plot.Bottom - barHeight;

                if (barHeight > 0f)
                {
                    var barRect = new Rectangle(
                        (int)Math.Round(x),
                        (int)Math.Round(y),
                        Math.Max(1, (int)Math.Round(barWidth)),
                        Math.Max(1, (int)Math.Round(barHeight)));
                    using var path = Theme.RoundedRect(barRect, 4);
                    g.FillPath(i == n - 1 ? todayBrush : normalBrush, path);
                }

                using var dayBrush = new SolidBrush(i == n - 1 ? Theme.TextPrimary : Theme.TextSecondary);
                using var sfCenter = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Near
                };
                g.DrawString(label, Font, dayBrush,
                    new RectangleF(plot.Left + i * slot, plot.Bottom + 6, slot, 18), sfCenter);

                if (value > 0m)
                {
                    using var valBrush = new SolidBrush(Theme.TextSecondary);
                    using var sfBottom = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Far
                    };
                    g.DrawString(Theme.Number(value), Font, valBrush,
                        new RectangleF(plot.Left + i * slot, Math.Max(0, y - 18), slot, 16), sfBottom);
                }
            }
        }
    }
}
