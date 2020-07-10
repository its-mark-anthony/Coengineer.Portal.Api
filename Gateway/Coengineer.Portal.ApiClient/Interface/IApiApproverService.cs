using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiApproverService
    {
        Task<ServiceCollectionResponse<ApprovalPathSummaryDto>> GetApproverPathSummaryAsync(Guid moduleId);

        Task<ServiceEntityResponse<ApproverDto>> GetApproverAsync(Guid id);
    }
}
