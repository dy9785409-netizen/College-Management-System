using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Fees
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Fee Fee { get; set; } = new();

        public SelectList StudentList { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Fee = await _context.Fees
                .FirstOrDefaultAsync(f => f.FeeId == id);

            if (Fee == null)
            {
                return NotFound();
            }

            await LoadStudents();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadStudents();
                return Page();
            }

            var fee = await _context.Fees
                .FirstOrDefaultAsync(f => f.FeeId == Fee.FeeId);

            if (fee == null)
            {
                return NotFound();
            }

            fee.StudentId = Fee.StudentId;
            fee.TotalAmount = Fee.TotalAmount;
            fee.PaidAmount = Fee.PaidAmount;
            fee.DueAmount = Fee.TotalAmount - Fee.PaidAmount;
            fee.PaymentDate = Fee.PaymentDate;
            fee.PaymentMode = Fee.PaymentMode;
            fee.Status = Fee.Status;
            fee.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }

        private async Task LoadStudents()
        {
            var students = await _context.Students
                .Where(s => !s.IsDeleted && s.Status)
                .OrderBy(s => s.FirstName)
                .ToListAsync();

            StudentList = new SelectList(
                students,
                "StudentId",
                "FirstName",
                Fee.StudentId);
        }
    }
}