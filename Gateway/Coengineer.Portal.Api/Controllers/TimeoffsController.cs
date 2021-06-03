using System;
using System.Collections.Generic;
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
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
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
        /// Search the list of timeoffs
        /// </summary>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("search")]
        [AuthorizePermission(PermissionCode.TimeOffView)]
        [ProducesResponseType(typeof(Response<List<TimeoffDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchAsync(
            [FromBody] TimeoffsCriteria criteria)
        {
            var response = await _apiTimeoffService.SearchEntitiesAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the timeoff details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [AuthorizePermission(PermissionCode.TimeOffView)]
        [ProducesResponseType(typeof(Response<TimeoffDetailsDto>), (int)HttpStatusCode.OK)]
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
        [ProducesResponseType(typeof(Response<List<TimeoffDetailsDto>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<List<TimeoffDetailsDto>>), (int)HttpStatusCode.UnprocessableEntity)]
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
        [ProducesResponseType(typeof(Response<TimeoffDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<TimeoffDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] TimeoffUpdateDto payload)
        {
            var response = await _apiTimeoffService.UpdateEntityAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Cancel the timeoff by id    
        /// </summary>
        /// <param name="id">Id of the target entity to be cancelled.</param>
        /// <param name="jobReference">Job Reference Object</param>
        [HttpPost]
        [Route("cancel/{id}")]
        [AuthorizePermission(PermissionCode.TimeOffEdit)]
        [ProducesResponseType(typeof(Response<TimeoffDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> CancelAsync(Guid id, [FromBody] JobReferenceDto jobReference)
        {
            var response = await _apiTimeoffService.CancelTimeoffAsync(id, jobReference);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the timeoff by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("{id}")]
        [AuthorizePermission(PermissionCode.TimeOffEdit)]
        [ProducesResponseType(typeof(Response<TimeoffDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var response = await _apiTimeoffService.DeleteEntityAsync(id);
            return ApiResponse(response);
        }

        ///// <summary>
        ///// Retrieves the Approval Path for the currently logged user
        ///// </summary>
        //[HttpGet]
        //[Route("approval-path")]
        //[AuthorizePermission(PermissionCode.TimeOffView)]
        //[ProducesResponseType(typeof(Response<ApprovalPathDto>), (int)HttpStatusCode.OK)]
        //public async Task<IActionResult> GetApprovalPathAsync()
        //{
        //    var response = await _apiTimeoffService.GetTimeoffApprovalPathAsync();
        //    return ApiResponse(response);
        //}

        ///// <summary>
        ///// Search all the Timeoffs for Approval by the currently logged approval path
        ///// </summary>
        ///// <param name="criteria">Search criteria for filtering</param>
        //[HttpPost]
        //[Route("approval-queue")]
        //[AuthorizePermission(PermissionCode.TimeOffManage)]
        //[ProducesResponseType(typeof(Response<List<TimeoffApprovalQueueDto>>), (int)HttpStatusCode.OK)]
        //public async Task<IActionResult> SearchApprovalQueueAsync(
        //    [FromBody] TimeoffsCriteria criteria)
        //{
        //    var response = await _apiTimeoffService.SearchTimeoffApprovalQueueAsync(criteria);
        //    return ApiResponse(response);
        //}

        ///// <summary>
        ///// Search all the Timeoffs for Approval by the currently logged approver
        ///// </summary>
        ///// <param name="criteria">Search criteria for filtering</param>
        //[HttpPost]
        //[Route("approval-queue-summary")]
        //[AuthorizePermission(PermissionCode.TimeOffManage)]
        //[ProducesResponseType(typeof(Response<List<TimeoffApprovalQueueDto>>), (int)HttpStatusCode.OK)]
        //public async Task<IActionResult> SearchApprovalQueueSummaryAsync(
        //    [FromBody] TimeoffsCriteria criteria)
        //{
        //    var response = await _apiTimeoffService.SearchTimeoffApprovalQueueAsync(criteria, true);
        //    return ApiResponse(response);
        //}

        ///// <summary>
        ///// Approves a single Timeoff
        ///// </summary>
        ///// <param name="id">Entity Id to approve</param>
        ///// <param name="approveInfo">Status update information</param>
        //[HttpPost]
        //[Route("{id}/approve")]
        //[AuthorizePermission(PermissionCode.TimeOffManage)]
        //[ProducesResponseType(typeof(Response<TimeoffDetailsDto>), (int)HttpStatusCode.OK)]
        //[ProducesResponseType(typeof(Response<TimeoffDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        //public async Task<IActionResult> ApproveAsync(Guid id, [FromBody] TimeoffStatusUpdateDto approveInfo)
        //{
        //    var response = await _apiTimeoffService.ApproveTimeoffAsync(id, approveInfo);
        //    return ApiResponse(response);
        //}

        ///// <summary>
        ///// Approves a bulk Timeoffs
        ///// </summary>
        ///// <param name="bulkApproveInfo">Bulk Status Update Information</param>
        //[HttpPost]
        //[Route("bulk-approve")]
        //[AuthorizePermission(PermissionCode.TimeOffManage)]
        //[ProducesResponseType(typeof(Response<List<TimeoffDetailsDto>>), (int)HttpStatusCode.OK)]
        //[ProducesResponseType(typeof(Response<List<TimeoffDetailsDto>>), (int)HttpStatusCode.UnprocessableEntity)]
        //public async Task<IActionResult> ApproveBulkAsync([FromBody] TimeoffBulkStatusUpdateDto bulkApproveInfo)
        //{
        //    var response = await _apiTimeoffService.ApproveBulkTimeoffAsync(bulkApproveInfo);
        //    return ApiResponse(response);
        //}

        ///// <summary>
        ///// Rejects the timeoff
        ///// </summary>
        ///// <param name="id">Id of the timeoff to be rejected</param>
        ///// <param name="rejectInfo">Reject payload</param>
        //[HttpPost]
        //[Route("{id}/reject")]
        //[AuthorizePermission(PermissionCode.TimeOffManage)]
        //[ProducesResponseType(typeof(Response<TimeoffDetailsDto>), (int)HttpStatusCode.OK)]
        //[ProducesResponseType(typeof(Response<TimeoffDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        //public async Task<IActionResult> RejectAsync(Guid id, [FromBody] TimeoffStatusUpdateDto rejectInfo)
        //{
        //    var response = await _apiTimeoffService.RejectTimeoffAsync(id, rejectInfo);
        //    return ApiResponse(response);
        //}

        ///// <summary>
        ///// Rejects the timeoff
        ///// </summary>
        ///// <param name="bulkRejectInfo">Reject payload</param>
        //[HttpPost]
        //[Route("bulk-reject")]
        //[AuthorizePermission(PermissionCode.TimeOffManage)]
        //[ProducesResponseType(typeof(Response<List<TimeoffDetailsDto>>), (int)HttpStatusCode.OK)]
        //[ProducesResponseType(typeof(Response<List<TimeoffDetailsDto>>), (int)HttpStatusCode.UnprocessableEntity)]
        //public async Task<IActionResult> RejectBulkAsync([FromBody] TimeoffBulkStatusUpdateDto bulkRejectInfo)
        //{
        //    var response = await _apiTimeoffService.RejectBulkTimeoffAsync(bulkRejectInfo);
        //    return ApiResponse(response);
        //}

        ///// <summary>
        ///// Gets the approver's timeoff statistics based on the provided query
        ///// </summary>
        //[HttpGet]
        //[Route("approval-statistics")]
        //[AuthorizePermission(PermissionCode.TimeOffManage)]
        //[ProducesResponseType(typeof(Response<TimeoffStatisticsDto>), (int)HttpStatusCode.OK)]
        //public async Task<IActionResult> GetApprovalStatisticsAsync()
        //{
        //    var response = await _apiTimeoffService.GetApprovalStatisticsAsync();
        //    return ApiResponse(response);
        //}

        /// <summary>
        /// Search User's Timeoff for Approver's View
        /// </summary>
        /// <param name="userId">Owner ID of the Timeoffs</param>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("users/{userId}/search")]
        [AuthorizePermission(PermissionCode.TimeOffManage)]
        [ProducesResponseType(typeof(Response<List<TimeoffDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserTimeoffsAsync(
            Guid userId,
            [FromBody] TimeoffsCriteria criteria)
        {
            criteria.UserIds = new[] { userId };

            var timeoffs = await _apiTimeoffService.SearchEntitiesAsync(criteria, ApiRequester.Admin);
            return ApiResponse(timeoffs);
        }
    }
}
