using System.Threading.Tasks;
using Coengineer.Portal.ApiClient;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Api.Controllers
{
    [Route("identity")]
    public class IdentityController : ControllerBase
    {
        private readonly IApiUserService _apiUserService;

        public IdentityController(IApiUserService apiUserService)
        {
            _apiUserService = apiUserService;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetUserIdentityAsync()
        {
            var response = await _apiUserService.GetUserIdentityAsync();
            return Ok(response);
        }
    }
}
