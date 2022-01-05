using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiIdentityService : IApiClientBase
    {
        Task<Response<UserIdentityDto>> GetUserIdentityAsync();
    }
}
