using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [Authorize]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectsController(
            IProjectService projectService,
            ITaskService taskService)
        {
            _projectService = projectService;
        }

        [HttpPost]
        [Route("projects/search")]
        public async Task<IActionResult> SearchAsync(
            [FromBody] ProjectsCriteriaDto criteria)
        {
            var projects = await _projectService.GetProjectsAsync(criteria);
            return Ok(projects);
        }

        [HttpGet]
        [Route("projects/{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var project = await _projectService.GetProjectAsync(id);
            return Ok(project);
        }

        [HttpPost]
        [Route("projects")]
        public async Task<IActionResult> CreateAsync([FromBody] ProjectCreateDto createEntity)
        {
            var createdEntity = await _projectService.CreateProjectAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("projects/{id}")]
        public async Task<IActionResult> UpdateAsync(
            Guid id,
            [FromBody] ProjectUpdateDto updateEntity)
        {
            var updatedEntity = await _projectService.UpdateProjectAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpPatch]
        [Route("projects/{id}")]
        public async Task<IActionResult> PatchAsync(
            Guid id,
            [FromBody] ProjectPatchDto patchEntity)
        {
            var updatedEntity = await _projectService.PatchProjectAsync(id, patchEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("projects/{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _projectService.DeleteProjectAsync(id);
            return Ok(deletedEntity);
        }

        [HttpPost]
        [Route("projects/{id}/clone")]
        public async Task<IActionResult> CloneAsync(
            Guid id,
            [FromBody] ProjectCloneDto payload)
        {
            var clonedEntity = await _projectService.CloneProjectAsync(id, payload);
            return Ok(clonedEntity);
        }

        [HttpGet]
        [Route("projects/cashflow")]
        public async Task<IActionResult> GetProjectCashflowAsync([FromQuery] ProjectCashflowFilterDto filter)
            => Ok(await _projectService.GetProjectCashflowAsync(filter));
    }
}
