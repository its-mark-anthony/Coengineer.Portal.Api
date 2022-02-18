using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IApprovalPathService : IEntityServiceBase
    {
        Task<Response<ApprovalPathDetailsDto>> GetApprovalPathAsync(Guid id);

        Task<Response<List<ApprovalPathDto>>> GetApprovalPathsAsync(
            Request<ApprovalPathsCriteria> request);

        Task<Response<ApprovalPathDetailsDto>> CreateApprovalPathAsync(
            ApprovalPathCreateDto createEntity);

        Task<Response<ApprovalPathDetailsDto>> UpdateApprovalPathAsync(
            Guid id, ApprovalPathUpdateDto updateEntity);

        Task<Response<ApprovalPathDetailsDto>> DeleteApprovalPathAsync(Guid entityId);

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

        Task<Response<List<ApprovalPathDetailsDto>>> GetEntitiesByApproverAsync(
            Guid approverId);

        Task<Response<ApprovalPathDetailsDto>> CloneApprovalPathAsync(
            Guid id,
            ApprovalPathCloneDto payload);

        Task<Response<ApprovalPathDetailsDto>> GetApprovalPathByCodeAsync(
            EntityType entityType);

        //Entity Module Approval Path
        Task<Response<List<EntityModuleApprovalPathDto>>> GetEntityApprovalPathsAsync(
            Request<EntityModuleApprovalPathsCriteria> criteria);

        Task<Response<EntityModuleApprovalPathDto>> CreateEntityApprovalPathsAsync(
            EntityModuleApprovalPathCreateDto payload);

        Task<Response<EntityModuleApprovalPathDto>> UpdateEntityApprovalPathsAsync(
            Guid id,
            EntityModuleApprovalPathUpdateDto payload);

        Task<Response<EntityModuleApprovalPathDto>> DeleteEntityApprovalPathsAsync(
            Guid id);
    }
}
