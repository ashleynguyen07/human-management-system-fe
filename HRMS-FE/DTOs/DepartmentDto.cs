using System;

namespace HRMS_FE.DTOs
{
    
    // để "hứng" dữ liệu từ API
    public class DepartmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // Gán mặc định
        public string Code { get; set; } = string.Empty; // Gán mặc định
        public string? Description { get; set; }
        public int? HeadOfDepartmentId { get; set; }
        public string? HeadOfDepartmentName { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int EmployeeCount { get; set; }
    }
}