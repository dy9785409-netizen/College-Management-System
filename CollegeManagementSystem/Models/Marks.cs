using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Models
{
    public class Mark : BaseEntity
    {
        [Key]
        public int MarkId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public int SubjectId { get; set; }

        [Required]
        public int ExamId { get; set; }

        [Required]
        public int ObtainedMarks { get; set; }

        [Required]
        public int TotalMarks { get; set; }

        [StringLength(5)]
        public string? Grade { get; set; }

        // Navigation Properties
        public Student? Student { get; set; }

        public Subject? Subject { get; set; }

        public Exam? Exam { get; set; }
    }
}