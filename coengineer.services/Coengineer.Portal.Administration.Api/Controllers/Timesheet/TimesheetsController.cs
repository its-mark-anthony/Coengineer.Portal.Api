using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Timesheets controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class TimesheetsController : ControllerBase
    { 
        private readonly ITimesheetService _timesheetService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="timesheetService">Timesheets Service</param>
        public TimesheetsController(ITimesheetService timesheetService)
        {
            _timesheetService = timesheetService;
        }

        /// <summary>
        /// Gets own timesheets
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("timesheets")]
        [AuthorizePermission(PermissionCode.TimesheetView)]
        [ProducesResponseType(typeof(Response<List<TimesheetDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserTimesheetsAsync([FromQuery] TimesheetsCriteriaDto criteria)
        {
            var timesheets = await _timesheetService.GetUserTimesheetsAsync(criteria);
            return Ok(timesheets);
        }

        /// <summary>
        /// Search and obtained timesheets
        /// </summary>
        /// <param name="criteria"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("timesheets/search")]
        [AuthorizePermission(PermissionCode.TimesheetView)]
        [ProducesResponseType(typeof(Response<List<TimesheetDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchTimesheetsAsync([FromBody] TimesheetsCriteriaDto criteria)
        {
            var timesheets = await _timesheetService.GetTimesheetsAsync(criteria);
            return Ok(timesheets);
        }

        /// <summary>
        /// Gets the timesheet details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("timesheets/{id}")]
        [AuthorizePermission(
            PermissionCode.TimesheetView,
            PermissionCode.TimesheetManage
        )]
        [ProducesResponseType(typeof(Response<TimesheetDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetTimesheetAsync(Guid id)
        {
            var timesheet = await _timesheetService.GetTimesheetAsync(id);
            return Ok(timesheet);
        }

        /// <summary>
        /// Gets the week range of the timesheet
        /// </summary>
        /// <param name="date">Specific date for the current week covered.</param>
        [HttpGet]
        [Route("timesheets/week-range/{date}")]
        [AuthorizePermission(PermissionCode.TimesheetView)]
        [ProducesResponseType(typeof(Response<TimesheetDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetWeekRangeAsync(string date)
        {
            var timesheets = await _timesheetService.GetUserTimesheetByDateAsync(date);
            return Ok(timesheets);
        }

        /// <summary>
        /// Saves the timesheet
        /// </summary>
        /// <param name="payload">Payload of the entity to be saved.</param>
        [HttpPost]
        [Route("timesheets/save")]
        [AuthorizePermission(
            PermissionCode.TimesheetEdit,
            PermissionCode.TimesheetManage
        )]
        [ProducesResponseType(typeof(Response<TimesheetDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<TimesheetDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> SaveAsync([FromBody] TimesheetSaveDto payload)
        {
            var entity = await _timesheetService.SaveTimesheetAsync(payload);
            return Ok(entity);
        }

        /// <summary>
        /// Gets overdued timesheets
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("timesheets/overdue")]
        [AuthorizePermission(PermissionCode.TimesheetView)]
        [ProducesResponseType(typeof(Response<List<TimesheetOverdueDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchTimesheetOverdueAsync([FromQuery] TimesheetOverduesCriteriaDto criteria)
        {
            var response = await _timesheetService.GetOverdueTimesheetAsync(criteria);
            return Ok(response);
        }

        /// <summary>
        /// Gets the week range of the specified user's timesheet
        /// </summary>
        /// <param name="userId">User id of the target timesheet</param>
        /// <param name="date">Specific date for the current week covered.</param>
        [HttpGet]
        [Route("timesheets/week-range/{date}/users/{userId}")]
        [AuthorizePermission(PermissionCode.TimesheetManage)]
        [ProducesResponseType(typeof(Response<TimesheetDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserWeekRangeAsync(Guid userId, string date)
        {
            var timesheets = await _timesheetService.GetUserTimesheetByDateAsync(date, userId);
            return Ok(timesheets);
        }

        /// <summary>
        /// Clone provided timesheet (via id) to a new one for next week
        /// </summary>
        /// <param name="id">Timesheet id to clone</param>
        /// <param name="dateString">Date to apply the cloned timesheet</param>
        [HttpPost]
        [Route("timesheets/clone/{id}/week-range/{dateString}")]
        [AuthorizePermission(PermissionCode.TimesheetEdit)]
        [ProducesResponseType(typeof(Response<TimesheetDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<TimesheetDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> CloneTimeshetAsync(Guid id, string dateString)
        {
            var timesheet = await _timesheetService.CloneTimesheetAsync(id, dateString);
            return Ok(timesheet);
        }

        /// <summary>
        /// Gets timesheet summary of users for the month
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("timesheets/status/month")]
        [AuthorizePermission(PermissionCode.TimesheetViewOthers)]
        [ProducesResponseType(typeof(Response<List<TimesheetStatusDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetTimesheetStatusMonthAsync([FromQuery] TimesheetStatusCriteriaDto criteria)
        {
            var timesheet = await _timesheetService.GetTimesheetStatusMonthAsync(criteria);
            return Ok(timesheet);
        }

        /// <summary>
        /// Gets timesheet week coverage of a specific date
        /// </summary>
        /// <param name="date">Specific date for the current week covered.</param>
        [HttpGet]
        [Route("timesheets/{date}/coverage")]
        [AuthorizePermission(PermissionCode.TimesheetView)]
        [ProducesResponseType(typeof(Response<WeekRangeDateDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetTimesheetWeekDateCoverage([Required] string date)
            => Ok(await _timesheetService.GetWeekDateCoverage(date));

        /// <summary>
        /// Gets timesheet for generate report
        /// </summary>
        /// <param name="criteria">Search criteria.</param>
        [HttpGet]
        [Route("timesheets/report")]
        [AuthorizePermission(PermissionCode.TimesheetView)]
        [ProducesResponseType(typeof(Response<WeekRangeDateDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetGenerateReportTimesheetAsync([FromQuery] ReportGenerateTimesheetCriteriaDto criteria)
            => Ok(await _timesheetService.GetGenerateReportTimesheetAsync(criteria));
    }
}
