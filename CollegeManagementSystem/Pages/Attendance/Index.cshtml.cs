using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CollegeManagementSystem.Pages.Attendance
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;
        public IndexModel(AppDbContext context) => _context = context;

        public IList<Models.Attendance> Attendances { get; set; } = new List<Models.Attendance>();

        public async Task OnGetAsync()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var query = _context.Attendances
                .Include(a => a.Student)
                .Include(a => a.Subject)
                .Where(a => !a.IsDeleted);

            if (!User.IsInRole("Admin"))
            {
                query = query.Where(a => a.Subject != null &&
                    a.Subject.Teacher != null && a.Subject.Teacher.UserId == userId);
            }

            Attendances = await query
                .OrderByDescending(a => a.AttendanceDate)
                .ToListAsync();
        }
    }
}
