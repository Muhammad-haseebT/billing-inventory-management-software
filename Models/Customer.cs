using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WinFormsApp2.Models
{
    /// <summary>
    /// Maps to the <c>customer</c> table.
    /// NOTE: The column "recieved" preserves the original typo from the DB schema.
    /// </summary>
    [Table("customer")]
    public class Customer
    {
        [Key]
        [Column("cname")]
        [MaxLength(200)]
        public string Cname { get; set; } = string.Empty;

        [Column("credit", TypeName = "decimal(18,2)")]
        public decimal Credit { get; set; }

        /// <summary>
        /// Maps to DB column "recieved" (intentional typo — matches original schema).
        /// </summary>
        [Column("recieved", TypeName = "decimal(18,2)")]
        public decimal Recieved { get; set; }

        [Column("sale", TypeName = "decimal(18,2)")]
        public decimal Sale { get; set; }

        // Navigation
        public ICollection<InvoiceRecord> Invoices { get; set; } = new List<InvoiceRecord>();
        public ICollection<InvoiceDetail> InvoiceDetails { get; set; } = new List<InvoiceDetail>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
