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
    /// Users controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="userService">Users Service</param>
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Gets the list of users
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpPost]
        [Route("users/search")]
        [ProducesResponseType(typeof(Response<List<UserDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserManage)]
        public async Task<IActionResult> SearchAsync([FromBody] UsersCriteriaDto criteria)
        {
            var projects = await _userService.GetUsersAsync(criteria);
            return Ok(projects);
        }

        /// <summary>
        /// Gets the user details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("users/{id}")]
        [ProducesResponseType(typeof(Response<UserDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<UserDetailsDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.UserEdit)]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var user = await _userService.GetUserAsync(id);
            return Ok(user);
        }

        /// <summary>
        /// Creates the user by id
        /// </summary>
        /// <param name="createEntity">Payload to create the entity.</param>
        [HttpPost]
        [Route("users")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.UserEdit)]
        public async Task<IActionResult> CreateAsync([FromBody] UserCreateDto createEntity)
        {
            var createdEntity = await _userService.CreateUserAsync(createEntity);
            return Ok(createdEntity);
        }

        /// <summary>
        /// Updates the user by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="updateEntity">Payload to update the entity.</param>
        [HttpPut]
        [Route("users/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.UserEdit)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] UserUpdateDto updateEntity)
        {
            var updatedEntity = await _userService.UpdateUserAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        /// <summary>
        /// Patch User items
        /// </summary>
        /// <param name="id">User id to patch</param>
        /// <param name="payload">Payload to patch the entity.</param>
        [HttpPatch]
        [Route("users/{id}")]
        [AuthorizePermission(PermissionCode.UserManage)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> PatchUserAsync(Guid id, [FromBody] UserPatchDto payload)
        {
            var entity = await _userService.PatchUserAsync(id, payload);
            return Ok(entity);
        }

        /// <summary>
        /// Deletes the user by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("users/{id}")]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.UserManage)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _userService.DeleteEntityAsync(id);
            return Ok(deletedEntity);
        }

        /// <summary>
        /// Gets the user associated projects
        /// </summary>
        /// <param name="id">User id of the user</param>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("users/{id}/projects")]
        [ProducesResponseType(typeof(Response<UserProjectDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<UserProjectDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.UserManage)]
        public async Task<IActionResult> GetAllUserProjectsAsync(
            Guid id,
            [FromQuery] UserProjectsCriteriaDto criteria)
        {
            var projects = await _userService.GetAllUserProjectsAsync(id, criteria);
            return Ok(projects);
        }

        /// <summary>
        /// Assign user to project
        /// </summary>
        /// <param name="id">Id of the user where the role would be assigned</param>
        /// <param name="projectId">Project id to be assigned to the user</param>
        [HttpPost]
        [Route("users/{id}/projects/{projectId}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserManage)]
        public async Task<IActionResult> AssignUserProjectAsync(Guid id, Guid projectId)
        {
            var assignedEntity = await _userService.AssignUserProjectAsync(id, projectId);
            return Ok(assignedEntity);
        }

        /// <summary>
        /// Delete user associated project
        /// </summary>
        /// <param name="id">Id of the user where the project would be removed</param>
        /// <param name="projectId">Project id to be removed from user</param>
        [HttpDelete]
        [Route("users/{id}/projects/{projectId}")]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserManage)]
        public async Task<IActionResult> DeleteUserProjectAsync(Guid id, Guid projectId)
        {
            var deletedEntity = await _userService.DeleteUserProjectAsync(id, projectId);
            return Ok(deletedEntity);
        }

        /// <summary>
        /// Gets the user associated approval paths
        /// </summary>
        /// <param name="id">Id of the user where to obtain the approval-paths</param>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("users/{id}/approval-paths")]
        [ProducesResponseType(typeof(Response<UserModuleApprovalPathDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<UserModuleApprovalPathDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.UserManage)]
        public async Task<IActionResult> GetAllUserApprovalPathsAsync(
            Guid id,
            [FromQuery] UserModuleApprovalPathsCriteriaDto criteria)
        {
            var userApprovalPaths = await _userService.GetUserModuleApprovalPathsAsync(id, criteria);
            return Ok(userApprovalPaths);
        }

        /// <summary>
        /// Assign the user to specified approval path
        /// </summary>
        /// <param name="id">Id of the user to assign</param>
        /// <param name="approvalPathId">Approval path to be assigned on the user</param>
        /// <param name="targetEntityType">Entity Type of the approval path to be assigned on the user</param>
        [HttpPost]
        [Route("users/{id}/approval-paths/{approvalPathId}/modules/{targetEntityType}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserManage)]
        public async Task<IActionResult> AssignUserApprovalPathAsync(Guid id, Guid approvalPathId, EntityType targetEntityType)
        {
            var assignedEntity = await _userService.AssignUserModuleApprovalPathAsync(id, approvalPathId, targetEntityType);
            return Ok(assignedEntity);
        }

        /// <summary>
        /// Deletes the user specified approval path
        /// </summary>
        /// <param name="id">Id of the user to delete</param>
        /// <param name="approvalPathId">Approval path id to be deleted on the user</param>
        /// <param name="targetEntityType">Entity Type to be deleted on the user</param>
        [HttpDelete]
        [Route("users/{id}/approval-paths/{approvalPathId}/modules/{targetEntityType}")]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserManage)]
        public async Task<IActionResult> DeleteUserApprovalPathAsync(Guid id, Guid approvalPathId, EntityType targetEntityType)
        {
            var deletedEntity = await _userService.DeleteUserModuleApprovalPathAsync(id, approvalPathId, targetEntityType);
            return Ok(deletedEntity);
        }

        /// <summary>
        /// Get the module approval path of the user by entity type
        /// </summary>
        /// <param name="id">Id of the user.</param>
        /// <param name="targetEntityType">Target Entity Type</param>
        [HttpGet]
        [Route("users/{id}/modules/{targetEntityType}")]
        [ProducesResponseType(typeof(Response<List<SettingCategoryDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserView)]
        public async Task<IActionResult> GetUserModuleApprovalPathAsync(Guid id, EntityType targetEntityType)
        {
            var entities = await _userService.GetUserModuleApprovalPathAsync(id, targetEntityType);
            return Ok(entities);
        }

        /// <summary>
        /// Gets user's settings
        /// </summary>
        [HttpGet]
        [Route("users/settings")]
        [ProducesResponseType(typeof(Response<List<SettingCategoryDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserView)]
        public async Task<IActionResult> GetUserSettingsAsync()
        {
            var entities = await _userService.GetUserSettingsAsync();
            return Ok(entities);
        }

        /// <summary>
        /// Updates the settings of the specified user
        /// </summary>
        /// <param name="settingId">ID of the settings to update</param>
        /// <param name="payload">Setting update payload</param>
        [HttpPut]
        [Route("users/settings/{settingId}")]
        [ProducesResponseType(typeof(Response<List<SettingCategoryDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserEdit)]
        public async Task<IActionResult> UpdateUserSettingsAsync(
            Guid settingId,
            [FromBody] SettingUpdateDto payload)
        {
            var entities = await _userService.UpdateUserSettingsAsync(settingId, payload);
            return Ok(entities);
        }

        /// <summary>
        /// Gets the user status (pending approvals)
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("users/{id}/status")]
        [ProducesResponseType(typeof(Response<UserStatusDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<UserStatusDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.UserView)]
        public async Task<IActionResult> GetUserStatusAsync(Guid id)
        {
            var entity = await _userService.GetUserStatusAsync(id);
            return Ok(entity);
        }

        /// <summary>
        /// Close Pending Approvals of User
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpPost]
        [Route("users/{id}/close-pending-approvals")]
        [ProducesResponseType(typeof(Response<UserStatusDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<UserStatusDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.UserManage)]
        public async Task<IActionResult> CloseUserPendingApprovalsAsync(Guid id)
        {
            var entity = await _userService.CloseUserPendingApprovalsAsync(id);
            return Ok(entity);
        }
    }
}
