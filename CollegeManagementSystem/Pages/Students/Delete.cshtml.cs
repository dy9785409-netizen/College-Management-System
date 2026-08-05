using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Students
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Student Student { get; set; } = default!;

        // GET: /Students/Delete/5
        public async Task<IActionResult> OnGetAsync(int id)
        {
            Student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (Student == null)
            {
                return NotFound();
            }

            return Page();
        }

        // POST: /Students/Delete/5
        public async Task<IActionResult> OnPostAsync()
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentId == Student.StudentId);

            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}