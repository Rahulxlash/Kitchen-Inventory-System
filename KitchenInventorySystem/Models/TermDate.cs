using System.ComponentModel.DataAnnotations;

namespace KitchenInventorySystem.Models
{
    public class TermDate
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string TermName { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Year { get; set; } = string.Empty;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
