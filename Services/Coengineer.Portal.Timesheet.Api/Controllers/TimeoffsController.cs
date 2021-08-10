using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Timesheet.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Timesheet.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("timeoffs")]
    public class TimeoffsController : ControllerBase
    { 
        private readonly ITimeoffService _timeoffService;

        public TimeoffsController(ITimeoffService taskService)
        {
            _timeoffService = taskService;
        }

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchTimeoffsAsync([FromBody] TimeoffsCriteria criteria)
        {
            var dbRequest = new Request<TimeoffsCriteria>(criteria);
            var response = await _timeoffService.SearchTimeoffsAsync(dbRequest);
            return Ok(response);
        }

        [HttpPost]
        [Route("search-reports")]
        public async Task<IActionResult> SearchTimeoffReportsAsync([FromBody] TimeoffReportCriteria criteria)
        {
            var request = new Request<TimeoffReportCriteria>(criteria);
            var response = await _timeoffService.SearchTimeoffReportsAsync(request);
            return Ok(response);
        }

        [HttpGet]
        [Route("range/{id}")]
        public async Task<IActionResult> GetTimeoffRangeAsync(Guid id)
        {
            var response = await _timeoffService.GetTimeoffRangeAsync(id);
            return Ok(response);
        }

        [HttpPost]
        [Route("range/search")]
        public async Task<IActionResult> SearchTimeoffRangeAsync([FromBody] TimeoffRangesCriteria criteria)
        {
            var dbRequest = new Request<TimeoffRangesCriteria>(criteria);
            var response = await _timeoffService.SearchTimeoffRangesAsync(dbRequest);
            return Ok(response);
        }

        [HttpPut]
        [Route("range/{id}")]
        public async Task<IActionResult> UpdateTimeoffRangeAsync(Guid id, [FromBody] TimeoffRangeUpdateDto payload)
        {
            var response = await _timeoffService.UpdateTimeoffRangeAsync(id, payload);
            return Ok(response);
        }

        [HttpPost]
        [Route("range")]
        public async Task<IActionResult> CreateTimeoffRangeAsync([FromBody] TimeoffRangeCreateDto payload)
        {
            var response = await _timeoffService.CreateTimeoffRangeAsync(payload);
            return Ok(response);
        }
    }
}
