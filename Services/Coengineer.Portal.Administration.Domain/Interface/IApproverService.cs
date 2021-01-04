using System;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IApproverService
        : IEntityServiceBase<AdministrationDbContext,
            Approver,
            ApproverDto,
            ApproverDto,
            ApproverCreateDto,
            ApproverUpdateDto,
            ApproversCriteria>
    {
        [Obsolete("Move this method to approval-path controller.")]
        Task<ServiceCollectionResponse<ApprovalPathSummaryDto>> GetPathSummaryAsync(Guid moduleId);

        [Obsolete("Move this method to users controller.")]
        Task<ServiceEntityResponse<ApproverDto>> GetApproverByUserIdAsync(Guid userId);

        Task<ServiceCollectionResponse<UserDto>> GetAvailableUsersAsync();
    }
}
