using WinFormsApp2;
using Xunit;

namespace WinFormsApp2.UiSilent
{
    public class Form3SmokeTests
    {
        [Fact]
        public void Construct_Form3()
        {
            SilentHost.RunSta(() =>
            {
                FormHost.Mode = FormHost.ModeType.Silent;
                using var f = new Form3();
                Assert.NotNull(f);
            });
        }
    }
}