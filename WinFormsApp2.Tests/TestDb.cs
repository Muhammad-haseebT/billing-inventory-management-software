using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using WinFormsApp2.Data;

namespace WinFormsApp2.Tests;

/// <summary>
/// Test database helper. Reads AP_TEST_CONNECTION and refuses every database
/// name other than AP_Project_Test. Never touches AP_Project.
/// </summary>
public static class TestDb
{
    public const string AllowedDatabase = "AP_Project_Test";
    private static string? _connectionString;

    public static string ConnectionString
    {
        get
        {
            if (_connectionString is not null) return _connectionString;

            string? value = Environment.GetEnvironmentVariable("AP_TEST_CONNECTION");
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException(
                    "AP_TEST_CONNECTION is not set. Tests run only against AP_Project_Test.");

            var builder = new SqlConnectionStringBuilder(value);
            if (!string.Equals(builder.InitialCatalog, AllowedDatabase, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    $"Refusing to use database '{builder.InitialCatalog}'. Tests run only against {AllowedDatabase}.");

            _connectionString = builder.ConnectionString;
            return _connectionString;
        }
    }

    public static void InitializeApp() => DatabaseService.Initialize(ConnectionString);

    private static string SqlPath(string relative) =>
        Path.Combine(AppContext.BaseDirectory, "sql", relative);

    public static void Execute(string sql, int timeoutSeconds = 120)
    {
        using SqlConnection conn = Open();
        using SqlCommand cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.CommandTimeout = timeoutSeconds;
        cmd.ExecuteNonQuery();
    }

    public static T Scalar<T>(string sql)
    {
        using SqlConnection conn = Open();
        using SqlCommand cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.CommandTimeout = 120;
        object? value = cmd.ExecuteScalar();
        if (value is null || value is DBNull)
            throw new InvalidOperationException("Query returned NULL or no row.");
        return (T)Convert.ChangeType(value, typeof(T));
    }

    /// <summary>Drops all app tables and recreates the pre-Phase-1 schema in AP_Project_Test.</summary>
    public static void ResetToOldSchema()
    {
        Execute(@"
IF OBJECT_ID(N'dbo.payment_allocation', N'U') IS NOT NULL DROP TABLE dbo.payment_allocation;
IF OBJECT_ID(N'dbo.payment', N'U') IS NOT NULL DROP TABLE dbo.payment;
IF OBJECT_ID(N'dbo.invoicedetail', N'U') IS NOT NULL DROP TABLE dbo.invoicedetail;
IF OBJECT_ID(N'dbo.invoice', N'U') IS NOT NULL DROP TABLE dbo.invoice;
IF OBJECT_ID(N'dbo.customer', N'U') IS NOT NULL DROP TABLE dbo.customer;
IF OBJECT_ID(N'dbo.product', N'U') IS NOT NULL DROP TABLE dbo.product;
IF OBJECT_ID(N'dbo.accounts', N'U') IS NOT NULL DROP TABLE dbo.accounts;
IF OBJECT_ID(N'dbo.schema_version', N'U') IS NOT NULL DROP TABLE dbo.schema_version;");

        string schema = File.ReadAllText(SqlPath("old_schema.sql"));
        foreach (string batch in SplitBatches(schema))
            Execute(batch);
    }

    /// <summary>Old schema + migrations\001_phase1.sql. Also initializes DatabaseService.</summary>
    public static void ResetToNewSchema()
    {
        ResetToOldSchema();
        ApplyScript("001_phase1.sql");
        InitializeApp();
    }

    public static void ApplyScript(string fileName, string? replace = null, string? with = null)
    {
        string sql = File.ReadAllText(SqlPath(Path.Combine("migrations", fileName)));
        if (replace is not null)
            sql = sql.Replace(replace, with ?? string.Empty);
        Execute(sql);
    }

    public static void ApplyReconcile(bool apply) =>
        ApplyScript(
            "002_reconcile.sql",
            "DECLARE @Apply BIT = 0;",
            apply ? "DECLARE @Apply BIT = 1;" : "DECLARE @Apply BIT = 0;");

    public static bool TableExists(string tableName) =>
        Scalar<int>($"SELECT COUNT(*) FROM sys.tables WHERE name = N'{tableName}'") > 0;

    /// <summary>Full snapshot of the data rows that migrations may change.</summary>
    public static string Snapshot()
    {
        var sb = new StringBuilder();
        AppendRows(sb, "customer",
            "SELECT cname, sale, credit, recieved FROM dbo.customer ORDER BY cname");
        AppendRows(sb, "invoice",
            "SELECT id, customer_name, sale, purchase, profit, receive, credit FROM dbo.invoice ORDER BY id");
        AppendRows(sb, "invoicedetail",
            "SELECT invoiceid, Pname, Qty, price, discount, tp, cname, cost FROM dbo.invoicedetail ORDER BY invoiceid, Pname");
        AppendRows(sb, "payment", "SELECT COUNT(*) FROM dbo.payment");
        AppendRows(sb, "payment_allocation", "SELECT COUNT(*) FROM dbo.payment_allocation");
        return sb.ToString();
    }

    private static void AppendRows(StringBuilder sb, string label, string sql)
    {
        using SqlConnection conn = Open();
        using SqlCommand cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.CommandTimeout = 120;
        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            sb.Append(label).Append('|');
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (i > 0) sb.Append('|');
                object value = reader.GetValue(i);
                sb.Append(Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture));
            }
            sb.AppendLine();
        }
    }

    private static SqlConnection Open()
    {
        var conn = new SqlConnection(ConnectionString);
        conn.Open();
        return conn;
    }

    private static IEnumerable<string> SplitBatches(string sql) =>
        Regex.Split(sql, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)
             .Where(b => !string.IsNullOrWhiteSpace(b));
}
