using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Timeoff.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Timeoff.Api.Controllers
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

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest(query, page, pageSize);
            var response = await _timeoffService.GetTimeoffsAsync(dbRequest);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var response = await _timeoffService.GetEntityAsync(id);
            return Ok(response);
        }

        [HttpGet]
        [Route("admin/{id}")]
        public async Task<IActionResult> GetTimeoffAdminAsync(Guid id)
        {
            var response = await _timeoffService.GetTimeoffAdminAsync(id);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] TimeoffCreateDto createEntity)
        {
            var createdEntity = await _timeoffService.CreateEntityAsync(createEntity);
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
        [Route("cancel/{id}")]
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
        [Route("approval-queue-summary")]
        public async Task<IActionResult> GetApprovalQueueSummaryAsync(
            [FromBody] ApprovalPathSummaryListDto payload,
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var request = new DbRequest(query, page, pageSize);
            var response = await _timeoffService.GetApprovalQueueSummaryAsync(request, payload);
            return Ok(response);
        }

        [HttpPost]
        [Route("approval-queue")]
        public async Task<IActionResult> GetApprovalQueueAsync(
            [FromBody] ApprovalPathSummaryListDto payload,
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var request = new DbRequest(query, page, pageSize);
            var response = await _timeoffService.GetApprovalQueueAsync(request, payload);
            return Ok(response);
        }

        [HttpGet]
        [Route("duration")]
        public async Task<IActionResult> GetTimeoffDurationByDateRangeAsync(
            Guid userId,
            string dateFrom,
            string dateTo)
        {
            var response = await _timeoffService.GetTimeoffDurationByDateRangeAsync(userId, dateFrom, dateTo);
            return Ok(response);
        }

        [HttpPost]
        [Route("approval-statistics")]
        public async Task<IActionResult> GetApprovalStatisticsAsync(Guid approverId, string query, [FromBody] ApprovalPathSummaryListDto pathSummaryList)
        {
            var request = new DbRequest(query, 1, int.MaxValue);
            var response = await _timeoffService.GetApprovalStatisticsAsync(approverId, request, pathSummaryList);
            return Ok(response);
        }
    }
}
