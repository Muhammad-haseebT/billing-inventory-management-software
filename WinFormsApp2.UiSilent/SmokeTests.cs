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
                var form = new Form { Text = "Test", Size = new Size(200, 100) };
                var btn = new Button { Text = "OK", Location = new Point(10, 10), Size = new Size(80, 30) };
                form.Controls.Add(btn);
                using var bmp = SilentHost.Render(form, 200, 100);
                // pixel variance check
                var c1 = bmp.GetPixel(10, 10);
                var c2 = bmp.GetPixel(90, 20);
                // pixel variance: at least two different colors
                Assert.True(c1 != c2);
                Assert.True(SilentHost.ForegroundUnchanged(before));
            });
        }
    }
}