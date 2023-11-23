using Coengineer.Portal.Core.Config;
using Coengineer.Portal.Mailer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Core
{
    public static class CoreMailerConfiguration
    {
        public static IServiceCollection ConfigureMailer(this IServiceCollection services,
            IMicroserviceSecrets secretsConfig)
        {
            services.AddSingleton<IEmailService, EmailService>(service =>
            {
                var logger = service.GetRequiredService<ILogger<EmailService>>();
                return new EmailService(logger, new Mailer.Email.EmailConfig
                {
                    SmtpServer = secretsConfig.SmtpServer,
                    SmtpPort = secretsConfig.SmtpPort,
                    SmtpFrom = secretsConfig.SmtpFrom,
                    SmtpUser = secretsConfig.SmtpUser,
                    SmtpPassword = secretsConfig.SmtpPassword
                });
            });
            return services;
        }
    }
}
