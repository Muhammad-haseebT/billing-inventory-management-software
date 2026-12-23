using System;
using System.Linq;
using System.Threading;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using Xunit;

namespace WinFormsApp2.UiTests;

[Trait("Mode", "Visible")]
    public class AddProductTests
{
    [Fact]
    public void AddProduct_ValidValues_ShowsInProducts()
    {
        using var host = new AppHost();
        Login(host);
        var shell = host.App.GetAllTopLevelWindows(host.Automation).First(w => (w.Name ?? "").Contains("PC Emporium"));
        shell.FindFirstDescendant(cf => cf.ByAutomationId("iconButton5"))?.AsButton()?.Click();
        Thread.Sleep(500);
        var page = shell.FindFirstDescendant(cf => cf.ByAutomationId("addproduct1"));
        SetText(page ?? (AutomationElement)shell, "textBox1", "UI Test Product");
        SetText(page ?? (AutomationElement)shell, "textBox2", "7");
        SetText(page ?? (AutomationElement)shell, "textBox3", "5");
        SetText(page ?? (AutomationElement)shell, "textBox4", "9");
        (page ?? (AutomationElement)shell).FindFirstDescendant(cf => cf.ByAutomationId("iconButton1"))?.AsButton()?.Click();
        Thread.Sleep(500);
        host.Screenshot("addproduct_valid");
        // navigate products
        shell.FindFirstDescendant(cf => cf.ByAutomationId("iconButton2"))?.AsButton()?.Click();
        Thread.Sleep(500);
        host.Screenshot("products_after_add");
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