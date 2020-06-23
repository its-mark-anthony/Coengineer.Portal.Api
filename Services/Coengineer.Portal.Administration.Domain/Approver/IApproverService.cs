using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public interface IApproverService : IEntityService
    {
        Task<ServiceCollectionResponse<ApproverDto>> GetAllApproversAsync(DbRequest request);

        Task<ServiceEntityResponse<ApproverDto>> GetApproverAsync(Guid id);

        Task<ServiceEntityResponse<ApproverDto>> CreateApproverAsync(ApproverCreateDto createEntity);

        Task<ServiceEntityResponse<ApproverDto>> UpdateApproverAsync(Guid id, ApproverUpdateDto updateEntity);

        Task<ServiceEntityResponse<ApproverDto>> DeleteApproverAsync(Guid id);

        Task<ServiceCollectionResponse<ApprovalPathSummaryDto>> GetPathSummaryAsync(Guid moduleId);
    }
}
