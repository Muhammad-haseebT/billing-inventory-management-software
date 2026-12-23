using System.Text;

namespace WinFormsApp2.Services
{
    /// <summary>
    /// File logger. Full exception details go to logs\app.log (next to the executable).
    /// Dialogs show a generic message plus the short error id returned by <see cref="Error"/>.
    /// </summary>
    public static class AppLog
    {
        private static readonly object Gate = new();

        public static string LogDirectory => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");

        public static string LogFilePath => Path.Combine(LogDirectory, "app.log");

        /// <summary>Logs an exception and returns a short error id for the dialog.</summary>
        public static string Error(string context, Exception? ex)
        {
            string errorId = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpperInvariant();
            Write("ERROR", errorId, context, ex);
            return errorId;
        }

        public static void Info(string message) => Write("INFO", null, message, null);

        private static void Write(string level, string? errorId, string context, Exception? ex)
        {
            var sb = new StringBuilder();
            sb.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            sb.Append(" [").Append(level).Append(']');
            if (errorId is not null)
                sb.Append(" [ErrorId ").Append(errorId).Append(']');
            sb.Append(' ').Append(context);
            if (ex is not null)
            {
                sb.AppendLine();
                sb.Append(ex.ToString());
            }
            sb.AppendLine();

            try
            {
                lock (Gate)
                {
                    Directory.CreateDirectory(LogDirectory);
                    File.AppendAllText(LogFilePath, sb.ToString());
                }
            }
            catch (Exception logEx)
            {
                // Logging must never crash the app; keep the detail in debugger output.
                System.Diagnostics.Debug.WriteLine($"AppLog write failed: {logEx.Message}");
            }
        }
    }
}
