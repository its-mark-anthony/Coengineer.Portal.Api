using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IApproverService : IEntityService
    {
        Task<ServiceCollectionResponse<ApproverDto>> GetAllApproversAsync(DbRequest request);

        Task<ServiceEntityResponse<ApproverDetailsDto>> GetApproverAsync(Guid id);

        Task<ServiceEntityResponse<ApproverDto>> CreateApproverAsync(ApproverCreateDto createEntity);

        Task<ServiceEntityResponse<ApproverDto>> UpdateApproverAsync(Guid id, ApproverUpdateDto updateEntity);

        Task<ServiceEntityResponse<ApproverDto>> DeleteApproverAsync(Guid id);
    }
}
