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
            var userId = int.Parse(User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier)!);

            if (User.IsInRole("Admin"))
            {
                TotalStudents = await _context.Students.CountAsync(s => !s.IsDeleted && s.Status);
                TotalTeachers = await _context.Teachers.CountAsync(t => !t.IsDeleted);
                TotalCourses = await _context.Courses.CountAsync(c => !c.IsDeleted);
                TotalDepartments = await _context.Departments.CountAsync(d => !d.IsDeleted);
                TotalFees = await _context.Fees.Where(f => !f.IsDeleted).SumAsync(f => (decimal?)f.TotalAmount) ?? 0;
                TotalFeesCollected = await _context.Fees.Where(f => !f.IsDeleted).SumAsync(f => (decimal?)f.PaidAmount) ?? 0;
                PendingFees = await _context.Fees.Where(f => !f.IsDeleted).SumAsync(f => (decimal?)f.DueAmount) ?? 0;
                RecentStudents = await _context.Students.Include(s => s.Course)
                    .Where(s => !s.IsDeleted).OrderByDescending(s => s.StudentId).Take(5).ToListAsync();
                RecentFees = await _context.Fees.Include(f => f.Student)
                    .Where(f => !f.IsDeleted).OrderByDescending(f => f.FeeId).Take(5).ToListAsync();
                return;
            }

            if (User.IsInRole("Teacher"))
            {
                var assignedStudents = _context.StudentSubjects
                    .Where(ss => !ss.IsDeleted && !ss.Subject!.IsDeleted &&
                                 ss.Subject.Teacher != null && ss.Subject.Teacher.UserId == userId)
                    .Select(ss => ss.Student!)
                    .Where(s => !s.IsDeleted && s.Status)
                    .Distinct();

                TotalStudents = await assignedStudents.CountAsync();
                RecentStudents = await assignedStudents.Include(s => s.Course)
                    .OrderBy(s => s.FirstName).Take(5).ToListAsync();
                return;
            }

            if (User.IsInRole("Student"))
            {
                var ownStudent = _context.Students.Where(s =>
                    s.UserId == userId && !s.IsDeleted && s.Status);
                TotalStudents = await ownStudent.CountAsync();
                RecentStudents = await ownStudent.Include(s => s.Course).ToListAsync();

                var ownFees = _context.Fees.Where(f =>
                    !f.IsDeleted && f.Student != null && f.Student.UserId == userId);
                TotalFees = await ownFees.SumAsync(f => (decimal?)f.TotalAmount) ?? 0;
                TotalFeesCollected = await ownFees.SumAsync(f => (decimal?)f.PaidAmount) ?? 0;
                PendingFees = await ownFees.SumAsync(f => (decimal?)f.DueAmount) ?? 0;
            }
        }
    }
}