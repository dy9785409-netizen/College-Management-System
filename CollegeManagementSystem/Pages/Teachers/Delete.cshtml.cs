using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Teachers
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Teacher Teacher { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Teacher = await _context.Teachers
                .Include(t => t.Department)
                .FirstOrDefaultAsync(t => t.TeacherId == id);

            if (Teacher == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var teacher = await _context.Teachers
                .FirstOrDefaultAsync(t => t.TeacherId == Teacher.TeacherId);

            if (teacher == null)
            {
                return NotFound();
            }

            // Soft Delete
            teacher.IsDeleted = true;
            teacher.Status = false;

            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}