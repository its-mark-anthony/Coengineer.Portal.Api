using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiApproverService: IApiClientFactoryBase<
        ApproverDto,
        ApproverDto,
        ApproverCreateDto,
        ApproverUpdateDto,
        ApproversCriteria>
    {
        Task<ServiceCollectionResponse<ApprovalPathSummaryDto>> GetApproverPathSummaryAsync(Guid moduleId);

        Task<ServiceEntityResponse<ApproverDto>> GetApproverAsync(Guid id);

        Task<ServiceCollectionResponse<UserDto>> GetAvailableUsersAsync();
    }
}
