using System;
using System.ComponentModel.DataAnnotations;

namespace HRMS_FE.DTOs
{
    public class UpdateEmployeeDto
    {
        [EmailAddress]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Display(Name = "First Name")]
        public string? FirstName { get; set; }

        [Display(Name = "Last Name")]
        public string? LastName { get; set; }

        [Phone]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateOnly? DateOfBirth { get; set; }

        [Display(Name = "Department")]
        public int? DepartmentId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Hire Date")]
        public DateOnly? HireDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Termination Date")]
        public DateOnly? TerminationDate { get; set; }

        [Range(0, (double)decimal.MaxValue)]
        public decimal? Salary { get; set; }

        [Display(Name = "Manager")]
        public int? ManagerId { get; set; }

        public string? Address { get; set; }

        [Display(Name = "Emergency Contact Name")]
        public string? EmergencyContactName { get; set; }

        [Display(Name = "Emergency Contact Phone")]
        public string? EmergencyContactPhone { get; set; }

        [Display(Name = "Is Active")]
 
        public bool IsActive { get; set; }
    }
}