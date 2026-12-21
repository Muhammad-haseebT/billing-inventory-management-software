using System.ComponentModel.DataAnnotations.Schema;

namespace WinFormsApp2.Models
{
    /// <summary>
    /// Maps to the <c>payment_allocation</c> table.
    /// Composite PK: (payment_id, invoiceid). Links a payment to an invoice.
    /// </summary>
    [Table("payment_allocation")]
    public class PaymentAllocation
    {
        [Column("payment_id")]
        public int PaymentId { get; set; }

        [Column("invoiceid")]
        public int InvoiceId { get; set; }

        [Column("amount", TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        // Navigation
        [ForeignKey(nameof(PaymentId))]
        public Payment? Payment { get; set; }

        [ForeignKey(nameof(InvoiceId))]
        public InvoiceRecord? Invoice { get; set; }
    }
}
