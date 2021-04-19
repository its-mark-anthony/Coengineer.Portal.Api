using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Coengineer.Portal.Models;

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
            [FromBody] ProjectManagersCriteria criteria,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<ProjectManagersCriteria>(criteria, page, pageSize);
            var managers = await _projectManagerService.GetEntitiesAsync(dbRequest);
            return Ok(managers);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var manager = await _projectManagerService.GetEntityAsync(id);
            return Ok(manager);
        }
    }
}
