using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Timesheet.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Timesheet.Api.Controllers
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

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var timesheet = await _timesheetService.GetTimesheetAsync(id);
            return Ok(timesheet);
        }

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync(
            [FromBody] TimesheetsCriteria criteria)
        {
            var dbRequest = new Request<TimesheetsCriteria>(criteria);
            var timesheets = await _timesheetService.GetTimesheetsAsync(dbRequest);
            return Ok(timesheets);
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
        [Route("{id}/submit")]
        public async Task<IActionResult> SubmitAsync(Guid id, [FromBody] TimesheetStatusDetailsUpdateDto submitPayload)
        {
            var entity = await _timesheetService.SubmitTimesheetAsync(id, submitPayload);
            return Ok(entity);
        }

        [HttpPost]
        [Route("{id}/reopen")]
        public async Task<IActionResult> ReopenAsync(Guid id, [FromBody] TimesheetStatusDetailsUpdateDto reopenPayload)
        {
            var entity = await _timesheetService.ReopenTimesheetAsync(id, reopenPayload);
            return Ok(entity);
        }

        [HttpPost]
        [Route("{id}/approve")]
        public async Task<IActionResult> ApproveAsync(Guid id, [FromBody] TimesheetStatusDetailsUpdateDto approvePayload)
        {
            var response = await _timesheetService.ApproveTimesheetAsync(id, approvePayload);
            return Ok(response);
        }

        [HttpPost]
        [Route("bulk-approve")]
        public async Task<IActionResult> ApproveBulkAsync([FromBody] TimesheetBulkApproveDto bulkApproveDetails)
        {
            var response = await _timesheetService.ApproveBulkTimesheetAsync(bulkApproveDetails);
            return Ok(response);
        }

        [HttpPost]
        [Route("{id}/reject")]
        public async Task<IActionResult> RejectAsync(Guid id, [FromBody] TimesheetStatusDetailsUpdateDto rejectPayload)
        {
            var response = await _timesheetService.RejectTimesheetAsync(id, rejectPayload);
            return Ok(response);
        }

        [HttpPost]
        [Route("bulk-reject")]
        public async Task<IActionResult> RejectBulkAsync([FromBody] TimesheetBulkRejectDto bulkRejectPayload)
        {
            var response = await _timesheetService.RejectBulkTimesheetAsync(bulkRejectPayload);
            return Ok(response);
        }

        [HttpPost]
        [Route("approval-queue")]
        public async Task<IActionResult> SearchApprovalQueueAsync(
            [FromBody] TimesheetsCriteria criteria)
        {
            var request = new Request<TimesheetsCriteria>(criteria);
            var response = await _timesheetService.SearchApprovalQueueAsync(request);
            return Ok(response);
        }

        [HttpPost]
        [Route("overdue")]
        public async Task<IActionResult> SearchTimesheetOverdueAsync(
            [FromBody] TimesheetsCriteria criteria)
        {
            var request = new Request<TimesheetsCriteria>(criteria);
            var response = await _timesheetService.SearchTimesheetOverdueAsync(request);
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
        [Route("clone/{id}")]
        public async Task<IActionResult> CloneAsync(Guid id)
        {
            var timesheet = await _timesheetService.CloneTimesheetAsync(id);
            return Ok(timesheet);
        }
    }
}
