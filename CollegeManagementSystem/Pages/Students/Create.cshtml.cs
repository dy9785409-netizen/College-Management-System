using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Students
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Student Student { get; set; } = new();

        public SelectList DepartmentList { get; set; } = default!;
        public SelectList CourseList { get; set; } = default!;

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

            Student.CreatedDate = DateTime.Now;
            Student.Status = true;
            Student.IsDeleted = false;

            _context.Students.Add(Student);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }

        private async Task LoadDropdowns()
        {
            var departments = await _context.Departments
                .Where(d => !d.IsDeleted && d.Status)
                .ToListAsync();

            var courses = await _context.Courses
                .Where(c => !c.IsDeleted && c.Status)
                .ToListAsync();

            DepartmentList = new SelectList(
                departments,
                "DepartmentId",
                "DepartmentName");

            CourseList = new SelectList(
                courses,
                "CourseId",
                "CourseName");
        }
    }
}