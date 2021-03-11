using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IApproverService : IEntityServiceBase
    {
        Task<ServiceCollectionResponse<ApproverDto>> GetEntitiesAsync(
            DbRequest<ApproversCriteria> request);

        Task<ServiceEntityResponse<ApproverDto>> GetEntityAsync(Guid id);

        Task<ServiceEntityResponse<ApproverDto>> CreateEntityAsync(
            ApproverCreateDto createPayload);

        Task<ServiceEntityResponse<ApproverDto>> UpdateEntityAsync(
            Guid id, ApproverUpdateDto updatePayload);

        Task<ServiceEntityResponse<ApproverDto>> DeleteEntityAsync(Guid entityId);

        Task<ServiceEntityResponse<ApproverDto>> GetApproverByUserAsync(Guid userId);

        Task<ServiceCollectionResponse<UserDto>> GetAvailableUsersAsync();
    }
}
