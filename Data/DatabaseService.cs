using Microsoft.EntityFrameworkCore;

namespace WinFormsApp2.Data
{
    /// <summary>
    /// Provides access to the database throughout the application.
    /// 
    /// Design decision: each call to <see cref="CreateContext"/> returns a NEW
    /// short-lived <see cref="AppDbContext"/> instance. This is the recommended
    /// pattern for WinForms (not web) apps — avoids stale change-tracking state
    /// across unrelated operations that span long periods of time.
    ///
    /// Usage:
    ///   using var ctx = DatabaseService.CreateContext();
    ///   var products = ctx.Products.ToList();
    /// </summary>
    public static class DatabaseService
    {
        private static string? _connectionString;

        /// <summary>
        /// Must be called once at application startup (in Program.cs) before any form is shown.
        /// </summary>
        public static void Initialize(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentNullException(nameof(connectionString));

            _connectionString = connectionString;
        }

        /// <summary>
        /// Creates and returns a new <see cref="AppDbContext"/>.
        /// Callers are responsible for disposing it (use <c>using var ctx = ...</c>).
        /// </summary>
        public static AppDbContext CreateContext()
        {
            if (_connectionString is null)
                throw new InvalidOperationException(
                    "DatabaseService has not been initialized. Call DatabaseService.Initialize() in Program.cs first.");

            DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(_connectionString)
                .Options;

            return new AppDbContext(options);
        }
    }
}
