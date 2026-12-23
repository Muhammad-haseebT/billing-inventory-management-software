using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.UIA2;
using Xunit;

namespace WinFormsApp2.UiTests;

[Trait("Mode", "Visible")]
    public class PerformanceTests
{
    private const int Runs = 5;
    private static readonly string ConnStr = Environment.GetEnvironmentVariable("AP_TEST_CONNECTION") ?? string.Empty;

    [Fact]
    public void Performance_Budgets()
    {
        var results = new List<PerfResult>();

        results.Add(Measure("AppStart_LoginVisible", 2.5, () =>
        {
            using var session = Launch();
            return session.LoginVisibleMs / 1000.0;
        }));

        results.Add(Measure("LoginClick_ShellVisible", 2.0, () =>
        {
            using var session = Launch();
            return session.LoginToShellMs / 1000.0;
        }));

        string[] buttons = { "iconButton1", "iconButton4", "iconButton3", "iconButton2", "iconButton5", "iconButton6", "iconButton7", "iconButton9", "iconButton8" };
        string[] names = { "Dashboard", "Sell", "Invoices", "Products", "AddProduct", "Stock", "Ledger", "CustomerLedger", "UpdateLedger" };
        for (int i = 0; i < buttons.Length; i++)
        {
            int idx = i;
            results.Add(Measure($"ScreenSwitch_{names[idx]}", 0.4, () =>
            {
                using var session = LaunchAndLogin();
                return session.SwitchScreenMs(buttons[idx]) / 1000.0;
            }));
        }

        results.Add(Measure("Products_Load_5000", 1.5, () =>
        {
            using var session = LaunchAndLogin();
            return session.ProductsLoadMs / 1000.0;
        }));

        results.Add(Measure("Products_SearchKeystroke_5000", 0.6, () =>
        {
            using var session = LaunchAndLogin();
            return session.ProductsSearchMs / 1000.0;
        }));

        results.Add(Measure("Invoices_Load_5000", 1.5, () =>
        {
            using var session = LaunchAndLogin();
            return session.InvoicesLoadMs / 1000.0;
        }));

        string root = FindProjectRoot();
        string path = Path.Combine(root, "ui-audit", "perf.json");
        Directory.CreateDirectory(Path.Combine(root, "ui-audit"));
        File.WriteAllText(path, JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true }));
    }

    private static PerfResult Measure(string name, double budget, Func<double> run)
    {
        var runs = new List<double>();
        for (int i = 0; i < Runs; i++)
        {
            try { runs.Add(run()); }
            catch { runs.Add(double.NaN); }
            Thread.Sleep(500);
        }
        var valid = runs.Where(r => !double.IsNaN(r)).ToList();
        double median = valid.Count == 0 ? double.NaN : valid.OrderBy(r => r).Skip(valid.Count / 2).First();
        double worst = valid.Count == 0 ? double.NaN : valid.Max();
        return new PerfResult
        {
            Name = name,
            BudgetSeconds = budget,
            RunsSeconds = runs,
            MedianSeconds = median,
            WorstSeconds = worst,
            Pass = !double.IsNaN(median) && median <= budget
        };
    }

    private static LaunchSession Launch()
    {
        string exe = FindExe();
        string dir = Path.GetDirectoryName(exe)!;
        var psi = new ProcessStartInfo(exe) { WorkingDirectory = dir, UseShellExecute = false };
        psi.EnvironmentVariables["ConnectionStrings__DefaultConnection"] = ConnStr;
        string? dotnetRoot = Environment.GetEnvironmentVariable("DOTNET_ROOT");
        if (!string.IsNullOrWhiteSpace(dotnetRoot)) psi.EnvironmentVariables["DOTNET_ROOT"] = dotnetRoot;

        var sw = Stopwatch.StartNew();
        var app = FlaUI.Core.Application.Launch(psi);
        var automation = new UIA2Automation();
        var window = app.GetMainWindow(automation, TimeSpan.FromSeconds(20));
        long loginVisibleMs = sw.ElapsedMilliseconds;

        return new LaunchSession(app, automation, window, loginVisibleMs);
    }

    private static LaunchSession LaunchAndLogin()
    {
        var session = Launch();
        var window = session.MainWindow;
        var user = window.FindFirstDescendant(cf => cf.ByAutomationId("textBox12"))?.AsTextBox();
        var pass = window.FindFirstDescendant(cf => cf.ByAutomationId("textBox2"))?.AsTextBox();
        var signIn = window.FindFirstDescendant(cf => cf.ByAutomationId("button2"))?.AsButton();
        user!.Text = "admin";
        pass!.Text = "Admin123!";

        var sw = Stopwatch.StartNew();
        signIn!.Click();
        var shell = WaitForShell(session.App, session.Automation, TimeSpan.FromSeconds(20));
        session.Shell = shell;
        session.LoginToShellMs = sw.ElapsedMilliseconds;
        Thread.Sleep(1000);
        return session;
    }

    private static Window WaitForShell(FlaUI.Core.Application app, UIA2Automation automation, TimeSpan timeout)
    {
        var end = DateTime.UtcNow + timeout;
        while (DateTime.UtcNow < end)
        {
            var shells = app.GetAllTopLevelWindows(automation)
                .Where(w => (w.Name ?? "").Contains("PC Emporium")).ToList();
            if (shells.Count() > 0) return shells[0];
            Thread.Sleep(100);
        }
        throw new TimeoutException("Shell did not appear.");
    }

    private class LaunchSession : IDisposable
    {
        public FlaUI.Core.Application App { get; }
        public UIA2Automation Automation { get; }
        public Window MainWindow { get; }
        public Window? Shell { get; set; }
        public long LoginVisibleMs { get; }
        public long LoginToShellMs { get; set; }
        public long SwitchScreenMs(string buttonId)
        {
            var shell = Shell!;
            var btn = shell.FindFirstDescendant(cf => cf.ByAutomationId(buttonId))?.AsButton();
            var title = shell.FindFirstDescendant(cf => cf.ByAutomationId("labelPageTitle"))?.AsLabel();
            string before = title?.Text ?? string.Empty;
            var sw = Stopwatch.StartNew();
            btn!.Click();
            var end = DateTime.UtcNow + TimeSpan.FromSeconds(5);
            while (DateTime.UtcNow < end)
            {
                string now = shell.FindFirstDescendant(cf => cf.ByAutomationId("labelPageTitle"))?.AsLabel()?.Text ?? string.Empty;
                if (!string.Equals(now, before, StringComparison.Ordinal)) break;
                Thread.Sleep(50);
            }
            return sw.ElapsedMilliseconds;
        }

        public long ProductsLoadMs
        {
            get
            {
                var shell = Shell!;
                var btn = shell.FindFirstDescendant(cf => cf.ByAutomationId("iconButton2"))?.AsButton();
                btn!.Click();
                var sw = Stopwatch.StartNew();
                var end = DateTime.UtcNow + TimeSpan.FromSeconds(10);
                while (DateTime.UtcNow < end)
                {
                    var grid = shell.FindFirstDescendant(cf => cf.ByAutomationId("dataGridView1"));
                    if (grid != null && grid.FindAllDescendants(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.DataItem)).Count() > 0)
                        break;
                    Thread.Sleep(50);
                }
                return sw.ElapsedMilliseconds;
            }
        }

        public long ProductsSearchMs
        {
            get
            {
                var shell = Shell!;
                // ensure products screen
                var btn = shell.FindFirstDescendant(cf => cf.ByAutomationId("iconButton2"))?.AsButton();
                btn!.Click();
                Thread.Sleep(1500);
                var box = shell.FindFirstDescendant(cf => cf.ByAutomationId("textBox1"))?.AsTextBox();
                var grid = shell.FindFirstDescendant(cf => cf.ByAutomationId("dataGridView1"));
                int before = grid?.FindAllDescendants(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.DataItem)).Count() ?? 0;
                var sw = Stopwatch.StartNew();
                if (box != null) box.Text = "z";
                var end = DateTime.UtcNow + TimeSpan.FromSeconds(5);
                while (DateTime.UtcNow < end)
                {
                    int now = grid?.FindAllDescendants(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.DataItem)).Count() ?? 0;
                    if (now != before) break;
                    Thread.Sleep(50);
                }
                return sw.ElapsedMilliseconds;
            }
        }

        public long InvoicesLoadMs
        {
            get
            {
                var shell = Shell!;
                var btn = shell.FindFirstDescendant(cf => cf.ByAutomationId("iconButton3"))?.AsButton();
                btn!.Click();
                var sw = Stopwatch.StartNew();
                var end = DateTime.UtcNow + TimeSpan.FromSeconds(10);
                while (DateTime.UtcNow < end)
                {
                    var grid = shell.FindFirstDescendant(cf => cf.ByAutomationId("dataGridView1"));
                    if (grid != null && grid.FindAllDescendants(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.DataItem)).Count() > 0)
                        break;
                    Thread.Sleep(50);
                }
                return sw.ElapsedMilliseconds;
            }
        }

        public LaunchSession(FlaUI.Core.Application app, UIA2Automation automation, Window mainWindow, long loginVisibleMs)
        {
            App = app;
            Automation = automation;
            MainWindow = mainWindow;
            LoginVisibleMs = loginVisibleMs;
        }

        public void Dispose()
        {
            try { Shell?.Close(); } catch { }
            try { MainWindow?.Close(); } catch { }
            try { App?.Kill(); } catch { }
            try { Automation?.Dispose(); } catch { }
        }
    }

    private class PerfResult
    {
        public string Name { get; set; } = string.Empty;
        public double BudgetSeconds { get; set; }
        public List<double> RunsSeconds { get; set; } = new();
        public double MedianSeconds { get; set; }
        public double WorstSeconds { get; set; }
        public bool Pass { get; set; }
    }

    private static string FindExe()
    {
        string root = FindProjectRoot();
        string candidate = Path.Combine(root, "bin", "Debug", "net8.0-windows", "WinFormsApp2.exe");
        if (File.Exists(candidate)) return candidate;
        throw new FileNotFoundException("WinFormsApp2.exe not found. Build Debug first.");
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
}