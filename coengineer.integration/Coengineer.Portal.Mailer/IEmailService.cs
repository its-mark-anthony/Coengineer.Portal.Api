using Coengineer.Portal.Mailer.Email;
using System.Threading.Tasks;

namespace Coengineer.Portal.Mailer
{
    public interface IEmailService
    {
        Task SendEmailAsync(EmailMessage message);
    }
}