using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.Service;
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
        [Route("{id}")]
        public async Task<IActionResult> Get(Guid projectId)
        {
            var project = await _projectService.GetProject(projectId);
            return Ok(project);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromBody] DbRequest request)
        {
            var projects = await _projectService.GetProjects(request);
            return Ok(projects);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProjectCreateDto createEntity)
        {
            var createdEntity = await _projectService.CreateProject(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ProjectUpdateDto updateEntity)
        {
            var updatedEntity = await _projectService.UpdateProject(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deletedEntity = await _projectService.DeleteProject(id);
            return Ok(deletedEntity);
        }
    }
}
