using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Project Manager controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ProjectManagersController : ControllerBase
    { 
        private readonly IProjectManagerService _projectManagerService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="projectManagerService">Project Manager Service</param>
        public ProjectManagersController(IProjectManagerService projectManagerService)
        {
            _projectManagerService = projectManagerService;
        }

        /// <summary>
        /// Search the project managers
        /// </summary>
        /// <param name="criteria">Search criteria</param>
        [HttpPost]
        [Route("project-managers/search")]
        [AuthorizePermission(PermissionCode.ProjectView)]
        [ProducesResponseType(typeof(Response<List<ProjectManagerDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchAsync(
            [FromBody] ProjectManagersCriteria criteria)
        {
            var dbRequest = new Request<ProjectManagersCriteria>(criteria);
            var managers = await _projectManagerService.GetProjectManagersAsync(dbRequest);
            return Ok(managers);
        }

        /// <summary>
        /// Get the project manager by id
        /// </summary>
        /// <param name="id"></param>
        [HttpGet]
        [Route("project-managers/{id}")]
        [AuthorizePermission(PermissionCode.ProjectView)]
        [ProducesResponseType(typeof(Response<ProjectManagerDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var manager = await _projectManagerService.GetProjectManagerAsync(id);
            return Ok(manager);
        }
    }
}
