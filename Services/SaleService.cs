using System.Data;
using System.Data.Common;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using WinFormsApp2.Data;
using WinFormsApp2.Models;

namespace WinFormsApp2.Services
{
    public sealed class SaleLineInput
    {
        public string ProductName { get; set; } = string.Empty;
        public int Qty { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountPercent { get; set; }
    }

    public sealed class SaleResult
    {
        public int InvoiceId { get; init; }
        public string InvoicePath { get; init; } = string.Empty;
        public decimal Sale { get; init; }
        public decimal Purchase { get; init; }
        public decimal Profit { get; init; }
        public decimal Received { get; init; }
        public decimal Credit { get; init; }
    }

    /// <summary>
    /// Sale create/edit write paths. Each call uses one AppDbContext and one transaction.
    /// No MessageBox calls in this class.
    /// </summary>
    public static class SaleService
    {
        public static string InvoicePdfPath(int invoiceId)
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Invoices");
            return Path.Combine(folder, $"{invoiceId}.pdf");
        }

        public static SaleResult CreateSale(
            string customerName,
            IReadOnlyList<SaleLineInput> lines,
            decimal received)
        {
            customerName = (customerName ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(customerName))
                throw new ValidationException("Please enter the customer's name.");
            if (customerName.Length > 200)
                throw new ValidationException("Customer name is too long (max 200 characters).");

            var cleanLines = ValidateAndNormalize(lines);
            received = Money.Round(received);

            using var ctx = DatabaseService.CreateContext();
            using var tx = ctx.Database.BeginTransaction(IsolationLevel.Serializable);
            try
            {
                // Invoice id is read with UPDLOCK/HOLDLOCK inside the transaction,
                // so a second session waits and then gets the next id.
                int invoiceId = GetNextInvoiceIdLocked(ctx);
                string invoicePath = InvoicePdfPath(invoiceId);

                var totals = CalculateTotals(ctx, cleanLines);
                if (received < 0)
                    throw new ValidationException("Received amount cannot be negative.");
                if (received > totals.Sale)
                    throw new ValidationException(
                        $"Received amount ({received:0.00}) cannot be more than the sale total ({totals.Sale:0.00}).");
                decimal credit = Money.Round(totals.Sale - received);

                // Re-check stock in the same transaction; fail if any row cannot be deducted.
                foreach (var line in cleanLines)
                {
                    int affected = ctx.Products
                        .Where(p => p.Name == line.ProductName && p.Qty >= line.Qty)
                        .ExecuteUpdate(s => s.SetProperty(p => p.Qty, p => p.Qty - line.Qty));

                    if (affected == 0)
                        throw new ValidationException(
                            $"Not enough stock for '{line.ProductName}'.");
                }

                var customer = ctx.Customers.Find(customerName);
                if (customer is null)
                {
                    ctx.Customers.Add(new Customer
                    {
                        Cname = customerName,
                        Sale = totals.Sale,
                        Recieved = received,
                        Credit = credit
                    });
                }
                else
                {
                    customer.Sale = Money.Round(customer.Sale + totals.Sale);
                    customer.Recieved = Money.Round(customer.Recieved + received);
                    customer.Credit = Money.Round(customer.Credit + credit);
                }

                ctx.Invoices.Add(new InvoiceRecord
                {
                    Id = invoiceId,
                    CustomerName = customerName,
                    InvoicePath = invoicePath,
                    Date = DateTime.Now,
                    Sale = totals.Sale,
                    Profit = totals.Profit,
                    Loss = 0m,
                    Purchase = totals.Purchase,
                    Receive = received,
                    Credit = credit
                });

                foreach (var line in cleanLines)
                {
                    ctx.InvoiceDetails.Add(new InvoiceDetail
                    {
                        InvoiceId = invoiceId,
                        Pname = line.ProductName,
                        Qty = line.Qty,
                        Price = line.UnitPrice,
                        Discount = line.DiscountPercent,
                        Tp = line.LineTotal,
                        Cname = customerName,
                        Cost = line.Cost
                    });
                }

                ctx.SaveChanges();
                tx.Commit();

                return new SaleResult
                {
                    InvoiceId = invoiceId,
                    InvoicePath = invoicePath,
                    Sale = totals.Sale,
                    Purchase = totals.Purchase,
                    Profit = totals.Profit,
                    Received = received,
                    Credit = credit
                };
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public static SaleResult UpdateSale(
            int invoiceId,
            string customerName,
            IReadOnlyList<SaleLineInput> lines,
            decimal received)
        {
            customerName = (customerName ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(customerName))
                throw new ValidationException("Please enter the customer's name.");
            if (customerName.Length > 200)
                throw new ValidationException("Customer name is too long (max 200 characters).");

            var cleanLines = ValidateAndNormalize(lines);
            received = Money.Round(received);

            using var ctx = DatabaseService.CreateContext();
            using var tx = ctx.Database.BeginTransaction(IsolationLevel.Serializable);
            try
            {
                var invoice = ctx.Invoices
                    .Include(i => i.InvoiceDetails)
                    .FirstOrDefault(i => i.Id == invoiceId)
                    ?? throw new ValidationException($"Invoice {invoiceId} was not found.");

                string oldCustomerName = invoice.CustomerName;
                decimal oldSale = invoice.Sale;
                decimal oldReceive = invoice.Receive;
                decimal oldCredit = invoice.Credit;

                var oldDetails = invoice.InvoiceDetails.ToList();

                // 1. Restore stock for the old lines.
                foreach (var detail in oldDetails)
                {
                    ctx.Products
                        .Where(p => p.Name == detail.Pname)
                        .ExecuteUpdate(s => s.SetProperty(p => p.Qty, p => p.Qty + detail.Qty));
                }

                // 2. Compute new totals from the new grid.
                var totals = CalculateTotals(ctx, cleanLines);
                if (received < 0)
                    throw new ValidationException("Received amount cannot be negative.");
                if (received > totals.Sale)
                    throw new ValidationException(
                        $"Received amount ({received:0.00}) cannot be more than the sale total ({totals.Sale:0.00}).");
                decimal credit = Money.Round(totals.Sale - received);

                // 3. Deduct stock for the new lines, with a stock check.
                foreach (var line in cleanLines)
                {
                    int affected = ctx.Products
                        .Where(p => p.Name == line.ProductName && p.Qty >= line.Qty)
                        .ExecuteUpdate(s => s.SetProperty(p => p.Qty, p => p.Qty - line.Qty));

                    if (affected == 0)
                        throw new ValidationException(
                            $"Not enough stock for '{line.ProductName}'.");
                }

                // 4. Reverse the old customer totals and apply the new ones.
                var oldCustomer = ctx.Customers.Find(oldCustomerName);
                if (oldCustomer is not null)
                {
                    oldCustomer.Sale = Money.Round(oldCustomer.Sale - oldSale);
                    oldCustomer.Recieved = Money.Round(oldCustomer.Recieved - oldReceive);
                    oldCustomer.Credit = Money.Round(oldCustomer.Credit - oldCredit);
                }

                var newCustomer = ctx.Customers.Find(customerName);
                if (newCustomer is null)
                {
                    ctx.Customers.Add(new Customer
                    {
                        Cname = customerName,
                        Sale = totals.Sale,
                        Recieved = received,
                        Credit = credit
                    });
                }
                else
                {
                    newCustomer.Sale = Money.Round(newCustomer.Sale + totals.Sale);
                    newCustomer.Recieved = Money.Round(newCustomer.Recieved + received);
                    newCustomer.Credit = Money.Round(newCustomer.Credit + credit);
                }

                // 5. Update the invoice header.
                invoice.CustomerName = customerName;
                invoice.InvoicePath = InvoicePdfPath(invoiceId);
                invoice.Sale = totals.Sale;
                invoice.Purchase = totals.Purchase;
                invoice.Profit = totals.Profit;
                invoice.Loss = 0m;
                invoice.Receive = received;
                invoice.Credit = credit;

                // 6. Replace the old detail lines inside the same transaction.
                ctx.InvoiceDetails.RemoveRange(oldDetails);
                ctx.SaveChanges(); // still inside the transaction

                foreach (var line in cleanLines)
                {
                    ctx.InvoiceDetails.Add(new InvoiceDetail
                    {
                        InvoiceId = invoiceId,
                        Pname = line.ProductName,
                        Qty = line.Qty,
                        Price = line.UnitPrice,
                        Discount = line.DiscountPercent,
                        Tp = line.LineTotal,
                        Cname = customerName,
                        Cost = line.Cost
                    });
                }

                ctx.SaveChanges();
                tx.Commit();

                return new SaleResult
                {
                    InvoiceId = invoiceId,
                    InvoicePath = invoice.InvoicePath!,
                    Sale = totals.Sale,
                    Purchase = totals.Purchase,
                    Profit = totals.Profit,
                    Received = received,
                    Credit = credit
                };
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        private static int GetNextInvoiceIdLocked(AppDbContext ctx)
        {
            DbConnection connection = ctx.Database.GetDbConnection();
            using var cmd = connection.CreateCommand();
            cmd.Transaction = ctx.Database.CurrentTransaction!.GetDbTransaction();
            cmd.CommandText = "SELECT ISNULL(MAX(id), 0) + 1 FROM dbo.invoice WITH (UPDLOCK, HOLDLOCK)";
            object? result = cmd.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        private sealed class NormalizedLine
        {
            public string ProductName = string.Empty;
            public int Qty;
            public decimal UnitPrice;
            public decimal DiscountPercent;
            public decimal LineTotal;
            public decimal Cost;
        }

        private sealed class SaleTotals
        {
            public decimal Sale;
            public decimal Purchase;
            public decimal Profit;
        }

        private static List<NormalizedLine> ValidateAndNormalize(IReadOnlyList<SaleLineInput>? lines)
        {
            if (lines is null || lines.Count == 0)
                throw new ValidationException("Please add products to sell.");

            var result = new List<NormalizedLine>();
            var seen = new HashSet<string>(StringComparer.Ordinal);

            foreach (var line in lines)
            {
                string name = (line.ProductName ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(name))
                    throw new ValidationException("Product name is required.");
                if (name.Length > 200)
                    throw new ValidationException($"Product name '{name}' is too long.");
                if (!seen.Add(name))
                    throw new ValidationException($"Product '{name}' appears more than once in the cart.");
                if (line.Qty <= 0)
                    throw new ValidationException($"Quantity for '{name}' must be a whole number greater than zero.");
                if (line.UnitPrice <= 0)
                    throw new ValidationException($"Retail price for '{name}' must be greater than zero.");
                if (line.DiscountPercent < 0 || line.DiscountPercent > 100)
                    throw new ValidationException($"Discount for '{name}' must be between 0 and 100.");
                if (line.UnitPrice != Money.Round(line.UnitPrice))
                    throw new ValidationException($"Retail price for '{name}' can have at most 2 decimal places.");
                if (line.DiscountPercent != Money.Round(line.DiscountPercent))
                    throw new ValidationException($"Discount for '{name}' can have at most 2 decimal places.");

                result.Add(new NormalizedLine
                {
                    ProductName = name,
                    Qty = line.Qty,
                    UnitPrice = line.UnitPrice,
                    DiscountPercent = line.DiscountPercent,
                    LineTotal = Money.LineTotal(line.Qty, line.UnitPrice, line.DiscountPercent)
                });
            }

            return result;
        }

        private static SaleTotals CalculateTotals(AppDbContext ctx, List<NormalizedLine> lines)
        {
            var names = lines.Select(l => l.ProductName).Distinct().ToList();
            var products = ctx.Products
                .Where(p => names.Contains(p.Name))
                .Select(p => new { p.Name, p.Price })
                .ToDictionary(p => p.Name, p => p.Price);

            decimal sale = 0m;
            decimal purchase = 0m;

            foreach (var line in lines)
            {
                if (!products.TryGetValue(line.ProductName, out decimal cost))
                    throw new ValidationException($"Product '{line.ProductName}' was not found.");

                line.Cost = cost;
                sale += line.LineTotal;
                purchase += Money.Round(cost * line.Qty);
            }

            sale = Money.Round(sale);
            purchase = Money.Round(purchase);

            return new SaleTotals
            {
                Sale = sale,
                Purchase = purchase,
                Profit = Money.Round(sale - purchase)
            };
        }
    }
}
