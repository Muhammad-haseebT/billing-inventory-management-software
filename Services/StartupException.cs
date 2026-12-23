namespace WinFormsApp2.Services
{
    /// <summary>
    /// Startup failure with a message that is safe to show to the user.
    /// NEW-007: Program.cs shows this message; every other exception gets a generic
    /// message with an Error ID, while the full detail goes to the log.
    /// </summary>
    public sealed class StartupException : InvalidOperationException
    {
        public StartupException(string message) : base(message) { }

        public StartupException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
