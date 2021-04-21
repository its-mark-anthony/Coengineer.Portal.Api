using System;
using System.Collections.Generic;
using System.Threading.Tasks;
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
        Task<Response<List<ApprovalPathItemDto>>> SearchApprovalPathItemsAsync(
            Guid approvalPathId,
            ApprovalPathItemsCriteria criteria);

        Task<Response<ApprovalPathItemDto>> CreateApprovalPathItemAsync(
            Guid approvalPathId,
            ApprovalPathItemCreateDto payload);

        Task<Response<ApprovalPathItemDto>> UpdateApprovalPathItemAsync(
            Guid id,
            Guid itemId,
            ApprovalPathItemUpdateDto payload);

        Task<Response<ApprovalPathItemDto>> DeleteApprovalPathItemAsync(
            Guid approvalPathId,
            Guid approvalPathItemId);

        Task<Response<List<ApprovalPathSummaryDto>>> GetPathSummaryByModuleAsync(
            Guid moduleId);

        Task<Response<ApprovalPathDetailsDto>> GetUserApprovalPathAsync(
            Guid userId,
            Guid moduleId);

        Task<Response<ApprovalPathDetailsDto>> CloneAsync(
            Guid id,
            ApprovalPathCloneDto payload);
    }
}
