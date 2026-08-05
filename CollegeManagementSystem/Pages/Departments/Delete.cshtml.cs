using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Departments
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Department Department { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Department = await _context.Departments
                .FirstOrDefaultAsync(d => d.DepartmentId == id);

            if (Department == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var department = await _context.Departments
                .FirstOrDefaultAsync(d => d.DepartmentId == Department.DepartmentId);

            if (department == null)
            {
                return NotFound();
            }

            // Soft Delete
            department.IsDeleted = true;
            department.Status = false;

            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}