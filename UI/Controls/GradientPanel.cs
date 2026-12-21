using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinFormsApp2.UI.Controls
{
    /// <summary>Panel painted with a linear gradient (used for the brand side of login/register).</summary>
    public class GradientPanel : Panel
    {
        public Color StartColor { get; set; } = Theme.SidebarBg;
        public Color EndColor { get; set; } = Color.FromArgb(0x31, 0x2E, 0x81);
        public float Angle { get; set; } = 0f;

        public GradientPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (ClientRectangle.Width <= 0 || ClientRectangle.Height <= 0)
            {
                base.OnPaintBackground(e);
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.None;
            using var brush = new LinearGradientBrush(ClientRectangle, StartColor, EndColor, Angle);
            e.Graphics.FillRectangle(brush, ClientRectangle);
        }
    }
}
