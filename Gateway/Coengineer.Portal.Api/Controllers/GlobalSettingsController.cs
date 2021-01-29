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
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteGlobalSettings)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.InternalServerError)]
    public class GlobalSettingsController : ApiControllerBase
    {
        private readonly IApiGlobalSettingsService _apiGlobalSettingsService;

        public GlobalSettingsController(
            ILogger<GlobalSettingsController> logger,
            IApiGlobalSettingsService apiGlobalSettingsService)
            : base(logger)
        {
            _apiGlobalSettingsService = apiGlobalSettingsService;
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
