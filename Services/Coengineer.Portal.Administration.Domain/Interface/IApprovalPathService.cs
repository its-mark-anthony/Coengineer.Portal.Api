using System;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IApprovalPathService
        : IEntityServiceBase<AdministrationDbContext,
            ApprovalPath,
            ApprovalPathDto,
            ApprovalPathDto,
            ApprovalPathCreateDto,
            ApprovalPathUpdateDto>
    {
        Task<ServiceEntityResponse<ApprovalPathDto>> GetApprovalPathByUserModule(Guid userId, Guid moduleId);
    }
}
