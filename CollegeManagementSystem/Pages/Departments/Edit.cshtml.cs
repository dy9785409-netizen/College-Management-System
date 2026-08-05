using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Departments
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Department Department { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Department = await _context.Departments
                .FirstOrDefaultAsync(x => x.DepartmentId == id);

            if (Department == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var department = await _context.Departments
                .FirstOrDefaultAsync(x => x.DepartmentId == Department.DepartmentId);

            if (department == null)
                return NotFound();

            department.DepartmentCode = Department.DepartmentCode;
            department.DepartmentName = Department.DepartmentName;
            department.Description = Department.Description;
            department.Status = Department.Status;

            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}