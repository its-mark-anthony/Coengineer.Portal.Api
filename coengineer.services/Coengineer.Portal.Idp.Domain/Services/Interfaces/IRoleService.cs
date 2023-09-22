using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Coengineer.Portal.Idp.Models;
using Coengineer.Portal.Idp.Shared;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Identity;

namespace Coengineer.Portal.Idp.Domain
{
    public interface IRoleService : IEntityServiceBase, IRootService
    {
        Task<Response<List<AuthRoleDto>>> GetRolesAsync(AuthRoleFilterDto query);

        Task<Response<List<Claim>>> GetClaimsAsync(string roleName);

        Task<Response<AuthRoleDto>> CreateRoleAsync(AuthRoleCreateDto request);

        Task<Response<IdentityResult>> DeleteRoleAsync(string id);

    }
}
