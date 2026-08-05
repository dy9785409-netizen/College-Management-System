using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Models
{
    public class StudentSubject :BaseEntity
    {
        [Key]
        public int StudentSubjectId { get; set; }

        public int StudentId { get; set; }

        public int SubjectId { get; set; }

        public int Semester { get; set; }

        // Navigation Properties
        public Student? Student { get; set; }

        public Subject? Subject { get; set; }
    }
}