using System.Threading.Tasks;

namespace Coengineer.Portal.Mailer.Email
{
    public interface IEmailSender
    {
        Task SendEmailAsync(EmailMessage message);
    }
}
