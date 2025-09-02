using System.ComponentModel.DataAnnotations;

namespace WebApi_Assess.Models
{
    public class Employee
    {
        [Key]
        public int? EmployeeId { get; set; }
        [Required]
        public string? Name { get; set; }
        [Required]
        public string? Email { get; set; }
        [Required]
        public string? Role { get; set; } = "Employee";
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }
        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}
