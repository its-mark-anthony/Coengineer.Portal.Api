using Coengineer.Portal.Idp.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Idp.Api.Controllers
{
    [ApiController]
    [Route("")]
    [Route(ApiConstants.ApiRouteHome)]
    public class HomeController : ControllerBase
    {
        public IActionResult Index()
        {
            return Ok("Coengineer Authentication API");
        }
    }
}
