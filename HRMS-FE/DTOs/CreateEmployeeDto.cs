using System;
using System.ComponentModel.DataAnnotations;

namespace HRMS_FE.DTOs
{
    public class CreateEmployeeDto
    {
        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty; 
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty; 

        [Required]
        [StringLength(255, MinimumLength = 8)]
        public string Password { get; set; } = string.Empty; 

        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty; 

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty; 

        [Phone]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateOnly? DateOfBirth { get; set; }

        [Required]
        [Display(Name = "Department")]
        public int? DepartmentId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Hire Date")]
        public DateOnly? HireDate { get; set; }

        [Range(0, (double)decimal.MaxValue)]
        public decimal? Salary { get; set; }

        [Display(Name = "Manager")]
        public int? ManagerId { get; set; }

        public string? Address { get; set; }

        [Display(Name = "Emergency Contact Name")]
        public string? EmergencyContactName { get; set; }

        [Display(Name = "Emergency Contact Phone")]
        public string? EmergencyContactPhone { get; set; }
    }
}