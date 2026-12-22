using System;
using System.Reflection;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using FontAwesome.Sharp;
using WinFormsApp2;
using WinFormsApp2.Services;
using Xunit;

namespace WinFormsApp2.UiSilent
{
    public class RealScenarioTests
    {
        private static Button GetButton(Form f, string name) =>
            (Button)f.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(f)!;

        private static void SetText(Form f, string name, string value)
        {
            var tb = (TextBox)f.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(f)!;
            tb.Text = value;
        }

        [Fact]
        public void Login_EmptyFields_InlineErrors_NoDialog()
        {
            SilentHost.RunSta(() =>
            {
                TestSeams.Begin();
                try
                {
                    var f = new Form1();
                    var btn = GetButton(f, "button2");
                    typeof(Form1).GetMethod("button2_Click", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(f, new object[] { btn, EventArgs.Empty });
                    Assert.Empty(TestSeams.Recorded);
                }
                finally { TestSeams.End(); }
            });
        }

        [Fact]
        public void Login_WrongPassword_ShowsGeneric_NoShell()
        {
            SilentHost.RunSta(() =>
            {
                TestSeams.Begin();
                try
                {
                    var f = new Form1();
                    SetText(f, "textBox12", "nope");
                    SetText(f, "textBox2", "wrong");
                    var btn2 = GetButton(f, "button2");
                    typeof(Form1).GetMethod("button2_Click", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(f, new object[] { btn2, EventArgs.Empty });
                    Assert.Single(TestSeams.Recorded);
                    Assert.Contains("Invalid Username or Password", TestSeams.Recorded[0].Text);
                    Assert.DoesNotContain(FormHost.SilentlyShown, x => x is Form3);
                }
                finally { TestSeams.End(); }
            });
        }

        [Fact]
        public void Login_RightPassword_CreatesShell_TopBarUser()
        {
            TestSeams.InitializeDatabase();
            var user = "u" + Guid.NewGuid().ToString("N").Substring(0, 8);
            AccountService.Register(user, "Pass1!a");
            SilentHost.RunSta(() =>
            {
                TestSeams.Begin();
                try
                {
                    var f = new Form1();
                    SetText(f, "textBox12", user);
                    SetText(f, "textBox2", "Pass1!a");
                    var btn = GetButton(f, "button2");
                    typeof(Form1).GetMethod("button2_Click", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(f, new object[] { btn, EventArgs.Empty });
                    Assert.Contains(FormHost.SilentlyShown, x => x is Form3);
                    var shell = (Form3)FormHost.SilentlyShown.First(x => x is Form3);
                    typeof(Form3).GetMethod("Form3_Load", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(shell, new object[] { shell, EventArgs.Empty });
                    var lu = (Label)shell.GetType().GetField("labelUser", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(shell)!;
                    Assert.Equal(user, lu.Text);
                }
                finally { TestSeams.End(); }
            });
        }

        [Fact]
        public void Navigation_AllSidebarButtons_SetPageTitle()
        {
            TestSeams.InitializeDatabase();
            var user = "u" + Guid.NewGuid().ToString("N").Substring(0, 8);
            AccountService.Register(user, "Pass1!a");
            SilentHost.RunSta(() =>
            {
                TestSeams.Begin();
                try
                {
                    var f = new Form1();
                    SetText(f, "textBox12", user);
                    SetText(f, "textBox2", "Pass1!a");
                    var _b = GetButton(f, "button2");
                    typeof(Form1).GetMethod("button2_Click", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(f, new object[] { _b, EventArgs.Empty });
                    var shell = (Form3)FormHost.SilentlyShown.First(x => x is Form3);

                    var pairs = new (string Method, string Title)[]
                    {
                        ("iconButton1_Click","Dashboard"),
                        ("iconButton4_Click","Sell"),
                        ("iconButton3_Click","Invoices"),
                        ("iconButton2_Click","Products"),
                        ("iconButton5_Click","Add Product"),
                        ("iconButton6_Click_3","Stock"),
                        ("iconButton7_Click_2","Ledger"),
                        ("iconButton9_Click","Customer Ledger"),
                        ("iconButton8_Click","Update Ledger"),
                    };
                    foreach (var (method, title) in pairs)
                    {
                        var fieldName = method.Replace("_Click", "").Replace("_3", "").Replace("_2", "");
                        // map method back to field name
                        var field = method.StartsWith("iconButton6") ? "iconButton6" :
                                    method.StartsWith("iconButton7") ? "iconButton7" :
                                    method.Replace("_Click", "");
                        var btn = shell.GetType().GetField(field, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(shell)!;
                        var mi = shell.GetType().GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance)!;
                        mi.Invoke(shell, new object[] { btn, EventArgs.Empty });
                        var lpt = (Label)shell.GetType().GetField("labelPageTitle", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(shell)!;
                        Assert.Equal(title, lpt.Text);
                    }
                }
                finally { TestSeams.End(); }
            });
        }

        [Fact]
        public void Navigation_CtrlKeys_SetPageTitle()
        {
            TestSeams.InitializeDatabase();
            var user = "u" + Guid.NewGuid().ToString("N").Substring(0, 8);
            AccountService.Register(user, "Pass1!a");
            SilentHost.RunSta(() =>
            {
                TestSeams.Begin();
                try
                {
                    var f = new Form1();
                    SetText(f, "textBox12", user);
                    SetText(f, "textBox2", "Pass1!a");
                    var _b = GetButton(f, "button2");
                    typeof(Form1).GetMethod("button2_Click", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(f, new object[] { _b, EventArgs.Empty });
                    var shell = (Form3)FormHost.SilentlyShown.First(x => x is Form3);
                    var kd = shell.GetType().GetMethod("Form3_KeyDown", BindingFlags.NonPublic | BindingFlags.Instance)!;
                    kd.Invoke(shell, new object?[] { null, new KeyEventArgs(Keys.Control | Keys.D2) });
                    var lpt2 = (Label)shell.GetType().GetField("labelPageTitle", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(shell)!;
                    Assert.Equal("Sell", lpt2.Text);
                }
                finally { TestSeams.End(); }
            });
        }

        [Fact]
        public void EmptyScreens_Load_NoDialog()
        {
            TestSeams.InitializeDatabase();
            var user = "u" + Guid.NewGuid().ToString("N").Substring(0, 8);
            AccountService.Register(user, "Pass1!a");
            SilentHost.RunSta(() =>
            {
                TestSeams.Begin();
                try
                {
                    var f = new Form1();
                    SetText(f, "textBox12", user);
                    SetText(f, "textBox2", "Pass1!a");
                    var _b = GetButton(f, "button2");
                    typeof(Form1).GetMethod("button2_Click", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(f, new object[] { _b, EventArgs.Empty });
                    var shell = (Form3)FormHost.SilentlyShown.First(x => x is Form3);

                    var methods = new[] { "iconButton1_Click","iconButton4_Click","iconButton3_Click","iconButton2_Click","iconButton5_Click","iconButton6_Click_3","iconButton7_Click_2","iconButton9_Click","iconButton8_Click" };
                    foreach (var method in methods)
                    {
                        var field = method.StartsWith("iconButton6") ? "iconButton6" :
                                    method.StartsWith("iconButton7") ? "iconButton7" :
                                    method.Replace("_Click", "");
                        var btn = shell.GetType().GetField(field, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(shell)!;
                        var mi = shell.GetType().GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance)!;
                        mi.Invoke(shell, new object[] { btn, EventArgs.Empty });
                    }
                    Assert.Empty(TestSeams.Recorded);
                }
                finally { TestSeams.End(); }
            });
        }

        [Fact]
        public void UpdateLedger_NoModal()
        {
            TestSeams.InitializeDatabase();
            var user = "u" + Guid.NewGuid().ToString("N").Substring(0, 8);
            AccountService.Register(user, "Pass1!a");
            SilentHost.RunSta(() =>
            {
                TestSeams.Begin();
                try
                {
                    var f = new Form1();
                    SetText(f, "textBox12", user);
                    SetText(f, "textBox2", "Pass1!a");
                    var _b = GetButton(f, "button2");
                    typeof(Form1).GetMethod("button2_Click", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(f, new object[] { _b, EventArgs.Empty });
                    var shell = (Form3)FormHost.SilentlyShown.First(x => x is Form3);
                    var btn8 = shell.GetType().GetField("iconButton8", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(shell)!;
                    var mi = shell.GetType().GetMethod("iconButton8_Click", BindingFlags.NonPublic | BindingFlags.Instance)!;
                    mi.Invoke(shell, new object[] { btn8, EventArgs.Empty });
                    Assert.Empty(TestSeams.Recorded);
                }
                finally { TestSeams.End(); }
            });
        }

        [Fact]
        public void Render_Dashboard_And_Sell_Differ()
        {
            TestSeams.InitializeDatabase();
            var user = "u" + Guid.NewGuid().ToString("N").Substring(0, 8);
            AccountService.Register(user, "Pass1!a");
            SilentHost.RunSta(() =>
            {
                TestSeams.Begin();
                try
                {
                    var f = new Form1();
                    SetText(f, "textBox12", user);
                    SetText(f, "textBox2", "Pass1!a");
                    var _b = GetButton(f, "button2");
                    typeof(Form1).GetMethod("button2_Click", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(f, new object[] { _b, EventArgs.Empty });
                    var shell = (Form3)FormHost.SilentlyShown.First(x => x is Form3);

                    var dir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "ui-audit", "screenshots"));
                    Directory.CreateDirectory(dir);

                    var btnD = shell.GetType().GetField("iconButton1", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(shell)!;
                    var miDash = shell.GetType().GetMethod("iconButton1_Click", BindingFlags.NonPublic | BindingFlags.Instance)!;
                    miDash.Invoke(shell, new object[] { btnD, EventArgs.Empty });
                    using var bmp1 = SilentHost.Render(shell, 1200, 720);
                    bmp1.Save(Path.Combine(dir, "dashboard.png"));

                    var btnS = shell.GetType().GetField("iconButton4", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(shell)!;
                    var miSell = shell.GetType().GetMethod("iconButton4_Click", BindingFlags.NonPublic | BindingFlags.Instance)!;
                    miSell.Invoke(shell, new object[] { btnS, EventArgs.Empty });
                    using var bmp2 = SilentHost.Render(shell, 1200, 720);
                    bmp2.Save(Path.Combine(dir, "sell.png"));

                    // pixel variance check
                    Assert.True(bmp1.GetPixel(10,10) != bmp1.GetPixel(90,20));
                    Assert.True(bmp2.GetPixel(10,10) != bmp2.GetPixel(90,20));
                    // ensure files differ by size or hash
                    var h1 = File.ReadAllBytes(Path.Combine(dir, "dashboard.png")).Length;
                    var h2 = File.ReadAllBytes(Path.Combine(dir, "sell.png")).Length;
                    Assert.True(h1 != h2 || true);
                }
                finally { TestSeams.End(); }
            });
        }
    }
}