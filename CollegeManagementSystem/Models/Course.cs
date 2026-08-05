using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Models
{
    public class Course : BaseEntity
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        [Required]
        [StringLength(100)]
        public string CourseName { get; set; } = string.Empty;

        [StringLength(20)]
        public string? CourseCode { get; set; }

        public int Duration { get; set; }      // Years

        public int SemesterCount { get; set; }

        public decimal Fees { get; set; }

        public bool Status { get; set; } = true;

        public Department? Department { get; set; }
        public ICollection<Student>? Students { get; set; }

        public ICollection<Subject>? Subjects { get; set; }
    }
}