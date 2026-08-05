using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Results
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public int? StudentId { get; set; }

        public SelectList StudentList { get; set; } =
            new SelectList(Enumerable.Empty<object>());

        public Student? Student { get; set; }

        public List<Mark> Marks { get; set; } = new();

        public int TotalObtained { get; set; }
        public int TotalMaximum { get; set; }
        public double Percentage { get; set; }
        public string OverallGrade { get; set; } = "";
        public string ResultStatus { get; set; } = "";

        public async Task OnGetAsync()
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

            StudentList = new SelectList(
                students,
                "StudentId",
                "FullName",
                StudentId
            );

            if (StudentId == null)
                return;

            Student = await _context.Students
                .Include(s => s.Department)
                .Include(s => s.Course)
                .FirstOrDefaultAsync(s =>
                    s.StudentId == StudentId);

            Marks = await _context.Marks
                .Include(m => m.Subject)
                .Include(m => m.Exam)
                .Where(m =>
                    m.StudentId == StudentId &&
                    !m.IsDeleted)
                .ToListAsync();

            if (Marks.Any())
            {
                TotalObtained = Marks.Sum(m => m.ObtainedMarks);
                TotalMaximum = Marks.Sum(m => m.TotalMarks);

                Percentage = TotalMaximum > 0
                    ? (double)TotalObtained / TotalMaximum * 100
                    : 0;

                OverallGrade = CalculateGrade(Percentage);

                ResultStatus = Marks.Any(m =>
                    m.ObtainedMarks < m.TotalMarks * 0.33)
                    ? "Fail"
                    : "Pass";
            }
        }

        private string CalculateGrade(double percentage)
        {
            if (percentage >= 90) return "A+";
            if (percentage >= 80) return "A";
            if (percentage >= 70) return "B";
            if (percentage >= 60) return "C";
            if (percentage >= 50) return "D";

            return "F";
        }
    }
}