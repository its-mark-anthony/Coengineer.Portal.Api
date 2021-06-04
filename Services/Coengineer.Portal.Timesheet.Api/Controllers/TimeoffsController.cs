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

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetTimeOffAsync(Guid id)
        {
            var response = await _timeoffService.GetTimeOffAsync(id);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTimeOffAsync([FromBody] TimeoffCreateDetailsDto createEntity)
        {
            var createdEntity = await _timeoffService.CreateTimeoffAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateTimeoffAsync(Guid id, [FromBody] TimeoffUpdateDto updateEntity)
        {
            var updatedEntity = await _timeoffService.UpdateTimeOffAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpPost]
        [Route("search-reports")]
        public async Task<IActionResult> SearchTimeoffReportsAsync([FromBody] TimeoffsCriteria criteria)
        {
            var request = new Request<TimeoffsCriteria>(criteria);
            var response = await _timeoffService.SearchTimeoffReportsAsync(request);
            return Ok(response);
        }
    }
}
