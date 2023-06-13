using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using Coengineer.Portal.Idp.Infrastructure.Properties;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Coengineer.Portal.Idp.Infrastructure
{
    public class EmailSender : IEmailSender
    {
        private readonly Assembly _emailAssembly;
        private readonly EmailConfig _emailConfig;
        private readonly List<string> _templates;

        private readonly Dictionary<EmailType, Func<EmailMessage, MimeMessage>> _emailMap;
        private readonly Dictionary<EmailType, string> _templateMap;

        public EmailSender(EmailConfig emailConfig)
        {
            _emailConfig = emailConfig;
            _emailAssembly = Assembly.GetExecutingAssembly();

            _templates = new List<string>(_emailAssembly.GetManifestResourceNames());
            _templateMap = new Dictionary<EmailType, string>()
            {
                { EmailType.ConfirmEmail, GetResourceNameByFileName("confirm-email.html") },
                { EmailType.ResetPassword, GetResourceNameByFileName("reset-password.html") }
            };

            _emailMap = new Dictionary<EmailType, Func<EmailMessage, MimeMessage>>()
            {
                { EmailType.ConfirmEmail, CreateConfirmEmailAsync },
                { EmailType.ResetPassword, CreateResetPasswordAsync }
            };
        }

        public async Task SendEmailAsync(EmailMessage message)
        {
            // For Reference: https://code-maze.com/send-email-with-attachments-aspnetcore-2/
            _emailMap.TryGetValue(message.EmailType, out var emailFunc);
            if (Equals(emailFunc, null)) return;

            var emailMessage = emailFunc(message);
            await SendAsync(emailMessage);
        }

        private MimeMessage CreateConfirmEmailAsync(EmailMessage message)
        {
            var emailMessage = new MimeMessage();
            emailMessage.From.Add(new MailboxAddress(_emailConfig.SmtpDisplayName, _emailConfig.SmtpFrom));
            emailMessage.To.AddRange(message.To);
            emailMessage.Subject = Resource.GetString(InfrastructureResource.VerifyEmail);

            // Attach body builder template
            _templateMap.TryGetValue(EmailType.ConfirmEmail, out var resourceName);

            var bodyBuilder = new BodyBuilder();
            using (Stream stream = _emailAssembly.GetManifestResourceStream(resourceName))
            using (StreamReader sourceReader = new(stream))
            {
                var htmlContent = sourceReader.ReadToEnd();
                htmlContent = htmlContent.Replace("{{action_url}}", message.ActionUrl);

                bodyBuilder.HtmlBody = htmlContent;
            }
            emailMessage.Body = bodyBuilder.ToMessageBody();
            return emailMessage;
        }

        private MimeMessage CreateResetPasswordAsync(EmailMessage message)
        {
            var emailMessage = new MimeMessage();
            emailMessage.From.Add(new MailboxAddress(_emailConfig.SmtpDisplayName,_emailConfig.SmtpFrom));
            emailMessage.To.AddRange(message.To);
            emailMessage.Subject = Resource.GetString(InfrastructureResource.ResetPassword);

            // Attach body builder template
            _templateMap.TryGetValue(EmailType.ResetPassword, out var resourceName);

            var bodyBuilder = new BodyBuilder();
            using (Stream stream = _emailAssembly.GetManifestResourceStream(resourceName))
            using (StreamReader sourceReader = new(stream))
            {
                var htmlContent = sourceReader.ReadToEnd();
                htmlContent = htmlContent.Replace("{{action_url}}", message.ActionUrl);

                bodyBuilder.HtmlBody = htmlContent;
            }
            emailMessage.Body = bodyBuilder.ToMessageBody();
            return emailMessage;
        }

        private string GetResourceNameByFileName(string fileName)
        {
            return _templates?.Find(template => template.Contains(fileName));
        }

        private async Task SendAsync(MimeMessage mailMessage)
        {
            using (var client = new SmtpClient())
            {
                try
                {
                    int.TryParse(_emailConfig.SmtpPort, out var smtpPort);
                    await client.ConnectAsync(_emailConfig.SmtpServer, smtpPort, SecureSocketOptions.StartTls);
                    client.AuthenticationMechanisms.Remove("XOAUTH2");
                    await client.AuthenticateAsync(_emailConfig.SmtpUser, _emailConfig.SmtpPassword);

                    await client.SendAsync(mailMessage);
                }
                catch (Exception ex)
                {
                    //log an error message or throw an exception or both.
                    throw;
                }
                finally
                {
                    await client.DisconnectAsync(true);
                    client.Dispose();
                }
            }
        }
    }
}
