using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiRoleService : IApiClientBase
    {
        Task<Response<List<RolePermissionDto>>> SearchRolePermissionsAsync(
            Guid roleId,
            RolePermissionsCriteriaDto criteria);

        Task<Response<List<RoleDto>>> SearchRolesAsync(
            RolesCriteriaDto criteria);

        Task<Response<RoleDto>> GetRoleAsync(
            Guid id);

        Task<Response<RoleDto>> CreateRoleAsync(
            RoleCreateDto payload);

        Task<Response<RoleDto>> UpdateRoleAsync(
            Guid id,
            RoleUpdateDto payload);

        Task<Response<RoleDto>> DeleteRoleAsync(
            Guid id);
    }
}
