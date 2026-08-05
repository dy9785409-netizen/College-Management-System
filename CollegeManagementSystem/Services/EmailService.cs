using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace CollegeManagementSystem.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(
            string receiverEmail,
            string subject,
            string message)
        {
            var senderName = _configuration["EmailSettings:SenderName"];
            var senderEmail = _configuration["EmailSettings:SenderEmail"];
            var appPassword = _configuration["EmailSettings:AppPassword"];
            var smtpServer = _configuration["EmailSettings:SmtpServer"];
            var port = int.Parse(_configuration["EmailSettings:Port"] ?? "587");

            var email = new MimeMessage();

            email.From.Add(new MailboxAddress(senderName, senderEmail));
            email.To.Add(MailboxAddress.Parse(receiverEmail));

            email.Subject = subject;

            email.Body = new TextPart("html")
            {
                Text = message
            };

            using var smtp = new SmtpClient();

            try
            {
                await smtp.ConnectAsync(
                    smtpServer,
                    port,
                    SecureSocketOptions.StartTls);

                await smtp.AuthenticateAsync(
                    senderEmail,
                    appPassword);

                await smtp.SendAsync(email);

                await smtp.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                throw new Exception("Email Sending Error: " + ex.ToString());
            }
        }
    }
}