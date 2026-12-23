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

        /// <summary>
        /// Creates a sale in one transaction: customer, invoice header, lines (cost
        /// snapshot per line), stock deduction, commit. The PDF path is saved later
        /// with <see cref="SaveInvoicePath"/> after the PDF is generated.
        /// </summary>
        public static SaleResult CreateSale(
            string customerName,
            IReadOnlyList<SaleLineInput> lines,
            decimal received)
        {
            customerName = ValidateCustomerName(customerName);
            var cleanLines = ValidateAndNormalize(lines);
            received = Money.Round(received);

            using var ctx = DatabaseService.CreateContext();
            using var tx = ctx.Database.BeginTransaction(IsolationLevel.Serializable);
            try
            {
                // Invoice id is read with UPDLOCK/HOLDLOCK inside the transaction,
                // so a second session waits and then gets the next id.
                int invoiceId = GetNextInvoiceIdLocked(ctx);

                var totals = CalculateTotals(ctx, cleanLines, oldCosts: null);
                if (received < 0)
                    throw new ValidationException("Received amount cannot be negative.");
                if (received > totals.Sale)
                    throw new ValidationException(
                        $"Received amount ({received:0.00}) cannot be more than the sale total ({totals.Sale:0.00}).");
                decimal credit = Money.Round(totals.Sale - received);

                // 1. Customer (keeps UpsertCustomer meaning: sale, credit, recieved).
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

                // 2. Invoice header. invoice_path stays NULL until the PDF exists.
                ctx.Invoices.Add(new InvoiceRecord
                {
                    Id = invoiceId,
                    CustomerName = customerName,
                    InvoicePath = null,
                    Date = DateTime.Now,
                    Sale = totals.Sale,
                    Profit = totals.Profit,
                    Loss = 0m,
                    Purchase = totals.Purchase,
                    Receive = received,
                    Credit = credit
                });

                // 3. Lines with the cost snapshot.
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

                // 4. Stock deduction: conditional update inside the same transaction.
                DeductStock(ctx, cleanLines);

                tx.Commit();

                return new SaleResult
                {
                    InvoiceId = invoiceId,
                    InvoicePath = InvoicePdfPath(invoiceId),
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

        /// <summary>
        /// Edits an invoice in one transaction: restore old stock, replace lines,
        /// recompute the header (old line costs are kept for existing products; new
        /// products take the current cost), deduct new stock, apply the differences
        /// to the customer. The customer name is locked. The received amount keeps
        /// its old value unless the caller passes extra cash.
        /// </summary>
        public static SaleResult UpdateSale(
            int invoiceId,
            string customerName,
            IReadOnlyList<SaleLineInput> lines,
            decimal received)
        {
            customerName = ValidateCustomerName(customerName);
            var cleanLines = ValidateAndNormalize(lines);
            received = Money.Round(received);

            using var ctx = DatabaseService.CreateContext();
            using var tx = ctx.Database.BeginTransaction(IsolationLevel.Serializable);
            try
            {
                var invoice = ctx.Invoices
                    .Include(i => i.InvoiceDetails)
                    .FirstOrDefault(i => i.Id == invoiceId)
                    ?? throw new ValidationException("Invoice not found.");

                if (!string.Equals(invoice.CustomerName, customerName, StringComparison.Ordinal))
                    throw new ValidationException("Customer name cannot be changed when editing an invoice.");

                string lockedCustomer = invoice.CustomerName;
                decimal oldSale = invoice.Sale;
                decimal oldReceive = invoice.Receive;
                decimal oldCredit = invoice.Credit;

                var oldDetails = invoice.InvoiceDetails.ToList();
                var oldCosts = oldDetails
                    .GroupBy(d => d.Pname, StringComparer.Ordinal)
                    .ToDictionary(g => g.Key, g => g.First().Cost, StringComparer.Ordinal);

                var totals = CalculateTotals(ctx, cleanLines, oldCosts);

                if (totals.Sale < oldReceive)
                    throw new ValidationException(
                        $"New invoice total ({totals.Sale:0.00}) is less than the amount already received ({oldReceive:0.00}).");
                if (received < oldReceive)
                    throw new ValidationException(
                        $"Received amount cannot be less than the amount already received ({oldReceive:0.00}).");
                if (received > totals.Sale)
                    throw new ValidationException(
                        $"Received amount ({received:0.00}) cannot be more than the sale total ({totals.Sale:0.00}).");
                decimal credit = Money.Round(totals.Sale - received);

                // 1. Restore stock for the old lines.
                foreach (var detail in oldDetails)
                {
                    int qty = detail.Qty;
                    ctx.Products
                        .Where(p => p.Name == detail.Pname)
                        .ExecuteUpdate(s => s.SetProperty(p => p.Qty, p => p.Qty + qty));
                }

                // 2. Replace the old detail lines inside the same transaction.
                ctx.InvoiceDetails.RemoveRange(oldDetails);
                ctx.SaveChanges();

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
                        Cname = lockedCustomer,
                        Cost = line.Cost
                    });
                }

                // 3. Recompute the invoice header. invoice_path is left untouched until
                //    the new PDF is generated and saved (after commit).
                invoice.Sale = totals.Sale;
                invoice.Purchase = totals.Purchase;
                invoice.Profit = totals.Profit;
                invoice.Loss = 0m;
                invoice.Receive = received;
                invoice.Credit = credit;

                // 4. Apply the differences to the locked customer.
                var customer = ctx.Customers.Find(lockedCustomer)
                    ?? throw new ValidationException("Customer not found for this invoice.");

                customer.Sale = Money.Round(customer.Sale + totals.Sale - oldSale);
                customer.Recieved = Money.Round(customer.Recieved + received - oldReceive);
                customer.Credit = Money.Round(customer.Credit + credit - oldCredit);

                ctx.SaveChanges();

                // 5. Deduct new stock with the same conditional update.
                DeductStock(ctx, cleanLines);

                tx.Commit();

                return new SaleResult
                {
                    InvoiceId = invoiceId,
                    InvoicePath = InvoicePdfPath(invoiceId),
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

        /// <summary>
        /// Saves invoice_path after the PDF file exists. One context, one transaction.
        /// </summary>
        public static void SaveInvoicePath(int invoiceId, string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ValidationException("Invoice path is empty.");

            using var ctx = DatabaseService.CreateContext();
            using var tx = ctx.Database.BeginTransaction();
            try
            {
                var invoice = ctx.Invoices.FirstOrDefault(i => i.Id == invoiceId)
                    ?? throw new ValidationException("Invoice not found.");

                invoice.InvoicePath = path;
                ctx.SaveChanges();
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        private static string ValidateCustomerName(string? customerName)
        {
            customerName = (customerName ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(customerName))
                throw new ValidationException("Please enter the customer's name.");
            if (customerName.Length > 200)
                throw new ValidationException("Customer name is too long (max 200 characters).");
            return customerName;
        }

        private static void DeductStock(AppDbContext ctx, List<NormalizedLine> lines)
        {
            foreach (var line in lines)
            {
                int qty = line.Qty;
                int affected = ctx.Products
                    .Where(p => p.Name == line.ProductName && p.Qty >= qty)
                    .ExecuteUpdate(s => s.SetProperty(p => p.Qty, p => p.Qty - qty));

                if (affected == 0)
                {
                    int available = ctx.Products
                        .Where(p => p.Name == line.ProductName)
                        .Select(p => (int?)p.Qty)
                        .FirstOrDefault() ?? 0;

                    throw new ValidationException(
                        $"Not enough stock for '{line.ProductName}'. Requested: {qty}, available: {available}.");
                }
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

        /// <summary>
        /// Resolves cost per line and computes header totals.
        /// On edit, <paramref name="oldCosts"/> keeps the original cost snapshot for
        /// products already on the invoice; new products use the current product.price.
        /// </summary>
        private static SaleTotals CalculateTotals(
            AppDbContext ctx,
            List<NormalizedLine> lines,
            IReadOnlyDictionary<string, decimal>? oldCosts)
        {
            var names = lines.Select(l => l.ProductName).Distinct().ToList();
            var currentCosts = ctx.Products
                .Where(p => names.Contains(p.Name))
                .Select(p => new { p.Name, p.Price })
                .ToDictionary(p => p.Name, p => p.Price);

            decimal sale = 0m;
            decimal purchase = 0m;

            foreach (var line in lines)
            {
                decimal cost;
                if (oldCosts is not null && oldCosts.TryGetValue(line.ProductName, out decimal oldCost))
                    cost = oldCost;
                else if (currentCosts.TryGetValue(line.ProductName, out decimal currentCost))
                    cost = currentCost;
                else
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
