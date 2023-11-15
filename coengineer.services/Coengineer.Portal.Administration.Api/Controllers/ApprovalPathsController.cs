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
    /// Approval Path controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class ApprovalPathsController : ControllerBase
    { 
        private readonly IApprovalPathService _approvalPathService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="approvalService">Approval Path Service</param>
        public ApprovalPathsController(IApprovalPathService approvalService)
        {
            _approvalPathService = approvalService;
        }

        /// <summary>
        /// Gets the list of approval paths
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("approval-paths")]
        [ProducesResponseType(typeof(Response<List<ApprovalPathDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ApprovalPathView)]
        public async Task<IActionResult> GetAllAsync([FromQuery] ApprovalPathsCriteriaDto criteria)
        {
            var approvers = await _approvalPathService.GetApprovalPathsAsync(criteria);
            return Ok(approvers);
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
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var entity = await _approvalPathService.GetApprovalPathAsync(id);
            return Ok(entity);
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
        public async Task<IActionResult> CreateAsync([FromBody] ApprovalPathCreateDto createEntity)
        {
            var createdEntity = await _approvalPathService.CreateApprovalPathAsync(createEntity);
            return Ok(createdEntity);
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
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ApprovalPathUpdateDto updateEntity)
        {
            var updatedEntity = await _approvalPathService.UpdateApprovalPathAsync(id, updateEntity);
            return Ok(updatedEntity);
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
            var deletedEntity = await _approvalPathService.DeleteApprovalPathAsync(id);
            return Ok(deletedEntity);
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
        public async Task<IActionResult> GetAllApprovalPathItemsAsync(Guid id, [FromQuery] ApprovalPathItemsCriteriaDto criteria)
        {
            var projects = await _approvalPathService.GetApprovalPathItemsAsync(id, criteria);
            return Ok(projects);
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
        public async Task<IActionResult> CreateApprovalPathItemAsync(Guid id, [FromBody] ApprovalPathItemCreateDto createDto)
        {
            var assignedEntity = await _approvalPathService.CreateApprovalPathItemAsync(id, createDto);
            return Ok(assignedEntity);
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
            [FromBody] ApprovalPathItemUpdateDto updateDto)
        {
            var assignedEntity = await _approvalPathService.UpdateApprovalPathItemAsync(id, itemId, updateDto);
            return Ok(assignedEntity);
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
        public async Task<IActionResult> DeleteApprovalPathItemAsync(Guid id, Guid approvalPathItemId)
        {
            var deletedEntity = await _approvalPathService.DeleteApprovalPathItemAsync(id, approvalPathItemId);
            return Ok(deletedEntity);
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
        public async Task<IActionResult> CloneApprovalPathAsync(Guid id, [FromBody] ApprovalPathCloneDto payload)
        {
            var response = await _approvalPathService.CloneApprovalPathAsync(id, payload);
            return Ok(response);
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
            var response = await _approvalPathService.GetApprovalPathByCodeAsync(targetEntityType);
            return Ok(response);
        }

        /// <summary>
        /// Get Entities Approval Paths
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("approval-paths/entity-approval-paths")]
        [AuthorizePermission(PermissionCode.ApprovalPathView)]
        [ProducesResponseType(typeof(Response<List<EntityModuleApprovalPathDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetEntityApprovalPathsAsync(
            [FromQuery] EntityModuleApprovalPathsCriteriaDto criteria)
        {
            var response = await _approvalPathService.GetEntityApprovalPathsAsync(criteria);
            return Ok(response);
        }

        /// <summary>
        /// Create Entity Aprpoval Path
        /// </summary>
        /// <param name="payload">Create entity approval path payload</param>
        [HttpPost]
        [Route("approval-paths/entity-approval-paths")]
        [AuthorizePermission(PermissionCode.ApprovalPathEdit)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> AssignEntityApprovalPathsAsync(
            [FromBody] EntityModuleApprovalPathSaveDto payload)
        {
            var response = await _approvalPathService.AssignEntityApprovalPathsAsync(payload);
            return Ok(response);
        }

        /// <summary>
        /// Delete Entity Approval Path
        /// </summary>
        /// <param name="id">Id of the approval path</param>
        [HttpDelete]
        [Route("approval-paths/entity-approval-paths/{id}")]
        [AuthorizePermission(PermissionCode.ApprovalPathEdit)]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> DeleteEntityApprovalPathsAsync(Guid id)
        {
            var response = await _approvalPathService.DeleteEntityApprovalPathsAsync(id);
            return Ok(response);
        }
    }
}
