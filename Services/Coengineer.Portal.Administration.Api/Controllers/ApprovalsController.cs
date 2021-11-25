using System.Threading.Tasks;
using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    [Route(ApiConstants.ApiRouteApprovals)]
    public class ApprovalsController : ControllerBase
    {
        private readonly IApprovalService _approvalService;

        public ApprovalsController(
            IApprovalService approvalService)
        {
            _approvalService = approvalService;
        }

        [HttpPost]
        [Route("action")]
        public async Task<IActionResult> DispatchApprovalActionAsync([FromBody] ApprovalActionRequestDto request)
        {
            var status = await _approvalService.DispatchApprovalActionAsync(request);
            return Ok(status);
        }

        [HttpPost]
        [Route("actions")]
        public async Task<IActionResult> DispatchApprovalActionsAsync([FromBody] ApprovalActionRequestsDto request)
        {
            var status = await _approvalService.DispatchApprovalActionsAsync(request);
            return Ok(status);
        }

        [HttpGet]
        [Route("entity-status")]
        public async Task<IActionResult> GetAllApprovalStatusAsync(
            [FromQuery] ApprovalStatusRequestDto criteria)
        {
            var status = await _approvalService.GetApprovalStatusAsync(criteria);
            return Ok(status);
        }

        [HttpPost]
        [Route("entity-statuses")]
        public async Task<IActionResult> SearchApprovalStatusesAsync([FromBody] ApprovalStatusesRequestDto request)
        {
            var status = await _approvalService.GetApprovalStatusesAsync(request);
            return Ok(status);
        }

        [HttpGet]
        [Route("statistics")]
        public async Task<IActionResult> GetAllApprovalStatisticsAsync(
            [FromQuery] ApprovalStatisticsRequestDto criteria)
        {
            var status = await _approvalService.GetApprovalStatistics(criteria);
            return Ok(status);
        }

        [HttpGet]
        [Route("queues")]
        public async Task<IActionResult> GetAllApprovalQueuesAsync(
            [FromQuery] ApprovalQueueCriteria criteria)
        {
            var request = new Request<ApprovalQueueCriteria>(criteria);
            var status = await _approvalService.GetApprovalQueueAsync(request);
            return Ok(status);
        }

        [HttpPost]
        [Route("histories")]
        public async Task<IActionResult> SearchApprovalHistoriesAsync([FromBody] ApprovalHistoriesCriteria criteria)
        {
            var request = new Request<ApprovalHistoriesCriteria>(criteria);
            var status = await _approvalService.GetApprovalHistoriesAsync(request);
            return Ok(status);
        }
    }
}
