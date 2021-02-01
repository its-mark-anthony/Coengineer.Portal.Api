using System.Threading.Tasks;
using Coengineer.Portal.Administration.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    [Route("global-settings")]
    public class GlobalSettingsController : ControllerBase
    { 
        private readonly IGlobalSettingsService _globalSettingsService;

        public GlobalSettingsController(IGlobalSettingsService globalSettingsService)
        {
            _globalSettingsService = globalSettingsService;
        }

        [HttpGet]
        [Route("calendar/holidays")]
        public async Task<IActionResult> GetHolidaysAsync()
        {
            var response = await _globalSettingsService.GetHolidaysAsync();
            return Ok(response);
        }
    }
}
