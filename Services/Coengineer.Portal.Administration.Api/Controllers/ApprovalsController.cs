using System.Threading.Tasks;
using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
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
        [Route("entity-status")]
        public async Task<IActionResult> SearchApprovalStatusAsync([FromBody] ApprovalStatusRequestDto request)
        {
            var status = await _approvalService.GetApprovalStatusAsync(request);
            return Ok(status);
        }

        //[HttpPost]
        //[Route("statistics")]
        //public async Task<IActionResult> SearchApprovalStatisticsAsync(
        //    [FromBody] ApprovalHistoriesCriteria criteria)
        //{
        //    var dbRequest = new Request<ApprovalHistoriesCriteria>(criteria);
        //    var histories = await _approvalHistoryService.GetApprovalStatisticsAsync(dbRequest);
        //    return Ok(histories);
        //}

        //[HttpPost]
        //[Route("latest")]
        //public async Task<IActionResult> SearchLatestApprovalHistoriesAsync(
        //    [FromBody] ApprovalHistoriesCriteria criteria)
        //{
        //    var dbRequest = new Request<ApprovalHistoriesCriteria>(criteria);
        //    var histories = await _approvalHistoryService.GetLatestApprovalHistoriesAsync(dbRequest);
        //    return Ok(histories);
        //}

        //[HttpPost]
        //[Route("entities/status")]
        //public async Task<IActionResult> SearchEntitiesStatus(
        //    [FromBody] EntityStatusCriteria criteria)
        //{
        //    var request = new Request<EntityStatusCriteria>(criteria);
        //    var entitiesStatus = await _approvalHistoryService.GetEntityStatusesAsync(request);
        //    return Ok(entitiesStatus);
        //}
    }
}
