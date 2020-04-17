using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.User.Service
{
    public interface IApprovalPathService : IEntityService
    {
        Task<ServiceCollectionResponse<ApprovalPathDto>> GetAllApprovalPathsAsync();

        Task<ServiceCollectionResponse<ApprovalPathDto>> SearchApprovalPathsAsync(DbRequest request);

        Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetApprovalPathAsync(Guid id);

        Task<ServiceEntityResponse<ApprovalPathDto>> CreateApprovalPathAsync(ApprovalPathCreateDto createEntity);

        Task<ServiceEntityResponse<ApprovalPathDto>> UpdateApprovalPathAsync(Guid id, ApprovalPathUpdateDto updateEntity);

        Task<ServiceEntityResponse<ApprovalPathDto>> DeleteApprovalPathAsync(Guid id);
    }
}
