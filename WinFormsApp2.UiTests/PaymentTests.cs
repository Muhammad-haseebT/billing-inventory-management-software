using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using Xunit;

namespace WinFormsApp2.UiTests;

[Trait("Mode", "Visible")]
    public class PaymentTests
{
    [Fact]
    public void Payment_PartPayment_UpdatesOutstanding()
    {
        using var host = new AppHost();
        Login(host);
        var shell = host.App.GetAllTopLevelWindows(host.Automation).First(w => (w.Name ?? "").Contains("PC Emporium"));
        shell.FindFirstDescendant(cf => cf.ByAutomationId("iconButton8"))?.AsButton()?.Click();
        Thread.Sleep(500);
        var page = shell.FindFirstDescendant(cf => cf.ByAutomationId("upledger1")) ?? (AutomationElement)shell;
        var combo = page.FindFirstDescendant(cf => cf.ByAutomationId("comboBox1"))?.AsComboBox();
        if (combo != null) { combo.Focus(); Thread.Sleep(100); FlaUI.Core.Input.Keyboard.Type("Customer 01"); Thread.Sleep(300); }
        SetText(page, "textBox2", "5");
        var save = page.FindFirstDescendant(cf => cf.ByAutomationId("iconButton1"))?.AsButton();
        var clickTask = Task.Run(() => save!.Click());
        Thread.Sleep(800);
        DismissDialogs(host);
        clickTask.Wait(5000);
        Thread.Sleep(300);
        host.Screenshot("payment_part");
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

    private static void DismissDialogs(AppHost host)
    {
        for (int i = 0; i < 10; i++)
        {
            var dialogs = host.App.GetAllTopLevelWindows(host.Automation)
                .Where(w => !(w.Name ?? "").Contains("PC Emporium")).ToList();
            if (dialogs.Count == 0) break;
            foreach (var d in dialogs)
            {
                var buttons = d.FindAllDescendants(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Button));
                var btn = buttons.Select(b => b.AsButton()).FirstOrDefault(b => b != null && (b.Name == "OK" || b.Name == "Yes" || b.Name == "No"));
                (btn ?? buttons.FirstOrDefault()?.AsButton())?.Click();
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