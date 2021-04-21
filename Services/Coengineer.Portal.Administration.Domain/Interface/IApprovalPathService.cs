using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public interface IApprovalPathService : IEntityServiceBase
    {
        Task<Response<ApprovalPathDetailsDto>> GetEntityAsync(Guid id);

        Task<Response<List<ApprovalPathDto>>> GetEntitiesAsync(
            Request<ApprovalPathsCriteria> request);

        Task<Response<ApprovalPathDetailsDto>> CreateEntityAsync(
            ApprovalPathCreateDto createEntity);

        Task<Response<ApprovalPathDetailsDto>> UpdateEntityAsync(
            Guid id, ApprovalPathUpdateDto updateEntity);

        Task<Response<ApprovalPathDetailsDto>> DeleteEntityAsync(Guid entityId);

        Task<Response<List<ApprovalPathItemDto>>> GetApprovalPathItemsAsync(
            Guid approvalPathId,
            Request<ApprovalPathItemsCriteria> request);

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

        Task<Response<ApprovalPathItemDto>> DeactivateApprovalPathItemAsync(
            Guid approvalPathId,
            Guid approvalPathItemId);

        Task<Response<List<ApprovalPathSummaryDto>>> GetSummaryByModuleAsync(
            Guid moduleId);

        Task<Response<ApprovalPathDetailsDto>> GetUserApprovalPathAsync(
            Guid userId,
            Guid moduleId);

        Task<Response<List<ApprovalPathDetailsDto>>> GetEntitiesByApproverAsync(
            Guid approverId);

        Task<Response<ApprovalPathDetailsDto>> CloneApprovalPathAsync(
            Guid id,
            ApprovalPathCloneDto payload);
    }
}
