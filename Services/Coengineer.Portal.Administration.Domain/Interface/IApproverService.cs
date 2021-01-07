using System;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IApproverService
        : IEntityServiceBase<AdministrationDbContext,
            Approver,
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
