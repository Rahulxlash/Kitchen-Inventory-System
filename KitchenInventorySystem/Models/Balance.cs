using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KitchenInventorySystem.Models
{
    public class Balance
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string AdmissionNumber { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal BalanceAmount { get; set; } = 0;

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        [ForeignKey("AdmissionNumber")]
        public virtual Student Student { get; set; } = null!;
    }
}
