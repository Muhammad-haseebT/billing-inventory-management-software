using System.Data;
using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Data;
using WinFormsApp2.Models;

namespace WinFormsApp2.Services
{
    public sealed class PaymentResult
    {
        public int PaymentId { get; init; }
        public decimal CustomerCredit { get; init; }
        public decimal CustomerReceived { get; init; }
        public decimal Allocated { get; init; }
    }

    /// <summary>
    /// Records a customer payment. One AppDbContext, one transaction.
    /// The payment is allocated to the customer's unpaid invoices oldest first
    /// (date, then id). Writes payment + payment_allocation, updates invoice
    /// receive/credit and customer credit/recieved. No MessageBox calls here.
    /// </summary>
    public static class PaymentService
    {
        public static PaymentResult RecordPayment(string? customerName, decimal amount)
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

                var unpaidInvoices = ctx.Invoices
                    .Where(i => i.CustomerName == customerName && i.Credit > 0)
                    .OrderBy(i => i.Date)
                    .ThenBy(i => i.Id)
                    .ToList();

                decimal outstanding = 0m;
                foreach (var invoice in unpaidInvoices)
                    outstanding += invoice.Credit;
                outstanding = Money.Round(outstanding);

                if (amount > outstanding)
                    throw new ValidationException(
                        $"Payment ({amount:0.00}) cannot be more than the outstanding credit ({outstanding:0.00}).");

                decimal remaining = amount;
                var payment = new Payment
                {
                    Cname = customerName,
                    Amount = amount,
                    CreatedAt = DateTime.Now,
                    IsMigrated = false
                };

                foreach (var invoice in unpaidInvoices)
                {
                    if (remaining <= 0) break;

                    decimal take = Money.Round(Math.Min(invoice.Credit, remaining));
                    if (take <= 0) continue;

                    invoice.Receive = Money.Round(invoice.Receive + take);
                    invoice.Credit = Money.Round(invoice.Credit - take);
                    remaining = Money.Round(remaining - take);

                    payment.Allocations.Add(new PaymentAllocation
                    {
                        InvoiceId = invoice.Id,
                        Amount = take
                    });
                }

                if (remaining > 0)
                    throw new ValidationException(
                        "The unpaid invoices do not match the customer credit. Payment was not saved.");

                // Customer credit is derived from the invoice sums so both ledgers agree.
                customer.Credit = Money.Round(outstanding - amount);
                customer.Recieved = Money.Round(customer.Recieved + amount);

                ctx.Payments.Add(payment);
                ctx.SaveChanges();
                tx.Commit();

                return new PaymentResult
                {
                    PaymentId = payment.Id,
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
