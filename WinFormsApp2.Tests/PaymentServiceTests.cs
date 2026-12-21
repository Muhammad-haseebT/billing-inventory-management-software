using WinFormsApp2.Services;
using Xunit;

namespace WinFormsApp2.Tests;

[Collection("database")]
public class PaymentServiceTests
{
    private static decimal Dec(string sql) => TestDb.Scalar<decimal>(sql);

    private static void SeedProduct(string name, int qty, string cost, string retail) =>
        TestDb.Execute(
            $"INSERT INTO dbo.product (name, qty, price, retail) VALUES (N'{name}', {qty}, {cost}, {retail});");

    private static SaleLineInput Line(string product, int qty, decimal price) =>
        new() { ProductName = product, Qty = qty, UnitPrice = price, DiscountPercent = 0m };

    [Fact]
    public void RecordPayment_400On1000_Leaves600OutstandingInInvoiceCustomerAndBothLedgers()
    {
        TestDb.ResetToNewSchema();
        SeedProduct("Mouse", 10, "450.00", "1000.00");
        SaleResult sale = SaleService.CreateSale(
            "Ali", new List<SaleLineInput> { Line("Mouse", 1, 1000m) }, 0m);
        Assert.Equal(1000m, sale.Credit);

        PaymentResult pay = PaymentService.RecordPayment("Ali", 400m);

        Assert.Equal(600m, pay.CustomerCredit);
        Assert.Equal(400m, pay.CustomerReceived);
        Assert.Equal(400m, pay.Allocated);

        Assert.Equal(400m, Dec("SELECT receive FROM dbo.invoice WHERE id = 1"));
        Assert.Equal(600m, Dec("SELECT credit FROM dbo.invoice WHERE id = 1"));
        Assert.Equal(400m, Dec("SELECT recieved FROM dbo.customer WHERE cname = N'Ali'"));
        Assert.Equal(600m, Dec("SELECT credit FROM dbo.customer WHERE cname = N'Ali'"));

        // Ledger screen total = SUM(invoice.credit); Customer Ledger total = SUM(customer.credit).
        Assert.Equal(600m, Dec("SELECT ISNULL(SUM(credit), 0) FROM dbo.invoice"));
        Assert.Equal(600m, Dec("SELECT ISNULL(SUM(credit), 0) FROM dbo.customer"));
        Assert.Equal(400m, Dec("SELECT ISNULL(SUM(receive), 0) FROM dbo.invoice"));
        Assert.Equal(400m, Dec("SELECT ISNULL(SUM(recieved), 0) FROM dbo.customer"));

        Assert.Equal(1, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.payment WHERE is_migrated = 0"));
        Assert.Equal(400m, Dec("SELECT amount FROM dbo.payment"));
        Assert.Equal(400m, Dec("SELECT amount FROM dbo.payment_allocation WHERE invoiceid = 1"));
    }

    [Fact]
    public void RecordPayment_SpanningTwoInvoices_AllocatesOldestFirstByDateThenId()
    {
        TestDb.ResetToNewSchema();
        SeedProduct("Mouse", 10, "450.00", "1000.00");

        // Invoice 1 has the higher id but the newer date; invoice 2 must be paid first.
        SaleResult inv1 = SaleService.CreateSale("Ali", new List<SaleLineInput> { Line("Mouse", 1, 500m) }, 0m);
        SaleResult inv2 = SaleService.CreateSale("Ali", new List<SaleLineInput> { Line("Mouse", 1, 1000m) }, 0m);
        TestDb.Execute($"UPDATE dbo.invoice SET [date] = '2026-02-01' WHERE id = {inv1.InvoiceId};");
        TestDb.Execute($"UPDATE dbo.invoice SET [date] = '2026-01-01' WHERE id = {inv2.InvoiceId};");

        PaymentService.RecordPayment("Ali", 1200m);

        // Oldest invoice (inv2, 1000) is paid in full; the remaining 200 goes to inv1.
        Assert.Equal(1000m, Dec($"SELECT receive FROM dbo.invoice WHERE id = {inv2.InvoiceId}"));
        Assert.Equal(0m, Dec($"SELECT credit FROM dbo.invoice WHERE id = {inv2.InvoiceId}"));
        Assert.Equal(200m, Dec($"SELECT receive FROM dbo.invoice WHERE id = {inv1.InvoiceId}"));
        Assert.Equal(300m, Dec($"SELECT credit FROM dbo.invoice WHERE id = {inv1.InvoiceId}"));

        Assert.Equal(300m, Dec("SELECT credit FROM dbo.customer WHERE cname = N'Ali'"));
        Assert.Equal(1200m, Dec("SELECT recieved FROM dbo.customer WHERE cname = N'Ali'"));
        Assert.Equal(1500m, Dec("SELECT sale FROM dbo.customer WHERE cname = N'Ali'"));

        Assert.Equal(1200m, Dec("SELECT amount FROM dbo.payment"));
        Assert.Equal(0, TestDb.Scalar<int>("SELECT is_migrated FROM dbo.payment"));
        Assert.Equal(2, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.payment_allocation"));
        Assert.Equal(1000m, Dec($"SELECT amount FROM dbo.payment_allocation WHERE invoiceid = {inv2.InvoiceId}"));
        Assert.Equal(200m, Dec($"SELECT amount FROM dbo.payment_allocation WHERE invoiceid = {inv1.InvoiceId}"));
    }

    [Fact]
    public void RecordPayment_SameDate_AllocatesByInvoiceId()
    {
        TestDb.ResetToNewSchema();
        SeedProduct("Mouse", 10, "450.00", "1000.00");
        SaleResult inv1 = SaleService.CreateSale("Ali", new List<SaleLineInput> { Line("Mouse", 1, 500m) }, 0m);
        SaleResult inv2 = SaleService.CreateSale("Ali", new List<SaleLineInput> { Line("Mouse", 1, 1000m) }, 0m);
        TestDb.Execute("UPDATE dbo.invoice SET [date] = '2026-01-01';");

        PaymentService.RecordPayment("Ali", 600m);

        Assert.Equal(500m, Dec($"SELECT receive FROM dbo.invoice WHERE id = {inv1.InvoiceId}"));
        Assert.Equal(0m, Dec($"SELECT credit FROM dbo.invoice WHERE id = {inv1.InvoiceId}"));
        Assert.Equal(100m, Dec($"SELECT receive FROM dbo.invoice WHERE id = {inv2.InvoiceId}"));
        Assert.Equal(900m, Dec($"SELECT credit FROM dbo.invoice WHERE id = {inv2.InvoiceId}"));
    }

    [Fact]
    public void RecordPayment_RejectsOverpaymentZeroNegativeAndMissingCustomer()
    {
        TestDb.ResetToNewSchema();
        SeedProduct("Mouse", 10, "450.00", "1000.00");
        SaleService.CreateSale("Ali", new List<SaleLineInput> { Line("Mouse", 1, 1000m) }, 0m);
        string before = TestDb.Snapshot();

        var over = Assert.Throws<ValidationException>(() => PaymentService.RecordPayment("Ali", 1000.50m));
        Assert.Contains("outstanding credit", over.Message);
        Assert.Throws<ValidationException>(() => PaymentService.RecordPayment("Ali", 0m));
        Assert.Throws<ValidationException>(() => PaymentService.RecordPayment("Ali", -50m));
        Assert.Throws<ValidationException>(() => PaymentService.RecordPayment(null, 100m));
        Assert.Throws<ValidationException>(() => PaymentService.RecordPayment("", 100m));
        Assert.Throws<ValidationException>(() => PaymentService.RecordPayment("   ", 100m));
        Assert.Throws<ValidationException>(() => PaymentService.RecordPayment("Nobody", 100m));

        Assert.Equal(before, TestDb.Snapshot());
        Assert.Equal(0, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.payment"));

        // After the invoice is fully paid, any further payment is rejected.
        PaymentService.RecordPayment("Ali", 1000m);
        string afterFullPayment = TestDb.Snapshot();
        Assert.Throws<ValidationException>(() => PaymentService.RecordPayment("Ali", 1m));
        Assert.Equal(afterFullPayment, TestDb.Snapshot());
    }

    [Fact]
    public void RecordPayment_SeveralPayments_KeepInvoiceAndCustomerLedgerTotalsEqual()
    {
        TestDb.ResetToNewSchema();
        SeedProduct("Mouse", 50, "450.00", "1000.00");
        SaleService.CreateSale("Ali", new List<SaleLineInput> { Line("Mouse", 1, 1000m) }, 0m);   // inv 1: 1000 credit
        SaleService.CreateSale("Ali", new List<SaleLineInput> { Line("Mouse", 1, 500m) }, 100m);  // inv 2: 400 credit
        SaleService.CreateSale("Bilal", new List<SaleLineInput> { Line("Mouse", 1, 800m) }, 0m); // inv 3: 800 credit

        PaymentService.RecordPayment("Ali", 600m);   // inv 1 -> credit 400
        PaymentService.RecordPayment("Bilal", 300m); // inv 3 -> credit 500
        PaymentService.RecordPayment("Ali", 100m);   // inv 1 -> credit 300

        decimal invoiceCreditTotal = Dec("SELECT ISNULL(SUM(credit), 0) FROM dbo.invoice");
        decimal customerCreditTotal = Dec("SELECT ISNULL(SUM(credit), 0) FROM dbo.customer");
        Assert.Equal(1200m, invoiceCreditTotal);
        Assert.Equal(invoiceCreditTotal, customerCreditTotal);

        Assert.Equal(700m, Dec("SELECT credit FROM dbo.customer WHERE cname = N'Ali'"));
        Assert.Equal(500m, Dec("SELECT credit FROM dbo.customer WHERE cname = N'Bilal'"));
        Assert.Equal(
            Dec("SELECT ISNULL(SUM(credit), 0) FROM dbo.invoice WHERE customer_name = N'Ali'"),
            Dec("SELECT credit FROM dbo.customer WHERE cname = N'Ali'"));
        Assert.Equal(
            Dec("SELECT ISNULL(SUM(credit), 0) FROM dbo.invoice WHERE customer_name = N'Bilal'"),
            Dec("SELECT credit FROM dbo.customer WHERE cname = N'Bilal'"));

        Assert.Equal(
            Dec("SELECT ISNULL(SUM(receive), 0) FROM dbo.invoice"),
            Dec("SELECT ISNULL(SUM(recieved), 0) FROM dbo.customer"));

        Assert.Equal(3, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.payment WHERE is_migrated = 0"));
        Assert.Equal(3, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.payment_allocation"));
        Assert.Equal(
            Dec("SELECT ISNULL(SUM(amount), 0) FROM dbo.payment"),
            Dec("SELECT ISNULL(SUM(amount), 0) FROM dbo.payment_allocation"));
    }
}
