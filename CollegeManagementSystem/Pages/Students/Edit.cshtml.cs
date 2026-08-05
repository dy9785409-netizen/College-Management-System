using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Students
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Student Student { get; set; } = new();

        public SelectList DepartmentList { get; set; } = default!;
        public SelectList CourseList { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (Student == null)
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

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentId == Student.StudentId);

            if (student == null)
            {
                return NotFound();
            }

            // Update Student Details
            student.EnrollmentNo = Student.EnrollmentNo;
            student.FirstName = Student.FirstName;
            student.LastName = Student.LastName;
            student.Email = Student.Email;
            student.Phone = Student.Phone;
            student.DOB = Student.DOB;
            student.Gender = Student.Gender;
            student.Address = Student.Address;
            student.DepartmentId = Student.DepartmentId;
            student.CourseId = Student.CourseId;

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
                "DepartmentName",
                Student.DepartmentId);

            CourseList = new SelectList(
                courses,
                "CourseId",
                "CourseName",
                Student.CourseId);
        }
    }
}