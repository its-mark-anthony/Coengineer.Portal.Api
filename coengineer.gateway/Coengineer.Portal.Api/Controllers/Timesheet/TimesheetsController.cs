using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using AutoMapper;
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
    /// Timesheets controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteTimesheets)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class TimesheetsController : ApiControllerBase
    {
        private readonly IApiTimesheetService _apiTimesheetService;
        private readonly IUserContext _userContext;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiTimesheetService">API Timesheets Service</param>
        /// <param name="userContextService">API User Context Service</param>
        public TimesheetsController(
            IMapper mapper,
            ILogger<TimesheetsController> logger,

            IApiTimesheetService apiTimesheetService,
            IUserContext userContext)
            : base(logger, mapper)
        {
            _apiTimesheetService = apiTimesheetService;
            _userContext = userContext;
        }

        /// <summary>
        /// Gets the list of timesheets
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [AuthorizePermission(PermissionCode.TimesheetView)]
        [ProducesResponseType(typeof(Response<List<TimesheetDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllTimesheetsAsync(
            [FromQuery] TimesheetsCriteriaDto criteria)
        {
            var apiCriteria = mapper.Map<TimesheetsCriteria>(criteria);
            var response = await _apiTimesheetService.GetAllTimesheetsAsync(apiCriteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the week range of the timesheet
        /// </summary>
        /// <param name="date">Specific date for the current week covered.</param>
        [HttpGet]
        [Route("week-range/{date}")]
        [AuthorizePermission(PermissionCode.TimesheetView)]
        [ProducesResponseType(typeof(Response<TimesheetDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetTimesheetByWeekRangeAsync(string date)
        {
            var timesheets = await _apiTimesheetService.GetTimesheetByDateAsync(date);
            return ApiResponse(timesheets);
        }

        /// <summary>
        /// Gets the week range of the specified user's timesheet
        /// </summary>
        /// <param name="userId">User id of the target timesheet</param>
        /// <param name="date">Specific date for the current week covered.</param>
        [HttpGet]
        [Route("week-range/{date}/users/{userId}")]
        [AuthorizePermission(PermissionCode.TimesheetManage)]
        [ProducesResponseType(typeof(Response<TimesheetDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserWeekRangeAsync(Guid userId, string date)
        {
            var timesheets = await _apiTimesheetService.GetUserTimesheetWeekRangeAsync(userId, date);
            return ApiResponse(timesheets);
        }

        /// <summary>
        /// Gets the timesheet details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [AuthorizePermission(
            PermissionCode.TimesheetView,
            PermissionCode.TimesheetManage
        )]
        [ProducesResponseType(typeof(Response<TimesheetDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetTimesheetAsync(Guid id)
        {
            var request = _userContext.HasPermission(PermissionCode.TimesheetManage) ?
                ApiRequester.Admin : ApiRequester.Secured;
            var response = await _apiTimesheetService.GetTimesheetAsync(id, request);
            return ApiResponse(response);
        }

        /// <summary>
        /// Saves the timesheet
        /// </summary>
        /// <param name="payload">Payload of the entity to be saved.</param>
        [HttpPost]
        [AuthorizePermission(
            PermissionCode.TimesheetEdit,
            PermissionCode.TimesheetManage
        )]
        [ProducesResponseType(typeof(Response<TimesheetDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<TimesheetDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> SaveTimesheetAsync([FromBody] TimesheetSaveDto payload)
        {
            var requester = _userContext.HasPermission(PermissionCode.TimesheetManage) ?
                ApiRequester.Admin : ApiRequester.Secured;
            var response = await _apiTimesheetService.SaveTimesheetAsync(payload, requester);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets overdued timesheets
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("overdue")]
        [AuthorizePermission(PermissionCode.TimesheetView)]
        [ProducesResponseType(typeof(Response<List<TimesheetDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllTimesheetOverdueAsync(
            [FromQuery] TimesheetOverduesCriteriaDto criteria)
        {
            var response = await _apiTimesheetService.GetAllTimesheetOverdueAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets overdued timesheets under the same approval path
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("others-overdue")]
        [AuthorizePermission(PermissionCode.TimesheetManage)]
        [ProducesResponseType(typeof(Response<List<TimesheetDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllOthersTimesheetOverdueAsync(
            [FromQuery] TimesheetOverduesCriteriaDto criteria)
        {
            var response = await _apiTimesheetService.GetAllTimesheetOverdueAsync(criteria, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Clone provided timesheet (via id) to a new one for next week
        /// </summary>
        /// <param name="id">Timesheet id to clone</param>
        /// <param name="dateString">Date to apply the cloned timesheet</param>
        [HttpPost]
        [Route("clone/{id}/week-range/{dateString}")]
        [AuthorizePermission(PermissionCode.TimesheetEdit)]
        [ProducesResponseType(typeof(Response<TimesheetDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<TimesheetDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> CloneTimesheetAsync(Guid id, string dateString)
        {
            var timesheet = await _apiTimesheetService.CloneTimesheetAsync(id, dateString);
            return ApiResponse(timesheet);
        }

        /// <summary>
        /// Gets timesheet summary of users
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("summary")]
        [AuthorizePermission(PermissionCode.TimesheetViewOthers)]
        [ProducesResponseType(typeof(Response<List<TimesheetSummaryDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetTimesheetSummaryAsync(
            [FromQuery] TimesheetSummaryCriteriaDto criteria)
        {
            var response = await _apiTimesheetService.GetTimesheetSummaryAsync(criteria);
            return ApiResponse(response);
        }
    }
}
