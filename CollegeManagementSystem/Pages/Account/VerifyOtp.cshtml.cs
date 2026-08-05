using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Pages.Account
{
    public class VerifyOtpModel : PageModel
    {
        [BindProperty]
        [Required]
        public string Otp { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("PasswordResetOtp")))
            {
                return RedirectToPage("/Account/ForgotPassword");
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            var savedOtp = HttpContext.Session.GetString("PasswordResetOtp");
            var expiryString = HttpContext.Session.GetString("PasswordResetOtpExpiry");

            if (string.IsNullOrEmpty(savedOtp) || string.IsNullOrEmpty(expiryString))
            {
                ErrorMessage = "OTP has expired. Please request a new OTP.";
                return Page();
            }

            // Parse expiry correctly (UTC)
            var expiry = DateTime.Parse(
                expiryString,
                null,
                System.Globalization.DateTimeStyles.RoundtripKind);

            // Check if OTP has expired
            if (DateTime.UtcNow >= expiry)
            {
                HttpContext.Session.Remove("PasswordResetOtp");
                HttpContext.Session.Remove("PasswordResetOtpExpiry");

                ErrorMessage = "OTP has expired. Please request a new OTP.";
                return Page();
            }

            // Check OTP
            if (Otp != savedOtp)
            {
                ErrorMessage = "Invalid OTP. Please enter the correct OTP.";
                return Page();
            }

            // OTP verified
            HttpContext.Session.SetString("OtpVerified", "true");

            return RedirectToPage("/Account/ResetPassword");
        }
    }
}