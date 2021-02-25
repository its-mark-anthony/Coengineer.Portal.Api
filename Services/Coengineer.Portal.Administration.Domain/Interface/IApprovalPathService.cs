using System;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IApprovalPathService
        : IEntityServiceBase<AdministrationDbContext,
            ApprovalPath,
            ApprovalPathDto,
            ApprovalPathDetailsDto,
            ApprovalPathCreateDto,
            ApprovalPathUpdateDto,
            ApprovalPathsCriteria>
    {
        Task<ServiceCollectionResponse<ApprovalPathItemDto>> GetApprovalPathItemsAsync(
            Guid approvalPathId,
            DbRequest<ApprovalPathItemsCriteria> request);

        Task<ServiceEntityResponse<ApprovalPathItemDto>> CreateApprovalPathItemAsync(
            Guid approvalPathId,
            ApprovalPathItemCreateDto payload);

        Task<ServiceEntityResponse<ApprovalPathItemDto>> DeleteApprovalPathItemAsync(
            Guid approvalPathId, 
            Guid approvalPathItemId);

        Task<ServiceCollectionResponse<ApprovalPathSummaryDto>> GetSummaryByModuleAsync(
            Guid moduleId);

        Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetUserApprovalPathAsync(
            Guid userId,
            Guid moduleId);
    }
}
