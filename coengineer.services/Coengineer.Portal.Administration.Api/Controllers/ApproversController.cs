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
    public class ApproversController : ControllerBase
    { 
        private readonly IApproverService _approverService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="approverService">Approver Service</param>
        public ApproversController(IApproverService approverService)
        {
            _approverService = approverService;
        }

        /// <summary>
        /// Gets the list of approvers
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("approvers")]
        [ProducesResponseType(typeof(Response<List<ApproverDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ApproverView)]
        public async Task<IActionResult> GetAllAsync([FromQuery] ApproversCriteria criteria)
        {
            var dbRequest = new Request<ApproversCriteria>(criteria);
            var approvers = await _approverService.GetApproversAsync(dbRequest);
            return Ok(approvers);
        }

        /// <summary>
        /// Gets the approver details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("approvers/{id}")]
        [ProducesResponseType(typeof(Response<ApproverDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ApproverDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ApproverView)]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var entity = await _approverService.GetApproverAsync(id);
            return Ok(entity);
        }

        /// <summary>
        /// Creates the approver
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("approvers")]
        [ProducesResponseType(typeof(Response<ApproverDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ApproverDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ApproverEdit)]
        public async Task<IActionResult> CreateAsync([FromBody] ApproverCreateDto createEntity)
        {
            var createdEntity = await _approverService.CreateApproverAsync(createEntity);
            return Ok(createdEntity);
        }

        /// <summary>
        /// Updates the approver by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("approvers/{id}")]
        [ProducesResponseType(typeof(Response<ApproverDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ApproverDto>), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(Response<ApproverDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ApproverEdit)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ApproverUpdateDto updateEntity)
        {
            var updatedEntity = await _approverService.UpdateApproverAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        /// <summary>
        /// Deletes the approver by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("approvers/{id}")]
        [ProducesResponseType(typeof(Response<ApproverDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ApproverDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ApproverEdit)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _approverService.DeleteEntityAsync(id);
            return Ok(deletedEntity);
        }

        /// <summary>
        /// Gets the available users for approver
        /// </summary>
        [HttpGet]
        [Route("approvers/available-users")]
        [ProducesResponseType(typeof(Response<List<UserDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ApproverView)]
        public async Task<IActionResult> GetAvailableUsersAsync()
        {
            var response = await _approverService.GetAvailableUsersAsync();
            return Ok(response);
        }

        /// <summary>
        /// Get approver's user info based on userId
        /// </summary>
        /// <param name="userId">Id of the target user.</param>
        [HttpGet]
        [Route("approvers/users/{userId}")]
        [ProducesResponseType(typeof(Response<List<UserDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ApproverView)]
        public async Task<IActionResult> GetApproverByUserAsync(Guid userId)
        {
            var response = await _approverService.GetApproverByUserAsync(userId);
            return Ok(response);
        }
    }
}
