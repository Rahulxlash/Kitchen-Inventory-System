using System.ComponentModel.DataAnnotations;

namespace KitchenInventorySystem.Models
{
    public class ProductCategory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public virtual ICollection<StockProduct> StockProducts { get; set; } = new List<StockProduct>();
    }
}
