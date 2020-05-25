using System;
using System.Threading.Tasks;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("timesheets")]
    public class TimesheetsController : Controller
    {
        private readonly IApiTimesheetService _timesheetService;

        public TimesheetsController(IApiTimesheetService timesheetService)
        {
            _timesheetService = timesheetService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest(query, page, pageSize);
            var response = await _timesheetService.GetTimesheetsAsync(dbRequest);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _timesheetService.GetTimesheetAsync(id);
            return Ok(response);
        }

        [HttpGet]
        [Route("week-range/{date}")]
        public async Task<IActionResult> GetWeekRange(string date)
        {
            var timesheets = await _timesheetService.GetTimesheetByDate(date);
            return Ok(timesheets);
        }

        [HttpPost]
        public async Task<IActionResult> SaveAsync([FromBody] TimesheetSaveDto dto)
        {
            var response = await _timesheetService.SaveTimesheetAsync(dto);
            return Ok(response);
        }

        [HttpPost]
        [Route("{id}/submit")]
        public async Task<IActionResult> SubmitAsync(Guid id)
        {
            var response = await _timesheetService.SubmitTimesheetAsync(id);
            return Ok(response);
        }

        [HttpPost]
        [Route("{id}/reopen")]
        public async Task<IActionResult> ReopenAsync(Guid id, string comment)
        {
            var response = await _timesheetService.ReopenTimesheetAsync(id, comment);
            return Ok(response);
        }
    }
}