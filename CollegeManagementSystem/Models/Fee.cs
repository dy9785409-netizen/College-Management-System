using CollegeManagementSystem.Enums;
using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Models
{
    public class Fee : BaseEntity
    {
        [Key]
        public int FeeId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public decimal TotalAmount { get; set; }

        public decimal PaidAmount { get; set; }

        public decimal DueAmount { get; set; }

        public DateTime PaymentDate { get; set; }

        [StringLength(50)]
        public string? PaymentMode { get; set; }

        public FeeStatus Status { get; set; }

        // Navigation Property
        public Student? Student { get; set; }
    }
}