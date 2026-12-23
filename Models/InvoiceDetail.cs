using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WinFormsApp2.Models
{
    /// <summary>
    /// Maps to the <c>invoicedetail</c> table.
    /// Composite PK: (InvoiceId, Pname).
    /// </summary>
    [Table("invoicedetail")]
    public class InvoiceDetail
    {
        [Column("invoiceid")]
        public int InvoiceId { get; set; }

        [Column("Pname")]
        [MaxLength(200)]
        public string Pname { get; set; } = string.Empty;

        [Column("Qty")]
        public int Qty { get; set; }

        [Column("price", TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        /// <summary>Discount percentage, stored as DECIMAL(5,2) (0..100).</summary>
        [Column("discount", TypeName = "decimal(5,2)")]
        public decimal Discount { get; set; }

        /// <summary>Total price after discount.</summary>
        [Column("tp", TypeName = "decimal(18,2)")]
        public decimal Tp { get; set; }

        [Column("cname")]
        [MaxLength(200)]
        public string Cname { get; set; } = string.Empty;

        /// <summary>Purchase cost per unit at sale time (snapshot).</summary>
        [Column("cost", TypeName = "decimal(18,2)")]
        public decimal Cost { get; set; }

        // Navigation
        [ForeignKey(nameof(InvoiceId))]
        public InvoiceRecord? Invoice { get; set; }

        [ForeignKey(nameof(Cname))]
        public Customer? Customer { get; set; }
    }
}
