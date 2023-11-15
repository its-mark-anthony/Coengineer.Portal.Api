using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Procurement Approvals controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ProcurementApprovalsController : ApiControllerBase
    {
        private readonly IApiApprovalService _apiApprovalService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiApprovalService">API Approval Service</param>
        public ProcurementApprovalsController(
            IMapper mapper,
            ILogger<ProcurementsController> logger,
            IApiApprovalService apiApprovalService)
            : base(logger, mapper)
        {
            _apiApprovalService = apiApprovalService;
        }

        /// <summary>
        /// Gets the approval queues for procurements
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("procurements/approvals/queues")]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        [ProducesResponseType(typeof(Response<List<ApprovalQueueDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetProcurementApprovalQueuesAsync(
            [FromQuery] ApprovalQueueCriteriaDto criteria)
        {
            var apiCriteria = mapper.Map<ApprovalQueueCriteria>(criteria);
            apiCriteria.TargetEntityType = EntityType.Procurement;

            var response = await _apiApprovalService.GetAllApprovalQueuesAsync(apiCriteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Dispatches an approval action based on the request payload provided for project procurements
        /// </summary>
        /// <param name="request">Approval action request payload</param>
        [HttpPost]
        [Route("procurements/approvals/action")]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        [ProducesResponseType(typeof(Response<ApprovalHistoryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DispatchProcurementApprovalActionAsync(
            [FromBody] ApprovalActionRequestDto request)
        {
            var response = await _apiApprovalService.DispatchApprovalActionAsync(request);
            return ApiResponse(response);
        }

        /// <summary>
        /// Dispatches an approval action based on the request payload provided provided for procurements
        /// </summary>
        /// <param name="request">Approval action request payload</param>
        [HttpPost]
        [Route("procurements/approvals/actions")]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        [ProducesResponseType(typeof(Response<JobSummaryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DispatchProcurementApprovalActionsAsync(
            [FromBody] ApprovalActionRequestsDto request)
        {
            var response = await _apiApprovalService.DispatchApprovalActionsAsync(request);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the approval statistics of the currently logged in approver under the procurements
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("procurements/approvals/statistics")]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        [ProducesResponseType(typeof(Response<ApprovalStatisticsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetProcurementApprovalStatisticsAsync(
            [FromBody] ApprovalStatisticsRequestDto criteria)
        {
            criteria.EntityType = EntityType.Procurement;

            var response = await _apiApprovalService.GetAllApprovalStatisticsAsync(criteria);
            return ApiResponse(response);
        }
    }
}
