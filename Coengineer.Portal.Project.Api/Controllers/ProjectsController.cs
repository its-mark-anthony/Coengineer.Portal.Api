using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Project.Api.Controllers
{
    [ApiController]
    [Route("projects")]
    public class ProjectsController : ControllerBase
    { 
        private readonly IProjectService _projectService;

        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var projects = await _projectService.GetProjectsAsync();
            return Ok(projects);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid projectId)
        {
            var project = await _projectService.GetProjectAsync(projectId);
            return Ok(project);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] ProjectCreateDto createEntity)
        {
            var createdEntity = await _projectService.CreateProjectAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync([FromBody] DbRequest request)
        {
            var createdEntity = await _projectService.SearchProjectsAsync(request);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ProjectUpdateDto updateEntity)
        {
            var updatedEntity = await _projectService.UpdateProjectAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _projectService.DeleteProjectAsync(id);
            return Ok(deletedEntity);
        }
    }
}
