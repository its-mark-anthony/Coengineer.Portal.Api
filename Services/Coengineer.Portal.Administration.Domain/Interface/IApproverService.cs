using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public interface IApproverService : IEntityServiceBase
    {
        Task<Response<List<ApproverDto>>> GetEntitiesAsync(
            Request<ApproversCriteria> request);

        Task<Response<ApproverDto>> GetEntityAsync(Guid id);

        Task<Response<ApproverDto>> CreateEntityAsync(
            ApproverCreateDto createPayload);

        Task<Response<ApproverDto>> UpdateEntityAsync(
            Guid id, ApproverUpdateDto updatePayload);

        Task<Response<ApproverDto>> DeleteEntityAsync(Guid entityId);

        Task<Response<ApproverDto>> GetApproverByUserAsync(Guid userId);

        Task<Response<List<UserDto>>> GetAvailableUsersAsync();
    }
}
