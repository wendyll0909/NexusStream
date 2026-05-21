using System.Net;
using System.Net.Mail;

namespace NexusStream.API.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> SendOtpEmailAsync(string toEmail, string otpCode)
        {
            try
            {
                var smtpHost = Environment.GetEnvironmentVariable("SMTP_HOST");
                var smtpPort = int.Parse(Environment.GetEnvironmentVariable("SMTP_PORT") ?? "587");
                var smtpUser = Environment.GetEnvironmentVariable("SMTP_USER");
                var smtpPass = Environment.GetEnvironmentVariable("SMTP_PASS");
                var fromEmail = Environment.GetEnvironmentVariable("FROM_EMAIL") ?? smtpUser;

                if (string.IsNullOrEmpty(smtpHost))
                {
                    _logger.LogWarning("SMTP not configured - Email would be sent to {ToEmail}: OTP {OtpCode}", toEmail, otpCode);
                    return true; // Return true in development
                }

                using var client = new SmtpClient(smtpHost, smtpPort);
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential(smtpUser, smtpPass);

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail ?? smtpUser ?? "w.erosido.463496@umindanao.edu.ph"),
                    Subject = "NexusStream Login Verification Code",
                    Body = $@"
                        <html>
                        <body style='font-family: Arial, sans-serif;'>
                            <div style='max-width: 500px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 10px;'>
                                <h2 style='color: #7c3aed;'>NexusStream ISCMS</h2>
                                <h3>Your Verification Code</h3>
                                <p>Please use the following code to complete your login:</p>
                                <div style='font-size: 32px; font-weight: bold; text-align: center; padding: 20px; background: #f3f4f6; border-radius: 8px; letter-spacing: 5px;'>
                                    {otpCode}
                                </div>
                                <p style='color: #666; font-size: 12px; margin-top: 20px;'>This code will expire in 5 minutes.</p>
                                <p style='color: #666; font-size: 12px;'>If you didn't request this, please ignore this email.</p>
                            </div>
                        </body>
                        </html>",
                    IsBodyHtml = true
                };
                mailMessage.To.Add(toEmail);

                await client.SendMailAsync(mailMessage);
                _logger.LogInformation("OTP email sent to {ToEmail}", toEmail);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send OTP email to {ToEmail}", toEmail);
                return false;
            }
        }
    }
}