using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Marks
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Mark Mark { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var mark = await _context.Marks
                .Include(m => m.Student)
                .Include(m => m.Subject)
                .Include(m => m.Exam)
                .FirstOrDefaultAsync(m =>
                    m.MarkId == id && !m.IsDeleted);

            if (mark == null)
                return NotFound();

            Mark = mark;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var mark = await _context.Marks
                .FirstOrDefaultAsync(m =>
                    m.MarkId == id && !m.IsDeleted);

            if (mark == null)
                return NotFound();

            // Soft Delete
            mark.IsDeleted = true;

            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}