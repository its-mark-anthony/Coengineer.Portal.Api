using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Auth = Coengineer.Portal.Core.Authentication;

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
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiApprovalService">API Approvals Service</param>
        public ApprovalsController(
            IMapper mapper,
            ILogger<ApprovalsController> logger,
            IApiApprovalService apiApprovalService)
            : base(logger, mapper)
        {
            _apiApprovalService = apiApprovalService;
        }

        /// <summary>
        /// Dispatches an approval action based on the request payload provided
        /// </summary>
        /// <param name="request">Approval action request payload</param>
        [HttpPost]
        [Route("action")]
        [Auth.AuthorizePermission(
            PermissionCode.TimeOffView,
            PermissionCode.TimesheetView
        )]
        [ProducesResponseType(typeof(Response<ApprovalHistoryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DispatchApprovalActionsAsync(
            [FromBody] ApprovalActionRequestDto request)
        {
            var response = await _apiApprovalService.DispatchApprovalActionAsync(request);
            return ApiResponse(response);
        }

        /// <summary>
        /// Dispatches an approval action based on the request payload provided
        /// </summary>
        /// <param name="request">Approval action request payload</param>
        [HttpPost]
        [Route("actions")]
        [Auth.AuthorizePermission(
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
        /// Dispatches an approval action with selected all records
        /// </summary>
        /// <param name="request">Approval action request payload</param>
        [HttpPost]
        [Route("actions/select-all")]
        [Auth.AuthorizePermission(
            PermissionCode.TimeOffView,
            PermissionCode.TimesheetView
        )]
        [ProducesResponseType(typeof(Response<JobSummaryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DispatchApprovalActionsSelectAllAsync([FromBody] ApprovalActionSelectAllRequestsDto request)
            => ApiResponse(await _apiApprovalService.DispatchApprovalActionsSelectAllAsync(request));

        /// <summary>
        /// Gets the approval status of the given request
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("entity-status")]
        [Auth.AuthorizePermission(
            PermissionCode.TimeOffView,
            PermissionCode.TimesheetView
        )]
        [ProducesResponseType(typeof(Response<ApprovalStatusDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllEntityApprovalStatusAsync(
            [FromQuery] ApprovalStatusRequestDto criteria)
        {
            var response = await _apiApprovalService.GetAllApprovalStatusAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Searches the approval statuses of the given entities
        /// </summary>
        /// <param name="request">Approval status request body</param>
        [HttpPost]
        [Route("entity-statuses")]
        [Auth.AuthorizePermission(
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
        /// Gets the approval queues based on the payload provided
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("queues")]
        [Auth.AuthorizePermission(
            PermissionCode.TimeOffManage,
            PermissionCode.TimesheetManage
        )]
        [ProducesResponseType(typeof(Response<List<ApprovalQueueDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllEntityApprovalQueuesAsync(
            [FromQuery] ApprovalQueueCriteriaDto criteria)
        {
            var apiCriteria = mapper.Map<ApprovalQueueCriteria>(criteria);
            var response = await _apiApprovalService.GetAllApprovalQueuesAsync(apiCriteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the approval statistics of the currently logged in approver
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("statistics")]
        [Auth.AuthorizePermission(
            PermissionCode.TimeOffManage,
            PermissionCode.TimesheetManage
        )]
        [ProducesResponseType(typeof(Response<ApprovalStatisticsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllApprovalStatisticsAsync(
            [FromQuery] ApprovalStatisticsRequestDto criteria)
        {
            var response = await _apiApprovalService.GetAllApprovalStatisticsAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the approval histories based on criteria
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("histories")]
        [Auth.AuthorizePermission(
            PermissionCode.TimeOffView,
            PermissionCode.TimesheetView
        )]
        [ProducesResponseType(typeof(Response<List<ApprovalHistoryDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllEntityApprovalHistoriesAsync(
            [FromQuery] ApprovalHistoriesCriteriaDto criteria)
        {
            var apiCriteria = mapper.Map<ApprovalHistoriesCriteria>(criteria);
            var response = await _apiApprovalService.GetAllApprovalHistoriesAsync(apiCriteria);
            return ApiResponse(response);
        }
    }
}
