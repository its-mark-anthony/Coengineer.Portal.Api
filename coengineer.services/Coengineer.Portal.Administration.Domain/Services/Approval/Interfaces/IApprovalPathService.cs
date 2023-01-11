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
            ApprovalPathsCriteriaDto criteria);

        Task<Response<ApprovalPathDetailsDto>> CreateApprovalPathAsync(
            ApprovalPathCreateDto createEntity);

        Task<Response<ApprovalPathDetailsDto>> UpdateApprovalPathAsync(
            Guid id, ApprovalPathUpdateDto updateEntity);

        Task<Response<bool>> DeleteApprovalPathAsync(Guid id);

        Task<Response<List<ApprovalPathItemDto>>> GetApprovalPathItemsAsync(
            Guid approvalPathId,
            ApprovalPathItemsCriteriaDto criteria);

        Task<Response<IdResponseDto>> CreateApprovalPathItemAsync(
            Guid approvalPathId,
            ApprovalPathItemCreateDto payload);

        Task<Response<ApprovalPathItemDto>> UpdateApprovalPathItemAsync(
            Guid id,
            Guid itemId,
            ApprovalPathItemUpdateDto payload);

        Task<Response<bool>> DeleteApprovalPathItemAsync(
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
            EntityModuleApprovalPathsCriteriaDto criteria);

        Task<Response<IdResponseDto>> AssignEntityApprovalPathsAsync(
            EntityModuleApprovalPathSaveDto payload);

        Task<Response<bool>> DeleteEntityApprovalPathsAsync(
            Guid id);
    }
}
