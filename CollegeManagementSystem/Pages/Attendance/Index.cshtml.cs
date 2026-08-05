using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Attendance
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<Models.Attendance> Attendances { get; set; }
            = new List<Models.Attendance>();

        public async Task OnGetAsync()
        {
            Attendances = await _context.Attendances
                .Include(a => a.Student)
                .Include(a => a.Subject)
                .Where(a => !a.IsDeleted)
                .OrderByDescending(a => a.AttendanceDate)
                .ToListAsync();
        }
    }
}