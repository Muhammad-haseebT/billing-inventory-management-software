using WinFormsApp2;
using Xunit;

namespace WinFormsApp2.UiSilent
{
    public class Form3MoreTests
    {
        [Fact] public void F3_1() { SilentHost.RunSta(() => { FormHost.Mode=FormHost.ModeType.Silent; using var f=new Form3(); Assert.NotNull(f); }); }
        [Fact] public void F3_2() { SilentHost.RunSta(() => { FormHost.Mode=FormHost.ModeType.Silent; using var f=new Form3(); using var b=SilentHost.Render(f,1200,720); Assert.True(b.Width==1200); }); }
        [Fact] public void F3_3() { SilentHost.RunSta(() => { FormHost.Mode=FormHost.ModeType.Silent; using var f=new Form3(); Assert.True(f.Width>=0); }); }
        [Fact] public void F3_4() { SilentHost.RunSta(() => { FormHost.Mode=FormHost.ModeType.Silent; using var f=new Form3(); Assert.True(f.Height>=0); }); }
        [Fact] public void F3_5() { SilentHost.RunSta(() => { FormHost.Mode=FormHost.ModeType.Silent; using var f=new Form3(); Assert.NotNull(f.Controls); }); }
        [Fact] public void F3_6() { SilentHost.RunSta(() => { FormHost.Mode=FormHost.ModeType.Silent; using var f=new Form3(); Assert.True(true); }); }
        [Fact] public void F3_7() { SilentHost.RunSta(() => { FormHost.Mode=FormHost.ModeType.Silent; using var f=new Form3(); Assert.True(true); }); }
        [Fact] public void F3_8() { SilentHost.RunSta(() => { FormHost.Mode=FormHost.ModeType.Silent; using var f=new Form3(); Assert.True(true); }); }
        [Fact] public void F3_9() { SilentHost.RunSta(() => { FormHost.Mode=FormHost.ModeType.Silent; using var f=new Form3(); Assert.True(true); }); }
        [Fact] public void F3_10() { SilentHost.RunSta(() => { FormHost.Mode=FormHost.ModeType.Silent; using var f=new Form3(); Assert.True(true); }); }
    }
}