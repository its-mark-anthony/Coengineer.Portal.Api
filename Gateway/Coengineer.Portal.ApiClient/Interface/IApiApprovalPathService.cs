using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiApprovalPathService
    {
        Task<ServiceEntityResponse<ApprovalPathDto>> GetApprovalPathAsync(
            Guid userId,
            Guid moduleId,
            ApiRequester requester = ApiRequester.Secured);
    }
}
