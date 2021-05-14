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
        public async Task<IActionResult> SearchAsync(
            [FromBody] TimeoffsCriteria criteria)
        {
            var dbRequest = new Request<TimeoffsCriteria>(criteria);
            var response = await _timeoffService.GetTimeOffsAsync(dbRequest);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var response = await _timeoffService.GetTimeOffAsync(id);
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
            var updatedEntity = await _timeoffService.UpdateTimeOffAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpPost]
        [Route("{id}/cancel")]
        public async Task<IActionResult> CancelAsync(Guid id, [FromBody] JobReferenceDto jobReference)
        {
            var cancelledEntity = await _timeoffService.CancelTimeoffAsync(id, jobReference);
            return Ok(cancelledEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _timeoffService.DeleteTimeOffAsync(id);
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
        [Route("bulk-approve")]
        public async Task<IActionResult> ApproveBulkAsync([FromBody] TimeoffBulkApproveDto bulkApproveDetails)
        {
            var response = await _timeoffService.ApproveBulkTimeoffAsync(bulkApproveDetails);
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
        [Route("bulk-reject")]
        public async Task<IActionResult> RejectBulkAsync([FromBody] TimeoffBulkRejectDto bulkRejectDetails)
        {
            var response = await _timeoffService.RejectBulkTimeoffAsync(bulkRejectDetails);
            return Ok(response);
        }

        [HttpPost]
        [Route("approval-queue")]
        public async Task<IActionResult> SearchApprovalQueueAsync(
            [FromBody] TimeoffsCriteria criteria)
        {
            var request = new Request<TimeoffsCriteria>(criteria);
            var response = await _timeoffService.SearchApprovalQueueAsync(request);
            return Ok(response);
        }

        [HttpPost]
        [Route("search-reports")]
        public async Task<IActionResult> SearchTimeoffReportsAsync(
            [FromBody] TimeoffsCriteria criteria)
        {
            var request = new Request<TimeoffsCriteria>(criteria);
            var response = await _timeoffService.GetTimeoffReportsAsync(request);
            return Ok(response);
        }
    }
}
