using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Home controller endpoint
    /// </summary>
    [ApiController]
    [Route("")]
    [Route(ApiConstants.ApiRouteHome)]
    public class HomeController : ControllerBase
    {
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
