using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiApproverService
    {
        Task<ServiceEntityResponse<ApprovalPathDto>> GetApprovalPathAsync(Guid userId, Guid moduleId);

        Task<ServiceCollectionResponse<ApprovalPathSummaryDto>> GetApproverPathSummary(Guid moduleId);

    }
}
