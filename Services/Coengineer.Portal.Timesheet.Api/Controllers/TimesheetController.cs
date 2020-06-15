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
    public class TimesheetController : ControllerBase
    { 
        private readonly ITimesheetService _timesheetService;

        public TimesheetController(ITimesheetService timesheetService)
        {
            _timesheetService = timesheetService;
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var timesheet = await _timesheetService.GetTimesheetAsync(id);
            return Ok(timesheet);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest(query, page, pageSize);
            var timesheets = await _timesheetService.GetTimesheetsAsync(dbRequest);
            return Ok(timesheets);
        }

        [HttpGet]
        [Route("week-range/{date}")]
        public async Task<IActionResult> GetWeekRange(string date)
        {
            var timesheets = await _timesheetService.GetTimesheetByDateAsync(date);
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
        public async Task<IActionResult> SubmitAsync(Guid id)
        {
            var entity = await _timesheetService.SubmitTimesheetAsync(id);
            return Ok(entity);
        }

        [HttpPost]
        [Route("{id}/reopen")]
        public async Task<IActionResult> ReopenAsync(Guid id, [FromBody] TimesheetReopenDto reopenPayload)
        {
            var entity = await _timesheetService.ReopenTimesheetAsync(id, reopenPayload);
            return Ok(entity);
        }

        [HttpPost]
        [Route("approval-queue")]
        public async Task<IActionResult> GetApprovalQueueAsync([FromBody] ApprovalPathSummaryDto approverInfo)
        {
            var response = await _timesheetService.GetTimesheetApprovalQueueAsync(approverInfo);
            return Ok(response);
        }

        [HttpPost]
        [Route("{id}/approve")]
        public async Task<IActionResult> ApproveAsync(Guid id, [FromBody] TimesheetApproveDto approvePayload)
        {
            var response = await _timesheetService.ApproveTimesheetAsync(id, approvePayload);
            return Ok(response);
        }

        [HttpPost]
        [Route("{id}/reject")]
        public async Task<IActionResult> RejectAsync(Guid id, [FromBody] TimesheetRejectDto rejectPayload)
        {
            var response = await _timesheetService.RejectTimesheetAsync(id, rejectPayload);
            return Ok(response);
        }
    }
}
