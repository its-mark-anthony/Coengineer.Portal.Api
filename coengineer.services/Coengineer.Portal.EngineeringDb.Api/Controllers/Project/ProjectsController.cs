using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.EngineeringDb.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.EngineeringDb.Api.Controllers
{
    [Authorize]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectsService;

        public ProjectsController(
            IProjectService projectsService
            )
        {
            _projectsService = projectsService;
        }

        [HttpGet]
        [Route("engineeringdb/projects")]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] EngineeringDbProjectsCriteriaDto criteria)
        {
            var response = await _projectsService.GetProjectsAsync(criteria);
            return Ok(response);
        }

        [HttpGet]
        [Route("engineeringdb/projects/{id}")]
        public async Task<IActionResult> GetAsync(
            Guid id)
        {
            var response = await _projectsService.GetProjectAsync(id);
            return Ok(response);
        }
    }
}
