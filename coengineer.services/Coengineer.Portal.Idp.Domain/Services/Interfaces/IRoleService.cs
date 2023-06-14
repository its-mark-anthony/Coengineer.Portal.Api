using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Idp.Models;
using Coengineer.Portal.Idp.Shared;
using Microsoft.AspNetCore.Identity;

namespace Coengineer.Portal.Idp.Domain
{
    public interface IRoleService : IEntityServiceBase, IRootService
    {
        Task<Response<List<RoleDto>>> GetRolesAsync(RoleQueryDto query);

        Task<Response<RoleDto>> CreateRoleAsync(RoleCreateDto request);

        Task<Response<IdentityResult>> DeleteRoleAsync(string id);
    }
}
