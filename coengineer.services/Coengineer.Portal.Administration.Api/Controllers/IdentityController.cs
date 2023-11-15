using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Identity controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class IdentityController : ControllerBase
    {
        private readonly IUserService _userService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="userService">User Service</param>
        public IdentityController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Gets the identity of the current logged in user
        /// </summary>
        [HttpGet]
        [Route("identity")]
        [ProducesResponseType(typeof(Response<UserIdentityDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetIdentityAsync()
        {
            var response = await _userService.GetUserIdentityAsync();
            return Ok(response);
        }
    }
}
