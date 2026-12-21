using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WinFormsApp2.Models
{
    /// <summary>
    /// Maps to the <c>payment</c> table. One row per customer payment.
    /// <see cref="IsMigrated"/> marks payments created by the reconciliation script.
    /// </summary>
    [Table("payment")]
    public class Payment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("cname")]
        [MaxLength(200)]
        public string Cname { get; set; } = string.Empty;

        [Column("amount", TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("is_migrated")]
        public bool IsMigrated { get; set; }

        // Navigation
        [ForeignKey(nameof(Cname))]
        public Customer? Customer { get; set; }

        public ICollection<PaymentAllocation> Allocations { get; set; } = new List<PaymentAllocation>();
    }
}
