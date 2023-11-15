using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Approval Path controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class ApprovalPathsController : ApiControllerBase
    {
        private readonly IApiApprovalPathService _apiApprovalPathService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiApprovalPathService">API Approval Path Service</param>
        public ApprovalPathsController(
            IMapper mapper,
            ILogger<ApprovalPathsController> logger,
            IApiApprovalPathService apiApprovalPathService)
            : base(logger, mapper)
        {
            _apiApprovalPathService = apiApprovalPathService;
        }

        /// <summary>
        /// Gets the list of approval paths
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("approval-paths")]
        [ProducesResponseType(typeof(Response<List<ApprovalPathDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ApprovalPathView)]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] ApprovalPathsCriteriaDto criteria)
        {
            var response = await _apiApprovalPathService.GetAllApprovalPathsAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the approval path details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("approval-paths/{id}")]
        [ProducesResponseType(typeof(Response<ApprovalPathDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ApprovalPathDetailsDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ApprovalPathView)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiApprovalPathService.GetApprovalPathAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the approval path
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("approval-paths")]
        [ProducesResponseType(typeof(Response<ApprovalPathDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ApprovalPathDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ApprovalPathEdit)]
        public async Task<IActionResult> CreateAsync([FromBody] ApprovalPathCreateDto payload)
        {
            var response = await _apiApprovalPathService.CreateApprovalPathAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the approval path by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("approval-paths/{id}")]
        [ProducesResponseType(typeof(Response<ApprovalPathDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ApprovalPathDetailsDto>), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(Response<ApprovalPathDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ApprovalPathEdit)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ApprovalPathUpdateDto payload)
        {
            var response = await _apiApprovalPathService.UpdateApprovalPathAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the approval path by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("approval-paths/{id}")]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ApprovalPathEdit)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var response = await _apiApprovalPathService.DeleteApprovalPathAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the items on the specified approval path id
        /// </summary>
        /// <param name="id">Id of the user where to obtain the approval-paths</param>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("approval-paths/{id}/items")]
        [ProducesResponseType(typeof(Response<List<ApprovalPathItemDto>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<List<ApprovalPathItemDto>>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ApprovalPathEdit)]
        public async Task<IActionResult> GetAllApprovalPathItemsAsync(
            Guid id,
            [FromQuery] ApprovalPathItemsCriteriaDto criteria)
        {
            var response = await _apiApprovalPathService.GetAllApprovalPathItemsAsync(id, criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the approval path item to the specified approval path id
        /// </summary>
        /// <param name="id">Id of the approval path</param>
        /// <param name="payload">Create approval path item payload</param>
        [HttpPost]
        [Route("approval-paths/{id}/items")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ApprovalPathEdit)]
        public async Task<IActionResult> CreateApprovalPathItemAsync(
            Guid id,
            [FromBody] ApprovalPathItemCreateDto payload)
        {
            var response = await _apiApprovalPathService.CreateApprovalPathItemAsync(
                id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the approval path item to the specified approval path id
        /// </summary>
        /// <param name="id">Id of the approval path</param>
        /// <param name="itemId">Id of the approval path item</param>
        /// <param name="payload">Update approval path item payload</param>
        [HttpPut]
        [Route("approval-paths/{id}/items/{itemId}")]
        [ProducesResponseType(typeof(Response<ApprovalPathItemDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ApprovalPathEdit)]
        public async Task<IActionResult> UpdateApprovalPathItemAsync(
            Guid id,
            Guid itemId,
            [FromBody] ApprovalPathItemUpdateDto payload)
        {
            var response = await _apiApprovalPathService.UpdateApprovalPathItemAsync(
                id, itemId, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the approval path item specified on the approval path
        /// </summary>
        /// <param name="id">Id of the approval path where the approval path item is attached</param>
        /// <param name="approvalPathItemId">Id of the approval path item to be deleted</param>
        [HttpDelete]
        [Route("approval-paths/{id}/items/{approvalPathItemId}")]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ApprovalPathEdit)]
        public async Task<IActionResult> DeleteUserModuleApprovalPathAsync(
            Guid id,
            Guid approvalPathItemId)
        {
            var response = await _apiApprovalPathService.DeleteApprovalPathItemAsync(id, approvalPathItemId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Clones a new approval path based from the input details and existing approval path
        /// </summary>
        /// <param name="id">Approval path id to clone</param>
        /// <param name="payload">Approval path details</param>
        [HttpPost]
        [Route("approval-paths/{id}/clone")]
        [ProducesResponseType(typeof(Response<ApprovalPathDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ApprovalPathDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ApprovalPathEdit)]
        public async Task<IActionResult> CloneAsync(
            Guid id,
            [FromBody] ApprovalPathCloneDto payload)
        {
            var response = await _apiApprovalPathService.CloneAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Retrieves the Approval Path of the currently logged user based from target entity type
        /// </summary>
        /// <param name="targetEntityType">Target Entity Type</param>
        [HttpGet]
        [Route("approval-paths/details")]
        [ProducesResponseType(typeof(Response<ApprovalPathDetailsDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(
            PermissionCode.TimeOffView,
            PermissionCode.TimesheetView
        )]
        public async Task<IActionResult> GetApprovalPathByCodeAsync([FromQuery] EntityType targetEntityType)
        {
            var response = await _apiApprovalPathService.GetApprovalPathByCodeAsync(targetEntityType);
            return ApiResponse(response);
        }
    }
}
