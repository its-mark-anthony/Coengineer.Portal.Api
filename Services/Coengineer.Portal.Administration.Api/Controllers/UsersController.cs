using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;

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
            [FromBody] UsersCriteria criteria,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<UsersCriteria>(criteria, page, pageSize);
            var projects = await _userService.GetEntitiesAsync(dbRequest);
            return Ok(projects);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var user = await _userService.GetEntityAsync(id);
            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] UserCreateDto createEntity)
        {
            var createdEntity = await _userService.CreateEntityAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] UserUpdateDto updateEntity)
        {
            var updatedEntity = await _userService.UpdateEntityAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _userService.DeleteEntityAsync(id);
            return Ok(deletedEntity);
        }

        [HttpPost]
        [Route("{id}/roles/search")]
        public async Task<IActionResult> SearchUserRolesAsync(
            [FromBody] UserRolesCriteria criteria,
            Guid id,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<UserRolesCriteria>(criteria, page, pageSize);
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

        [HttpPost]
        [Route("{id}/projects/search")]
        public async Task<IActionResult> SearchUserProjectsAsync(
            [FromBody] UserProjectsCriteria criteria,
            Guid id,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<UserProjectsCriteria>(criteria, page, pageSize);
            var projects = await _userService.GetUserProjectsAsync(id, dbRequest);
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

        [HttpPost]
        [Route("{id}/approval-paths/search")]
        public async Task<IActionResult> SearchUserApprovalPathsAsync(
            [FromBody] UserModuleApprovalPathsCriteria criteria,
            Guid id,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<UserModuleApprovalPathsCriteria>(criteria, page, pageSize);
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

        [HttpPost]
        [Route("{id}/settings/search")]
        public async Task<IActionResult> SearchUserSettingsAsync(
            [FromBody] UserSettingsCriteria criteria,
            Guid id,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var request = new DbRequest<UserSettingsCriteria>(criteria, page, pageSize);
            var entities = await _userService.GetUserSettingsAsync(id, request);
            return Ok(entities);
        }

        [HttpPut]
        [Route("{id}/settings")]
        public async Task<IActionResult> UpdateUserSettingsAsync(
            Guid id,
            [FromBody] SettingCategoriesUpdateDto payload)
        {
            var entities = await _userService.UpdateUserSettingsAsync(id, payload);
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
