using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Settings controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class SettingsController : ApiControllerBase
    {
        private readonly IApiSettingService _apiSettingService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiSettingService">API Settings Service</param>
        public SettingsController(
            IMapper mapper,
            ILogger<SettingsController> logger,
            IApiSettingService apiSettingService)
            : base(logger, mapper)
        {
            _apiSettingService = apiSettingService;
        }

        /// <summary>
        /// Gets the user settings
        /// </summary>
        [HttpGet]
        [Route("settings/user")]
        [AuthorizePermission(PermissionCode.UserView)]
        [ProducesResponseType(typeof(Response<SettingUserDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserSettingAsync()
            => ApiResponse(await _apiSettingService.GetUserSettingAsync());

        /// <summary>
        /// Create/Save the User settings
        /// </summary>
        /// <param name="payload">User Settings Reference</param>
        [HttpPatch]
        [Route("settings/user")]
        [AuthorizePermission(PermissionCode.UserManage)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> PatchUserSettingAsync([FromBody] SettingUserPatchDto payload)
            => ApiResponse(await _apiSettingService.PatchUserSettingAsync(payload));

        /// <summary>
        /// Gets the company settings
        /// </summary>
        [HttpGet]
        [Route("settings/company")]
        [AuthorizePermission(PermissionCode.CompanyView)]
        [ProducesResponseType(typeof(Response<SettingCompanyDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetCompanySettingAsync()
            => ApiResponse(await _apiSettingService.GetCompanySettingAsync());

        /// <summary>
        /// Create/Save the Comapny settings
        /// </summary>
        /// <param name="payload">User Settings Reference</param>
        [HttpPatch]
        [Route("settings/company")]
        [AuthorizePermission(PermissionCode.CompanyManage)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> PatchCompanySettingAsync([FromBody] SettingCompanyPatchDto payload)
            => ApiResponse(await _apiSettingService.PatchCompanySettingAsync(payload));

        #region Company Setting Logo
        /// <summary>
        /// Get the company setting logo
        /// </summary>
        [HttpGet]
        [Route("settings/company/logo")]
        [AuthorizePermission(PermissionCode.CompanyManage)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetCompanySettingLogoAsync()
            => ApiResponse(await _apiSettingService.GetCompanySettingLogoAsync());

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
            => ApiResponse(await _apiSettingService.UploadCompanySettingLogoAsync(payload));

        /// <summary>
        /// Remove the company setting logo
        /// </summary>
        [HttpDelete]
        [Route("settings/company/logo")]
        [AuthorizePermission(PermissionCode.CompanyManage)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> RemoveCompanySettingLogoAsync()
            => ApiResponse(await _apiSettingService.RemoveCompanySettingLogoAsync());
        #endregion
    }
}
