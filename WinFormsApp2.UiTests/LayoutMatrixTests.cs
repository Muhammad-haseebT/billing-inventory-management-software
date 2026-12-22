using System;
using System.IO;
using System.Linq;
using System.Threading;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using Xunit;

namespace WinFormsApp2.UiTests;

[Trait("Mode", "Visible")]
    public class LayoutMatrixTests
{
    [Fact]
    public void LayoutMatrix_Seeded()
    {
        using var host = new AppHost();
        Login(host);
        string root = FindProjectRoot();
        string auditDir = Path.Combine(root, "ui-audit");
        Directory.CreateDirectory(Path.Combine(auditDir, "screenshots"));
        Directory.CreateDirectory(Path.Combine(auditDir, "maps"));

        string[] screens = { "dashboard", "sell", "invoices", "products", "addproduct", "stock", "ledger", "customerledger", "updateledger" };
        (int w, int h)[] sizes = { (1200, 720), (1366, 768), (1920, 1080) };

        foreach (var screen in screens)
        {
            foreach (var size in sizes)
            {
                string resultPath = Path.Combine(auditDir, "result.json");
                if (File.Exists(resultPath)) File.Delete(resultPath);
                string cmdPath = Path.Combine(auditDir, "cmd.txt");
                File.WriteAllText(cmdPath, $"audit {screen} {size.w}x{size.h}");
                // wait for result.json
                for (int i = 0; i < 40; i++)
                {
                    Thread.Sleep(250);
                    if (File.Exists(resultPath)) break;
                }
                host.Screenshot($"layout_{screen}_{size.w}x{size.h}");
                Thread.Sleep(200);
            }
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