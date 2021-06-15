using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiRoleService : IApiClientFactoryBase<
        RoleDto,
        RoleDto,
        RoleCreateDto,
        RoleUpdateDto,
        RolesCriteria>
    {
        Task<Response<List<RolePermissionDto>>> SearchRolePermissionsAsync(
            Guid roleId,
            RolePermissionsCriteriaDto criteria);
    }
}
