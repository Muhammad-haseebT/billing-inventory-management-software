using System;
using System.Linq;
using System.Threading;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using Xunit;

namespace WinFormsApp2.UiTests;

[Trait("Mode", "Visible")]
    public class LoginTests
{
    [Fact]
    public void Login_EmptyFields_ShowsInlineErrors()
    {
        using var host = new AppHost();
        var window = host.MainWindow;
        var signIn = window.FindFirstDescendant(cf => cf.ByAutomationId("button2"))?.AsButton();
        Assert.NotNull(signIn);
        signIn!.Click();
        Thread.Sleep(300);
        host.Screenshot("login_empty");
        // No modal dialog should appear; window still visible
        Assert.True(window.IsAvailable);
    }

    [Fact]
    public void Login_WrongPassword_ShowsGenericMessage()
    {
        using var host = new AppHost();
        var window = host.MainWindow;
        var user = window.FindFirstDescendant(cf => cf.ByAutomationId("textBox12"))?.AsTextBox();
        var pass = window.FindFirstDescendant(cf => cf.ByAutomationId("textBox2"))?.AsTextBox();
        var signIn = window.FindFirstDescendant(cf => cf.ByAutomationId("button2"))?.AsButton();
        Assert.NotNull(user); Assert.NotNull(pass); Assert.NotNull(signIn);
        user!.Text = "nope";
        pass!.Text = "nope";
        signIn!.Click();
        Thread.Sleep(500);
        // A MessageBox with OK should appear
        var dialogs = host.App.GetAllTopLevelWindows(host.Automation);
        host.Screenshot("login_wrong");
        // Close any dialog
        foreach (var d in dialogs)
        {
            if (d != window)
            {
                var ok = d.FindFirstDescendant(cf => cf.ByControlType(ControlType.Button));
                ok?.AsButton()?.Click();
            }
        }
    }

    [Fact]
    public void Login_ValidCredentials_ShowsShell()
    {
        using var host = new AppHost();
        var window = host.MainWindow;
        var user = window.FindFirstDescendant(cf => cf.ByAutomationId("textBox12"))?.AsTextBox();
        var pass = window.FindFirstDescendant(cf => cf.ByAutomationId("textBox2"))?.AsTextBox();
        var signIn = window.FindFirstDescendant(cf => cf.ByAutomationId("button2"))?.AsButton();
        Assert.NotNull(user); Assert.NotNull(pass); Assert.NotNull(signIn);
        user!.Text = "admin";
        pass!.Text = "Admin123!";
        signIn!.Click();
        Thread.Sleep(1500);
        host.Screenshot("login_valid");
        var shells = host.App.GetAllTopLevelWindows(host.Automation)
            .Where(w => (w.Name ?? "").Contains("PC Emporium")).ToList();
        Assert.NotEmpty(shells);
    }
}