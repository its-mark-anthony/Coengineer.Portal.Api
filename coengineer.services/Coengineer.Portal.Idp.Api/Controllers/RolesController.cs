using System.Threading.Tasks;
using Coengineer.Portal.Idp.Domain;
using Coengineer.Portal.Idp.Models;
using Coengineer.Portal.Idp.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Idp.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteRoles)]
    public class RolesController : ApiControllerBase
    {
        private readonly IRoleService _roleService;

        public RolesController(
            ILogger<RolesController> logger,
            IRoleService roleService)
            : base(logger)
        {
            _roleService = roleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetRolesAsync([FromQuery] RoleQueryDto queryInfo)
        {
            var response = await _roleService.GetRolesAsync(queryInfo);
            return ApiResponse(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoleAsync([FromBody] RoleCreateDto createInfo)
        {
            var response = await _roleService.CreateRoleAsync(createInfo);
            return ApiResponse(response);
        }
    }
}
