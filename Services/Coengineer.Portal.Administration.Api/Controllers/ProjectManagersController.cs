using System;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("project-managers")]
    public class ProjectManagersController : ControllerBase
    { 
        private readonly IProjectManagerService _projectManagerService;

        public ProjectManagersController(IProjectManagerService projectManagerService)
        {
            _projectManagerService = projectManagerService;
        }

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync(
            [FromBody] ProjectManagersCriteria criteria)
        {
            var dbRequest = new Request<ProjectManagersCriteria>(criteria);
            var managers = await _projectManagerService.GetProjectManagersAsync(dbRequest);
            return Ok(managers);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var manager = await _projectManagerService.GetProjectManagerAsync(id);
            return Ok(manager);
        }
    }
}
