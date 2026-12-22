using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using WinFormsApp2.Data;
using WinFormsApp2.Models;
using WinFormsApp2.Services;

namespace WinFormsApp2.Seed;

internal static class Program
{
    static void Main(string[] args)
    {
        bool emptyMode = args != null && args.Any(a => a.Equals("--empty", StringComparison.OrdinalIgnoreCase));
        bool perfMode = args != null && args.Any(a => a.Equals("--perf", StringComparison.OrdinalIgnoreCase));

        string? connStr = Environment.GetEnvironmentVariable("AP_TEST_CONNECTION");
        if (string.IsNullOrWhiteSpace(connStr))
            throw new InvalidOperationException("AP_TEST_CONNECTION is not set.");
        WinFormsApp2.Testing.TestGuard.RequireTestDatabase(connStr);

        DatabaseService.Initialize(connStr);

        // Reset schema.
        DropAllTables(connStr);
        string script = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "CreateDatabase.sql"));
        foreach (string batch in Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase))
        {
            string trimmed = batch.TrimStart();
            if (string.IsNullOrWhiteSpace(trimmed)) continue;
            if (Regex.IsMatch(trimmed, @"^USE\s+", RegexOptions.IgnoreCase)) continue;
            if (Regex.IsMatch(trimmed, @"CREATE\s+DATABASE", RegexOptions.IgnoreCase)) continue;
            using var conn = new SqlConnection(connStr);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = batch;
            cmd.CommandTimeout = 120;
            cmd.ExecuteNonQuery();
        }

        // Seed accounts.
        try { AccountService.Register("admin", "Admin123!"); } catch { }
        if (!emptyMode && !perfMode)
        {
            try { AccountService.Register("cashier", "Cashier123!"); } catch { }
        }

        if (emptyMode)
        {
            // Remove the 3 sample products inserted by CreateDatabase.sql.
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "DELETE FROM dbo.product;";
                cmd.ExecuteNonQuery();
            }
        }
        else if (perfMode)
        {
            BulkSeedPerf(connStr);
        }
        else
        {
            // Seed products.
            var products = new (string name, int qty, decimal cost, decimal retail)[]
            {
                ("Product 01", 2, 10m, 15m),
                ("Product 02", 3, 12m, 18m),
                ("Product 03", 5, 8m, 12m),
                ("Product 04", 0, 9m, 14m),
                ("Product 05", 50, 11m, 17m),
                ("Product 06", 50, 13m, 20m),
                ("Product 07", 50, 7m, 11m),
                ("Product 08", 50, 15m, 22m),
                ("Product 09", 50, 6m, 10m),
                ("Product 10", 50, 14m, 21m),
                ("Product 11", 50, 16m, 24m),
                ("Product 12", 50, 5m, 9m),
                ("Product 13", 50, 18m, 27m),
                ("Product 14", 50, 20m, 30m),
                (new string('L', 70), 50, 25m, 38m),
            };
            foreach (var p in products)
            {
                try { ProductService.AddProduct(p.name, p.qty, p.cost, p.retail); } catch { }
            }

            // Seed customers by creating invoices.
            string[] customers = new[]
            {
                "Customer 01",
                "Customer 02",
                "Customer 03",
                "Customer 04",
                "Customer 05",
                new string('C', 60)
            };

            for (int i = 0; i < 12; i++)
            {
                var cust = customers[i % customers.Length];
                var line = new SaleLineInput
                {
                    ProductName = products[i % 5 == 3 ? 4 : i % 5].name,
                    Qty = 1,
                    UnitPrice = products[i % 5 == 3 ? 4 : i % 5].retail,
                    DiscountPercent = 0m
                };
                try
                {
                    SaleService.CreateSale(cust, new[] { line }, i % 3 == 0 ? line.UnitPrice * 0.5m : 0m);
                }
                catch { }
            }

            // Partial payments for first 3 customers.
            for (int i = 0; i < 3; i++)
            {
                try { PaymentService.RecordPayment(customers[i], 5m); } catch { }
            }
        }

        // Write test accounts file.
        string auditDir = Path.Combine(GetProjectRoot(), "ui-audit");
        Directory.CreateDirectory(auditDir);
        File.WriteAllText(Path.Combine(auditDir, "TEST_ACCOUNTS.txt"),
            (emptyMode || perfMode) ? "admin / Admin123!\n" : "admin / Admin123!\ncashier / Cashier123!\n");

        Console.WriteLine("Seed complete.");
    }

    static void BulkSeedPerf(string connStr)
    {
        const int productCount = 5000;
        const int customerCount = 100;
        const int invoiceCount = 5000;

        using var conn = new SqlConnection(connStr);
        conn.Open();

        // Products in chunks of 1000.
        for (int start = 1; start <= productCount; start += 1000)
        {
            int end = Math.Min(start + 999, productCount);
            var sb = new StringBuilder("INSERT INTO dbo.product (name, qty, price, retail) VALUES ");
            for (int i = start; i <= end; i++)
            {
                if (i > start) sb.Append(',');
                sb.Append($"(N'Perf Product {i:D5}', 50, 10.00, 15.00)");
            }
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.CommandTimeout = 120;
            cmd.ExecuteNonQuery();
        }

        // Customers.
        var csb = new StringBuilder("INSERT INTO dbo.customer (cname, credit, recieved, sale) VALUES ");
        for (int i = 1; i <= customerCount; i++)
        {
            if (i > 1) csb.Append(',');
            csb.Append($"(N'Perf Customer {i:D3}', 0, 0, 0)");
        }
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = csb.ToString();
            cmd.CommandTimeout = 120;
            cmd.ExecuteNonQuery();
        }

        // Invoices and details in chunks.
        for (int start = 1; start <= invoiceCount; start += 1000)
        {
            int end = Math.Min(start + 999, invoiceCount);
            var isb = new StringBuilder("INSERT INTO dbo.invoice (id, customer_name, date, sale, profit, loss, purchase, receive, credit) VALUES ");
            var dsb = new StringBuilder("INSERT INTO dbo.invoicedetail (invoiceid, Pname, Qty, price, discount, tp, cname, cost) VALUES ");
            bool firstI = true, firstD = true;
            for (int i = start; i <= end; i++)
            {
                int custNo = ((i - 1) % customerCount) + 1;
                string cust = $"Perf Customer {custNo:D3}";
                if (!firstI) isb.Append(',');
                firstI = false;
                isb.Append($"({100000 + i}, N'{cust}', GETDATE(), 15.00, 5.00, 0, 10.00, 0, 0)");

                if (!firstD) dsb.Append(',');
                firstD = false;
                dsb.Append($"({100000 + i}, N'Perf Product 00001', 1, 15.00, 0, 15.00, N'{cust}', 10.00)");
            }
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = isb.ToString();
                cmd.CommandTimeout = 120;
                cmd.ExecuteNonQuery();
            }
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = dsb.ToString();
                cmd.CommandTimeout = 120;
                cmd.ExecuteNonQuery();
            }
        }

        Console.WriteLine($"Perf seed complete: {productCount} products, {customerCount} customers, {invoiceCount} invoices.");
    }

    static void DropAllTables(string connStr)
    {
        string sql = @"
IF OBJECT_ID(N'dbo.payment_allocation', N'U') IS NOT NULL DROP TABLE dbo.payment_allocation;
IF OBJECT_ID(N'dbo.payment', N'U') IS NOT NULL DROP TABLE dbo.payment;
IF OBJECT_ID(N'dbo.invoicedetail', N'U') IS NOT NULL DROP TABLE dbo.invoicedetail;
IF OBJECT_ID(N'dbo.invoice', N'U') IS NOT NULL DROP TABLE dbo.invoice;
IF OBJECT_ID(N'dbo.customer', N'U') IS NOT NULL DROP TABLE dbo.customer;
IF OBJECT_ID(N'dbo.product', N'U') IS NOT NULL DROP TABLE dbo.product;
IF OBJECT_ID(N'dbo.accounts', N'U') IS NOT NULL DROP TABLE dbo.accounts;
IF OBJECT_ID(N'dbo.schema_version', N'U') IS NOT NULL DROP TABLE dbo.schema_version;";
        using var conn = new SqlConnection(connStr);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.CommandTimeout = 120;
        cmd.ExecuteNonQuery();
    }

    static string GetProjectRoot()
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