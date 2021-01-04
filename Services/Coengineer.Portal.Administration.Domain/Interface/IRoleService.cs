using System;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IRoleService : IEntityServiceBase<
        AdministrationDbContext, 
        Role, 
        RoleDto, 
        RoleDto, 
        RoleCreateDto, 
        RoleUpdateDto,
        RolesCriteria>
    {
        Task<ServiceEntityResponse<RoleDto>> GetRoleByNameAsync(string roleName);

        Task<ServiceCollectionResponse<RolePermissionDto>> GetRolePermissionsAsync(
            Guid roleId,
            DbRequest<RolePermissionsCriteria> request);
    }
}
