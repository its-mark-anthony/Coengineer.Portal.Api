using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IApproverService : IEntityServiceBase
    {
        Task<Response<List<ApproverDto>>> GetApproversAsync(
            Request<ApproversCriteria> request);

        Task<Response<ApproverDto>> GetApproverAsync(Guid id);

        Task<Response<ApproverDto>> CreateApproverAsync(
            ApproverCreateDto createPayload);

        Task<Response<ApproverDto>> UpdateApproverAsync(
            Guid id, ApproverUpdateDto updatePayload);

        Task<Response<ApproverDto>> DeleteEntityAsync(Guid entityId);

        Task<Response<ApproverDto>> GetApproverByUserAsync(Guid userId);

        Task<Response<List<UserDto>>> GetAvailableUsersAsync();
    }
}
