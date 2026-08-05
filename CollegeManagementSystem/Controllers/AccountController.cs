using CollegeManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace CollegeManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly EmailService _emailService;

        public AccountController(EmailService emailService)
        {
            _emailService = emailService;
        }

        // Forgot Password Page
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // Send OTP
        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            try
            {
                string otp = new Random().Next(100000, 999999).ToString();

                HttpContext.Session.SetString("OTP", otp);
                HttpContext.Session.SetString("Email", email);

                await _emailService.SendEmailAsync(
                    email,
                    "College Management System - OTP",
                    $"<h2>Your OTP is: {otp}</h2>"
                );

                TempData["Success"] = "OTP sent successfully.";

                return RedirectToAction("VerifyOTP");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View();
            }
        }

        // Verify OTP Page
        [HttpGet]
        public IActionResult VerifyOTP()
        {
            return View();
        }

        // Verify OTP
        [HttpPost]
        public IActionResult VerifyOTP(string otp)
        {
            var sessionOtp = HttpContext.Session.GetString("OTP");

            if (otp == sessionOtp)
            {
                return RedirectToAction("ResetPassword");
            }

            TempData["Error"] = "Invalid OTP";
            return View();
        }

        // Reset Password Page
        [HttpGet]
        public IActionResult ResetPassword()
        {
            return View();
        }

        // Save New Password
        [HttpPost]
        public IActionResult ResetPassword(string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                TempData["Error"] = "Passwords do not match.";
                return View();
            }

            // Database Update Code
            TempData["Success"] = "Password changed successfully.";

            return RedirectToAction("Login");
        }

        // Login Page
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
    }
}