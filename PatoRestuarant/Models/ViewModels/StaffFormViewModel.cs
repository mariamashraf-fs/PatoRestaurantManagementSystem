using System.ComponentModel.DataAnnotations;

namespace PatoRestuarant.Models.ViewModels
{
    public class StaffFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Full Name must be between 3 and 100 characters")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Job Title is required")]
        [StringLength(100, ErrorMessage = "Job Title cannot exceed 100 characters")]
        [Display(Name = "Job Title")]
        public string JobTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Salary is required")]
        [Range(100, 1000000, ErrorMessage = "Salary must be a positive value")]
        [Display(Name = "Monthly Salary (EGP/USD)")]
        public decimal Salary { get; set; }

        [Required(ErrorMessage = "Hire Date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Hire Date")]
        public DateTime HireDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Please select a shift")]
        [Display(Name = "Work Shift")]
        public string Shift { get; set; } = "Morning";

        [Display(Name = "Active Employee")]
        public bool IsActive { get; set; } = true;

        public bool IsEdit { get; set; }
    }
}
