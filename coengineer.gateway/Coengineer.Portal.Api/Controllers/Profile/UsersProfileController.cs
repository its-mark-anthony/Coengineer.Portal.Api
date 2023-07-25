using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Users controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class UsersProfileController : ApiControllerBase
    {
        private readonly IApiUserProfileService _apiUserProfileService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiUserProfileService">API Users Service</param>
        public UsersProfileController(
            IMapper mapper,
            ILogger<IdentityController> logger,
            IApiUserProfileService apiUserProfileService)
            : base(logger, mapper)
        {
            _apiUserProfileService = apiUserProfileService;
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
            var response = await _apiUserProfileService.GetUserProfileAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Patch User items
        /// </summary>
        /// <param name="id">User id to patch</param>
        /// <param name="payload">Payload to patch the entity.</param>
        [HttpPatch]
        [Route("profiles")]
        [AuthorizePermission(PermissionCode.UserEdit)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> PatchUserProfileAsync([FromBody] UserPatchDto payload)
        {
            var response = await _apiUserProfileService.PatchUserProfileAsync(payload);
            return ApiResponse(response);
        }
    }
}
