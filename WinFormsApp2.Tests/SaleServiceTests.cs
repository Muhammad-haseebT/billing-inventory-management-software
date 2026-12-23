using WinFormsApp2.Services;
using Xunit;

namespace WinFormsApp2.Tests;

[Collection("database")]
public class SaleServiceTests
{
    private static decimal Dec(string sql) => TestDb.Scalar<decimal>(sql);

    private static void SeedProduct(string name, int qty, string cost, string retail) =>
        TestDb.Execute(
            $"INSERT INTO dbo.product (name, qty, price, retail) VALUES (N'{name}', {qty}, {cost}, {retail});");

    private static SaleLineInput Line(string product, int qty, decimal price, decimal discount = 0m) =>
        new() { ProductName = product, Qty = qty, UnitPrice = price, DiscountPercent = discount };

    [Fact]
    public void CreateSale_Normal_SavesStockHeaderLinesCustomer_AndPathAfterCommit()
    {
        TestDb.ResetToNewSchema();
        SeedProduct("Mouse", 10, "450.00", "750.00");

        var lines = new List<SaleLineInput> { Line("Mouse", 2, 750m, 10m) };
        SaleResult result = SaleService.CreateSale("Ali", lines, 350m);

        Assert.Equal(1, result.InvoiceId);
        Assert.Equal(1350m, result.Sale);
        Assert.Equal(900m, result.Purchase);
        Assert.Equal(450m, result.Profit);
        Assert.Equal(350m, result.Received);
        Assert.Equal(1000m, result.Credit);

        Assert.Equal(8, TestDb.Scalar<int>("SELECT qty FROM dbo.product WHERE name = N'Mouse'"));
        Assert.Equal(1350m, Dec("SELECT sale FROM dbo.invoice WHERE id = 1"));
        Assert.Equal(900m, Dec("SELECT purchase FROM dbo.invoice WHERE id = 1"));
        Assert.Equal(450m, Dec("SELECT profit FROM dbo.invoice WHERE id = 1"));
        Assert.Equal(350m, Dec("SELECT receive FROM dbo.invoice WHERE id = 1"));
        Assert.Equal(1000m, Dec("SELECT credit FROM dbo.invoice WHERE id = 1"));
        // invoice_path is not written by CreateSale; it is saved after the PDF.
        Assert.Equal(1, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.invoice WHERE id = 1 AND invoice_path IS NULL"));

        Assert.Equal(2, TestDb.Scalar<int>("SELECT Qty FROM dbo.invoicedetail WHERE invoiceid = 1 AND Pname = N'Mouse'"));
        Assert.Equal(750m, Dec("SELECT price FROM dbo.invoicedetail WHERE invoiceid = 1 AND Pname = N'Mouse'"));
        Assert.Equal(10m, Dec("SELECT discount FROM dbo.invoicedetail WHERE invoiceid = 1 AND Pname = N'Mouse'"));
        Assert.Equal(1350m, Dec("SELECT tp FROM dbo.invoicedetail WHERE invoiceid = 1 AND Pname = N'Mouse'"));
        Assert.Equal(450m, Dec("SELECT cost FROM dbo.invoicedetail WHERE invoiceid = 1 AND Pname = N'Mouse'"));

        Assert.Equal(1350m, Dec("SELECT sale FROM dbo.customer WHERE cname = N'Ali'"));
        Assert.Equal(1000m, Dec("SELECT credit FROM dbo.customer WHERE cname = N'Ali'"));
        Assert.Equal(350m, Dec("SELECT recieved FROM dbo.customer WHERE cname = N'Ali'"));

        SaleService.SaveInvoicePath(result.InvoiceId, result.InvoicePath);
        string escaped = result.InvoicePath.Replace("'", "''");
        Assert.Equal(1, TestDb.Scalar<int>(
            $"SELECT COUNT(*) FROM dbo.invoice WHERE id = 1 AND invoice_path = N'{escaped}'"));
    }

    [Fact]
    public void CreateSale_LineInsertFailure_RollsBackEverything()
    {
        TestDb.ResetToNewSchema();
        SeedProduct("Mouse", 10, "450.00", "750.00");
        TestDb.Execute(@"
CREATE TRIGGER trg_test_fail_line ON dbo.invoicedetail AFTER INSERT AS
BEGIN
    IF EXISTS (SELECT 1 FROM inserted WHERE cname = N'LineFail')
        THROW 51020, N'Injected line failure', 1;
END");
        try
        {
            var lines = new List<SaleLineInput> { Line("Mouse", 2, 750m) };
            Assert.ThrowsAny<Exception>(() => SaleService.CreateSale("LineFail", lines, 0m));

            Assert.Equal(10, TestDb.Scalar<int>("SELECT qty FROM dbo.product WHERE name = N'Mouse'"));
            Assert.Equal(0, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.customer"));
            Assert.Equal(0, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.invoice"));
            Assert.Equal(0, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.invoicedetail"));
        }
        finally
        {
            TestDb.Execute(
                "IF OBJECT_ID(N'dbo.trg_test_fail_line', N'TR') IS NOT NULL DROP TRIGGER dbo.trg_test_fail_line;");
        }
    }

    [Fact]
    public void CreateSale_InsufficientStock_RejectedWithClearResult_NothingSaved()
    {
        TestDb.ResetToNewSchema();
        SeedProduct("Mouse", 2, "450.00", "750.00");

        var lines = new List<SaleLineInput> { Line("Mouse", 3, 750m) };
        var ex = Assert.Throws<ValidationException>(() => SaleService.CreateSale("Ali", lines, 0m));

        Assert.Contains("Mouse", ex.Message);
        Assert.Contains("3", ex.Message);
        Assert.Contains("2", ex.Message);

        // Customer, invoice and lines were written before the stock step; rollback removed them.
        Assert.Equal(2, TestDb.Scalar<int>("SELECT qty FROM dbo.product WHERE name = N'Mouse'"));
        Assert.Equal(0, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.customer"));
        Assert.Equal(0, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.invoice"));
        Assert.Equal(0, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.invoicedetail"));
    }

    [Fact]
    public async Task CreateSale_TwoParallelSalesOfLastUnits_ExactlyOneSucceeds()
    {
        TestDb.ResetToNewSchema();
        SeedProduct("Mouse", 1, "450.00", "750.00");

        using var gate = new ManualResetEventSlim(false);
        int success = 0, failure = 0;
        string? failureMessage = null;

        Task[] tasks = new[] { "CustA", "CustB" }.Select(name => Task.Run(() =>
        {
            gate.Wait();
            try
            {
                SaleService.CreateSale(name, new List<SaleLineInput> { Line("Mouse", 1, 750m) }, 0m);
                Interlocked.Increment(ref success);
            }
            catch (Exception ex)
            {
                Interlocked.Increment(ref failure);
                failureMessage = ex is ValidationException ? ex.Message : ex.ToString();
            }
        })).ToArray();

        gate.Set();
        await Task.WhenAll(tasks);

        Assert.Equal(1, success);
        Assert.Equal(1, failure);
        Assert.Contains("Mouse", failureMessage ?? string.Empty);
        Assert.Equal(0, TestDb.Scalar<int>("SELECT qty FROM dbo.product WHERE name = N'Mouse'"));
        Assert.Equal(1, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.invoice"));
        Assert.Equal(1, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.customer"));
    }

    [Fact]
    public async Task CreateSale_ParallelSales_UniqueInvoiceNumbersWithoutGaps()
    {
        TestDb.ResetToNewSchema();
        SeedProduct("Mouse", 10, "450.00", "750.00");

        using var gate = new ManualResetEventSlim(false);
        string[] names = { "CustA", "CustB", "CustC" };
        var results = new SaleResult[names.Length];

        Task[] tasks = names.Select((name, i) => Task.Run(() =>
        {
            gate.Wait();
            results[i] = SaleService.CreateSale(name, new List<SaleLineInput> { Line("Mouse", 1, 750m) }, 0m);
        })).ToArray();

        gate.Set();
        await Task.WhenAll(tasks);

        Assert.Equal(new[] { 1, 2, 3 }, results.Select(r => r.InvoiceId).OrderBy(x => x).ToArray());
        Assert.Equal(3, TestDb.Scalar<int>("SELECT COUNT(DISTINCT id) FROM dbo.invoice"));
        Assert.Equal(3, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.invoice"));
        Assert.Equal(7, TestDb.Scalar<int>("SELECT qty FROM dbo.product WHERE name = N'Mouse'"));
    }

    [Fact]
    public void UpdateSale_FiveToTwo_UpdatesStockHeaderAndCustomer()
    {
        TestDb.ResetToNewSchema();
        SeedProduct("Mouse", 10, "450.00", "750.00");

        SaleResult created = SaleService.CreateSale(
            "Ali", new List<SaleLineInput> { Line("Mouse", 5, 750m) }, 0m);
        Assert.Equal(3750m, created.Sale);
        Assert.Equal(5, TestDb.Scalar<int>("SELECT qty FROM dbo.product WHERE name = N'Mouse'"));

        SaleResult edit = SaleService.UpdateSale(
            created.InvoiceId, "Ali", new List<SaleLineInput> { Line("Mouse", 2, 750m) }, 0m);

        Assert.Equal(1500m, edit.Sale);
        Assert.Equal(900m, edit.Purchase);
        Assert.Equal(600m, edit.Profit);
        Assert.Equal(1500m, edit.Credit);

        Assert.Equal(8, TestDb.Scalar<int>("SELECT qty FROM dbo.product WHERE name = N'Mouse'"));
        Assert.Equal(1500m, Dec("SELECT sale FROM dbo.invoice WHERE id = 1"));
        Assert.Equal(900m, Dec("SELECT purchase FROM dbo.invoice WHERE id = 1"));
        Assert.Equal(600m, Dec("SELECT profit FROM dbo.invoice WHERE id = 1"));
        Assert.Equal(0m, Dec("SELECT receive FROM dbo.invoice WHERE id = 1"));
        Assert.Equal(1500m, Dec("SELECT credit FROM dbo.invoice WHERE id = 1"));
        Assert.Equal(2, TestDb.Scalar<int>("SELECT Qty FROM dbo.invoicedetail WHERE invoiceid = 1 AND Pname = N'Mouse'"));
        Assert.Equal(1500m, Dec("SELECT tp FROM dbo.invoicedetail WHERE invoiceid = 1 AND Pname = N'Mouse'"));

        Assert.Equal(1500m, Dec("SELECT sale FROM dbo.customer WHERE cname = N'Ali'"));
        Assert.Equal(1500m, Dec("SELECT credit FROM dbo.customer WHERE cname = N'Ali'"));
        Assert.Equal(0m, Dec("SELECT recieved FROM dbo.customer WHERE cname = N'Ali'"));
    }

    [Fact]
    public void UpdateSale_ExtraCash_IsAddedToReceived()
    {
        TestDb.ResetToNewSchema();
        SeedProduct("Mouse", 10, "600.00", "1000.00");

        SaleResult created = SaleService.CreateSale(
            "Ali", new List<SaleLineInput> { Line("Mouse", 1, 1000m) }, 400m);
        Assert.Equal(400m, created.Received);
        Assert.Equal(600m, created.Credit);

        SaleResult edit = SaleService.UpdateSale(
            created.InvoiceId, "Ali", new List<SaleLineInput> { Line("Mouse", 2, 1000m) }, 500m);

        Assert.Equal(2000m, edit.Sale);
        Assert.Equal(500m, edit.Received);
        Assert.Equal(1500m, edit.Credit);
        Assert.Equal(500m, Dec("SELECT recieved FROM dbo.customer WHERE cname = N'Ali'"));
        Assert.Equal(1500m, Dec("SELECT credit FROM dbo.customer WHERE cname = N'Ali'"));
        Assert.Equal(2000m, Dec("SELECT sale FROM dbo.customer WHERE cname = N'Ali'"));
    }

    [Fact]
    public void UpdateSale_BelowReceivedAmount_BlockedAndNothingChanged()
    {
        TestDb.ResetToNewSchema();
        SeedProduct("Mouse", 10, "450.00", "500.00");

        SaleResult created = SaleService.CreateSale(
            "Ali", new List<SaleLineInput> { Line("Mouse", 2, 500m) }, 600m);
        Assert.Equal(1000m, created.Sale);
        Assert.Equal(600m, created.Received);

        string before = TestDb.Snapshot();

        var ex = Assert.Throws<ValidationException>(() =>
            SaleService.UpdateSale(created.InvoiceId, "Ali", new List<SaleLineInput> { Line("Mouse", 1, 500m) }, 600m));
        Assert.Contains("already received", ex.Message);
        Assert.Equal(before, TestDb.Snapshot());

        var exRename = Assert.Throws<ValidationException>(() =>
            SaleService.UpdateSale(created.InvoiceId, "Other", new List<SaleLineInput> { Line("Mouse", 2, 500m) }, 600m));
        Assert.Contains("customer name", exRename.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(before, TestDb.Snapshot());

        var exLower = Assert.Throws<ValidationException>(() =>
            SaleService.UpdateSale(created.InvoiceId, "Ali", new List<SaleLineInput> { Line("Mouse", 2, 500m) }, 500m));
        Assert.Contains("already received", exLower.Message);
        Assert.Equal(before, TestDb.Snapshot());
    }

    [Fact]
    public void UpdateSale_ProductCostChange_DoesNotAlterOldInvoiceProfit()
    {
        TestDb.ResetToNewSchema();
        SeedProduct("Mouse", 10, "450.00", "750.00");

        SaleResult created = SaleService.CreateSale(
            "Ali", new List<SaleLineInput> { Line("Mouse", 2, 750m) }, 0m);
        Assert.Equal(900m, created.Purchase);
        Assert.Equal(600m, created.Profit);

        // Product cost changes after the sale; a new product is added too.
        TestDb.Execute("UPDATE dbo.product SET price = 600.00 WHERE name = N'Mouse';");
        SeedProduct("Cable", 5, "100.00", "300.00");

        var editLines = new List<SaleLineInput>
        {
            Line("Mouse", 3, 750m),
            Line("Cable", 1, 300m)
        };
        SaleResult edit = SaleService.UpdateSale(created.InvoiceId, "Ali", editLines, 0m);

        // Mouse keeps the old cost 450 (3 x 450 = 1350); Cable takes current cost 100.
        Assert.Equal(2550m, edit.Sale);
        Assert.Equal(1450m, edit.Purchase);
        Assert.Equal(1100m, edit.Profit);

        Assert.Equal(450m, Dec("SELECT cost FROM dbo.invoicedetail WHERE invoiceid = 1 AND Pname = N'Mouse'"));
        Assert.Equal(100m, Dec("SELECT cost FROM dbo.invoicedetail WHERE invoiceid = 1 AND Pname = N'Cable'"));
        Assert.Equal(7, TestDb.Scalar<int>("SELECT qty FROM dbo.product WHERE name = N'Mouse'"));
        Assert.Equal(4, TestDb.Scalar<int>("SELECT qty FROM dbo.product WHERE name = N'Cable'"));
        Assert.Equal(2550m, Dec("SELECT sale FROM dbo.customer WHERE cname = N'Ali'"));
        Assert.Equal(2550m, Dec("SELECT credit FROM dbo.customer WHERE cname = N'Ali'"));
    }

    [Fact]
    public void UpdateSale_MissingInvoice_ThrowsInvoiceNotFound()
    {
        TestDb.ResetToNewSchema();
        SeedProduct("Mouse", 10, "450.00", "750.00");

        var ex = Assert.Throws<ValidationException>(() =>
            SaleService.UpdateSale(999, "Ali", new List<SaleLineInput> { Line("Mouse", 1, 750m) }, 0m));

        Assert.Contains("Invoice not found", ex.Message);
        Assert.Equal(10, TestDb.Scalar<int>("SELECT qty FROM dbo.product WHERE name = N'Mouse'"));
        Assert.Equal(0, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.invoice"));
        Assert.Equal(0, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.customer"));
    }

    [Fact]
    public void ServiceValidation_RejectsBadInput_AndSavesNothing()
    {
        TestDb.ResetToNewSchema();
        SeedProduct("Mouse", 10, "450.00", "750.00");

        Assert.Throws<ValidationException>(() =>
            SaleService.CreateSale("", new List<SaleLineInput> { Line("Mouse", 1, 750m) }, 0m));
        Assert.Throws<ValidationException>(() =>
            SaleService.CreateSale("Ali", new List<SaleLineInput> { Line("Mouse", 0, 750m) }, 0m));
        Assert.Throws<ValidationException>(() =>
            SaleService.CreateSale("Ali", new List<SaleLineInput> { Line("Mouse", -1, 750m) }, 0m));
        Assert.Throws<ValidationException>(() =>
            SaleService.CreateSale("Ali", new List<SaleLineInput> { Line("Mouse", 1, 750m, 101m) }, 0m));
        Assert.Throws<ValidationException>(() =>
            SaleService.CreateSale("Ali", new List<SaleLineInput> { Line("Mouse", 1, 750m, -1m) }, 0m));
        Assert.Throws<ValidationException>(() =>
            SaleService.CreateSale("Ali", new List<SaleLineInput> { Line("Mouse", 1, 750m) }, -1m));
        Assert.Throws<ValidationException>(() =>
            SaleService.CreateSale("Ali", new List<SaleLineInput> { Line("Mouse", 1, 750m) }, 751m));
        Assert.Throws<ValidationException>(() =>
            SaleService.CreateSale("Ali", new List<SaleLineInput>(), 0m));
        Assert.Throws<ValidationException>(() =>
            SaleService.CreateSale("Ali", new List<SaleLineInput> { Line("Unknown", 1, 750m) }, 0m));

        Assert.Equal(10, TestDb.Scalar<int>("SELECT qty FROM dbo.product WHERE name = N'Mouse'"));
        Assert.Equal(0, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.invoice"));
        Assert.Equal(0, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.customer"));
    }
}
