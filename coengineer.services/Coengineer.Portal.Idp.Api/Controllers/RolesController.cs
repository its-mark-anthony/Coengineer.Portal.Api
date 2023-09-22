using System.Threading.Tasks;
using Coengineer.Portal.Idp.Domain;
using Coengineer.Portal.Idp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Idp.Api.Controllers
{
    [Authorize]
    [ApiController]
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
        [Route("roles")]
        public async Task<IActionResult> GetRolesAsync([FromQuery] AuthRoleFilterDto queryInfo)
        {
            var response = await _roleService.GetRolesAsync(queryInfo);
            return ApiResponse(response);
        }

        [HttpPost]
        [Route("roles")]
        public async Task<IActionResult> CreateRoleAsync([FromBody] AuthRoleCreateDto createInfo)
        {
            var response = await _roleService.CreateRoleAsync(createInfo);
            return ApiResponse(response);
        }
    }
}
