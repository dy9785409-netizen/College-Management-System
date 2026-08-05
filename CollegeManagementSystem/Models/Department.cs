using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Models
{
    public class Department : BaseEntity
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        [StringLength(100)]
        public string DepartmentName { get; set; } = string.Empty;

        [StringLength(20)]
        public string? DepartmentCode { get; set; }

        public string? Description { get; set; }

        public bool Status { get; set; } = true;

        // Navigation Property

        public ICollection<Course>? Courses { get; set; }
        public ICollection<Student>? Students { get; set; }
        public ICollection<Teacher>? Teachers { get; set; }
    }
}