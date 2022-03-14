using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IRoleService : IEntityServiceBase
    {
        Task<Response<RoleDto>> GetRoleAsync(Guid id);

        Task<Response<List<RoleDto>>> GetRolesAsync(
            Request<RolesCriteria> request);

        Task<Response<RoleDto>> CreateRoleAsync(
            RoleCreateDto createPayload);

        Task<Response<RoleDto>> UpdateRoleAsync(
            Guid id,
            RoleUpdateDto updatePayload);

        Task<Response<RoleDto>> DeleteRoleAsync(
            Guid id);

        Task<Response<RoleDto>> GetRoleByNameAsync(string roleName);

        Task<Response<List<RolePermissionDto>>> GetRolePermissionsAsync(
            Guid roleId,
            Request<RolePermissionsCriteria> request);
    }
}
