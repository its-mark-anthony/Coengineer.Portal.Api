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
        public async Task<IActionResult> SearchAsync(
            [FromBody] TimeoffsCriteria criteria,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<TimeoffsCriteria>(criteria, page, pageSize);
            var response = await _timeoffService.GetEntitiesAsync(dbRequest);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var response = await _timeoffService.GetEntityAsync(id);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTimeOffRangeAsync([FromBody] TimeoffCreateDetailsDto createEntity)
        {
            var createdEntity = await _timeoffService.CreateTimeOffRangeAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] TimeoffUpdateDto updateEntity)
        {
            var updatedEntity = await _timeoffService.UpdateEntityAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpPost]
        [Route("{id}/cancel")]
        public async Task<IActionResult> CancelAsync(Guid id)
        {
            var cancelledEntity = await _timeoffService.CancelTimeoffAsync(id);
            return Ok(cancelledEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _timeoffService.DeleteEntityAsync(id);
            return Ok(deletedEntity);
        }

        [HttpPost]
        [Route("{id}/approve")]
        public async Task<IActionResult> ApproveAsync(Guid id, [FromBody] TimeoffApproveDto approveDetails)
        {
            var response = await _timeoffService.ApproveTimeoffAsync(id, approveDetails);
            return Ok(response);
        }

        [HttpPost]
        [Route("{id}/reject")]
        public async Task<IActionResult> RejectAsync(Guid id, [FromBody] TimeoffRejectDto rejectDetails)
        {
            var response = await _timeoffService.RejectTimeoffAsync(id, rejectDetails);
            return Ok(response);
        }

        [HttpPost]
        [Route("approval-queue")]
        public async Task<IActionResult> SearchApprovalQueueAsync(
            [FromBody] TimeoffsCriteria criteria,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var request = new DbRequest<TimeoffsCriteria>(criteria, page, pageSize);
            var response = await _timeoffService.SearchApprovalQueueAsync(request);
            return Ok(response);
        }

        [HttpPost]
        [Route("search-reports")]
        public async Task<IActionResult> SearchTimeoffReportsAsync(
            [FromBody] TimeoffsCriteria criteria)
        {
            var request = new DbRequest<TimeoffsCriteria>(criteria);
            var response = await _timeoffService.GetTimeoffReportsAsync(request);
            return Ok(response);
        }
    }
}
