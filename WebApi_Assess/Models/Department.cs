using System.ComponentModel.DataAnnotations;

namespace WebApi_Assess.Models
{
    public class Department
    {
        [Key]
        public int? DepartmentId { get; set; }
        [Required]
        public string? Name { get; set; }
        [Required]
        public string? Location { get; set; }

        public int? ManagerId { get; set; }
        public Employee? Manager {  get; set; }
        public ICollection<Employee> Employees { get; set; }=new List<Employee>();
    }
}