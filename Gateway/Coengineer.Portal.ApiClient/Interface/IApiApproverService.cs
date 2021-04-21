using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiApproverService: IApiClientFactoryBase<
        ApproverDto,
        ApproverDto,
        ApproverCreateDto,
        ApproverUpdateDto,
        ApproversCriteria>
    {
        Task<Response<ApproverDto>> GetApproverByUserAsync(Guid userId);

        Task<Response<List<UserDto>>> GetAvailableUsersAsync();
    }
}
