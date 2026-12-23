using System;
using System.Diagnostics;
using System.IO;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaApp = FlaUI.Core.Application;
using FlaUI.UIA2;

namespace WinFormsApp2.UiTests;

public sealed class AppHost : IDisposable
{
    public FlaApp App { get; }
    public UIA2Automation Automation { get; }
    public Window MainWindow { get; }
    public string ScreenshotDir { get; }

    public AppHost()
    {
        string connStr = Environment.GetEnvironmentVariable("AP_TEST_CONNECTION") ?? string.Empty;
        WinFormsApp2.Testing.TestGuard.RequireTestDatabase(connStr);

        string exe = FindExe();
        string dir = Path.GetDirectoryName(exe)!;

        var psi = new ProcessStartInfo(exe)
        {
            WorkingDirectory = dir,
            UseShellExecute = false
        };
        psi.EnvironmentVariables["ConnectionStrings__DefaultConnection"] = connStr;
        psi.EnvironmentVariables["PCE_UI_AUDIT"] = "1";
        string? dotnetRoot = Environment.GetEnvironmentVariable("DOTNET_ROOT");
        if (!string.IsNullOrWhiteSpace(dotnetRoot))
            psi.EnvironmentVariables["DOTNET_ROOT"] = dotnetRoot;

        App = FlaApp.Launch(psi);
        Automation = new UIA2Automation();
        MainWindow = App.GetMainWindow(Automation, TimeSpan.FromSeconds(15));
        if (MainWindow is null)
            throw new InvalidOperationException("Login window did not appear.");

        ScreenshotDir = Path.Combine(FindProjectRoot(), "ui-audit", "screenshots");
        Directory.CreateDirectory(ScreenshotDir);
    }

    public void Screenshot(string name)
    {
        try
        {
            string path = Path.Combine(ScreenshotDir, name + ".png");
            MainWindow.CaptureToFile(path);
        }
        catch { }
    }

    public void Dispose()
    {
        try { MainWindow?.Close(); } catch { }
        try { App?.Kill(); } catch { }
        try { Automation?.Dispose(); } catch { }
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