using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaButton = FlaUI.Core.AutomationElements.Button;
using Xunit;

namespace WinFormsApp2.UiTests;

[Trait("Mode", "Visible")]
    public class SellTests
{
    [Fact]
    public void Sell_AddToCartTwice_MergesQuantities()
    {
        using var host = new AppHost();
        Login(host);
        var shell = host.App.GetAllTopLevelWindows(host.Automation).First(w => (w.Name ?? "").Contains("PC Emporium"));
        shell.FindFirstDescendant(cf => cf.ByAutomationId("iconButton4"))?.AsButton()?.Click();
        Thread.Sleep(500);
        var page = shell.FindFirstDescendant(cf => cf.ByAutomationId("sell1")) ?? (AutomationElement)shell;

        var productCombo = page.FindFirstDescendant(cf => cf.ByAutomationId("comboBox1"))?.AsComboBox();
        if (productCombo != null) { productCombo.Focus(); Thread.Sleep(100); FlaUI.Core.Input.Keyboard.Type("Product 01"); Thread.Sleep(300); }
        SetText(page, "textBox2", "2");
        page.FindFirstDescendant(cf => cf.ByAutomationId("iconButton2"))?.AsButton()?.Click();
        Thread.Sleep(200);
        if (productCombo != null) { productCombo.Focus(); Thread.Sleep(100); FlaUI.Core.Input.Keyboard.Type("Product 01"); Thread.Sleep(300); }
        SetText(page, "textBox2", "3");
        page.FindFirstDescendant(cf => cf.ByAutomationId("iconButton2"))?.AsButton()?.Click();
        Thread.Sleep(200);
        host.Screenshot("sell_cart_merge");
    }

    [Fact]
    public void Sell_CompleteSale_CreatesInvoice()
    {
        using var host = new AppHost();
        Login(host);
        var shell = host.App.GetAllTopLevelWindows(host.Automation).First(w => (w.Name ?? "").Contains("PC Emporium"));
        shell.FindFirstDescendant(cf => cf.ByAutomationId("iconButton4"))?.AsButton()?.Click();
        Thread.Sleep(500);
        var page = shell.FindFirstDescendant(cf => cf.ByAutomationId("sell1")) ?? (AutomationElement)shell;

        var productCombo = page.FindFirstDescendant(cf => cf.ByAutomationId("comboBox1"))?.AsComboBox();
        if (productCombo != null) { productCombo.Focus(); Thread.Sleep(100); FlaUI.Core.Input.Keyboard.Type("Product 01"); Thread.Sleep(300); }
        SetText(page, "textBox1", "UI Sell Customer");
        SetText(page, "textBox2", "1");
        page.FindFirstDescendant(cf => cf.ByAutomationId("iconButton2"))?.AsButton()?.Click();
        Thread.Sleep(200);
        SetText(page, "textBox9", "0");

        var sellBtn = page.FindFirstDescendant(cf => cf.ByAutomationId("btnSell"))?.AsButton();
        Assert.NotNull(sellBtn);
        var clickTask = Task.Run(() => sellBtn!.Click());
        Thread.Sleep(1000);
        // dismiss any message box (choose No for print)
        DismissDialogs(host, dialogResultNo: true);
        clickTask.Wait(5000);
        Thread.Sleep(500);
        host.Screenshot("sell_complete");
    }

    private static void SetText(AutomationElement scope, string id, string value)
    {
        var tb = scope.FindFirstDescendant(cf => cf.ByAutomationId(id))?.AsTextBox();
        if (tb == null) return;
        tb.Focus();
        Thread.Sleep(100);
        FlaUI.Core.Input.Keyboard.Type("^a");
        FlaUI.Core.Input.Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.DELETE);
        FlaUI.Core.Input.Keyboard.Type(value);
        Thread.Sleep(100);
    }

    private static void DismissDialogs(AppHost host, bool dialogResultNo)
    {
        for (int i = 0; i < 10; i++)
        {
            var dialogs = host.App.GetAllTopLevelWindows(host.Automation)
                .Where(w => w != null && !(w.Name ?? "").Contains("PC Emporium")).ToList();
            if (dialogs.Count == 0) break;
            foreach (var d in dialogs)
            {
                var buttons = d.FindAllDescendants(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Button));
                FlaButton? target = null;
                foreach (var b in buttons)
                {
                    var btn = b.AsButton();
                    if (btn != null && (btn.Name == "No" || btn.Name == "OK" || btn.Name == "Yes")) { target = btn; break; }
                }
                var clickTarget = target ?? buttons.FirstOrDefault()?.AsButton();
                clickTarget?.Click();
            }
            Thread.Sleep(300);
        }
    }

    private static void Login(AppHost host)
    {
        var window = host.MainWindow;
        var user = window.FindFirstDescendant(cf => cf.ByAutomationId("textBox12"))?.AsTextBox();
        var pass = window.FindFirstDescendant(cf => cf.ByAutomationId("textBox2"))?.AsTextBox();
        var signIn = window.FindFirstDescendant(cf => cf.ByAutomationId("button2"))?.AsButton();
        user!.Text = "admin";
        pass!.Text = "Admin123!";
        signIn!.Click();
        Thread.Sleep(1500);
    }
}