using Xunit;

namespace WinFormsApp2.Tests;

[CollectionDefinition("database")]
public class DatabaseCollection { }

[Collection("database")]
public class MigrationTests
{
    // Deliberately wrong old data:
    //  Ali      - edited invoice with stale header; payment reduced only customer (1000)
    //  Sara     - payment 700 reduced only customer; two invoices
    //  Bilal    - paid_later 1200 spanning two invoices; allocation oldest first
    //  NegPay   - negative paid_later (manual review)
    //  Overpaid - pays more than the invoice total (manual review)
    //  StaleOver- stale header larger than lines and overpaid (manual review)
    private const string SeedSql = @"
INSERT INTO dbo.customer (cname, sale, credit, recieved) VALUES
 (N'Ali', 3750, 2750, 1000),
 (N'Sara', 1500, 800, 700),
 (N'Bilal', 1900, 300, 1600),
 (N'NegPay', 1000, 500, 200),
 (N'Overpaid', 1000, -500, 1500),
 (N'StaleOver', 2000, -300, 800);

INSERT INTO dbo.invoice (id, customer_name, date, sale, profit, loss, purchase, receive, credit) VALUES
 (1, N'Ali', '2026-01-01', 3750, 0, 0, 0, 0, 3750),
 (2, N'Sara', '2026-01-02', 1000, 0, 0, 0, 0, 1000),
 (3, N'Sara', '2026-01-03', 500, 0, 0, 0, 0, 500),
 (4, N'Bilal', '2026-01-02', 1000, 0, 0, 0, 400, 600),
 (5, N'Bilal', '2026-01-05', 900, 0, 0, 0, 0, 900),
 (6, N'NegPay', '2026-01-06', 1000, 0, 0, 0, 500, 500),
 (7, N'Overpaid', '2026-01-07', 1000, 0, 0, 0, 0, 1000),
 (8, N'StaleOver', '2026-01-08', 2000, 0, 0, 0, 0, 2000);

INSERT INTO dbo.invoicedetail (invoiceid, Pname, Qty, price, discount, tp, cname, cost) VALUES
 (1, N'Mouse', 2, 750, 0, 1500, N'Ali', 450),
 (2, N'Mouse', 1, 1000, 0, 1000, N'Sara', 450),
 (3, N'Mouse', 1, 500, 0, 500, N'Sara', 450),
 (4, N'Mouse', 1, 1000, 0, 1000, N'Bilal', 450),
 (5, N'Mouse', 1, 900, 0, 900, N'Bilal', 450),
 (6, N'Mouse', 1, 1000, 0, 1000, N'NegPay', 450),
 (7, N'Mouse', 1, 1000, 0, 1000, N'Overpaid', 450),
 (8, N'Mouse', 1, 500, 0, 500, N'StaleOver', 450);
";

    private const string SeedManualOnlySql = @"
INSERT INTO dbo.customer (cname, sale, credit, recieved) VALUES
 (N'NegPay', 1000, 500, 200),
 (N'Overpaid', 1000, -500, 1500),
 (N'StaleOver', 2000, -300, 800);

INSERT INTO dbo.invoice (id, customer_name, date, sale, profit, loss, purchase, receive, credit) VALUES
 (6, N'NegPay', '2026-01-06', 1000, 0, 0, 0, 500, 500),
 (7, N'Overpaid', '2026-01-07', 1000, 0, 0, 0, 0, 1000),
 (8, N'StaleOver', '2026-01-08', 2000, 0, 0, 0, 0, 2000);

INSERT INTO dbo.invoicedetail (invoiceid, Pname, Qty, price, discount, tp, cname, cost) VALUES
 (6, N'Mouse', 1, 1000, 0, 1000, N'NegPay', 450),
 (7, N'Mouse', 1, 1000, 0, 1000, N'Overpaid', 450),
 (8, N'Mouse', 1, 500, 0, 500, N'StaleOver', 450);
";

    private static decimal Dec(string sql) => TestDb.Scalar<decimal>(sql);

