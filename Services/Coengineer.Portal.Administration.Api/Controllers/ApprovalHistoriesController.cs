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

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<ApprovalHistoriesCriteria>(query, page, pageSize);
            var histories = await _approvalHistoryService.GetEntitiesAsync(dbRequest);
            return Ok(histories);
        }

        [HttpGet]
        [Route("statistics")]
        public async Task<IActionResult> GetApprovalStatisticsAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<ApprovalHistoriesCriteria>(query, page, pageSize);
            var histories = await _approvalHistoryService.GetApprovalStatisticsAsync(dbRequest);
            return Ok(histories);
        }

        [HttpGet]
        [Route("latest")]
        public async Task<IActionResult> GetLatestApprovalHistoriesAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<ApprovalHistoriesCriteria>(query, page, pageSize);
            var histories = await _approvalHistoryService.GetLatestApprovalHistoriesAsync(dbRequest);
            return Ok(histories);
        }
    }
}
