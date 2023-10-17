using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [Authorize]
    [ApiController]
    public class TimeoffsController : ControllerBase
    { 
        private readonly ITimeoffService _timeoffService;

        public TimeoffsController(ITimeoffService taskService)
        {
            _timeoffService = taskService;
        }

        [HttpPost]
        [Route("timeoffs/search")]
        public async Task<IActionResult> SearchTimeoffsAsync([FromBody] TimeoffsCriteriaDto criteria)
        {
            var response = await _timeoffService.SearchTimeoffsAsync(criteria);
            return Ok(response);
        }

        [HttpPost]
        [Route("timeoffs/range/search")]
        public async Task<IActionResult> SearchTimeoffRangeAsync([FromBody] TimeoffRangesCriteriaDto criteria)
        {
            var response = await _timeoffService.SearchTimeoffRangesAsync(criteria);
            return Ok(response);
        }

        [HttpGet]
        [Route("timeoffs/range/{id}")]
        public async Task<IActionResult> GetTimeoffRangeAsync(Guid id)
        {
            var option = new EntityRetrievalOptionDto { ShowAllByTenant = true };
            var response = await _timeoffService.GetTimeoffRangeAsync(id, option);
            return Ok(response);
        }

        [HttpGet]
        [Route("timeoffs/week-range/{date}")]
        public async Task<IActionResult> GetTimeoffWeekByDateAsync(string date)
        {
            var response = await _timeoffService.GetTimeoffWeekByDateAsync(date);
            return Ok(response);
        }

        [HttpGet]
        [Route("timeoffs/week-range/{date}/users/{userId}")]
        public async Task<IActionResult> GetTimeoffWeekByDateAsync(string date, Guid userId)
        {
            var response = await _timeoffService.GetTimeoffWeekByDateAsync(date, userId);
            return Ok(response);
        }

        [HttpPost]
        [Route("timeoffs/range")]
        public async Task<IActionResult> CreateTimeoffRangeAsync([FromBody] TimeoffRangeSaveDto payload)
        {
            var response = await _timeoffService.CreateTimeoffRangeAsync(payload);
            return Ok(response);
        }

        [HttpPut]
        [Route("timeoffs/range/{id}")]
        public async Task<IActionResult> UpdateTimeoffRangeAsync(Guid id, [FromBody] TimeoffRangeSaveDto payload)
        {
            var response = await _timeoffService.UpdateTimeoffRangeAsync(id, payload);
            return Ok(response);
        }

        [HttpGet]
        [Route("timeoffs/status/month")]
        public async Task<IActionResult> GetTimeoffStatusMonthAsync([FromQuery] TimeoffStatusCriteriaDto criteria)
        {
            var response = await _timeoffService.GetTimeoffStatusMonthAsync(criteria);
            return Ok(response);
        }
    }
}
