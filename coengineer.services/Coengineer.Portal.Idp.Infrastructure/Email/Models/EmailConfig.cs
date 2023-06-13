namespace Coengineer.Portal.Idp.Infrastructure
{
    public class EmailConfig
    {
        public string SmtpServer { get; set; }

        public string SmtpPort { get; set; }

        public string SmtpFrom { get; set; }

        public string SmtpUser { get; set; }

        public string SmtpPassword { get; set; }

        public string SmtpDisplayName => $"{SmtpFrom} (Coengineer)";
    }
}
