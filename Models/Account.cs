using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WinFormsApp2.Models
{
    /// <summary>
    /// Maps to the <c>accounts</c> table.
    /// </summary>
    [Table("accounts")]
    public class Account
    {
        [Key]
        [Column("Username")]
        [MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [Column("Password")]
        [MaxLength(200)]
        public string Password { get; set; } = string.Empty;
    }
}
