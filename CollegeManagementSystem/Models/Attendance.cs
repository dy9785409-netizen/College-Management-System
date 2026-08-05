using CollegeManagementSystem.Enums;
using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Models
{
    public class Attendance : BaseEntity
    {
        [Key]
        public int AttendanceId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public int SubjectId { get; set; }

        [Required]
        public DateTime AttendanceDate { get; set; }

        [Required]
        public AttendanceStatus Status { get; set; }

        // Navigation Properties
        public Student? Student { get; set; }

        public Subject? Subject { get; set; }
    }
}