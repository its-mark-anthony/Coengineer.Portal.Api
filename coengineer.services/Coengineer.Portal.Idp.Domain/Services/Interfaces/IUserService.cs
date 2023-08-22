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

        Task<Response<IList<string>>> GetUserRolesAsync(Guid id);
        Task<Response<IList<string>>> CreateUserRolesAsync(Guid id, AuthUserRoleCreateDto payload);
        Task<Response<IList<string>>> SaveUserRolesAsync(Guid id, AuthUserRoleSaveDto payload);
        Task<Response<IList<string>>> DeleteUserRolesAsync(Guid id, string role);
    }
}
