using System.Threading.Tasks;
using Coengineer.Portal.ApiClient;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("identity")]
    public class IdentityController : ControllerBase
    {
        private readonly IApiAdministrationService _apiAdministrationService;

        public IdentityController(IApiAdministrationService apiAdministrationService)
        {
            _apiAdministrationService = apiAdministrationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUserIdentityAsync()
        {
            var response = await _apiAdministrationService.GetUserIdentityAsync();
            return Ok(response);
        }
    }
}
