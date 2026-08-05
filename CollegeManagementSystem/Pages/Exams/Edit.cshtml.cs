using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Exams
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Exam Exam { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Exam = await _context.Exams.FirstOrDefaultAsync(x => x.ExamId == id);

            if (Exam == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var examInDb = await _context.Exams
                .FirstOrDefaultAsync(x => x.ExamId == Exam.ExamId);

            if (examInDb == null)
            {
                return NotFound();
            }

            examInDb.ExamName = Exam.ExamName;
            examInDb.Semester = Exam.Semester;
            examInDb.ExamDate = Exam.ExamDate;
            examInDb.TotalMarks = Exam.TotalMarks;
            examInDb.Status = Exam.Status;

            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}