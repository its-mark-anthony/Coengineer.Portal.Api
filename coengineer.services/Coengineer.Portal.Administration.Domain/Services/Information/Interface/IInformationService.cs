using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IInformationService : IEntityServiceBase
    {
        Task<Response<UserStatusDto>> GetUserStatusAsync();
    }
}
