using System.Net;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Home controller endpoint
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("")]
    [Route(ApiConstants.ApiRouteHome)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.InternalServerError)]
    public class HomeController : ApiControllerBase
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger">Data logger</param>
        public HomeController(
            ILogger<HomeController> logger) : base(logger)
        {

        }

        /// <summary>
        /// Coengineer portal home
        /// </summary>
        [HttpGet]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult Index()
        {
            return Ok("Coengineer Portal API");
        }
    }
}
