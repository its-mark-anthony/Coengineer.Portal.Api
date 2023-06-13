using System.Threading.Tasks;

namespace Coengineer.Portal.Idp.Infrastructure
{
    public interface IEmailSender
    {
        Task SendEmailAsync(EmailMessage message);
    }
}
