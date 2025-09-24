using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KitchenInventorySystem.Models
{
    public class StockProduct
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        public int CategoryId { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Required]
        [StringLength(50)]
        public string Unit { get; set; } = string.Empty;

        public int CurrentStock { get; set; } = 0;

        public int MinimumStock { get; set; } = 0;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [ForeignKey("CategoryId")]
        public virtual ProductCategory Category { get; set; } = null!;
        public virtual ICollection<Stock> StockEntries { get; set; } = new List<Stock>();
    }
}
