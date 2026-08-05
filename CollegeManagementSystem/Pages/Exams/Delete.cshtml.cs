using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Exams
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Exam Exam { get; set; } = new();

        // Record Load
        public async Task<IActionResult> OnGetAsync(int id)
        {
            Exam = await _context.Exams
                .FirstOrDefaultAsync(x => x.ExamId == id);

            if (Exam == null)
            {
                return NotFound();
            }

            return Page();
        }

        // Record Delete
        public async Task<IActionResult> OnPostAsync()
        {
            var exam = await _context.Exams
                .FirstOrDefaultAsync(x => x.ExamId == Exam.ExamId);

            if (exam == null)
            {
                return NotFound();
            }

            _context.Exams.Remove(exam);

            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}