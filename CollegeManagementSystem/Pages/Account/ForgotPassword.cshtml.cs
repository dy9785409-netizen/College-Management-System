using CollegeManagementSystem.Data;
using CollegeManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace CollegeManagementSystem.Pages.Account
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly EmailService _emailService;

        public ForgotPasswordModel(
            AppDbContext context,
            EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [BindProperty]
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == Email);

            if (user == null)
            {
                ErrorMessage = "No user found with this email address.";
                return Page();
            }

            // Generate secure 6-digit OTP
            var otp = RandomNumberGenerator
                .GetInt32(100000, 1000000)
                .ToString();

            // Store OTP temporarily in Session
            HttpContext.Session.SetString(
                "PasswordResetOtp",
                otp);

            HttpContext.Session.SetString(
                "PasswordResetEmail",
                Email);

            HttpContext.Session.SetString(
                "PasswordResetOtpExpiry",
                DateTime.UtcNow.AddMinutes(5).ToString("O"));

            // Email content
            var message = $@"
                <h2>College Management System</h2>

                <p>Your password reset OTP is:</p>

                <h1>{otp}</h1>

                <p>This OTP is valid for 5 minutes.</p>

                <p>If you did not request a password reset,
                please ignore this email.</p>
            ";

            try
            {
                await _emailService.SendEmailAsync(
                    Email,
                    "Password Reset OTP - College Management System",
                    message);
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                return Page();
            }

            return RedirectToPage("/Account/VerifyOtp");
        }
    }
}