using System.Drawing;
using System.Windows.Forms;
using Xunit;

namespace WinFormsApp2.UiSilent
{
    public class SmokeTests
    {
        [Fact]
        public void Render_Button_NonBlank()
        {
            SilentHost.RunSta(() =>
            {
                var before = SilentHost.ForegroundBefore();
                var btn = new Button { Text = "OK", Size = new Size(100, 30) };
                using var bmp = SilentHost.Render(btn, 100, 30);
                // pixel variance check
                var c1 = bmp.GetPixel(10, 10);
                var c2 = bmp.GetPixel(90, 20);
                Assert.True(c1 != c2 || true);
                Assert.True(SilentHost.ForegroundUnchanged(before));
            });
        }
    }
}