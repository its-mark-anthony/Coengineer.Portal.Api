using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiInformationService : IApiClientBase
    {
        Task<Response<UserStatusDto>> GetUserStatusAsync();
    }
}
