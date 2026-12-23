using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Services;

namespace WinFormsApp2.Data
{
    /// <summary>
    /// Startup check: the app needs the Phase 1 schema (schema_version table).
    /// </summary>
    public static class SchemaCheck
    {
        public const string MigrationHint = @"Run migrations\001_phase1.sql";

        /// <summary>
        /// Throws <see cref="StartupException"/> with a clear, user-facing
        /// message when the database cannot be reached or the schema is too old.
        /// </summary>
        public static void EnsureSchemaVersion()
        {
            using var ctx = DatabaseService.CreateContext();

            bool hasSchemaVersion;
            try
            {
                hasSchemaVersion = ctx.Database
                    .SqlQueryRaw<int>(
                        "SELECT COUNT(*) AS Value FROM sys.tables " +
                        "WHERE name = N'schema_version' AND schema_id = SCHEMA_ID(N'dbo')")
                    .Single() > 0;
            }
            catch (Exception ex)
            {
                throw new StartupException(
                    "Cannot connect to the database. Please check your connection settings.", ex);
            }

            if (!hasSchemaVersion)
            {
                throw new StartupException(
                    $"The database schema is not up to date. {MigrationHint} against the database, then start the app again.");
            }
        }
    }
}
