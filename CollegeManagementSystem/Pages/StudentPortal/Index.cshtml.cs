using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CollegeManagementSystem.Pages.StudentPortal
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;
        public IndexModel(AppDbContext context) => _context = context;

        public Student? Student { get; private set; }
        public List<CollegeManagementSystem.Models.Attendance> Attendances { get; private set; } = new();
        public List<Mark> Marks { get; private set; } = new();
        public List<Fee> Fees { get; private set; } = new();

        public async Task OnGetAsync()
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(claim, out var userId))
                return;

            Student = await _context.Students
                .AsNoTracking()
                .Include(s => s.Department)
                .Include(s => s.Course)
                .FirstOrDefaultAsync(s => s.UserId == userId && !s.IsDeleted && s.Status);

            if (Student == null)
                return;

            Attendances = await _context.Attendances
                .AsNoTracking()
                .Include(a => a.Subject)
                .Where(a => a.StudentId == Student.StudentId && !a.IsDeleted)
                .OrderByDescending(a => a.AttendanceDate)
                .Take(50)
                .ToListAsync();

            Marks = await _context.Marks
                .AsNoTracking()
                .Include(m => m.Subject)
                .Include(m => m.Exam)
                .Where(m => m.StudentId == Student.StudentId && !m.IsDeleted)
                .OrderByDescending(m => m.MarkId)
                .ToListAsync();

            Fees = await _context.Fees
                .AsNoTracking()
                .Where(f => f.StudentId == Student.StudentId && !f.IsDeleted)
                .OrderByDescending(f => f.FeeId)
                .ToListAsync();
        }
    }
}
