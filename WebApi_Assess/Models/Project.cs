using System.ComponentModel.DataAnnotations;

namespace WebApi_Assess.Models
{
    public class Project
    {
        [Key]
        public int? ProjectId { get; set; }
        [Required]
        public string? Title { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }

        public ICollection<Employee?> Employees { get; set; } = new List<Employee>();
    }
}
