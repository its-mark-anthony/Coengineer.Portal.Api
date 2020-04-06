using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Approver.Service
{
    public interface IApproverService : IEntityService
    {
        Task<ServiceCollectionResponse<ApproverDto>> GetApprovers(DbRequest request);

        Task<ServiceEntityResponse<ApproverDetailsDto>> GetApprover(Guid id);

        Task<ServiceEntityResponse<ApproverDto>> CreateApprover(ApproverCreateDto createEntity);

        Task<ServiceEntityResponse<ApproverDto>> UpdateApprover(Guid id, ApproverUpdateDto updateEntity);

        Task<ServiceEntityResponse<ApproverDto>> DeleteApprover(Guid id);
    }
}
