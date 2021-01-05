using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiApproverService: IApiClientFactoryBase<
        ApproverDto,
        ApproverDto,
        ApproverCreateDto,
        ApproverUpdateDto,
        ApproversCriteria>
    {
        Task<ServiceEntityResponse<ApproverDto>> GetApproverByUserAsync(Guid userId);

        Task<ServiceCollectionResponse<UserDto>> GetAvailableUsersAsync();
    }
}
