using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Attendance
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Models.Attendance Attendance { get; set; } = new();

        // Delete Page Load
        public async Task<IActionResult> OnGetAsync(int id)
        {
            Attendance = await _context.Attendances
                .Include(a => a.Student)
                .Include(a => a.Subject)
                .FirstOrDefaultAsync(a => a.AttendanceId == id);

            if (Attendance == null)
            {
                return NotFound();
            }

            return Page();
        }

        // Delete Record
        public async Task<IActionResult> OnPostAsync()
        {
            var attendance = await _context.Attendances
                .FirstOrDefaultAsync(a => a.AttendanceId == Attendance.AttendanceId);

            if (attendance == null)
            {
                return NotFound();
            }

            // Soft Delete
            attendance.IsDeleted = true;

            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}