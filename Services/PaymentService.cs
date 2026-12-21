using System.Data;
using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Data;

namespace WinFormsApp2.Services
{
    public sealed class PaymentResult
    {
        public decimal CustomerCredit { get; init; }
        public decimal CustomerReceived { get; init; }
        public decimal Allocated { get; init; }
    }

    /// <summary>
    /// Records a customer payment. One AppDbContext, one transaction.
    /// The payment is allocated to the customer's unpaid invoices (oldest first)
    /// so the invoice ledger and the customer ledger stay in agreement.
    /// No MessageBox calls in this class.
    /// </summary>
    public static class PaymentService
    {
        public static PaymentResult RecordPayment(string customerName, decimal amount)
        {
            customerName = (customerName ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(customerName))
                throw new ValidationException("Please select a customer.");

            amount = Money.Round(amount);
            if (amount <= 0)
                throw new ValidationException("Payment amount must be greater than zero.");

            using var ctx = DatabaseService.CreateContext();
            using var tx = ctx.Database.BeginTransaction(IsolationLevel.Serializable);
            try
            {
                var customer = ctx.Customers.Find(customerName)
                    ?? throw new ValidationException("Customer not found.");

                if (amount > customer.Credit)
                    throw new ValidationException(
                        $"Payment ({amount:0.00}) cannot be more than the outstanding credit ({customer.Credit:0.00}).");

                decimal remaining = amount;

                var unpaidInvoices = ctx.Invoices
                    .Where(i => i.CustomerName == customerName && i.Credit > 0)
                    .OrderBy(i => i.Date)
                    .ThenBy(i => i.Id)
                    .ToList();

                foreach (var invoice in unpaidInvoices)
                {
                    if (remaining <= 0) break;

                    decimal take = Math.Min(invoice.Credit, remaining);
                    invoice.Receive = Money.Round(invoice.Receive + take);
                    invoice.Credit = Money.Round(invoice.Credit - take);
                    remaining = Money.Round(remaining - take);
                }

                if (remaining > 0)
                    throw new ValidationException(
                        "The unpaid invoices do not match the customer credit. Payment was not saved.");

                customer.Credit = Money.Round(customer.Credit - amount);
                customer.Recieved = Money.Round(customer.Recieved + amount);

                ctx.SaveChanges();
                tx.Commit();

                return new PaymentResult
                {
                    CustomerCredit = customer.Credit,
                    CustomerReceived = customer.Recieved,
                    Allocated = amount
                };
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
