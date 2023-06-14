using System.Threading.Tasks;
using Coengineer.Portal.Idp.Infrastructure;
using Coengineer.Portal.Idp.Shared;

namespace Coengineer.Portal.Idp.Domain
{
    public interface IEmailService : IRootService
    {
        Task SendEmailAsync(EmailMessage message);
    }
}
