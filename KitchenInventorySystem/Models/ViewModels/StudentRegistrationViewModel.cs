using System.ComponentModel.DataAnnotations;

namespace KitchenInventorySystem.Models.ViewModels
{
    public class StudentRegistrationViewModel
    {
        [Required]
        [StringLength(20)]
        [Display(Name = "Admission Number")]
        public string AdmissionNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Surname")]
        public string Surname { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Gender")]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Class Admitted")]
        public string ClassAdmitted { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        [Display(Name = "Term Admitted")]
        public string TermAdmitted { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        [Display(Name = "Year Admitted")]
        public string YearAdmitted { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Display(Name = "Current Class")]
        public string CurrentClass { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        [Display(Name = "Current Term")]
        public string CurrentTerm { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        [Display(Name = "Current Year")]
        public string CurrentYear { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Display(Name = "Contact Number 1")]
        [Phone]
        public string ContactNumber1 { get; set; } = string.Empty;

        [StringLength(20)]
        [Display(Name = "Contact Number 2")]
        [Phone]
        public string ContactNumber2 { get; set; } = string.Empty;

        [Display(Name = "Photo")]
        public IFormFile? PhotoFile { get; set; }

        [Display(Name = "Special Diet")]
        public bool SpecialDiet { get; set; } = false;
    }
}
