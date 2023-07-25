using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    public class UsersProfileController : ControllerBase
    {
        private readonly IUserProfileService _userProfileService;

        public UsersProfileController(IUserProfileService userProfileService)
        {
            _userProfileService = userProfileService;
        }

        [HttpGet]
        [Route("profiles")]
        public async Task<IActionResult> GetUserProfileAsync()
        {
            var user = await _userProfileService.GetUserProfileAsync();
            return Ok(user);
        }

        [HttpPatch]
        [Route("profiles/{id}")]
        public async Task<IActionResult> PatchUserProfileAsync(Guid id, [FromBody] UserPatchDto payload)
        {
            var entity = await _userProfileService.PatchUserProfileAsync(id, payload);
            return Ok(entity);
        }
    }
}
