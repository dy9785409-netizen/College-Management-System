using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Models
{
    public class Role : BaseEntity
    {
        [Key]
        public int RoleId { get; set; }

        [Required]
        [StringLength(50)]
        public string RoleName { get; set; } = string.Empty;
    }
}