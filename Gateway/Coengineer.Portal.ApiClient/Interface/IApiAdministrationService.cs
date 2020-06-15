using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiAdministrationService
    {
        Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityAsync();

        Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityByTokenAsync(string token);

        Task<ServiceEntityResponse<UserDto>> GetUserByIdAsync(Guid id);

        Task<ServiceEntityResponse<ModuleDto>> GetModuleByCodeAsync(ModuleCode code);

        Task<ServiceEntityResponse<ApprovalPathDto>> GetApprovalPathAsync(Guid userId, Guid moduleId);

        Task<ServiceEntityResponse<ApprovalPathSummaryDto>> GetApproverPathSummary(Guid moduleId);
    }
}
