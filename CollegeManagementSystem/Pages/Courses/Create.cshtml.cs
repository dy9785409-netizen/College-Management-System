using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Courses
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Course Course { get; set; } = new();

        public SelectList DepartmentList { get; set; } = default!;

        public async Task OnGetAsync()
        {
            await LoadDepartments();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadDepartments();
                return Page();
            }

            Course.CreatedDate = DateTime.Now;
            Course.IsDeleted = false;

            _context.Courses.Add(Course);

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
                "DepartmentName");
        }
    }
}