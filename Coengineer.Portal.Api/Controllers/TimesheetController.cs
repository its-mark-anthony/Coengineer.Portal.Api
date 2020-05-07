using System;
using System.Threading.Tasks;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Api.Controllers
{
    [ApiController]
    [Route("timesheets")]
    public class TimesheetController : Controller
    {
        private readonly IApiTimesheetService _timesheetService;

        public TimesheetController(IApiTimesheetService timesheetService)
        {
            _timesheetService = timesheetService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var response = await _timesheetService.GetTimesheetsAsync();
            return Ok(response);
        }

        [HttpGet]
        [Route("range")]
        public async Task<IActionResult> GetByRange(string dateFrom, string dateTo)
        {
            var response = await _timesheetService.GetTimesheetByRangeAsync(dateFrom, dateTo);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _timesheetService.GetTimesheetAsync(id);
            return Ok(response);
        }

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync([FromBody] DbRequest request)
        {
            var response = await _timesheetService.SearchTimesheetsAsync(request);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> SaveAsync([FromBody] TimesheetProcessEntryDto dto)
        {
            var response = await _timesheetService.SaveTimesheetAsync(dto);
            return Ok(response);
        }
    }
}