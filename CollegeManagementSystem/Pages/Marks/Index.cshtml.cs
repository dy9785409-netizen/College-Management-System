using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Marks
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Mark> Marks { get; set; } = new();

        public async Task OnGetAsync()
        {
            Marks = await _context.Marks
                .Include(m => m.Student)
                .Include(m => m.Subject)
                .Include(m => m.Exam)
                .Where(m => !m.IsDeleted)
                .OrderByDescending(m => m.MarkId)
                .ToListAsync();
        }
    }
}