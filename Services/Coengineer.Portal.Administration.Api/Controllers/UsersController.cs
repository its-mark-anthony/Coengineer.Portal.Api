using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    [Route("users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync(
            [FromBody] UsersCriteria criteria)
        {
            var dbRequest = new Request<UsersCriteria>(criteria);
            var projects = await _userService.GetUsersAsync(dbRequest);
            return Ok(projects);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var user = await _userService.GetUserAsync(id);
            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] UserCreateDto createEntity)
        {
            var createdEntity = await _userService.CreateUserAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] UserUpdateDto updateEntity)
        {
            var updatedEntity = await _userService.UpdateUserAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _userService.DeleteEntityAsync(id);
            return Ok(deletedEntity);
        }

        [HttpGet]
        [Route("{id}/roles")]
        public async Task<IActionResult> GetAllUserRolesAsync(
            Guid id,
            [FromQuery] UserRolesCriteria criteria)
        {
            var dbRequest = new Request<UserRolesCriteria>(criteria);
            var projects = await _userService.GetUserRolesAsync(id, dbRequest);
            return Ok(projects);
        }

        [HttpPost]
        [Route("{id}/roles/{roleId}")]
        public async Task<IActionResult> AssingUserRoleAsync(Guid id, Guid roleId)
        {
            var assignedEntity = await _userService.AssignUserRoleAsync(id, roleId);
            return Ok(assignedEntity);
        }

        [HttpDelete]
        [Route("{id}/roles/{roleId}")]
        public async Task<IActionResult> DeleteUserRoleAsync(Guid id, Guid roleId)
        {
            var deletedEntity = await _userService.DeleteUserRoleAsync(id, roleId);
            return Ok(deletedEntity);
        }

        [HttpGet]
        [Route("{id}/projects")]
        public async Task<IActionResult> GetAllUserProjectsAsync(
            Guid id,
            [FromQuery] UserProjectsCriteria criteria)
        {
            var dbRequest = new Request<UserProjectsCriteria>(criteria);
            var projects = await _userService.GetAllUserProjectsAsync(id, dbRequest);
            return Ok(projects);
        }

        [HttpPost]
        [Route("{id}/projects/{projectId}")]
        public async Task<IActionResult> AssignUserProjectAsync(Guid id, Guid projectId)
        {
            var assignedEntity = await _userService.AssignUserProjectAsync(id, projectId);
            return Ok(assignedEntity);
        }

        [HttpDelete]
        [Route("{id}/projects/{projectId}")]
        public async Task<IActionResult> DeleteUserProjectAsync(Guid id, Guid projectId)
        {
            var deletedEntity = await _userService.DeleteUserProjectAsync(id, projectId);
            return Ok(deletedEntity);
        }

        [HttpGet]
        [Route("{id}/approval-paths")]
        public async Task<IActionResult> GetAllUserApprovalPathsAsync(
            Guid id,
            [FromQuery] UserModuleApprovalPathsCriteria criteria)
        {
            var dbRequest = new Request<UserModuleApprovalPathsCriteria>(criteria);
            var userApprovalPaths = await _userService.GetUserModuleApprovalPathsAsync(id, dbRequest);
            return Ok(userApprovalPaths);
        }

        [HttpPost]
        [Route("{id}/approval-paths/{approvalPathId}/modules/{moduleId}")]
        public async Task<IActionResult> AssignUserApprovalPathAsync(Guid id, Guid approvalPathId, Guid moduleId)
        {
            var assignedEntity = await _userService.AssignUserModuleApprovalPathAsync(id, approvalPathId, moduleId);
            return Ok(assignedEntity);
        }

        [HttpDelete]
        [Route("{id}/approval-paths/{approvalPathId}/modules/{moduleId}")]
        public async Task<IActionResult> DeleteUserApprovalPathAsync(Guid id, Guid approvalPathId, Guid moduleId)
        {
            var deletedEntity = await _userService.DeleteUserModuleApprovalPathAsync(id, approvalPathId, moduleId);
            return Ok(deletedEntity);
        }

        [HttpGet]
        [Route("{id}/modules/{moduleId}")]
        public async Task<IActionResult> GetUserModuleApprovalPathAsync(Guid id, Guid moduleId)
        {
            var entities = await _userService.GetUserModuleApprovalPathAsync(id, moduleId);
            return Ok(entities);
        }

        [HttpGet]
        [Route("settings")]
        public async Task<IActionResult> GetUserSettingsAsync()
        {
            var entities = await _userService.GetUserSettingsAsync();
            return Ok(entities);
        }

        [HttpPut]
        [Route("settings/{settingId}")]
        public async Task<IActionResult> UpdateUserSettingsAsync(
            Guid settingId,
            [FromBody] SettingUpdateDto payload)
        {
            var entities = await _userService.UpdateUserSettingsAsync(settingId, payload);
            return Ok(entities);
        }

        [HttpPut]
        [Route("{id}/activate")]
        public async Task<IActionResult> ActivateUserAsync(
            Guid id)
        {
            var entity = await _userService.ActivateUserAsync(id);
            return Ok(entity);
        }

        [HttpPut]
        [Route("{id}/deactivate")]
        public async Task<IActionResult> DeactivateUserAsync(
            Guid id)
        {
            var entity = await _userService.DeactivateUserAsync(id);
            return Ok(entity);
        }
    }
}
