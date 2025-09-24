using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KitchenInventorySystem.Models
{
    public class Deduction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string AdmissionNumber { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        public DateTime DeductionDate { get; set; }

        [Required]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string DeductionType { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [ForeignKey("AdmissionNumber")]
        public virtual Student Student { get; set; } = null!;
    }
}
