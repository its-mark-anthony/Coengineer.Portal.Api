using System;
using System.Net;
using System.Threading.Tasks;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core;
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
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.InternalServerError)]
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
        /// Gets the list of timesheets
        /// </summary>
        /// <param name="query">Query string to filter. Defaults to all if not provided.</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        [HttpGet]
        [AuthorizePermission(PermissionCode.TimesheetView)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<TimesheetDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<TimesheetsCriteria>(query, page, pageSize);
            var response = await _apiTimesheetService.GetTimesheetsAsync(dbRequest);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the timesheet details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [AuthorizePermission(PermissionCode.TimesheetView)]
        [ProducesResponseType(typeof(ServiceEntityResponse<TimesheetDetailsDto>), (int)HttpStatusCode.OK)]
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
        [ProducesResponseType(typeof(ServiceEntityResponse<TimesheetDetailsDto>), (int)HttpStatusCode.OK)]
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
        [ProducesResponseType(typeof(ServiceEntityResponse<TimesheetDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<TimesheetDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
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
        /// <returns></returns>
        [HttpPost]
        [Route("{id}/submit")]
        [AuthorizePermission(PermissionCode.TimesheetEdit)]
        [ProducesResponseType(typeof(ServiceEntityResponse<TimesheetDetailsDto>), (int)HttpStatusCode.OK)]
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
        [ProducesResponseType(typeof(ServiceEntityResponse<TimesheetDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<TimesheetDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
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
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetApprovalPathAsync()
        {
            var response = await _apiTimesheetService.GetTimesheetApprovalPathAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Get Timesheets for Approval of the Currently Logged Approver User
        /// </summary>
        /// <param name="query">Query string to filter. Defaults to all if not provided.</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        [HttpGet]
        [Route("approval-queue-summary")]
        [AuthorizePermission(PermissionCode.TimesheetManage)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<TimesheetApprovalQueueDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetApprovalQueueSummaryAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var request = new DbRequest<TimesheetsCriteria>(query, page, pageSize);
            var response = await _apiTimesheetService.GetTimesheetApprovalQueueSummaryAsync(request);
            return ApiResponse(response);
        }

        /// <summary>
        /// Get timesheets for Approval of the currently logged approval path
        /// </summary>
        /// <param name="query">Query string to filter. Defaults to all if not provided.</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        [HttpGet]
        [Route("approval-queue")]
        [AuthorizePermission(PermissionCode.TimesheetManage)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<TimesheetApprovalQueueDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetApprovalQueueAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var request = new DbRequest<TimesheetsCriteria>(query, page, pageSize);
            var response = await _apiTimesheetService.GetTimesheetApprovalQueueAsync(request);
            return ApiResponse(response);
        }

        /// <summary>
        /// Get overdued timesheets under the same approval path
        /// </summary>
        /// <param name="query">Query string to filter. Defaults to all if not provided.</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        [HttpGet]
        [Route("overdue")]
        [AuthorizePermission(PermissionCode.TimesheetManage)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<TimesheetOverdueDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetTimesheetOverdueAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var request = new DbRequest<TimesheetsCriteria>(query, page, pageSize);
            var response = await _apiTimesheetService.GetTimesheetOverdueAsync(request);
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
        [ProducesResponseType(typeof(ServiceEntityResponse<TimesheetDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<TimesheetDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> ApproveAsync(Guid id, [FromBody] TimesheetStatusUpdateDto approveInfo)
        {
            var response = await _apiTimesheetService.ApproveTimesheetAsync(id, approveInfo);
            return ApiResponse(response);
        }

        /// <summary>
        /// Rejects a timesheet
        /// </summary>
        /// <param name="id">Entity Id to reject</param>
        /// <param name="rejectInfo">Rejection information</param>
        /// <returns></returns>
        [HttpPost]
        [Route("{id}/reject")]
        [AuthorizePermission(PermissionCode.TimesheetManage)]
        [ProducesResponseType(typeof(ServiceEntityResponse<TimesheetDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<TimesheetDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> RejectAsync(Guid id, [FromBody] TimesheetStatusUpdateDto rejectInfo)
        {
            var response = await _apiTimesheetService.RejectTimesheetAsync(id, rejectInfo);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the approver's timeoff statistics based on the provided query
        /// </summary>
        [HttpGet]
        [Route("approval-statistics")]
        [AuthorizePermission(PermissionCode.TimesheetManage)]
        [ProducesResponseType(typeof(ServiceEntityResponse<TimesheetStatisticsDto>), (int)HttpStatusCode.OK)]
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
        [ProducesResponseType(typeof(ServiceEntityResponse<TimesheetDetailsDto>), (int)HttpStatusCode.OK)]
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
        [ProducesResponseType(typeof(ServiceEntityResponse<TimesheetDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<TimesheetDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> CloneTimesheetAsync(Guid id)
        {
            var timesheet = await _apiTimesheetService.CloneTimesheetAsync(id);
            return ApiResponse(timesheet);
        }
    }
}
