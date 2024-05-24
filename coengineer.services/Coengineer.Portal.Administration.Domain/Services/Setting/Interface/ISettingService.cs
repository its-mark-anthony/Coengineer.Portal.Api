using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public interface ISettingService : IEntityServiceBase
    {
        Task<Response<SettingUserDto>> GetUserSettingAsync();
        Task<Response<IdResponseDto>> PatchUserSettingAsync(SettingUserPatchDto payload);

        Task<Response<SettingCompanyDto>> GetCompanySettingAsync();
        Task<Response<IdResponseDto>> PatchCompanySettingAsync(SettingCompanyPatchDto payload);
    }
}
