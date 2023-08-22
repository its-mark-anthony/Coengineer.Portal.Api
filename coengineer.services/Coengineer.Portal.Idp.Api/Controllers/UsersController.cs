using Coengineer.Portal.Idp.Domain;
using Coengineer.Portal.Idp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Idp.Api.Controllers
{
    [Authorize]
    [ApiController]
    public class UsersController : ApiControllerBase
    {
        private readonly IUserService userService;

        public UsersController(
            ILogger<UsersController> logger,
            IUserService userService)
            : base(logger)
        {
            this.userService = userService;
        }

        [HttpGet]
        [Route("users/information")]
        public async Task<IActionResult> GetUserInformationAsync([FromQuery] AuthUserCriteriaDto criteria)
            => ApiResponse(await userService.GetUserInformationAsync(criteria));

        [HttpGet]
        [Route("users/{id}/roles")]
        public async Task<IActionResult> GetUserRolesAsync(Guid id)
            => ApiResponse(await userService.GetUserRolesAsync(id));

        [HttpPost]
        [Route("users/{id}/roles")]
        public async Task<IActionResult> CreateUserRolesAsync(Guid id, AuthUserRoleCreateDto payload)
            => ApiResponse(await userService.CreateUserRolesAsync(id, payload));

        [HttpPut]
        [Route("users/{id}/roles")]
        public async Task<IActionResult> SaveUserRolesAsync(Guid id, AuthUserRoleSaveDto payload)
            => ApiResponse(await userService.SaveUserRolesAsync(id, payload));

        [HttpDelete]
        [Route("users/{id}/roles/{role}")]
        public async Task<IActionResult> DeleteUserRolesAsync(Guid id, string role)
            => ApiResponse(await userService.DeleteUserRolesAsync(id, role));
    }
}
