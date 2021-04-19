using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    [Route("approval-histories")]
    public class ApprovalHistoriesController : ControllerBase
    {
        private readonly IApprovalHistoryService _approvalHistoryService;

        public ApprovalHistoriesController(
            IApprovalHistoryService approvalHistoryService)
        {
            _approvalHistoryService = approvalHistoryService;
        }

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync(
            [FromBody] ApprovalHistoriesCriteria criteria,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<ApprovalHistoriesCriteria>(criteria, page, pageSize);
            var histories = await _approvalHistoryService.GetEntitiesAsync(dbRequest);
            return Ok(histories);
        }

        [HttpPost]
        [Route("statistics")]
        public async Task<IActionResult> SearchApprovalStatisticsAsync(
            [FromBody] ApprovalHistoriesCriteria criteria)
        {
            var dbRequest = new DbRequest<ApprovalHistoriesCriteria>(criteria);
            var histories = await _approvalHistoryService.GetApprovalStatisticsAsync(dbRequest);
            return Ok(histories);
        }

        [HttpPost]
        [Route("latest")]
        public async Task<IActionResult> SearchLatestApprovalHistoriesAsync(
            [FromBody] ApprovalHistoriesCriteria criteria)
        {
            var dbRequest = new DbRequest<ApprovalHistoriesCriteria>(criteria);
            var histories = await _approvalHistoryService.GetLatestApprovalHistoriesAsync(dbRequest);
            return Ok(histories);
        }

        [HttpPost]
        [Route("entities/status")]
        public async Task<IActionResult> SearchEntitiesStatus(
            [FromBody] EntityStatusCriteria criteria)
        {
            var request = new DbRequest<EntityStatusCriteria>(criteria);
            var entitiesStatus = await _approvalHistoryService.GetEntitiesStatusAsync(request);
            return Ok(entitiesStatus);
        }
    }
}
