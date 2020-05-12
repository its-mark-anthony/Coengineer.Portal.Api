using System.Threading.Tasks;
using Coengineer.Portal.ApiClient;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Api.Controllers
{
    [Route("identity")]
    public class IdentityController : ControllerBase
    {
        private readonly IApiAdministrationService _apiAdministrationService;

        public IdentityController(IApiAdministrationService apiAdministrationService)
        {
            _apiAdministrationService = apiAdministrationService;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetUserIdentityAsync()
        {
            var response = await _apiAdministrationService.GetUserIdentityAsync();
            return Ok(response);
        }
    }
}
