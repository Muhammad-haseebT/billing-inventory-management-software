using Microsoft.Extensions.Configuration;
using WinFormsApp2.Data;

namespace WinFormsApp2
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // ── Global error handlers ────────────────────────────────────────
            // Catches unhandled exceptions on the UI thread and shows a friendly dialog
            // instead of the default Windows crash report.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
            {
                MessageBox.Show(
                    e.Exception.Message,
                    "Unhandled Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            };

            // Catches unhandled exceptions on background threads (last-resort logging).
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                string msg = e.ExceptionObject is Exception ex
                    ? ex.Message
                    : e.ExceptionObject?.ToString() ?? "Unknown error";

                MessageBox.Show(
                    $"A fatal error occurred:\n{msg}",
                    "Fatal Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            };

            // ── Configuration ────────────────────────────────────────────────
            // Load connection string from appsettings.json (copied to output dir)
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .Build();

            string connectionString = config.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' not found in appsettings.json.");

            // Initialize the database service once for the whole application lifetime
            DatabaseService.Initialize(connectionString);

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}