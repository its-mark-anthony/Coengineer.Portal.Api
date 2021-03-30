using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IApprovalPathService : IEntityServiceBase
    {
        Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetEntityAsync(Guid id);

        Task<ServiceCollectionResponse<ApprovalPathDto>> GetEntitiesAsync(
            DbRequest<ApprovalPathsCriteria> request);

        Task<ServiceEntityResponse<ApprovalPathDetailsDto>> CreateEntityAsync(
            ApprovalPathCreateDto createEntity);

        Task<ServiceEntityResponse<ApprovalPathDetailsDto>> UpdateEntityAsync(
            Guid id, ApprovalPathUpdateDto updateEntity);

        Task<ServiceEntityResponse<ApprovalPathDetailsDto>> DeleteEntityAsync(Guid entityId);

        Task<ServiceCollectionResponse<ApprovalPathItemDto>> GetApprovalPathItemsAsync(
            Guid approvalPathId,
            DbRequest<ApprovalPathItemsCriteria> request);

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

        Task<ServiceEntityResponse<ApprovalPathItemDto>> DeactivateApprovalPathItemAsync(
            Guid approvalPathId,
            Guid approvalPathItemId);

        Task<ServiceCollectionResponse<ApprovalPathSummaryDto>> GetSummaryByModuleAsync(
            Guid moduleId);

        Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetUserApprovalPathAsync(
            Guid userId,
            Guid moduleId);

        Task<ServiceCollectionResponse<ApprovalPathDetailsDto>> GetEntitiesByApproverAsync(
            Guid approverId);

        Task<ServiceEntityResponse<ApprovalPathDetailsDto>> CloneApprovalPathAsync(
            Guid id,
            ApprovalPathCloneDto payload);
    }
}
