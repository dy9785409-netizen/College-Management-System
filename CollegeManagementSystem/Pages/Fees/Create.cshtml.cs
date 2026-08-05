using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Fees
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Fee Fee { get; set; } = new();

        public SelectList StudentList { get; set; } = default!;

        public async Task OnGetAsync()
        {
            await LoadStudents();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadStudents();
                return Page();
            }

            // Due Amount Calculate
            Fee.DueAmount = Fee.TotalAmount - Fee.PaidAmount;

            Fee.CreatedDate = DateTime.Now;
            Fee.IsDeleted = false;

            _context.Fees.Add(Fee);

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
                "FirstName");
        }
    }
}