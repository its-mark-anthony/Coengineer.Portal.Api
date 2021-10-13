using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiApproverService : IApiClientBase
    {
        Task<Response<ApproverDto>> GetApproverByUserAsync(Guid userId);

        Task<Response<List<UserDto>>> GetAvailableUsersAsync();

        Task<Response<ApproverDto>> GetApproverAsync(
            Guid id);

        Task<Response<List<ApproverDto>>> GetAllApproversAsync(
            ApproversCriteriaDto criteria);

        Task<Response<ApproverDto>> CreateApproverAsync(
            ApproverCreateDto payload);

        Task<Response<ApproverDto>> UpdateApproverAsync(
            Guid id,
            ApproverUpdateDto payload);

        Task<Response<ApproverDto>> DeleteApproverAsync(
            Guid id);
    }
}
