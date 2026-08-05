using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Marks
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Mark Mark { get; set; } = new();

        public SelectList StudentList { get; set; } =
            new SelectList(Enumerable.Empty<object>());

        public SelectList SubjectList { get; set; } =
            new SelectList(Enumerable.Empty<object>());

        public SelectList ExamList { get; set; } =
            new SelectList(Enumerable.Empty<object>());

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var mark = await _context.Marks
                .FirstOrDefaultAsync(m =>
                    m.MarkId == id && !m.IsDeleted);

            if (mark == null)
                return NotFound();

            Mark = mark;

            await LoadDropdowns();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Mark.TotalMarks <= 0)
            {
                ModelState.AddModelError(
                    "Mark.TotalMarks",
                    "Total Marks must be greater than 0.");
            }

            if (Mark.ObtainedMarks > Mark.TotalMarks)
            {
                ModelState.AddModelError(
                    "Mark.ObtainedMarks",
                    "Obtained Marks cannot be greater than Total Marks.");
            }

            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return Page();
            }

            var existingMark = await _context.Marks
                .FirstOrDefaultAsync(m => m.MarkId == Mark.MarkId);

            if (existingMark == null)
                return NotFound();

            existingMark.StudentId = Mark.StudentId;
            existingMark.SubjectId = Mark.SubjectId;
            existingMark.ExamId = Mark.ExamId;
            existingMark.ObtainedMarks = Mark.ObtainedMarks;
            existingMark.TotalMarks = Mark.TotalMarks;

            double percentage =
                (double)Mark.ObtainedMarks / Mark.TotalMarks * 100;

            if (percentage >= 90)
                existingMark.Grade = "A+";
            else if (percentage >= 80)
                existingMark.Grade = "A";
            else if (percentage >= 70)
                existingMark.Grade = "B";
            else if (percentage >= 60)
                existingMark.Grade = "C";
            else if (percentage >= 50)
                existingMark.Grade = "D";
            else
                existingMark.Grade = "F";

            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private async Task LoadDropdowns()
        {
            var students = await _context.Students
                .Where(s => !s.IsDeleted && s.Status)
                .Select(s => new
                {
                    s.StudentId,
                    FullName = s.EnrollmentNo + " - " +
                               s.FirstName + " " +
                               (s.LastName ?? "")
                })
                .ToListAsync();

            var subjects = await _context.Subjects
                .Where(s => !s.IsDeleted)
                .ToListAsync();

            var exams = await _context.Exams
                .Where(e => !e.IsDeleted && e.Status)
                .ToListAsync();

            StudentList = new SelectList(
                students, "StudentId", "FullName", Mark.StudentId);

            SubjectList = new SelectList(
                subjects, "SubjectId", "SubjectName", Mark.SubjectId);

            ExamList = new SelectList(
                exams, "ExamId", "ExamName", Mark.ExamId);
        }
    }
}