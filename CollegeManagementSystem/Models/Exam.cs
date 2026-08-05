using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Models
{
    public class Exam : BaseEntity
    {
        [Key]
        public int ExamId { get; set; }

        [Required]
        [StringLength(100)]
        public string ExamName { get; set; } = string.Empty;

        [Required]
        public int Semester { get; set; }

        [Required]
        public DateTime ExamDate { get; set; }

        [Required]
        public int TotalMarks { get; set; }

        public bool Status { get; set; } = true;

        public ICollection<Mark>? Marks { get; set; }
    }
}