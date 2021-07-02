using System.Net;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.ApiClient;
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
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class IdentityController : ApiControllerBase
    {
        private readonly IApiIdentityService _apiIdentityService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiAdministrationService">API Administration Service</param>
        public IdentityController(
            IMapper mapper,
            ILogger<IdentityController> logger,
            IApiIdentityService apiAdministrationService)
            : base(logger, mapper)
        {
            _apiIdentityService = apiAdministrationService;
        }

        /// <summary>
        /// Gets the identity of the current logged in user
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(Response<UserIdentityDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserIdentityAsync()
        {
            var response = await _apiIdentityService.GetUserIdentityAsync();
            return ApiResponse(response);
        }
        [HttpPost]
        [ProducesResponseType(typeof(Response<UserIdentityDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SetUserIdentityAsync()
        {
            var response = await _apiIdentityService.GetUserIdentityAsync();
            return ApiResponse(response);
        }
    }
}
