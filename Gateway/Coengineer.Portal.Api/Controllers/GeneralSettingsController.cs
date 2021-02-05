using System;
using System.Net;
using System.Threading.Tasks;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// General Settings controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteGlobalSettings)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.InternalServerError)]
    public class GeneralSettingsController : ApiControllerBase
    {
        private readonly IApiGlobalSettingsService _apiGlobalSettingsService;

        public GeneralSettingsController(
            ILogger<GeneralSettingsController> logger,
            IApiGlobalSettingsService apiGlobalSettingsService)
            : base(logger)
        {
            _apiGlobalSettingsService = apiGlobalSettingsService;
        }

        /// <summary>
        /// Gets the list of general settings
        /// </summary>
        /// <param name="query">Query string to filter. Defaults to all if not provided.</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        [HttpGet]
        [AuthorizePermission(PermissionCode.GeneralSettingManage)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<GeneralSettingsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<GeneralSettingsCriteria>(query, page, pageSize);
            var response = await _apiGlobalSettingsService.GetEntitiesAsync(dbRequest, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the general settings details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [AuthorizePermission(PermissionCode.GeneralSettingManage)]
        [ProducesResponseType(typeof(ServiceEntityResponse<GeneralSettingsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiGlobalSettingsService.GetEntityAsync(id, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the general settings
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [AuthorizePermission(PermissionCode.GeneralSettingManage)]
        [ProducesResponseType(typeof(ServiceEntityResponse<GeneralSettingsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<GeneralSettingsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> CreateAsync([FromBody] GeneralSettingsCreateDto payload)
        {
            var response = await _apiGlobalSettingsService.CreateEntityAsync(payload, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the general settings by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("{id}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<GeneralSettingsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<GeneralSettingsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.GeneralSettingManage)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] GeneralSettingsUpdateDto payload)
        {
            var response = await _apiGlobalSettingsService.UpdateEntityAsync(id, payload, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the general settings by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("{id}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<GeneralSettingsDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.GeneralSettingManage)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var response = await _apiGlobalSettingsService.DeleteEntityAsync(id, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets public holidays base on logged user's timezone
        /// </summary>
        [HttpGet]
        [Route("calendar/holidays")]
        [AuthorizePermission(PermissionCode.TimeOffView)]
        [AuthorizePermission(PermissionCode.TimesheetView)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<HolidayDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetPublicHolidays()
        {
            var response = await _apiGlobalSettingsService.GetHolidaysAsync();
            return ApiResponse(response);
        }
    }
}
