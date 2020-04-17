using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.User.Service
{
    public interface IApproverService : IEntityService
    {
        Task<ServiceCollectionResponse<ApproverDto>> GetAllApproversAsync();

        Task<ServiceCollectionResponse<ApproverDto>> SearchApproversAsync(DbRequest request);

        Task<ServiceEntityResponse<ApproverDetailsDto>> GetApproverAsync(Guid id);

        Task<ServiceEntityResponse<ApproverDto>> CreateApproverAsync(ApproverCreateDto createEntity);

        Task<ServiceEntityResponse<ApproverDto>> UpdateApproverAsync(Guid id, ApproverUpdateDto updateEntity);

        Task<ServiceEntityResponse<ApproverDto>> DeleteApproverAsync(Guid id);
    }
}
