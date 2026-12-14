using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CollegeManagementSystem.Pages.Marks
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;
        public IndexModel(AppDbContext context) => _context = context;

        public List<Mark> Marks { get; set; } = new();

        public async Task OnGetAsync()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var query = _context.Marks
                .Include(m => m.Student)
                .Include(m => m.Subject)
                .Include(m => m.Exam)
                .Where(m => !m.IsDeleted);

            if (!User.IsInRole("Admin"))
            {
                query = query.Where(m => m.Subject != null &&
                    m.Subject.Teacher != null && m.Subject.Teacher.UserId == userId);
            }

            Marks = await query.OrderByDescending(m => m.MarkId).ToListAsync();
        }
    }
}
