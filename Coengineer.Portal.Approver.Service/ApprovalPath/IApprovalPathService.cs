using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Approver.Service
{
    public interface IApprovalPathService : IEntityService
    {
        Task<ServiceCollectionResponse<ApprovalPathDto>> GetApprovalPaths(DbRequest request);

        Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetApprovalPath(Guid id);

        Task<ServiceEntityResponse<ApprovalPathDto>> CreateApprovalPath(ApprovalPathCreateDto createEntity);

        Task<ServiceEntityResponse<ApprovalPathDto>> UpdateApprovalPath(Guid id, ApprovalPathUpdateDto updateEntity);

        Task<ServiceEntityResponse<ApprovalPathDto>> DeleteApprovalPath(Guid id);
    }
}
