using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public interface IRoleService : IEntityServiceBase
    {
        Task<Response<RoleDto>> GetEntityAsync(Guid id);

        Task<Response<List<RoleDto>>> GetEntitiesAsync(
            Request<RolesCriteria> request);

        Task<Response<RoleDto>> CreateEntityAsync(
            RoleCreateDto createPayload);

        Task<Response<RoleDto>> UpdateEntityAsync(
            Guid id,
            RoleUpdateDto updatePayload);

        Task<Response<RoleDto>> DeleteEntityAsync(
            Guid id);

        Task<Response<RoleDto>> GetRoleByNameAsync(string roleName);

        Task<Response<List<RolePermissionDto>>> GetRolePermissionsAsync(
            Guid roleId,
            Request<RolePermissionsCriteria> request);
    }
}
