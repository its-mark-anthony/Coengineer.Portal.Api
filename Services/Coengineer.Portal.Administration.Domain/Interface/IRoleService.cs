using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IRoleService : IEntityServiceBase
    {
        Task<ServiceEntityResponse<RoleDto>> GetEntityAsync(Guid id);

        Task<ServiceCollectionResponse<RoleDto>> GetEntitiesAsync(
            DbRequest<RolesCriteria> request);

        Task<ServiceEntityResponse<RoleDto>> CreateEntityAsync(
            RoleCreateDto createPayload);

        Task<ServiceEntityResponse<RoleDto>> UpdateEntityAsync(
            Guid id,
            RoleUpdateDto updatePayload);

        Task<ServiceEntityResponse<RoleDto>> DeleteEntityAsync(
            Guid id);

        Task<ServiceEntityResponse<RoleDto>> GetRoleByNameAsync(string roleName);

        Task<ServiceCollectionResponse<RolePermissionDto>> GetRolePermissionsAsync(
            Guid roleId,
            DbRequest<RolePermissionsCriteria> request);
    }
}
