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
        Task<Response<List<ApprovalPathDto>>> GetAllApprovalPathsAsync(ApprovalPathsCriteriaDto criteria);

        Task<Response<ApprovalPathDetailsDto>> GetApprovalPathAsync(Guid id);

        Task<Response<ApprovalPathDetailsDto>> GetApprovalPathByCodeAsync(EntityType moduleCode);

        Task<Response<ApprovalPathDetailsDto>> CreateApprovalPathAsync(ApprovalPathCreateDto payload);

        Task<Response<ApprovalPathDetailsDto>> UpdateApprovalPathAsync(Guid id, ApprovalPathUpdateDto payload);

        Task<Response<ApprovalPathDetailsDto>> DeleteApprovalPathAsync(Guid id);

        Task<Response<ApprovalPathDetailsDto>> CloneAsync(Guid id, ApprovalPathCloneDto payload);

        // Approval Path Items
        Task<Response<List<ApprovalPathItemDto>>> GetAllApprovalPathItemsAsync(
            Guid approvalPathId,
            ApprovalPathItemsCriteriaDto criteria);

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

        //Entity Approval Paths
        Task<Response<List<EntityModuleApprovalPathDto>>> GetEntityApprovalPathsAsync(
            EntityModuleApprovalPathsCriteria criteria);

        Task<Response<EntityModuleApprovalPathDto>> CreateEntityApprovalPathAsync(
            Guid entityId,
            EntityModuleApprovalPathCreateDto createPayload);

        Task<Response<EntityModuleApprovalPathDto>> UpdateEntityApprovalPathAsync(
            Guid id,
            EntityModuleApprovalPathUpdateDto updatePayload);

        Task<Response<EntityModuleApprovalPathDto>> DeleteEntityApprovalPathAsync(Guid id);
    }
}
