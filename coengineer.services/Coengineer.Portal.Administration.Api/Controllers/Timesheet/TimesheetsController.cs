using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Administration.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [Authorize]
    [ApiController]
    public class TimesheetsController : ControllerBase
    { 
        private readonly ITimesheetService _timesheetService;

        public TimesheetsController(
            ITimesheetService timesheetService)
        {
            _timesheetService = timesheetService;
        }

        [HttpGet]
        [Route("timesheets")]
        public async Task<IActionResult> GetUserTimesheetsAsync(
            [FromQuery] TimesheetsCriteriaDto criteria)
        {
            var timesheets = await _timesheetService.GetUserTimesheetsAsync(criteria);
            return Ok(timesheets);
        }

        [HttpPost]
        [Route("timesheets/search")]
        public async Task<IActionResult> SearchTimesheetsAsync(
            [FromBody] TimesheetsCriteriaDto criteria)
        {
            var timesheets = await _timesheetService.GetTimesheetsAsync(criteria);
            return Ok(timesheets);
        }

        [HttpGet]
        [Route("timesheets/{id}")]
        public async Task<IActionResult> GetTimesheetAsync(Guid id)
        {
            var timesheet = await _timesheetService.GetTimesheetAsync(id);
            return Ok(timesheet);
        }

        [HttpGet]
        [Route("timesheets/week-range/{date}")]
        public async Task<IActionResult> GetWeekRangeAsync(string date)
        {
            var timesheets = await _timesheetService.GetUserTimesheetByDateAsync(date);
            return Ok(timesheets);
        }

        [HttpPost]
        [Route("timesheets/save")]
        public async Task<IActionResult> SaveAsync([FromBody] TimesheetSaveDto payload)
        {
            var entity = await _timesheetService.SaveTimesheetAsync(payload);
            return Ok(entity);
        }

        [HttpGet]
        [Route("timesheets/overdue")]
        public async Task<IActionResult> SearchTimesheetOverdueAsync(
            [FromQuery] TimesheetOverduesCriteriaDto criteria)
        {
            var response = await _timesheetService.GetOverdueTimesheetAsync(criteria);
            return Ok(response);
        }

        [HttpGet]
        [Route("timesheets/week-range/{date}/users/{userId}")]
        public async Task<IActionResult> GetUserWeekRangeAsync(Guid userId, string date)
        {
            var timesheets = await _timesheetService.GetUserTimesheetByDateAsync(date, userId);
            return Ok(timesheets);
        }

        [HttpPost]
        [Route("timesheets/clone/{id}/week-range/{dateString}")]
        public async Task<IActionResult> CloneTimeshetAsync(Guid id, string dateString)
        {
            var timesheet = await _timesheetService.CloneTimesheetAsync(id, dateString);
            return Ok(timesheet);
        }

        [HttpGet]
        [Route("timesheets/status/month")]
        public async Task<IActionResult> GetTimesheetStatusMonthAsync(
            [FromQuery] TimesheetStatusCriteriaDto criteria)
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
        [ProducesResponseType(typeof(Response<WeekRangeDateDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetTimesheetWeekDateCoverage([Required] string date)
            => Ok(await _timesheetService.GetWeekDateCoverage(date));

        /// <summary>
        /// Gets timesheet for generate report
        /// </summary>
        /// <param name="criteria">Search criteria.</param>
        [HttpGet]
        [Route("timesheets/report")]
        [ProducesResponseType(typeof(Response<WeekRangeDateDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetGenerateReportTimesheetAsync([FromQuery] ReportGenerateTimesheetCriteriaDto criteria)
            => Ok(await _timesheetService.GetGenerateReportTimesheetAsync(criteria));
    }
}
