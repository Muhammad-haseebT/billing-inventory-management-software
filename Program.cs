using Microsoft.Extensions.Configuration;
using WinFormsApp2.Data;
using WinFormsApp2.Services;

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
            // Full details go to logs\app.log; dialogs show a generic message + error id.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
            {
                string errorId = AppLog.Error("Unhandled UI thread error", e.Exception);
                MessageBox.Show(
                    $"An unexpected error occurred.\n\nError ID: {errorId}",
                    "Unhandled Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            };

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                var ex = e.ExceptionObject as Exception;
                string errorId = AppLog.Error("Unhandled background thread error", ex);
                MessageBox.Show(
                    $"A fatal error occurred.\n\nError ID: {errorId}",
                    "Fatal Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            };

            // ── Configuration ────────────────────────────────────────────────
            // Environment variable ConnectionStrings__DefaultConnection wins over
            // appsettings.json (sources added later override earlier ones).
            try
            {
                IConfiguration config = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
                    .AddEnvironmentVariables()
                    .Build();

                string connectionString = config.GetConnectionString("DefaultConnection")
                    ?? throw new StartupException(
                        "Connection string 'DefaultConnection' not found. Set the environment variable " +
                        "ConnectionStrings__DefaultConnection or add appsettings.json.");

                // In audit mode, refuse anything but the test database.
#if DEBUG
                if (Environment.GetEnvironmentVariable("PCE_UI_AUDIT") == "1")
                    WinFormsApp2.Testing.TestGuard.RequireTestDatabase(connectionString);
#endif

                // Initialize the database service once for the whole application lifetime
                DatabaseService.Initialize(connectionString);

                // Refuse to start on an old schema.
                SchemaCheck.EnsureSchemaVersion();
            }
            catch (StartupException ex)
            {
                // Expected startup messages (missing config, old schema, DB down) are safe to show.
                if (ex.InnerException is not null)
                    AppLog.Error("Startup database or schema check failed", ex);
                MessageBox.Show(ex.Message, "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Startup failed", ex);
                MessageBox.Show(
                    $"The application could not start.\n\nError ID: {errorId}",
                    "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
