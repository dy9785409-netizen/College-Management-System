using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Models
{
    public class Teacher : BaseEntity
    {
        [Key]
        public int TeacherId { get; set; }

        // Nullable during rollout so existing teacher rows remain valid until accounts are linked.
        public int? UserId { get; set; }

        [Required]
        [StringLength(20)]
        public string EmployeeCode { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? LastName { get; set; }

        [Required]
        [Phone]
        [RegularExpression(@"^[0-9]{10}$",
            ErrorMessage = "Phone number must be exactly 10 digits.")]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        public string? Qualification { get; set; }

        public int Experience { get; set; }

        public DateTime JoiningDate { get; set; }

        public bool Status { get; set; } = true;

        public int DepartmentId { get; set; }

        public Department? Department { get; set; }

        public ICollection<Subject>? Subjects { get; set; }
    }
}