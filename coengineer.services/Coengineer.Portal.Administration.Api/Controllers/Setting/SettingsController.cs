using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Settings controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class SettingsController : ControllerBase
    { 
        private readonly ISettingService _settingService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="settingService">Settings Service</param>
        public SettingsController(ISettingService settingService)
        {
            _settingService = settingService;
        }

        /// <summary>
        /// Gets the user settings
        /// </summary>
        [HttpGet]
        [Route("settings/user")]
        [AuthorizePermission(PermissionCode.UserView)]
        [ProducesResponseType(typeof(Response<SettingUserDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserSettingAsync()
            => Ok(await _settingService.GetUserSettingAsync());

        /// <summary>
        /// Gets the company settings
        /// </summary>
        [HttpGet]
        [Route("settings/company")]
        [AuthorizePermission(PermissionCode.CompanyView)]
        [ProducesResponseType(typeof(Response<SettingCompanyDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetCompanySettingAsync()
            => Ok(await _settingService.GetCompanySettingAsync());

        /// <summary>
        /// Create/Save the User settings
        /// </summary>
        /// <param name="payload">User Settings Reference</param>
        [HttpPatch]
        [Route("settings/user")]
        [AuthorizePermission(PermissionCode.UserManage)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> PatchUserSettingAsync([FromBody] SettingUserPatchDto payload)
            => Ok(await _settingService.PatchUserSettingAsync(payload));

        /// <summary>
        /// Create/Save the Comapny settings
        /// </summary>
        /// <param name="payload">User Settings Reference</param>
        [HttpPatch]
        [Route("settings/company")]
        [AuthorizePermission(PermissionCode.CompanyManage)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> PatchCompanySettingAsync([FromBody] SettingCompanyPatchDto payload)
            => Ok(await _settingService.PatchCompanySettingAsync(payload));

        #region Company Setting Logo
        /// <summary>
        /// Get the company setting logo
        /// </summary>
        [HttpGet]
        [Route("settings/company/logo")]
        [AuthorizePermission(PermissionCode.CompanyManage)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetCompanySettingLogoAsync()
            => Ok(await _settingService.GetCompanySettingLogoAsync());

        /// <summary>
        /// Create/Save the company setting logo
        /// </summary>
        /// <param name="payload">Attachment Upload Request</param>
        [HttpPost]
        [Route("settings/company/logo")]
        [AuthorizePermission(PermissionCode.CompanyManage)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> UploadCompanySettingLogoAsync([FromBody] AttachmentRequestDto payload)
            => Ok(await _settingService.UploadCompanySettingLogoAsync(payload));

        /// <summary>
        /// Remove the company setting logo
        /// </summary>
        [HttpDelete]
        [Route("settings/company/logo")]
        [AuthorizePermission(PermissionCode.CompanyManage)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> RemoveCompanySettingLogoAsync()
            => Ok(await _settingService.RemoveCompanySettingLogoAsync());
        #endregion
    }
}
