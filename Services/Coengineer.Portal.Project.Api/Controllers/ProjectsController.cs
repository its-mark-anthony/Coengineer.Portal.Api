using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.Domain;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Project.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("projects")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync(
            [FromBody] ProjectsCriteria criteria,
            int page = ApiConstants.DefaultPageIndex, 
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<ProjectsCriteria>(criteria, page, pageSize);
            var projects = await _projectService.GetEntitiesAsync(dbRequest);
            return Ok(projects);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var project = await _projectService.GetEntityAsync(id);
            return Ok(project);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] ProjectCreateDto createEntity)
        {
            var createdEntity = await _projectService.CreateEntityAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ProjectUpdateDto updateEntity)
        {
            var updatedEntity = await _projectService.UpdateEntityAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _projectService.DeleteEntityAsync(id);
            return Ok(deletedEntity);
        }

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchProject([FromBody] ProjectsCriteria criteria)
        {
            var request = new DbRequest<ProjectsCriteria>(criteria);
            var projects = await _projectService.GetEntitiesFromChild(request);
            return Ok(projects);
        }

        [HttpPost]
        [Route("{id}/clone")]
        public async Task<IActionResult> CloneAsync(Guid id, [FromBody] ProjectCloneDto payload)
        {
            var clonedEntity = await _projectService.CloneEntityAsync(id, payload);
            return Ok(clonedEntity);
        }

        [HttpPost]
        [Route("{id}/tasks/search")]
        public async Task<IActionResult> GetTasksAsync(
            [FromBody] TasksCriteria criteria,
            Guid id,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<TasksCriteria>(criteria, page, pageSize);
            dbRequest.Criteria.ProjectId = id == Guid.Empty ? null : (Guid?)id;
            var response = await _projectService.GetTasksAsync(dbRequest);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}/tasks/{taskId}")]
        public async Task<IActionResult> GetTaskAsync(
            Guid id,
            Guid taskId)
        {
            var response = await _projectService.GetTaskAsync(id, taskId);
            return Ok(response);
        }

        [HttpPost]
        [Route("{id}/tasks")]
        public async Task<IActionResult> CreateTaskAsync(
            Guid id,
            ProjectTaskCreateDto createPayload)
        {
            var response = await _projectService.CreateTaskAsync(id, createPayload);
            return Ok(response);
        }

        [HttpPut]
        [Route("{id}/tasks/{taskId}")]
        public async Task<IActionResult> UpdateTaskAsync(
            Guid id,
            Guid taskId,
            ProjectTaskUpdateDto updatePayload)
        {
            var response = await _projectService.UpdateTaskAsync(id, taskId, updatePayload);
            return Ok(response);
        }

        [HttpDelete]
        [Route("{id}/tasks/{taskId}")]
        public async Task<IActionResult> DeleteTaskAsync(
            Guid id,
            Guid taskId)
        {
            var response = await _projectService.DeleteTaskAsync(id, taskId);
            return Ok(response);
        }
    }
}
