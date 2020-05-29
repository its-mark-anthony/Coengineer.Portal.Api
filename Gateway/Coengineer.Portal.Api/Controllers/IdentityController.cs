using System.Net;
using System.Threading.Tasks;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Identity controller class
    /// </summary>
    [Route("identity")]
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(ServiceEntityResponse<ErrorBase>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ServiceEntityResponse<ErrorBase>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ServiceEntityResponse<ErrorBase>), (int)HttpStatusCode.BadRequest)]
    public class IdentityController : ControllerBase
    {
        private readonly IApiAdministrationService _apiAdministrationService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="apiAdministrationService">API Administration Service</param>
        public IdentityController(IApiAdministrationService apiAdministrationService)
        {
            _apiAdministrationService = apiAdministrationService;
        }

        /// <summary>
        /// Gets the identity of the current logged in user
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ServiceEntityResponse<UserIdentityDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserIdentityAsync()
        {
            var response = await _apiAdministrationService.GetUserIdentityAsync();
            return Ok(response);
        }
    }
}
