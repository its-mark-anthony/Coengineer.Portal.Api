using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiAdministrationService
    {
        Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityAsync();

        Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityByTokenAsync(string token);
    }
}
