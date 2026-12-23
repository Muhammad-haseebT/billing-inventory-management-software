using WinFormsApp2;
using Xunit;

namespace WinFormsApp2.UiSilent
{
    public class Form1SmokeTests
    {
        [Fact]
        public void Construct_Form1()
        {
            SilentHost.RunSta(() =>
            {
                FormHost.Mode = FormHost.ModeType.Silent;
                using var f = new Form1();
                Assert.NotNull(f);
            });
        }

        [Fact]
        public void Render_Form1()
        {
            SilentHost.RunSta(() =>
            {
                FormHost.Mode = FormHost.ModeType.Silent;
                using var f = new Form1();
                using var bmp = SilentHost.Render(f, 1200, 720);
                Assert.True(bmp.Width == 1200);
            });
        }
    }
}