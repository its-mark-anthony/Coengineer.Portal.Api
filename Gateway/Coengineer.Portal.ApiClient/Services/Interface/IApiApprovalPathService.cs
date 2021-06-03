using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiApprovalPathService : IApiClientBase
    {
        // Approval Paths
        Task<Response<List<ApprovalPathDto>>> SearchApprovalPathsAsync(ApprovalPathsCriteriaDto criteria);

        Task<Response<ApprovalPathDetailsDto>> GetApprovalPathAsync(Guid id);

        Task<Response<ApprovalPathDetailsDto>> CreateApprovalPathAsync(ApprovalPathCreateDto payload);

        Task<Response<ApprovalPathDetailsDto>> UpdateApprovalPathAsync(Guid id, ApprovalPathUpdateDto payload);

        Task<Response<ApprovalPathDetailsDto>> DeleteApprovalPathAsync(Guid id);

        Task<Response<ApprovalPathDetailsDto>> CloneAsync(Guid id, ApprovalPathCloneDto payload);

        // Approval Path Items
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

        [Obsolete("Use the Approvals Controller in getting approval queue")]
        Task<Response<List<ApprovalPathSummaryDto>>> GetPathSummaryByModuleAsync(
            Guid moduleId);

        [Obsolete("Use the Approvals Controller in getting approval queue")]
        Task<Response<ApprovalPathDetailsDto>> GetUserApprovalPathAsync(
            Guid userId,
            Guid moduleId);
    }
}
