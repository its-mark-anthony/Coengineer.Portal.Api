using Coengineer.Portal.Idp.Models;
using Coengineer.Portal.Idp.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.Idp.Domain
{
    public interface IUserService : IEntityServiceBase, IRootService
    {
        Task<Response<AuthUserDto>> GetUserInformationAsync(AuthUserCriteriaDto criteria);

        Task<Response<AuthRoleDto>> GetUserRolesAsync(Guid id);
        Task<Response<AuthRoleDto>> CreateUserRolesAsync(Guid id, AuthUserRoleCreateDto payload);
        Task<Response<AuthRoleDto>> SaveUserRolesAsync(Guid id, AuthUserRoleSaveDto payload);
        Task<Response<AuthRoleDto>> DeleteUserRolesAsync(Guid id, string role);
    }
}
