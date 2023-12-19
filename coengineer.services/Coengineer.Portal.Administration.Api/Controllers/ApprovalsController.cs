using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Approvers controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class ApprovalsController : ControllerBase
    {
        private readonly IApprovalService _approvalService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="approvalService">Approvals Service</param>
        public ApprovalsController(IApprovalService approvalService)
        {
            _approvalService = approvalService;
        }

        /// <summary>
        /// Dispatches an approval action based on the request payload provided
        /// </summary>
        /// <param name="request">Approval action request payload</param>
        [HttpPost]
        [Route("approvals/action")]
        [AuthorizePermission(
            PermissionCode.TimeOffView,
            PermissionCode.TimesheetView
        )]
        [ProducesResponseType(typeof(Response<ApprovalHistoryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DispatchApprovalActionAsync([FromBody] ApprovalActionRequestDto request)
        {
            var status = await _approvalService.DispatchApprovalActionByUserAsync(request);
            return Ok(status);
        }

        /// <summary>
        /// Dispatches an approval action based on the request payload provided
        /// </summary>
        /// <param name="request">Approval action request payload</param>
        [HttpPost]
        [Route("approvals/actions")]
        [AuthorizePermission(
            PermissionCode.TimeOffView,
            PermissionCode.TimesheetView
        )]
        [ProducesResponseType(typeof(Response<JobSummaryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DispatchApprovalActionsAsync([FromBody] ApprovalActionRequestsDto request)
        {
            var status = await _approvalService.DispatchApprovalActionsAsync(request);
            return Ok(status);
        }

        /// <summary>
        /// Patches an approval history status
        /// </summary>
        /// <param name="id">The entity id of the history record.</param>
        /// <param name="payload">The patch approval history payload.</param>
        [HttpPatch]
        [Route("approvals/{id}")]
        [AuthorizePermission(
            PermissionCode.TimeOffView,
            PermissionCode.TimesheetView
        )]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> PatchApprovalStatusAsync(Guid id, [FromBody] ApprovalStatusPatchDto payload)
            => Ok(await _approvalService.PatchApprovalStatusAsync(id, payload));

        /// <summary>
        /// Gets the approval status of the given request
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("approvals/entity-status")]
        [AuthorizePermission(
            PermissionCode.TimeOffView,
            PermissionCode.TimesheetView
        )]
        [ProducesResponseType(typeof(Response<ApprovalStatusDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllApprovalStatusAsync([FromQuery] ApprovalStatusRequestDto criteria)
        {
            var status = await _approvalService.GetApprovalStatusAsync(criteria);
            return Ok(status);
        }

        /// <summary>
        /// Searches the approval statuses of the given entities
        /// </summary>
        /// <param name="request">Approval status request body</param>
        [HttpPost]
        [Route("approvals/entity-statuses")]
        [AuthorizePermission(
            PermissionCode.TimeOffView,
            PermissionCode.TimesheetView
        )]
        [ProducesResponseType(typeof(Response<List<ApprovalStatusDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchApprovalStatusesAsync([FromBody] ApprovalStatusesRequestDto request)
        {
            var status = await _approvalService.GetApprovalStatusesAsync(request);
            return Ok(status);
        }

        /// <summary>
        /// Gets the approval statistics of the currently logged in approver
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("approvals/statistics")]
        [AuthorizePermission(
            PermissionCode.TimeOffManage,
            PermissionCode.TimesheetManage
        )]
        [ProducesResponseType(typeof(Response<ApprovalStatisticsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllApprovalStatisticsAsync([FromQuery] ApprovalStatisticsRequestDto criteria)
        {
            var status = await _approvalService.GetApprovalStatistics(criteria);
            return Ok(status);
        }

        /// <summary>
        /// Gets the approval queues based on the payload provided
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("approvals/queues")]
        [AuthorizePermission(
            PermissionCode.TimeOffManage,
            PermissionCode.TimesheetManage
        )]
        [ProducesResponseType(typeof(Response<List<ApprovalQueueDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllApprovalQueuesAsync(
            [FromQuery] ApprovalQueueCriteria criteria)
        {
            var request = new Request<ApprovalQueueCriteria>(criteria);
            var status = await _approvalService.GetApprovalQueueAsync(request);
            return Ok(status);
        }

        /// <summary>
        /// Gets the approval histories based on criteria
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("approvals/histories")]
        [AuthorizePermission(
            PermissionCode.TimeOffView,
            PermissionCode.TimesheetView
        )]
        [ProducesResponseType(typeof(Response<List<ApprovalHistoryDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchApprovalHistoriesAsync([FromQuery] ApprovalHistoriesCriteria criteria)
        {
            var status = await _approvalService.GetApprovalHistoriesAsync(criteria);
            return Ok(status);
        }

        /// <summary>
        /// Gets the approval statuses for the current approver of the history
        /// </summary>
        /// <param name="id">The entity id of the history record.</param>
        /// <param name="filter">Search Filter</param>
        [HttpGet]
        [Route("approvals/{id}/statuses")]
        [AuthorizePermission(
            PermissionCode.TimeOffView,
            PermissionCode.TimesheetView,
            PermissionCode.InvoiceView,
            PermissionCode.ProcurementView
        )]
        [ProducesResponseType(typeof(Response<List<ApproverSubStatusesDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetApproversStatusesAsync(Guid id, [FromQuery] ApprovalStatusFilterDto filter)
            => Ok(await _approvalService.GetApproversStatusesAsync(id, filter));
    }
}
