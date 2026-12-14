
using CollegeManagementSystem.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; //abhi add hua hai
namespace CollegeManagementSystem.Models

{
    [Table("Students")]
   
        public class Student : BaseEntity
    {
        [Key]
        public int StudentId { get; set; }

        // Nullable during rollout so existing student rows remain valid until accounts are linked.
        public int? UserId { get; set; }

        [Required]
        [StringLength(20)]
        public string EnrollmentNo { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? LastName { get; set; }

        [Required]
    public Gender   Gender { get; set; }

    public DateTime DOB { get; set; }

        [Required]
        [Phone]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Phone number must be exactly 10 digits.")]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        public string? Address { get; set; }

        public int DepartmentId { get; set; }

        public int CourseId { get; set; }

        public DateTime AdmissionDate { get; set; }

        public int CurrentSemester { get; set; }

        public bool Status { get; set; } = true;

        // Navigation Properties
        public Department? Department { get; set; }
        public Course? Course { get; set; }

        public ICollection<StudentSubject>? StudentSubjects { get; set; }
        public ICollection<Attendance>? Attendances { get; set; }
        public ICollection<Mark>? Marks { get; set; }

        public ICollection<Fee>? Fees { get; set; }

    }
}