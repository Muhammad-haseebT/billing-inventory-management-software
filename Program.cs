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
                    ?? throw new InvalidOperationException(
                        "Connection string 'DefaultConnection' not found. Set the environment variable " +
                        "ConnectionStrings__DefaultConnection or add appsettings.json.");

                // Initialize the database service once for the whole application lifetime
                DatabaseService.Initialize(connectionString);

                // Refuse to start on an old schema (BUG: schema drift guard).
                SchemaCheck.EnsureSchemaVersion();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Cannot connect to the database. Please check your connection settings.",
                    "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
