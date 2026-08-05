using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Courses
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Course Course { get; set; } = new();

        public SelectList DepartmentList { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Course = await _context.Courses
                .FirstOrDefaultAsync(c => c.CourseId == id);

            if (Course == null)
            {
                return NotFound();
            }

            await LoadDepartments();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadDepartments();
                return Page();
            }

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.CourseId == Course.CourseId);

            if (course == null)
            {
                return NotFound();
            }

            course.DepartmentId = Course.DepartmentId;
            course.CourseCode = Course.CourseCode;
            course.CourseName = Course.CourseName;
            course.Duration = Course.Duration;
            course.SemesterCount = Course.SemesterCount;
            course.Fees = Course.Fees;
            course.Status = Course.Status;

            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }

        private async Task LoadDepartments()
        {
            var departments = await _context.Departments
                .Where(d => !d.IsDeleted && d.Status)
                .OrderBy(d => d.DepartmentName)
                .ToListAsync();

            DepartmentList = new SelectList(
                departments,
                "DepartmentId",
                "DepartmentName",
                Course.DepartmentId);
        }
    }
}