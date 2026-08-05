using CollegeManagementSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Attendance
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Models.Attendance Attendance { get; set; } = new();

        public SelectList StudentList { get; set; } = default!;
        public SelectList SubjectList { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Attendance = await _context.Attendances
                .FirstOrDefaultAsync(a => a.AttendanceId == id);

            if (Attendance == null)
            {
                return NotFound();
            }

            await LoadDropdowns();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return Page();
            }

            var attendance = await _context.Attendances
                .FirstOrDefaultAsync(a => a.AttendanceId == Attendance.AttendanceId);

            if (attendance == null)
            {
                return NotFound();
            }

            attendance.StudentId = Attendance.StudentId;
            attendance.SubjectId = Attendance.SubjectId;
            attendance.AttendanceDate = Attendance.AttendanceDate;
            attendance.Status = Attendance.Status;
            attendance.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }

        private async Task LoadDropdowns()
        {
            var students = await _context.Students
                .Where(s => !s.IsDeleted && s.Status)
                .OrderBy(s => s.FirstName)
                .ToListAsync();

            var subjects = await _context.Subjects
                .Where(s => !s.IsDeleted)
                .OrderBy(s => s.SubjectName)
                .ToListAsync();

            StudentList = new SelectList(
                students,
                "StudentId",
                "FirstName",
                Attendance.StudentId);

            SubjectList = new SelectList(
                subjects,
                "SubjectId",
                "SubjectName",
                Attendance.SubjectId);
        }
    }
}