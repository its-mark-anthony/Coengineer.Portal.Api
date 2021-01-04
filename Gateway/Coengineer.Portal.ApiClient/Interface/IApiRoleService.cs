using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiRoleService : IApiClientFactoryBase<
        RoleDto,
        RoleDto,
        RoleCreateDto,
        RoleUpdateDto,
        RolesCriteria>
    {
        Task<ServiceCollectionResponse<RolePermissionDto>> GetRolePermissionsAsync(
            Guid roleId,
            DbRequest<RolePermissionsCriteria> request);
    }
}
