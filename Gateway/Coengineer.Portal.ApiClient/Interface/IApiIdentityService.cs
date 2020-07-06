using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiIdentityService
    {
        Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityAsync();
    }
}
