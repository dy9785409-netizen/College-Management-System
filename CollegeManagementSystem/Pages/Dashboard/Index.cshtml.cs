using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace CollegeManagementSystem.Pages.Dashboard
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public int TotalStudents { get; set; }
        public int TotalTeachers { get; set; }
        public int TotalCourses { get; set; }
        public int TotalDepartments { get; set; }

        public decimal TotalFees { get; set; }
        public decimal TotalFeesCollected { get; set; }
        public decimal PendingFees { get; set; }

        public List<Student> RecentStudents { get; set; } = new();
        public List<Fee> RecentFees { get; set; } = new();

        public async Task OnGetAsync()
        {
            // Dashboard Counts
            TotalStudents = await _context.Students
                .CountAsync(s => !s.IsDeleted && s.Status);

            TotalTeachers = await _context.Teachers
                .CountAsync(t => !t.IsDeleted);

            TotalCourses = await _context.Courses
                .CountAsync(c => !c.IsDeleted);

            TotalDepartments = await _context.Departments
                .CountAsync(d => !d.IsDeleted);

            // Fee Summary
            TotalFees = await _context.Fees
                .Where(f => !f.IsDeleted)
                .SumAsync(f => (decimal?)f.TotalAmount) ?? 0;

            TotalFeesCollected = await _context.Fees
                .Where(f => !f.IsDeleted)
                .SumAsync(f => (decimal?)f.PaidAmount) ?? 0;

            PendingFees = await _context.Fees
                .Where(f => !f.IsDeleted)
                .SumAsync(f => (decimal?)f.DueAmount) ?? 0;

            // Recent 5 Students
            RecentStudents = await _context.Students
                .Include(s => s.Course)
                .Where(s => !s.IsDeleted)
                .OrderByDescending(s => s.StudentId)
                .Take(5)
                .ToListAsync();

            // Recent 5 Fee Payments
            RecentFees = await _context.Fees
                .Include(f => f.Student)
                .Where(f => !f.IsDeleted)
                .OrderByDescending(f => f.FeeId)
                .Take(5)
                .ToListAsync();
        }
    }
}