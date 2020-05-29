using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Api.Controllers
{
    [ApiController]
    [Route("")]
    [Route("home")]
    public class HomeController : ControllerBase
    {
        public IActionResult Index()
        {
            return Ok("Coengineer Portal API");
        }
    }
}
