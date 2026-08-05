using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.Fees
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<Fee> Fees { get; set; } = new List<Fee>();

        public async Task OnGetAsync()
        {
            Fees = await _context.Fees
                .Include(f => f.Student)
                .Where(f => !f.IsDeleted)
                .OrderByDescending(f => f.PaymentDate)
                .ToListAsync();
        }
    }
}