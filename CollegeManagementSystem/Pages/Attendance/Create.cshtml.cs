using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Attendance
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Models.Attendance Attendance { get; set; } = new();

        public SelectList StudentList { get; set; } = default!;
        public SelectList SubjectList { get; set; } = default!;

        public async Task OnGetAsync()
        {
            await LoadDropdowns();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return Page();
            }

            Attendance.CreatedDate = DateTime.Now;
            Attendance.IsDeleted = false;

            _context.Attendances.Add(Attendance);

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
                "FirstName");

            SubjectList = new SelectList(
                subjects,
                "SubjectId",
                "SubjectName");
        }
    }
}