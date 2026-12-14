using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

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
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = User.IsInRole("Admin");
            var isTeacher = User.IsInRole("Teacher");
            var isStudent = User.IsInRole("Student");

            var allowedStudents = _context.Students
                .Where(s => !s.IsDeleted && s.Status);

            if (isStudent)
            {
                allowedStudents = allowedStudents.Where(s => s.UserId == userId);
            }
            else if (isTeacher)
            {
                allowedStudents = allowedStudents.Where(s =>
                    s.StudentSubjects!.Any(ss =>
                        !ss.IsDeleted &&
                        !ss.Subject!.IsDeleted &&
                        ss.Subject.Teacher != null &&
                        ss.Subject.Teacher.UserId == userId));
            }
            else if (!isAdmin)
            {
                Response.StatusCode = StatusCodes.Status403Forbidden;
                return;
            }

            var students = await allowedStudents
                .Select(s => new
                {
                    s.StudentId,
                    FullName = s.EnrollmentNo + " - " + s.FirstName + " " + (s.LastName ?? "")
                })
                .ToListAsync();

            StudentList = new SelectList(students, "StudentId", "FullName", StudentId);

            // Students are always restricted to their own profile. A teacher can
            // view only students enrolled in at least one of their assigned subjects.
            if (isStudent)
            {
                StudentId = students.Select(s => (int?)s.StudentId).SingleOrDefault();
            }

            if (StudentId == null || !students.Any(s => s.StudentId == StudentId.Value))
                return;

            Student = await allowedStudents
                .Include(s => s.Department)
                .Include(s => s.Course)
                .FirstOrDefaultAsync(s => s.StudentId == StudentId.Value);

            if (Student == null)
                return;

            Marks = await _context.Marks
                .Include(m => m.Subject)
                .Include(m => m.Exam)
                .Where(m => m.StudentId == StudentId.Value && !m.IsDeleted)
                .ToListAsync();

            if (Marks.Any())
            {
                TotalObtained = Marks.Sum(m => m.ObtainedMarks);
                TotalMaximum = Marks.Sum(m => m.TotalMarks);
                Percentage = TotalMaximum > 0 ? (double)TotalObtained / TotalMaximum * 100 : 0;
                OverallGrade = CalculateGrade(Percentage);
                ResultStatus = Marks.Any(m => m.ObtainedMarks < m.TotalMarks * 0.33) ? "Fail" : "Pass";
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