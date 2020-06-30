using System.Net;
using System.Threading.Tasks;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Identity controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteIdentity)]
    [ProducesResponseType(typeof(ServiceEntityResponse<ErrorBase>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ServiceEntityResponse<ErrorBase>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ServiceEntityResponse<ErrorBase>), (int)HttpStatusCode.BadRequest)]
    public class IdentityController : ApiControllerBase
    {
        private readonly IApiAdministrationService _apiAdministrationService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger">Data logger</param>
        /// <param name="apiAdministrationService">API Administration Service</param>
        public IdentityController(
            ILogger<IdentityController> logger,
            IApiAdministrationService apiAdministrationService)
            : base(logger)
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
            return ApiResponse(response);
        }
    }
}
