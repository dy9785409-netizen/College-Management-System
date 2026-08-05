using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Pages.Account
{
    public class ResetPasswordModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public ResetPasswordModel(
            AppDbContext context,
            IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        [BindProperty]
        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; } = string.Empty;

        [BindProperty]
        [Required]
        [Compare("NewPassword")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }

        public string? SuccessMessage { get; set; }

        public IActionResult OnGet()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("PasswordResetEmail")))
            {
                return RedirectToPage("/Account/ForgotPassword");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var email = HttpContext.Session.GetString("PasswordResetEmail");

            if (string.IsNullOrEmpty(email))
            {
                ErrorMessage = "Session expired.";
                return Page();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == email);

            if (user == null)
            {
                ErrorMessage = "User not found.";
                return Page();
            }

            user.PasswordHash =
                _passwordHasher.HashPassword(user, NewPassword);

            user.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            HttpContext.Session.Remove("PasswordResetOtp");
            HttpContext.Session.Remove("PasswordResetEmail");
            HttpContext.Session.Remove("PasswordResetOtpExpiry");

            SuccessMessage = "Password changed successfully.";

            return RedirectToPage("/Account/Login");
        }
    }
}