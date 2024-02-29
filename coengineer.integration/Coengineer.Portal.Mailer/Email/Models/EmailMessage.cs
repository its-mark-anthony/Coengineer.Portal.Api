using Coengineer.Portal.Shared;
using MimeKit;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Mailer.Email
{
    public class EmailMessage
    {
        public List<MailboxAddress> To { get; set; }

        public string Subject { get; set; }

        public string Content { get; set; }

        public string ActionUrl { get; set; }

        public EmailType EmailType { get; set; }

        public Dictionary<string, string> ContentValueList { get; set; }

        public FileData FileData { get; set; }

        public EmailMessage(
            EmailType emailType,
            IList<string> to,
            string subject,
            Dictionary<string, string> content,
            string actionUrl,
            FileData fileData = null)
        {
            Initialize(emailType, to, subject, content, actionUrl, fileData);
        }

        public EmailMessage(
            EmailType emailType,
            string to,
            string subject,
            Dictionary<string, string> content,
            string actionUrl)
        {
            Initialize(emailType, new List<string>() { to }, subject, content, actionUrl, null);
        }

        public EmailMessage(
            EmailType emailType,
            string to,
            string actionUrl)
        {
            Initialize(emailType, new List<string>() { to }, string.Empty, null, actionUrl, null);
        }

        private void Initialize(EmailType emailType,
            IList<string> to,
            string subject,
            Dictionary<string, string> content,
            string actionUrl,
            FileData fileData)
        {
            EmailType = emailType;
            To = new List<MailboxAddress>();
            To.AddRange(to.Select(x => new MailboxAddress(null, x)));

            Subject = subject;
            ContentValueList = content;
            ActionUrl = actionUrl;
            FileData = fileData;
        }
    }
}
