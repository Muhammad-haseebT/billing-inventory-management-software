using System;
using System.IO;
using System.Linq;
using System.Threading;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using Xunit;

namespace WinFormsApp2.UiTests;

[Trait("Mode", "Visible")]
    public class EmptyDatabaseTests
{
    [Fact]
    public void EmptyDatabase_AllScreens_NoModal_AndAudit()
    {
        using var host = new AppHost();
        Login(host);
        var shell = host.App.GetAllTopLevelWindows(host.Automation).First(w => (w.Name ?? "").Contains("PC Emporium"));
        string root = FindProjectRoot();
        string auditDir = Path.Combine(root, "ui-audit");
        Directory.CreateDirectory(Path.Combine(auditDir, "screenshots"));
        Directory.CreateDirectory(Path.Combine(auditDir, "maps"));

        string[] screens = { "dashboard", "sell", "invoices", "products", "addproduct", "stock", "ledger", "customerledger", "updateledger" };
        string[] buttons = { "iconButton1", "iconButton4", "iconButton3", "iconButton2", "iconButton5", "iconButton6", "iconButton7", "iconButton9", "iconButton8" };

        for (int i = 0; i < screens.Length; i++)
        {
            var btn = shell.FindFirstDescendant(cf => cf.ByAutomationId(buttons[i]))?.AsButton();
            Assert.NotNull(btn);
            int before = host.App.GetAllTopLevelWindows(host.Automation).Count();
            btn!.Click();
            Thread.Sleep(500);
            int after = host.App.GetAllTopLevelWindows(host.Automation).Count();
            Assert.True(after <= before, $"Modal dialog appeared on {screens[i]}.");

            string[] emptyNames = screens[i] switch
            {
                "dashboard" => new[] { "emptyStateRecent", "emptyStateTop" },
                "products" => new[] { "emptyStateProducts" },
                "invoices" => new[] { "emptyStateInvoices" },
                "ledger" => new[] { "emptyStateLedger" },
                "customerledger" => new[] { "emptyStateCustomers" },
                _ => Array.Empty<string>()
            };
            foreach (var name in emptyNames)
            {
                var es = shell.FindFirstDescendant(cf => cf.ByAutomationId(name));
                if (es != null)
                    Assert.True(es.IsAvailable, $"Empty state {name} not visible.");
            }

            string resultPath = Path.Combine(auditDir, "result.json");
            if (File.Exists(resultPath)) File.Delete(resultPath);
            string cmdPath = Path.Combine(auditDir, "cmd.txt");
            File.WriteAllText(cmdPath, $"audit {screens[i]} 1200x720");
            for (int j = 0; j < 40; j++)
            {
                Thread.Sleep(250);
                if (File.Exists(resultPath)) break;
            }
            host.Screenshot($"empty_{screens[i]}_1200x720");
            Thread.Sleep(200);
        }
    }

    private static string FindProjectRoot()
    {
        string dir = AppContext.BaseDirectory;
        for (int i = 0; i < 8; i++)
        {
            if (File.Exists(Path.Combine(dir, "WinFormsApp2.csproj"))) return dir;
            dir = Path.GetDirectoryName(dir)!;
        }
        return Directory.GetCurrentDirectory();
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