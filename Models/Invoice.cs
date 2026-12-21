using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WinFormsApp2.Models
{
    /// <summary>
    /// Maps to the <c>invoice</c> table.
    /// Renamed to InvoiceRecord to avoid collision with the Invoice UserControl form.
    /// IMPORTANT: <see cref="Id"/> is NOT an IDENTITY column — values are set manually.
    /// </summary>
    [Table("invoice")]
    public class InvoiceRecord
    {
        /// <summary>Manually assigned invoice number (NOT IDENTITY).</summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("customer_name")]
        [MaxLength(200)]
        public string CustomerName { get; set; } = string.Empty;

        [Column("invoice_path")]
        [MaxLength(500)]
        public string? InvoicePath { get; set; }

        [Column("date")]
        public DateTime Date { get; set; } = DateTime.Now;

        [Column("sale", TypeName = "decimal(18,2)")]
        public decimal Sale { get; set; }

        [Column("profit", TypeName = "decimal(18,2)")]
        public decimal Profit { get; set; }

        [Column("loss", TypeName = "decimal(18,2)")]
        public decimal Loss { get; set; }

        [Column("purchase", TypeName = "decimal(18,2)")]
        public decimal Purchase { get; set; }

        [Column("receive", TypeName = "decimal(18,2)")]
        public decimal Receive { get; set; }

        [Column("credit", TypeName = "decimal(18,2)")]
        public decimal Credit { get; set; }

        // Navigation
        [ForeignKey(nameof(CustomerName))]
        public Customer? Customer { get; set; }

        public ICollection<InvoiceDetail> InvoiceDetails { get; set; } = new List<InvoiceDetail>();
        public ICollection<PaymentAllocation> PaymentAllocations { get; set; } = new List<PaymentAllocation>();
    }
}
