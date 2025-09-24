using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KitchenInventorySystem.Models
{
    public class Student
    {
        [Key]
        [StringLength(20)]
        public string AdmissionNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Surname { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Gender { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [StringLength(20)]
        public string ClassAdmitted { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string TermAdmitted { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string YearAdmitted { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string CurrentClass { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string CurrentTerm { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string CurrentYear { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string ContactNumber1 { get; set; } = string.Empty;

        [StringLength(20)]
        public string ContactNumber2 { get; set; } = string.Empty;

        public byte[]? Photo { get; set; }

        public bool SpecialDiet { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime ModifiedDate { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public string FullName => $"{Surname} {FirstName} {LastName}";

        public virtual Balance? Balance { get; set; }
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public virtual ICollection<Deduction> Deductions { get; set; } = new List<Deduction>();
    }
}
