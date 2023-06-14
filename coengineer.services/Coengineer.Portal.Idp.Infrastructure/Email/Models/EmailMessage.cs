using System.Collections.Generic;
using System.Linq;
using MimeKit;

namespace Coengineer.Portal.Idp.Infrastructure
{
    public class EmailMessage
    {
        public List<MailboxAddress> To { get; set; }

        public string Subject { get; set; }

        public string Content { get; set; }

        public string ActionUrl { get; set; }

        public EmailType EmailType { get; set; }

        public EmailMessage(
            EmailType emailType,
            IList<string> to, 
            string subject, 
            string content, 
            string actionUrl)
        {
            Initialize(emailType, to, subject, content, actionUrl);
        }

        public EmailMessage(
            EmailType emailType,
            string to,
            string subject,
            string content,
            string actionUrl)
        {
            Initialize(emailType, new List<string>() { to }, subject, content, actionUrl);
        }

        public EmailMessage(
            EmailType emailType,
            string to,
            string actionUrl)
        {
            Initialize(emailType, new List<string>() { to }, string.Empty, string.Empty, actionUrl);
        }

        private void Initialize(EmailType emailType,
            IList<string> to,
            string subject,
            string content,
            string actionUrl)
        {
            EmailType = emailType;
            To = new List<MailboxAddress>();
            To.AddRange(to.Select(x => new MailboxAddress(x)));

            Subject = subject;
            Content = content;
            ActionUrl = actionUrl;
        } 
    }
}
