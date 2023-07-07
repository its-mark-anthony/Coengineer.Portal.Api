using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiSettingService : IApiClientBase
    {
        Task<Response<SettingUserDto>> GetUserSettingAsync();
        Task<Response<IdResponseDto>> PatchUserSettingAsync(SettingUserPatchDto payload);

        Task<Response<SettingCompanyDto>> GetCompanySettingAsync();
        Task<Response<IdResponseDto>> PatchCompanySettingAsync(SettingCompanyPatchDto payload);
    }
}
