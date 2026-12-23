using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WinFormsApp2.Models
{
    /// <summary>
    /// Maps to the <c>product</c> table.
    /// Column order in DB: id, name, qty, price (cost), retail (selling price).
    /// </summary>
    [Table("product")]
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("name")]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Column("qty")]
        public int Qty { get; set; }

        /// <summary>Purchase / cost price.</summary>
        [Column("price", TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        /// <summary>Retail / selling price.</summary>
        [Column("retail", TypeName = "decimal(18,2)")]
        public decimal Retail { get; set; }

    }
}
