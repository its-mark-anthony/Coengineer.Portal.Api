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
    /// Timeoff controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteTimeOffs)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.InternalServerError)]
    public class TimeoffsController : ApiControllerBase
    {
        private readonly IApiTimeoffService _apiTimeoffService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger">Data logger</param>
        /// <param name="apiTimeoffService">API Timeoff Service</param>
        public TimeoffsController(
            ILogger<TimeoffsController> logger,
            IApiTimeoffService apiTimeoffService)
            : base(logger)
        {
            _apiTimeoffService = apiTimeoffService;
        }

        /// <summary>
        /// Gets the list of timeoffs
        /// </summary>
        /// <param name="query">Query string to filter. Defaults to all if not provided.</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        [HttpGet]
        [AuthorizePermission(PermissionCode.TimeOffView)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<TimeoffDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<TimeoffsCriteria>(query, page, pageSize);
            var response = await _apiTimeoffService.GetEntitiesAsync(dbRequest);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the timeoff details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [AuthorizePermission(PermissionCode.TimeOffView)]
        [ProducesResponseType(typeof(ServiceEntityResponse<TimeoffDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var requester = UserContext.GetInstance().HasPermission(PermissionCode.TimeOffManage)
                ? ApiRequester.Admin : ApiRequester.Secured;
            var response = await _apiTimeoffService.GetEntityAsync(id, requester);
            return ApiResponse(response);
        }

        /// <summary>
        /// Create timeoff/s base from the dates provided
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [AuthorizePermission(PermissionCode.TimeOffEdit)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<TimeoffDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<TimeoffDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> CreateTimeOffRangeAsync([FromBody] TimeoffCreateDto payload)
        {
            var response = await _apiTimeoffService.CreateTimeOffRangeAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the timeoff by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("{id}")]
        [AuthorizePermission(PermissionCode.TimeOffEdit)]
        [ProducesResponseType(typeof(ServiceEntityResponse<TimeoffDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<TimeoffDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] TimeoffUpdateDto payload)
        {
            var response = await _apiTimeoffService.UpdateEntityAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Cancel the timeoff by id
        /// </summary>
        /// <param name="id">Id of the target entity to be cancelled.</param>
        [HttpPost]
        [Route("cancel/{id}")]
        [AuthorizePermission(PermissionCode.TimeOffManage)]
        [ProducesResponseType(typeof(ServiceEntityResponse<TimeoffDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> CancelAsync(Guid id)
        {
            var response = await _apiTimeoffService.CancelTimeoffAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the timeoff by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("{id}")]
        [AuthorizePermission(PermissionCode.TimeOffManage)]
        [ProducesResponseType(typeof(ServiceEntityResponse<TimeoffDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var response = await _apiTimeoffService.DeleteEntityAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Retrieves the Approval Path for the currently logged user
        /// </summary>
        [HttpGet]
        [Route("approval-path")]
        [AuthorizePermission(PermissionCode.TimeOffView)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetApprovalPathAsync()
        {
            var response = await _apiTimeoffService.GetTimeoffApprovalPathAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets approval queue summary on my pending
        /// </summary>
        /// <param name="query">Query string to filter. Defaults to all if not provided.</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        [HttpGet]
        [Route("approval-queue-summary")]
        [AuthorizePermission(PermissionCode.TimeOffManage)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<TimeoffApprovalQueueDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetApprovalQueueSummaryAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var request = new DbRequest<TimeoffsCriteria>(query, page, pageSize);
            var response = await _apiTimeoffService.GetTimeoffApprovalQueueSummaryAsync(request);
            return ApiResponse(response);
        }

        /// <summary>
        /// Retrieves all the Timeoffs for Approval by the currently logged approver
        /// </summary>
        /// <param name="query">Query string to filter. Defaults to all if not provided.</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        [HttpGet]
        [Route("approval-queue")]
        [AuthorizePermission(PermissionCode.TimeOffManage)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<TimeoffApprovalQueueDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetApprovalQueueAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var request = new DbRequest<TimeoffsCriteria>(query, page, pageSize);
            var response = await _apiTimeoffService.GetTimeoffApprovalQueueAsync(request);
            return ApiResponse(response);
        }

        /// <summary>
        /// Approves a single Timeoff
        /// </summary>
        /// <param name="id">Entity Id to approve</param>
        /// <param name="approveInfo">Status update information</param>
        [HttpPost]
        [Route("{id}/approve")]
        [AuthorizePermission(PermissionCode.TimeOffManage)]
        [ProducesResponseType(typeof(ServiceEntityResponse<TimeoffDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<TimeoffDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> ApproveAsync(Guid id, [FromBody] TimeoffStatusUpdate approveInfo)
        {
            var response = await _apiTimeoffService.ApproveTimeoffAsync(id, approveInfo);
            return ApiResponse(response);
        }

        /// <summary>
        /// Rejects the timeoff
        /// </summary>
        /// <param name="id">Id of the timeoff to be rejected</param>
        /// <param name="rejectInfo">Reject payload</param>
        [HttpPost]
        [Route("{id}/reject")]
        [AuthorizePermission(PermissionCode.TimeOffManage)]
        [ProducesResponseType(typeof(ServiceEntityResponse<TimeoffDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<TimeoffDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> RejectAsync(Guid id, [FromBody] TimeoffStatusUpdate rejectInfo)
        {
            var response = await _apiTimeoffService.RejectTimeoffAsync(id, rejectInfo);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the approver's timeoff statistics based on the provided query
        /// </summary>
        [HttpGet]
        [Route("approval-statistics")]
        [AuthorizePermission(PermissionCode.TimeOffManage)]
        [ProducesResponseType(typeof(ServiceEntityResponse<TimeoffStatisticsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetApprovalStatisticsAsync()
        {
            var response = await _apiTimeoffService.GetApprovalStatisticsAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Get User's Timeoff for Approver's View
        /// </summary>
        /// <param name="userId">Owner ID of the Timeoffs</param>
        /// <param name="query">Query string to filter. Defaults to all if not provided.</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        [HttpGet]
        [Route("users/{userId}")]
        [AuthorizePermission(PermissionCode.TimeOffManage)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<TimeoffDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserTimeoffsAsync(
            Guid userId,
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var request = new DbRequest<TimeoffsCriteria>(query, page, pageSize);
            request.Criteria.UserIds = new[] { userId };

            var timeoffs = await _apiTimeoffService.GetEntitiesAsync(request, ApiRequester.Admin);
            return ApiResponse(timeoffs);
        }
    }
}
