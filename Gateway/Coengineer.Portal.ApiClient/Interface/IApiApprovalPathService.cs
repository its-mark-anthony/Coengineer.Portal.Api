using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiApprovalPathService : IApiClientFactoryBase<
        ApprovalPathDto,
        ApprovalPathDto,
        ApprovalPathCreateDto,
        ApprovalPathUpdateDto>
    {
        [Obsolete("Move this to user service instead. And change the name accordingly")]
        Task<ServiceEntityResponse<ApprovalPathDto>> GetApprovalPathAsync(
            Guid userId,
            Guid moduleId,
            ApiRequester requester = ApiRequester.Secured);
    }
}
