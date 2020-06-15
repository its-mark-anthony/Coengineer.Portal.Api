using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IApprovalPathService : IEntityService
    {
        Task<ServiceCollectionResponse<ApprovalPathDto>> GetAllApprovalPathsAsync(DbRequest request);

        Task<ServiceEntityResponse<ApprovalPathDto>> GetApprovalPathAsync(Guid id);

        Task<ServiceEntityResponse<ApprovalPathDto>> GetApprovalPathByUserModule(Guid userId, Guid moduleId);
    }
}
