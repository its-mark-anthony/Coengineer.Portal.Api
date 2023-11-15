using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// User Profile controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class UsersProfileController : ControllerBase
    {
        private readonly IUserProfileService _userProfileService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="userProfileService">Users Service</param>
        public UsersProfileController(IUserProfileService userProfileService)
        {
            _userProfileService = userProfileService;
        }

        /// <summary>
        /// Gets the user details by id
        /// </summary>
        [HttpGet]
        [Route("profiles")]
        [ProducesResponseType(typeof(Response<UserDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<UserDetailsDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.UserEdit)]
        public async Task<IActionResult> GetUserProfileAsync()
        {
            var user = await _userProfileService.GetUserProfileAsync();
            return Ok(user);
        }

        /// <summary>
        /// Patch User items
        /// </summary>
        /// <param name="id">User id to patch</param>
        /// <param name="payload">Payload to patch the entity.</param>
        [HttpPatch]
        [Route("profiles/{id}")]
        [AuthorizePermission(PermissionCode.UserEdit)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> PatchUserProfileAsync(Guid id, [FromBody] UserPatchDto payload)
        {
            var entity = await _userProfileService.PatchUserProfileAsync(id, payload);
            return Ok(entity);
        }
    }
}
