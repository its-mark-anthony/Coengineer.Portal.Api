using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiApprovalPathService : IApiClientFactoryBase<
        ApprovalPathDto,
        ApprovalPathDetailsDto,
        ApprovalPathCreateDto,
        ApprovalPathUpdateDto,
        ApprovalPathsCriteria>
    {
        Task<ServiceCollectionResponse<ApprovalPathItemDto>> SearchApprovalPathItemsAsync(
            Guid approvalPathId,
            ApprovalPathItemsCriteria criteria,
            Paging paging);

        Task<ServiceEntityResponse<ApprovalPathItemDto>> CreateApprovalPathItemAsync(
            Guid approvalPathId,
            ApprovalPathItemCreateDto payload);

        Task<ServiceEntityResponse<ApprovalPathItemDto>> UpdateApprovalPathItemAsync(
            Guid id,
            Guid itemId,
            ApprovalPathItemUpdateDto payload);

        Task<ServiceEntityResponse<ApprovalPathItemDto>> DeleteApprovalPathItemAsync(
            Guid approvalPathId,
            Guid approvalPathItemId);

        Task<ServiceCollectionResponse<ApprovalPathSummaryDto>> GetPathSummaryByModuleAsync(
            Guid moduleId);

        Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetUserApprovalPathAsync(
            Guid userId,
            Guid moduleId);

        Task<ServiceEntityResponse<ApprovalPathDetailsDto>> CloneAsync(
            Guid id,
            ApprovalPathCloneDto payload);
    }
}
