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
        public async Task<IActionResult> ReopenAsync(Guid id, string comment)
        {
            var entity = await _timesheetService.ReopenTimesheetAsync(id, comment);
            return Ok(entity);
        }

        [HttpPost]
        [Route("approval-queue")]
        public async Task<IActionResult> GetApprovalQueueAsync([FromBody] ApproverInfoDto approverInfo)
        {
            var response = await _timesheetService.GetTimesheetApprovalQueueAsync(approverInfo);
            return Ok(response);
        }
    }
}
