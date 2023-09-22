using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Idp.Models;
using Coengineer.Portal.Idp.Shared;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Idp.Domain
{
    public interface IUserService : IEntityServiceBase, IRootService
    {
        Task<Response<AuthUserDto>> GetUserInformationAsync(AuthUserCriteriaDto criteria);

        Task<Response<List<AuthRoleDto>>> GetUserRolesAsync(Guid id);
        Task<Response<IdResponseDto>> CreateUserRolesAsync(Guid id, AuthUserRoleCreateDto payload);
        Task<Response<IdResponseDto>> SaveUserRolesAsync(Guid id, AuthUserRoleSaveDto payload);
        Task<Response<IdResponseDto>> DeleteUserRolesAsync(Guid id, string role);
    }
}
