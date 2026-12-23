using System;
using System.Linq;
using System.Threading;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using Xunit;

namespace WinFormsApp2.UiTests;

[Trait("Mode", "Visible")]
    public class LifecycleTests
{
    [Fact]
    public void Lifecycle_LogoutThenLogin_Again()
    {
        using var host = new AppHost();
        Login(host);
        var shell = host.App.GetAllTopLevelWindows(host.Automation).First(w => (w.Name ?? "").Contains("PC Emporium"));
        shell.FindFirstDescendant(cf => cf.ByAutomationId("iconButton10"))?.AsButton()?.Click();
        Thread.Sleep(1000);
        // login form should be visible again
        var login = host.App.GetAllTopLevelWindows(host.Automation).FirstOrDefault(w => (w.Name ?? "").Contains("Login"));
        Assert.NotNull(login);
        host.Screenshot("lifecycle_logout");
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