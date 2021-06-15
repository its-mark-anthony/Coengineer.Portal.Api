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
    /// Users controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteUsers)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class UsersController : ApiControllerBase
    {
        private readonly IApiUserService _apiUserService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiUsersService">API Users Service</param>
        public UsersController(
            IMapper mapper,
            ILogger<IdentityController> logger,
            IApiUserService apiUsersService)
            : base(logger, mapper)
        {
            _apiUserService = apiUsersService;
        }

        /// <summary>
        /// Search the list of users
        /// </summary>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("search")]
        [ProducesResponseType(typeof(Response<List<UserDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserManage)]
        public async Task<IActionResult> SearchAsync(
            [FromBody] UsersCriteriaDto criteria)
        {
            var apiCriteria = mapper.Map<UsersCriteria>(criteria);
            var response = await _apiUserService.SearchEntitiesAsync(apiCriteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the user details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [ProducesResponseType(typeof(Response<UserDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<UserDetailsDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.UserEdit)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiUserService.GetEntityAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the user by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("{id}")]
        [ProducesResponseType(typeof(Response<UserDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<UserDetailsDto>), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(Response<UserDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.UserEdit)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] UserUpdateDto payload)
        {
            var response = await _apiUserService.UpdateEntityAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the user by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("{id}")]
        [ProducesResponseType(typeof(Response<UserDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<UserDetailsDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.UserManage)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var response = await _apiUserService.DeleteEntityAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Search the user associated roles
        /// </summary>
        /// <param name="id">User id of the user</param>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("{id}/roles/search")]
        [ProducesResponseType(typeof(Response<UserRoleDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<UserRoleDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.UserManage)]
        public async Task<IActionResult> SearchUserRolesAsync(
            Guid id,
            [FromBody] UserRolesCriteriaDto criteria)
        {
            var response = await _apiUserService.SearchUserRolesAsync(id, criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Assign user to role
        /// </summary>
        /// <param name="id">Id of the user where the role would be assigned</param>
        /// <param name="roleId">Role id to be assigned to the user</param>
        [HttpPost]
        [Route("{id}/roles/{roleId}")]
        [ProducesResponseType(typeof(Response<UserRoleDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserManage)]
        public async Task<IActionResult> AssignUserRoleAsync(Guid id, Guid roleId)
        {
            var response = await _apiUserService.AssignUserRoleAsync(id, roleId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Delete user associated role
        /// </summary>
        /// <param name="id">Id of the user where the role would be removed</param>
        /// <param name="roleId">Role id to be removed from user</param>
        [HttpDelete]
        [Route("{id}/roles/{roleId}")]
        [ProducesResponseType(typeof(Response<UserRoleDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserManage)]
        public async Task<IActionResult> DeleteUserRoleAsync(Guid id, Guid roleId)
        {
            var response = await _apiUserService.DeleteUserRoleAsync(id, roleId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Search the user associated projects
        /// </summary>
        /// <param name="id">User id of the user</param>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("{id}/projects/search")]
        [ProducesResponseType(typeof(Response<UserProjectDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<UserProjectDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.UserManage)]
        public async Task<IActionResult> SearchUserProjectsAsync(
            Guid id,
            [FromBody] UserProjectsCriteriaDto criteria)
        {
            var response = await _apiUserService.SearchUserProjectsAsync(id, criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Assign user to project
        /// </summary>
        /// <param name="id">Id of the user where the role would be assigned</param>
        /// <param name="projectId">Project id to be assigned to the user</param>
        [HttpPost]
        [Route("{id}/projects/{projectId}")]
        [ProducesResponseType(typeof(Response<UserProjectDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserManage)]
        public async Task<IActionResult> AssignUserProjectAsync(Guid id, Guid projectId)
        {
            var response = await _apiUserService.AssignUserProjectAsync(id, projectId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Delete user associated project
        /// </summary>
        /// <param name="id">Id of the user where the project would be removed</param>
        /// <param name="projectId">Project id to be removed from user</param>
        [HttpDelete]
        [Route("{id}/projects/{projectId}")]
        [ProducesResponseType(typeof(Response<UserProjectDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserManage)]
        public async Task<IActionResult> DeleteUserProjectAsync(Guid id, Guid projectId)
        {
            var response = await _apiUserService.DeleteUserProjectAsync(id, projectId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Search the user associated approval paths
        /// </summary>
        /// <param name="id">Id of the user where to obtain the approval-paths</param>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("{id}/approval-paths/search")]
        [ProducesResponseType(typeof(Response<UserModuleApprovalPathDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<UserModuleApprovalPathDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.UserManage)]
        public async Task<IActionResult> SearchUserModuleApprovalPathsAsync(
            Guid id,
            [FromBody] UserModuleApprovalPathsCriteria criteria)
        {
            var response = await _apiUserService.SearchUserModuleApprovalPathsAsync(id, criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Assign the user to specified approval path
        /// </summary>
        /// <param name="id">Id of the user to assign</param>
        /// <param name="approvalPathId">Approval path to be assigned on the user</param>
        /// <param name="moduleId">Module of the approval path to be assigned on the user</param>
        [HttpPost]
        [Route("{id}/approval-paths/{approvalPathId}/modules/{moduleId}")]
        [ProducesResponseType(typeof(Response<UserModuleApprovalPathDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserManage)]
        public async Task<IActionResult> AssignUserModuleApprovalPathAsync(
            Guid id,
            Guid approvalPathId,
            Guid moduleId)
        {
            var response = await _apiUserService.AssignUserModuleApprovalPathAsync(id, approvalPathId, moduleId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the user specified approval path
        /// </summary>
        /// <param name="id">Id of the user to delete</param>
        /// <param name="approvalPathId">Approval path id to be deleted on the user</param>
        /// <param name="moduleId">Module id to be deleted on the user</param>
        [HttpDelete]
        [Route("{id}/approval-paths/{approvalPathId}/modules/{moduleId}")]
        [ProducesResponseType(typeof(Response<UserModuleApprovalPathDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserManage)]
        public async Task<IActionResult> DeleteUserModuleApprovalPathAsync(
            Guid id,
            Guid approvalPathId,
            Guid moduleId)
        {
            var response = await _apiUserService.DeleteUserModuleApprovalPathAsync(id, approvalPathId, moduleId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Search user's settings
        /// </summary>
        /// <param name="id">User id</param>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("{id}/settings/search")]
        [ProducesResponseType(typeof(Response<List<SettingCategoryDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserView)]
        public async Task<IActionResult> SearchSettingsAsync(
            [FromBody] UserSettingsCriteriaDto criteria,
            Guid id)
        {
            var response = await _apiUserService.SearchSettingsAsync(id, criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the settings of the specified user
        /// </summary>
        /// <param name="id">ID of the user to update it's setting</param>
        /// <param name="payload">Setting update payload</param>
        [HttpPut]
        [Route("{id}/settings")]
        [ProducesResponseType(typeof(Response<List<SettingCategoryDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserEdit)]
        public async Task<IActionResult> UpdateSettingsAsync(Guid id, [FromBody] SettingCategoriesUpdateDto payload)
        {
            var response = await _apiUserService.UpdateSettingsAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Activate user
        /// </summary>
        /// <param name="id">User id to activate</param>
        [HttpPut]
        [Route("{id}/activate")]
        [AuthorizePermission(PermissionCode.UserManage)]
        [ProducesResponseType(typeof(Response<UserDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> ActivateUserAsync(Guid id)
        {
            var response = await _apiUserService.ActivateUserAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deactivate user
        /// </summary>
        /// <param name="id">User id to deactivate</param>
        [HttpPut]
        [Route("{id}/deactivate")]
        [AuthorizePermission(PermissionCode.UserManage)]
        [ProducesResponseType(typeof(Response<UserDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeactivateUserAsync(Guid id)
        {
            var response = await _apiUserService.DeactivateUserAsync(id);
            return ApiResponse(response);
        }
    }
}
