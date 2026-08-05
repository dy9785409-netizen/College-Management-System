using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Fees
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Fee Fee { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Fee = await _context.Fees
                .Include(f => f.Student)
                .FirstOrDefaultAsync(f => f.FeeId == id);

            if (Fee == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var fee = await _context.Fees
                .FirstOrDefaultAsync(f => f.FeeId == Fee.FeeId);

            if (fee == null)
            {
                return NotFound();
            }

            // Soft Delete
            fee.IsDeleted = true;

            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}