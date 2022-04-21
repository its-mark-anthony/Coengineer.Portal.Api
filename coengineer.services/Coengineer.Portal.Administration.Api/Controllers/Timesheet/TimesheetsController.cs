using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Administration.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("timesheets")]
    public class TimesheetsController : ControllerBase
    { 
        private readonly ITimesheetService _timesheetService;
        private readonly ITimesheetEntryService _timesheetEntryService;

        public TimesheetsController(
            ITimesheetService timesheetService,
            ITimesheetEntryService timesheetEntryService)
        {
            _timesheetService = timesheetService;
            _timesheetEntryService = timesheetEntryService;
        }

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchTimesheetsAsync(
            [FromBody] TimesheetsCriteria criteria)
        {
            var dbRequest = new Request<TimesheetsCriteria>(criteria);
            var timesheets = await _timesheetService.GetTimesheetsAsync(dbRequest);
            return Ok(timesheets);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetTimesheetAsync(Guid id)
        {
            var timesheet = await _timesheetService.GetTimesheetAsync(id);
            return Ok(timesheet);
        }

        [HttpGet]
        [Route("week-range/{date}")]
        public async Task<IActionResult> GetWeekRangeAsync(string date)
        {
            var timesheets = await _timesheetService.GetUserTimesheetByDateAsync(date);
            return Ok(timesheets);
        }

        [HttpPost]
        [Route("save")]
        public async Task<IActionResult> SaveAsync([FromBody] TimesheetSaveDto payload)
        {
            var entity = await _timesheetService.SaveTimesheetAsync(payload);
            return Ok(entity);
        }

        [HttpPost]
        [Route("overdue")]
        public async Task<IActionResult> SearchTimesheetOverdueAsync(
            [FromBody] TimesheetOverduesCriteria criteria)
        {
            var request = new Request<TimesheetOverduesCriteria>(criteria);
            var response = await _timesheetService.GetOverdueTimesheetAsync(request);
            return Ok(response);
        }

        [HttpPost]
        [Route("search-reports")]
        public async Task<IActionResult> SearchTimesheetReportsAsync(
            [FromBody] TimesheetsCriteria criteria)
        {
            var dbRequest = new Request<TimesheetsCriteria>(criteria);
            var response = await _timesheetService.GetTimesheetReportsAsync(dbRequest);
            return Ok(response);
        }

        [HttpPost]
        [Route("task-durations")]
        public async Task<IActionResult> SearchTimesheetEntryTaskHoursAsync(
            [FromBody] TimesheetEntriesCriteria criteria)
        {
            var request = new Request<TimesheetEntriesCriteria>(criteria);
            var response = await _timesheetEntryService.GetEntryTaskActualHoursAsync(request);
            return Ok(response);
        }

        [HttpGet]
        [Route("week-range/{date}/users/{userId}")]
        public async Task<IActionResult> GetUserWeekRangeAsync(Guid userId, string date)
        {
            var timesheets = await _timesheetService.GetUserTimesheetByDateAsync(date, userId);
            return Ok(timesheets);
        }

        [HttpPost]
        [Route("clone/{id}/week-range/{dateString}")]
        public async Task<IActionResult> CloneTimeshetAsync(Guid id, string dateString)
        {
            var timesheet = await _timesheetService.CloneTimesheetAsync(id, dateString);
            return Ok(timesheet);
        }

        [HttpGet]
        [Route("status/month")]
        public async Task<IActionResult> GetTimesheetStatusMonthAsync(
            [FromQuery] TimesheetStatusCriteriaDto criteria)
        {
            var timesheet = await _timesheetService.GetTimesheetStatusMonthAsync(criteria);
            return Ok(timesheet);
        }
    }
}
