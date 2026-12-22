using WinFormsApp2;
using Xunit;

namespace WinFormsApp2.UiSilent
{
    public class Form2SmokeTests
    {
        [Fact]
        public void Construct_Form2()
        {
            SilentHost.RunSta(() =>
            {
                FormHost.Mode = FormHost.ModeType.Silent;
                using var f = new Form2();
                Assert.NotNull(f);
            });
        }
    }
}