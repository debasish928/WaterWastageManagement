using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace WaterWastageManagement.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendWelcomeEmailAsync(string userEmail, string userName, string otpCode = null)
        {
            var smtp = _config.GetSection("SmtpSettings");
            string senderEmail = smtp["SenderEmail"];
            string appPassword = smtp["AppPassword"];

            using var client = new SmtpClient(smtp["Server"], int.Parse(smtp["Port"]))
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(senderEmail, appPassword)
            };

            string body = string.IsNullOrEmpty(otpCode)
                ? $"Hi {userName}, welcome! Your account is active."
                : $"Hi {userName}, your verification code is: {otpCode}";

            var mail = new MailMessage(senderEmail, userEmail)
            {
                Subject = "Verification",
                Body = body,
                IsBodyHtml = true
            };

            await client.SendMailAsync(mail);
        }
    }
}