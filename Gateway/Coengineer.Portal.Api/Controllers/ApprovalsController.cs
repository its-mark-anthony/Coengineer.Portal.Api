using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Approvers controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteApprovals)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class ApprovalsController : ApiControllerBase
    {
        private readonly IApiApprovalService _apiApprovalService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger">Data logger</param>
        /// <param name="apiApprovalService">API Approvals Service</param>
        public ApprovalsController(
            ILogger<ApprovalsController> logger,
            IApiApprovalService apiApprovalService)
            : base(logger)
        {
            _apiApprovalService = apiApprovalService;
        }

        /// <summary>
        /// Dispatches an approval action based on the request payload provided
        /// </summary>
        /// <param name="request">Approval action request payload</param>
        [HttpPost]
        [Route("actions")]
        [AuthorizePermission(
            PermissionCode.TimeOffView,
            PermissionCode.TimesheetView
        )]
        [ProducesResponseType(typeof(Response<JobSummaryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DispatchApprovalActionsAsync(
            [FromBody] ApprovalActionRequestsDto request)
        {
            var response = await _apiApprovalService.DispatchApprovalActionsAsync(request);
            return ApiResponse(response);
        }

        /// <summary>
        /// Searches the approval status of the given request
        /// </summary>
        /// <param name="request">Approval status request body</param>
        [HttpPost]
        [Route("entity-status")]
        [AuthorizePermission(
            PermissionCode.TimeOffView,
            PermissionCode.TimesheetView
        )]
        [ProducesResponseType(typeof(Response<ApprovalStatusDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchEntityApprovalStatusAsync(
            [FromBody] ApprovalStatusRequestDto request)
        {
            var response = await _apiApprovalService.SearchApprovalStatusAsync(request);
            return ApiResponse(response);
        }

        /// <summary>
        /// Searches the approval statuses of the given entities
        /// </summary>
        /// <param name="request">Approval status request body</param>
        [HttpPost]
        [Route("entity-statuses")]
        [AuthorizePermission(
            PermissionCode.TimeOffView,
            PermissionCode.TimesheetView
        )]
        [ProducesResponseType(typeof(Response<List<ApprovalStatusDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchEntityApprovalStatusesAsync(
            [FromBody] ApprovalStatusesRequestDto request)
        {
            var response = await _apiApprovalService.SearchApprovalStatusesAsync(request);
            return ApiResponse(response);
        }

        /// <summary>
        /// Searches the approval queues based on the payload provided
        /// </summary>
        /// <param name="criteria">Approval Queue Body Request</param>
        [HttpPost]
        [Route("queues")]
        [AuthorizePermission(
            PermissionCode.TimeOffManage,
            PermissionCode.TimesheetManage
        )]
        [ProducesResponseType(typeof(Response<List<ApprovalQueueDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchEntityApprovalQueuesAsync(
            [FromBody] ApprovalQueueCriteriaDto criteria)
        {
            var response = await _apiApprovalService.SearchApprovalQueuesAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Searchs the approval statistics of the currently logged in approver
        /// </summary>
        /// <param name="request">Approval statistics request payload</param>
        [HttpPost]
        [Route("statistics")]
        [AuthorizePermission(
            PermissionCode.TimeOffManage,
            PermissionCode.TimesheetManage
        )]
        [ProducesResponseType(typeof(Response<ApprovalStatisticsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchApprovalStatisticsAsync(
            [FromBody] ApprovalStatisticsRequestDto request)
        {
            var response = await _apiApprovalService.SearchApprovalStatisticsAsync(request);
            return ApiResponse(response);
        }
    }
}
