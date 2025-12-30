using System.Net;
using System.Net.Mail;

namespace MvcUserProject.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendPasswordResetEmailAsync(string toEmail, string resetToken)
        {
            try
            {
                var resetLink = $"http://localhost:5000/User/ResetPassword?token={resetToken}&email={toEmail}";

                var smtpServer = _configuration["EmailSettings:SmtpServer"] ?? "smtp.gmail.com";
                var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "587");
                var senderEmail = _configuration["EmailSettings:SenderEmail"] ?? "shilocuz.noreply@gmail.com";
                var senderPassword = _configuration["EmailSettings:SenderPassword"] ?? "your-gmail-app-password";

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(senderEmail, "SHI-LOCUZ"),
                    Subject = "Password Reset Request - SHI-LOCUZ",
                    Body = $@"
                        <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                            <h2 style='color: #667eea;'>🔐 Password Reset Request</h2>
                            <p>Hello,</p>
                            <p>You requested to reset your password for your SHI-LOCUZ account.</p>
                            <p>Click the button below to reset your password:</p>
                            <div style='text-align: center; margin: 30px 0;'>
                                <a href='{resetLink}' style='background: linear-gradient(45deg, #667eea, #764ba2); color: white; padding: 15px 30px; text-decoration: none; border-radius: 25px; font-weight: bold; display: inline-block;'>Reset Password</a>
                            </div>
                            <p><strong>This link will expire in 1 hour.</strong></p>
                            <p>If you didn't request this password reset, please ignore this email.</p>
                            <hr style='margin: 30px 0; border: none; border-top: 1px solid #eee;'>
                            <p style='color: #666; font-size: 12px;'>Best regards,<br>SHI-LOCUZ Team</p>
                        </div>
                    ",
                    IsBodyHtml = true
                };

                mailMessage.To.Add(toEmail);

                using var smtpClient = new SmtpClient(smtpServer, smtpPort)
                {
                    Credentials = new NetworkCredential(senderEmail, senderPassword),
                    EnableSsl = true
                };

                await smtpClient.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                // Log error but don't throw - fallback to showing link
                Console.WriteLine($"Email sending failed: {ex.Message}");
            }
        }
    }
}