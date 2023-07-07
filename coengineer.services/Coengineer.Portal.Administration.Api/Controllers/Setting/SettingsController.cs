using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    public class SettingsController : ControllerBase
    { 
        private readonly ISettingService _settingService;

        public SettingsController(ISettingService settingService)
        {
            _settingService = settingService;
        }

        [HttpGet]
        [Route("settings/user")]
        public async Task<IActionResult> GetUserSettingAsync()
            => Ok(await _settingService.GetUserSettingAsync());

        [HttpGet]
        [Route("settings/company")]
        public async Task<IActionResult> GetCompanySettingAsync()
            => Ok(await _settingService.GetCompanySettingAsync());

        [HttpPatch]
        [Route("settings/user")]
        public async Task<IActionResult> PatchUserSettingAsync([FromBody] SettingUserPatchDto payload)
            => Ok(await _settingService.PatchUserSettingAsync(payload));

        [HttpPatch]
        [Route("settings/company")]
        public async Task<IActionResult> PatchCompanySettingAsync([FromBody] SettingCompanyPatchDto payload)
            => Ok(await _settingService.PatchCompanySettingAsync(payload));

    }
}
