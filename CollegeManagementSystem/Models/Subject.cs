using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Models
{
    public class Subject : BaseEntity
    {
        [Key]
        public int SubjectId { get; set; }

        [Required]
        [StringLength(20)]
        public string SubjectCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string SubjectName { get; set; } = string.Empty;

        [Required]
        public int Semester { get; set; }

        public int Credits { get; set; }

        // Foreign Keys
        public int CourseId { get; set; }

        public int TeacherId { get; set; }

        // Navigation Properties
        public Course? Course { get; set; }

        public Teacher? Teacher { get; set; }

        public ICollection<StudentSubject>? StudentSubjects { get; set; }
        public ICollection<Attendance>? Attendances { get; set; }

        public ICollection<Mark>? Marks { get; set; }
    }
}