using System;
using System.Threading.Tasks;
using Coengineer.Portal.Idp.Infrastructure;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Idp.Domain
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;
        private readonly IEmailSender _emailSender;

        public EmailService(
            ILogger<EmailService> logger,
            IEnvironmentService environmentService)
        {
            _logger = logger;
            _emailSender = new EmailSender(new EmailConfig()
            {
                SmtpServer = environmentService.SmtpServer,
                SmtpPort = environmentService.SmtpPort,
                SmtpFrom = environmentService.SmtpFrom,
                SmtpUser = environmentService.SmtpUser,
                SmtpPassword = environmentService.SmtpPassword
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
