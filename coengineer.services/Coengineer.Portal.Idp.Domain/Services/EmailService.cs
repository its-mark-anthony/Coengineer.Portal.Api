using Coengineer.Portal.Core.Config;
using Coengineer.Portal.Idp.Infrastructure;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Idp.Domain
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;
        private readonly IEmailSender _emailSender;

        public EmailService(
            ILogger<EmailService> logger,
            IMicroserviceSecrets secretsConfig)
        {
            _logger = logger;
            _emailSender = new EmailSender(new EmailConfig()
            {
                SmtpServer = secretsConfig.SmtpServer,
                SmtpPort = secretsConfig.SmtpPort,
                SmtpFrom = secretsConfig.SmtpFrom,
                SmtpUser = secretsConfig.SmtpUser,
                SmtpPassword = secretsConfig.SmtpPassword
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
