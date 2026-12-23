using System;
using System.Linq;
using System.Threading;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using Xunit;

namespace WinFormsApp2.UiTests;

[Trait("Mode", "Visible")]
    public class NavigationTests
{
    [Fact]
    public void Navigation_AllSidebarItems_ChangePageTitle()
    {
        using var host = new AppHost();
        Login(host);
        var shell = host.App.GetAllTopLevelWindows(host.Automation).First(w => (w.Name ?? "").Contains("PC Emporium"));
        string[] buttons = { "iconButton1", "iconButton4", "iconButton3", "iconButton2", "iconButton5", "iconButton6", "iconButton7", "iconButton9", "iconButton8" };
        foreach (var id in buttons)
        {
            var btn = shell.FindFirstDescendant(cf => cf.ByAutomationId(id))?.AsButton();
            Assert.NotNull(btn);
            btn!.Click();
            Thread.Sleep(300);
            var title = shell.FindFirstDescendant(cf => cf.ByAutomationId("labelPageTitle"))?.AsLabel();
            Assert.NotNull(title);
            Assert.False(string.IsNullOrWhiteSpace(title!.Text));
            host.Screenshot("nav_" + id);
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