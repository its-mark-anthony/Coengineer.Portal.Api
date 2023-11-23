using Coengineer.Portal.Mailer.Email;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Mailer
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;
        private readonly IEmailSender _emailSender;

        public EmailService(
            ILogger<EmailService> logger,
            EmailConfig config)
        {
            _logger = logger;
            _emailSender = new EmailSender(new EmailConfig()
            {
                SmtpServer = config.SmtpServer,
                SmtpPort = config.SmtpPort,
                SmtpFrom = config.SmtpFrom,
                SmtpUser = config.SmtpUser,
                SmtpPassword = config.SmtpPassword
            });
        }

        public async Task SendEmailAsync(EmailMessage message)
        {
            try
            {
                await _emailSender.SendEmailAsync(message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
        }
    }
}
