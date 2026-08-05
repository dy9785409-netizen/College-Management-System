using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Teachers
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Teacher Teacher { get; set; } = new();

        public SelectList DepartmentList { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Teacher = await _context.Teachers
                .FirstOrDefaultAsync(t => t.TeacherId == id);

            if (Teacher == null)
                return NotFound();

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

            var teacher = await _context.Teachers
                .FirstOrDefaultAsync(t => t.TeacherId == Teacher.TeacherId);

            if (teacher == null)
                return NotFound();

            teacher.EmployeeCode = Teacher.EmployeeCode;
            teacher.DepartmentId = Teacher.DepartmentId;
            teacher.FirstName = Teacher.FirstName;
            teacher.LastName = Teacher.LastName;
            teacher.Phone = Teacher.Phone;
            teacher.Email = Teacher.Email;
            teacher.Qualification = Teacher.Qualification;
            teacher.Experience = Teacher.Experience;
            teacher.JoiningDate = Teacher.JoiningDate;
            teacher.Status = Teacher.Status;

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
                Teacher.DepartmentId);
        }
    }
}