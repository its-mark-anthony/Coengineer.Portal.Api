using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Project Procurement Approvals controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteProjects)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ProjectProcurementApprovalsController : ApiControllerBase
    {
        private readonly IApiApprovalService _apiApprovalService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiApprovalService">API Approval Service</param>
        public ProjectProcurementApprovalsController(
            IMapper mapper,
            ILogger<ProcurementsController> logger,
            IApiApprovalService apiApprovalService)
            : base(logger, mapper)
        {
            _apiApprovalService = apiApprovalService;
        }

        /// <summary>
        /// Gets the approval queues for project procurements
        /// </summary>
        /// <param name="id">Id of the Project.</param>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("{id}/procurements/approvals/queues")]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        [ProducesResponseType(typeof(Response<List<ApprovalQueueDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetProcurementApprovalQueuesAsync(Guid id,
            [FromQuery] ApprovalQueueCriteriaDto criteria)
        {
            var apiCriteria = mapper.Map<ApprovalQueueCriteria>(criteria);
            apiCriteria.EntityParentId = id;
            apiCriteria.EntityType = EntityType.Procurement;

            var response = await _apiApprovalService.GetAllApprovalQueuesAsync(apiCriteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Dispatches an approval action based on the request payload provided for project procurements
        /// </summary>
        /// <param name="id">Id of the Project.</param>
        /// <param name="request">Approval action request payload</param>
        [HttpPost]
        [Route("{id}/procurements/approvals/action")]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        [ProducesResponseType(typeof(Response<ApprovalHistoryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DispatchProcurementApprovalActionAsync(Guid id,
            [FromBody] ApprovalActionRequestDto request)
        {
            request.EntityParentId = id;
            var response = await _apiApprovalService.DispatchApprovalActionAsync(request);
            return ApiResponse(response);
        }

        /// <summary>
        /// Dispatches an approval action based on the request payload provided provided for project procurements
        /// </summary>
        /// <param name="id">Id of the Project.</param>
        /// <param name="request">Approval action request payload</param>
        [HttpPost]
        [Route("{id}/procurements/approvals/actions")]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        [ProducesResponseType(typeof(Response<JobSummaryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DispatchProcurementApprovalActionsAsync(Guid id,
            [FromBody] ApprovalActionRequestsDto request)
        {
            foreach (var record in request.Data)
                record.EntityParentId = id;

            var response = await _apiApprovalService.DispatchApprovalActionsAsync(request);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the approval statistics of the currently logged in approver under the project procurements
        /// </summary>
        /// <param name="id">Id of the Project.</param>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("{id}/procurements/approvals/statistics")]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        [ProducesResponseType(typeof(Response<ApprovalStatisticsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DispatchProcurementApprovalActionsAsync(Guid id,
            [FromBody] ApprovalStatisticsRequestDto criteria)
        {
            criteria.EntityType = EntityType.Procurement;

            var response = await _apiApprovalService.GetAllApprovalStatisticsAsync(criteria);
            return ApiResponse(response);
        }
    }
}
