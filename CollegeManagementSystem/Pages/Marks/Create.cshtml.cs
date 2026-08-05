using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Marks
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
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

        public async Task OnGetAsync()
        {
            await LoadDropdowns();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Mark.TotalMarks <= 0)
            {
                ModelState.AddModelError(
                    "Mark.TotalMarks",
                    "Total Marks must be greater than 0."
                );
            }

            if (Mark.ObtainedMarks > Mark.TotalMarks)
            {
                ModelState.AddModelError(
                    "Mark.ObtainedMarks",
                    "Obtained Marks cannot be greater than Total Marks."
                );
            }

            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return Page();
            }

            double percentage =
                (double)Mark.ObtainedMarks / Mark.TotalMarks * 100;

            if (percentage >= 90)
                Mark.Grade = "A+";
            else if (percentage >= 80)
                Mark.Grade = "A";
            else if (percentage >= 70)
                Mark.Grade = "B";
            else if (percentage >= 60)
                Mark.Grade = "C";
            else if (percentage >= 50)
                Mark.Grade = "D";
            else
                Mark.Grade = "F";

            Mark.CreatedDate = DateTime.Now;
            Mark.IsDeleted = false;

            _context.Marks.Add(Mark);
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
                students,
                "StudentId",
                "FullName"
            );

            SubjectList = new SelectList(
                subjects,
                "SubjectId",
                "SubjectName"
            );

            ExamList = new SelectList(
                exams,
                "ExamId",
                "ExamName"
            );
        }
    }
}