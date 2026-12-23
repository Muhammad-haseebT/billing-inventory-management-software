using Microsoft.Data.SqlClient;

namespace WinFormsApp2.Testing
{
    /// <summary>
    /// Refuses every database except AP_Project_Test. Used by seed, tests, and audit harness.
    /// </summary>
    public static class TestGuard
    {
        public const string AllowedDatabase = "AP_Project_Test";

        public static void RequireTestDatabase(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string is empty.", nameof(connectionString));

            SqlConnectionStringBuilder builder;
            try
            {
                builder = new SqlConnectionStringBuilder(connectionString);
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Connection string is not valid.", nameof(connectionString), ex);
            }

            if (!string.Equals(builder.InitialCatalog, AllowedDatabase, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    $"Refusing to use database '{builder.InitialCatalog}'. Only {AllowedDatabase} is allowed.");
        }
    }
}