using System;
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
    /// Timesheets controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteTimesheets)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class TimesheetsController : ApiControllerBase
    {
        private readonly IApiTimesheetService _apiTimesheetService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger">Data logger</param>
        /// <param name="apiTimesheetService">API Timesheets Service</param>
        public TimesheetsController(
            ILogger<TimesheetsController> logger,
            IApiTimesheetService apiTimesheetService)
            : base(logger)
        {
            _apiTimesheetService = apiTimesheetService;
        }

        /// <summary>
        /// Search the list of timesheets
        /// </summary>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("search")]
        [AuthorizePermission(PermissionCode.TimesheetView)]
        [ProducesResponseType(typeof(Response<List<TimesheetDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchAsync(
            [FromBody] TimesheetsCriteria criteria)
        {
            var response = await _apiTimesheetService.SearchTimesheetsAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the timesheet details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [AuthorizePermission(PermissionCode.TimesheetView)]
        [ProducesResponseType(typeof(Response<TimesheetDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiTimesheetService.GetTimesheetAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the week range of the timesheet
        /// </summary>
        /// <param name="date">Specific date for the current week covered.</param>
        [HttpGet]
        [Route("week-range/{date}")]
        [AuthorizePermission(PermissionCode.TimesheetView)]
        [ProducesResponseType(typeof(Response<TimesheetDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetWeekRange(string date)
        {
            var timesheets = await _apiTimesheetService.GetTimesheetByDateAsync(date);
            return ApiResponse(timesheets);
        }

        /// <summary>
        /// Saves the timesheet
        /// </summary>
        /// <param name="payload">Payload of the entity to be saved.</param>
        [HttpPost]
        [AuthorizePermission(PermissionCode.TimesheetEdit)]
        [ProducesResponseType(typeof(Response<TimesheetDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<TimesheetDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> SaveAsync([FromBody] TimesheetSaveDto payload)
        {
            var response = await _apiTimesheetService.SaveTimesheetAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Submits the timesheet
        /// </summary>
        /// <param name="id">Entity id to be submitted.</param>
        /// <Param name="payload">Submit Information</Param>
        [HttpPost]
        [Route("{id}/submit")]
        [AuthorizePermission(PermissionCode.TimesheetEdit)]
        [ProducesResponseType(typeof(Response<TimesheetDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SubmitAsync(Guid id, [FromBody] TimesheetStatusUpdateDto payload)
        {
            var response = await _apiTimesheetService.SubmitTimesheetAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Reopens the timesheet
        /// </summary>
        /// <param name="id">Entity id to be re-opened</param>
        /// <param name="reopenPayload">Reopen information</param>
        [HttpPost]
        [Route("{id}/reopen")]
        [AuthorizePermission(PermissionCode.TimesheetEdit)]
        [ProducesResponseType(typeof(Response<TimesheetDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<TimesheetDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> ReopenAsync(Guid id, [FromBody] TimesheetStatusUpdateDto reopenPayload)
        {
            var response = await _apiTimesheetService.ReopenTimesheetAsync(id, reopenPayload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Get Approval Path of the Currently Logged User
        /// </summary>
        [HttpGet]
        [Route("approval-path")]
        [AuthorizePermission(PermissionCode.TimesheetView)]
        [ProducesResponseType(typeof(Response<ApprovalPathDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetApprovalPathAsync()
        {
            var response = await _apiTimesheetService.GetTimesheetApprovalPathAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Search timesheets for Approval of the currently logged approval path
        /// </summary>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("approval-queue")]
        [AuthorizePermission(PermissionCode.TimesheetManage)]
        [ProducesResponseType(typeof(Response<List<TimesheetApprovalQueueDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchApprovalQueueAsync(
            [FromBody] TimesheetsCriteria criteria)
        {
            var response = await _apiTimesheetService.SearchTimesheetApprovalQueueAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Search timesheets for Approval of the currently logged approver
        /// </summary>
        /// <param name="criteria"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("approval-queue-summary")]
        [AuthorizePermission(PermissionCode.TimesheetManage)]
        [ProducesResponseType(typeof(Response<List<TimesheetApprovalQueueDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchApprovalQueueSummaryAsync(
            [FromBody] TimesheetsCriteria criteria)
        {
            var response = await _apiTimesheetService.SearchTimesheetApprovalQueueAsync(criteria, true);
            return ApiResponse(response);
        }

        /// <summary>
        /// Search overdued timesheets under the same approval path
        /// </summary>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("approval-overdue")]
        [AuthorizePermission(PermissionCode.TimesheetManage)]
        [ProducesResponseType(typeof(Response<List<TimesheetOverdueDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchTimesheetApprovalOverdueAsync(
            [FromBody] TimesheetsCriteria criteria)
        {
            var response = await _apiTimesheetService.SearchTimesheetOverdueAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Search overdued timesheets
        /// </summary>
        /// <param name="criteria"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("overdue")]
        [AuthorizePermission(PermissionCode.TimesheetView)]
        [ProducesResponseType(typeof(Response<List<TimesheetOverdueDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchTimesheetOverdueAsync(
            [FromBody] TimesheetsCriteria criteria)
        {
            criteria.UserIds = new[] { userContext.UserId };
            var response = await _apiTimesheetService.SearchTimesheetOverdueAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Approves a Timesheet
        /// </summary>
        /// <param name="id">Entity Id to approve</param>
        /// <param name="approveInfo">Status update information</param>
        [HttpPost]
        [Route("{id}/approve")]
        [AuthorizePermission(PermissionCode.TimesheetManage)]
        [ProducesResponseType(typeof(Response<TimesheetDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<TimesheetDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> ApproveAsync(Guid id, [FromBody] TimesheetStatusUpdateDto approveInfo)
        {
            var response = await _apiTimesheetService.ApproveTimesheetAsync(id, approveInfo);
            return ApiResponse(response);
        }

        /// <summary>
        /// Bulk Approves timesheets
        /// </summary>
        /// <param name="approvalBulkInfo">Approve Bulk Information</param>
        [HttpPost]
        [Route("bulk-approve")]
        [AuthorizePermission(PermissionCode.TimesheetManage)]
        [ProducesResponseType(typeof(Response<List<TimesheetDetailsDto>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<List<TimesheetDetailsDto>>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> ApproveBulkAsync([FromBody] TimesheetBulkStatusUpdateDto approvalBulkInfo)
        {
            var response = await _apiTimesheetService.ApproveBulkTimesheetAsync(approvalBulkInfo);
            return ApiResponse(response);
        }

        /// <summary>
        /// Rejects a timesheet
        /// </summary>
        /// <param name="id">Entity Id to reject</param>
        /// <param name="rejectInfo">Rejection information</param>
        [HttpPost]
        [Route("{id}/reject")]
        [AuthorizePermission(PermissionCode.TimesheetManage)]
        [ProducesResponseType(typeof(Response<TimesheetDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<TimesheetDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> RejectAsync(Guid id, [FromBody] TimesheetStatusUpdateDto rejectInfo)
        {
            var response = await _apiTimesheetService.RejectTimesheetAsync(id, rejectInfo);
            return ApiResponse(response);
        }

        /// <summary>
        /// Rejects bulk timesheets
        /// </summary>
        /// <param name="rejectBulkInfo">Reject Bulk Information</param>
        [HttpPost]
        [Route("bulk-reject")]
        [AuthorizePermission(PermissionCode.TimesheetManage)]
        [ProducesResponseType(typeof(Response<List<TimesheetDetailsDto>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<List<TimesheetDetailsDto>>), (int)HttpStatusCode.UnprocessableEntity)]

        public async Task<IActionResult>  RejectBulkAsync([FromBody] TimesheetBulkStatusUpdateDto rejectBulkInfo)
        {
            var response = await _apiTimesheetService.RejectBulkTimesheetAsync(rejectBulkInfo);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the approver's timeoff statistics based on the provided query
        /// </summary>
        [HttpGet]
        [Route("approval-statistics")]
        [AuthorizePermission(PermissionCode.TimesheetManage)]
        [ProducesResponseType(typeof(Response<TimesheetStatisticsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetApprovalStatisticsAsync()
        {
            var response = await _apiTimesheetService.GetApprovalStatisticsAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the week range of the specified user's timesheet
        /// </summary>
        /// <param name="userId">User id of the target timesheet</param>
        /// <param name="date">Specific date for the current week covered.</param>
        [HttpGet]
        [Route("week-range/{date}/users/{userId}")]
        [AuthorizePermission(PermissionCode.TimesheetManage)]
        [ProducesResponseType(typeof(Response<TimesheetDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserWeekRangeAsync(Guid userId, string date)
        {
            var timesheets = await _apiTimesheetService.GetUserTimesheetWeekRangeAsync(userId, date);
            return ApiResponse(timesheets);
        }

        /// <summary>
        /// Clone provided timesheet (via id) to a new one for next week
        /// </summary>
        /// <param name="id">Timesheet id to clone</param>
        [HttpPost]
        [Route("clone/{id}")]
        [AuthorizePermission(PermissionCode.TimesheetEdit)]
        [ProducesResponseType(typeof(Response<TimesheetDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<TimesheetDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> CloneTimesheetAsync(Guid id)
        {
            var timesheet = await _apiTimesheetService.CloneTimesheetAsync(id);
            return ApiResponse(timesheet);
        }
    }
}