    [Fact]
    public void Migration001_AddsSchema_BackfillsCost_AndIsIdempotent()
    {
        TestDb.ResetToOldSchema();
        TestDb.Execute(@"
INSERT INTO dbo.product (name, qty, price, retail) VALUES (N'Mouse', 10, 450.00, 750.00);
INSERT INTO dbo.customer (cname, sale, credit, recieved) VALUES (N'Ali', 1500, 1500, 0);
INSERT INTO dbo.invoice (id, customer_name, date, sale, profit, loss, purchase, receive, credit)
 VALUES (1, N'Ali', '2026-01-01', 1500, 0, 0, 0, 0, 1500);
INSERT INTO dbo.invoicedetail (invoiceid, Pname, Qty, price, discount, tp, cname)
 VALUES (1, N'Mouse', 2, 750, 12.5, 1312.50, N'Ali');");

        TestDb.ApplyScript("001_phase1.sql");
        TestDb.ApplyScript("001_phase1.sql"); // idempotent

        Assert.Equal(1, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.schema_version WHERE version = 1"));
        Assert.True(TestDb.TableExists("payment"));
        Assert.True(TestDb.TableExists("payment_allocation"));
        Assert.Equal(450.00m, Dec("SELECT cost FROM dbo.invoicedetail WHERE invoiceid = 1 AND Pname = N'Mouse'"));
        Assert.Equal(1, TestDb.Scalar<int>(@"
SELECT COUNT(*) FROM sys.columns c
JOIN sys.types t ON t.user_type_id = c.user_type_id
WHERE c.object_id = OBJECT_ID(N'dbo.invoicedetail') AND c.name = N'discount'
  AND t.name = N'decimal' AND c.precision = 5 AND c.scale = 2"));
        Assert.Equal(3, TestDb.Scalar<int>(@"
SELECT COUNT(*) FROM sys.indexes
WHERE name IN (N'IX_invoice_customer_name', N'IX_invoice_date', N'IX_invoicedetail_cname')"));
        Assert.Equal(3, TestDb.Scalar<int>(@"
SELECT COUNT(*) FROM sys.check_constraints
WHERE name IN (N'CK_product_qty', N'CK_invoicedetail_qty', N'CK_invoicedetail_discount')"));
        Assert.Equal(12.50m, Dec("SELECT discount FROM dbo.invoicedetail WHERE invoiceid = 1 AND Pname = N'Mouse'"));
    }

    [Fact]
    public void Migration001_StopsAndRollsBack_WhenDiscountOutsideRange()
    {
        TestDb.ResetToOldSchema();
        TestDb.Execute(@"
INSERT INTO dbo.customer (cname, sale, credit, recieved) VALUES (N'Ali', 100, 100, 0);
INSERT INTO dbo.invoice (id, customer_name, date, sale, profit, loss, purchase, receive, credit)
 VALUES (1, N'Ali', '2026-01-01', -50, 0, 0, 0, 0, -50);
INSERT INTO dbo.invoicedetail (invoiceid, Pname, Qty, price, discount, tp, cname)
 VALUES (1, N'Mouse', 1, 100, 150, -50, N'Ali');");

        Assert.ThrowsAny<Exception>(() => TestDb.ApplyScript("001_phase1.sql"));

        Assert.False(TestDb.TableExists("schema_version"));
        Assert.Equal(0, TestDb.Scalar<int>(@"
SELECT COUNT(*) FROM sys.columns
WHERE object_id = OBJECT_ID(N'dbo.invoicedetail') AND name = N'cost'"));
    }

    [Fact]
    public void Reconcile_DryRun_ChangesNothing()
    {
        TestDb.ResetToNewSchema();
        TestDb.Execute(SeedSql);

        string before = TestDb.Snapshot();
        TestDb.ApplyReconcile(apply: false);
        string after = TestDb.Snapshot();

        Assert.Equal(before, after);
        Assert.Equal(0, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.payment"));
    }

    [Fact]
    public void Reconcile_Apply_FixesTotalsAndAllocatesOldestFirst()
    {
        TestDb.ResetToNewSchema();
        TestDb.Execute(SeedSql);

        TestDb.ApplyReconcile(apply: true);

        // Ali: stale header fixed from lines; payment 1000 allocated to invoice 1.
        Assert.Equal(1500m, Dec("SELECT sale FROM dbo.customer WHERE cname = N'Ali'"));
        Assert.Equal(500m, Dec("SELECT credit FROM dbo.customer WHERE cname = N'Ali'"));
        Assert.Equal(1000m, Dec("SELECT recieved FROM dbo.customer WHERE cname = N'Ali'"));
        Assert.Equal(1500m, Dec("SELECT sale FROM dbo.invoice WHERE id = 1"));
        Assert.Equal(900m, Dec("SELECT purchase FROM dbo.invoice WHERE id = 1"));
        Assert.Equal(600m, Dec("SELECT profit FROM dbo.invoice WHERE id = 1"));
        Assert.Equal(1000m, Dec("SELECT receive FROM dbo.invoice WHERE id = 1"));
        Assert.Equal(500m, Dec("SELECT credit FROM dbo.invoice WHERE id = 1"));

        // Sara: payment 700 goes to the oldest invoice first.
        Assert.Equal(1500m, Dec("SELECT sale FROM dbo.customer WHERE cname = N'Sara'"));
        Assert.Equal(800m, Dec("SELECT credit FROM dbo.customer WHERE cname = N'Sara'"));
        Assert.Equal(700m, Dec("SELECT recieved FROM dbo.customer WHERE cname = N'Sara'"));
        Assert.Equal(700m, Dec("SELECT receive FROM dbo.invoice WHERE id = 2"));
        Assert.Equal(300m, Dec("SELECT credit FROM dbo.invoice WHERE id = 2"));
        Assert.Equal(0m, Dec("SELECT receive FROM dbo.invoice WHERE id = 3"));
        Assert.Equal(500m, Dec("SELECT credit FROM dbo.invoice WHERE id = 3"));

        // Bilal: paid_later 1200 spans invoice 4 (600) then invoice 5 (600), oldest first.
        Assert.Equal(1900m, Dec("SELECT sale FROM dbo.customer WHERE cname = N'Bilal'"));
        Assert.Equal(300m, Dec("SELECT credit FROM dbo.customer WHERE cname = N'Bilal'"));
        Assert.Equal(1600m, Dec("SELECT recieved FROM dbo.customer WHERE cname = N'Bilal'"));
        Assert.Equal(1000m, Dec("SELECT receive FROM dbo.invoice WHERE id = 4"));
        Assert.Equal(0m, Dec("SELECT credit FROM dbo.invoice WHERE id = 4"));
        Assert.Equal(600m, Dec("SELECT receive FROM dbo.invoice WHERE id = 5"));
        Assert.Equal(300m, Dec("SELECT credit FROM dbo.invoice WHERE id = 5"));

        // Payments: one migrated payment per corrected customer; allocations sum to payment amount.
        Assert.Equal(3, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.payment WHERE is_migrated = 1"));
        Assert.Equal(1000m, Dec("SELECT amount FROM dbo.payment WHERE cname = N'Ali' AND is_migrated = 1"));
        Assert.Equal(700m, Dec("SELECT amount FROM dbo.payment WHERE cname = N'Sara' AND is_migrated = 1"));
        Assert.Equal(1200m, Dec("SELECT amount FROM dbo.payment WHERE cname = N'Bilal' AND is_migrated = 1"));
        Assert.Equal(2, TestDb.Scalar<int>(@"
SELECT COUNT(*) FROM dbo.payment_allocation pa
JOIN dbo.payment p ON p.id = pa.payment_id
WHERE p.cname = N'Bilal'"));
        Assert.Equal(1200m, Dec(@"
SELECT SUM(pa.amount) FROM dbo.payment_allocation pa
JOIN dbo.payment p ON p.id = pa.payment_id WHERE p.cname = N'Bilal'"));
        Assert.Equal(0, TestDb.Scalar<int>(@"
SELECT COUNT(*) FROM dbo.payment p
WHERE p.cname IN (N'NegPay', N'Overpaid', N'StaleOver')"));

        // MANUAL REVIEW customers are untouched.
        Assert.Equal(1000m, Dec("SELECT sale FROM dbo.customer WHERE cname = N'NegPay'"));
        Assert.Equal(500m, Dec("SELECT credit FROM dbo.customer WHERE cname = N'NegPay'"));
        Assert.Equal(200m, Dec("SELECT recieved FROM dbo.customer WHERE cname = N'NegPay'"));
        Assert.Equal(500m, Dec("SELECT receive FROM dbo.invoice WHERE id = 6"));
        Assert.Equal(1500m, Dec("SELECT recieved FROM dbo.customer WHERE cname = N'Overpaid'"));
        Assert.Equal(-500m, Dec("SELECT credit FROM dbo.customer WHERE cname = N'Overpaid'"));
        Assert.Equal(0m, Dec("SELECT receive FROM dbo.invoice WHERE id = 7"));
        Assert.Equal(2000m, Dec("SELECT sale FROM dbo.invoice WHERE id = 8"));
        Assert.Equal(0m, Dec("SELECT purchase FROM dbo.invoice WHERE id = 8"));
        Assert.Equal(2000m, Dec("SELECT credit FROM dbo.invoice WHERE id = 8"));
    }

    [Fact]
    public void Reconcile_SecondApply_RefusesAndChangesNothing()
    {
        TestDb.ResetToNewSchema();
        TestDb.Execute(SeedSql);
        TestDb.ApplyReconcile(apply: true);

        string afterFirst = TestDb.Snapshot();

        Assert.ThrowsAny<Exception>(() => TestDb.ApplyReconcile(apply: true));
        Assert.Equal(afterFirst, TestDb.Snapshot());

        Assert.ThrowsAny<Exception>(() => TestDb.ApplyReconcile(apply: false));
        Assert.Equal(afterFirst, TestDb.Snapshot());
    }

    [Fact]
    public void Reconcile_ManualReviewCases_AreUntouched()
    {
        TestDb.ResetToNewSchema();
        TestDb.Execute(SeedManualOnlySql);

        string before = TestDb.Snapshot();
        TestDb.ApplyReconcile(apply: true);

        Assert.Equal(before, TestDb.Snapshot());
        Assert.Equal(0, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.payment"));
    }
}
